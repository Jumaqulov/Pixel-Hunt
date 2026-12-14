using System;
using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        // An atomic snapshot holds unsent stock and its reserved trips, plus all departed ants.
        // A departed ant keeps its original crate and seat even after another crate takes that seat.
        [Serializable] private sealed class Snapshot
        {
            public int version, level, unlocked, preferred, turn, hintsLeft;
            public int speedBoostsLeft, bonusSeatMask;
            public bool fast, tutorialDone, hintUsed, countAtDeparture;
            public float nextLaunch;
            public long collection, failedMask, stars, starsHigh, energyAnchorUtc;
            public int[] delivered;
            public ColorTray.SavedCard[] cards;
            public ColorTray.SavedPlan dispatchPlan;
            public SavedTrip[] trips;
            public EnergySave energyState;
        }

        [Serializable] private sealed class SavedTrip
        {
            public int seat, target, order;
            public bool queued, carrying;
            public float elapsed;
            public int[] path;
        }

        private const int SaveVersion=3, OriginalAlbumSize=10;
        private readonly HashSet<int> delivered=new();
        private long collectedMask, failedMask;
        private long reportedCollection = -1;
        private StarLedger starLedger;
        private bool dirty, tutorialDone, hintUsed;
        internal int LastEarnedStars { get; private set; } = StarLedger.MaxStarsPerLevel;
        internal int Stars(int index) => starLedger.Get(collectedMask, index);
        internal int TotalStars => starLedger.Total(collectedMask, LevelCatalog.All.Length);
        internal int MaxTotalStars => LevelCatalog.All.Length * StarLedger.MaxStarsPerLevel;
        private int deliveriesSinceSave, savedProgress;
        private bool savedCarrying, saveImmediate;
        private float nextCheckpoint, savedWaveTime;
        private bool campaignBlocked, campaignWriteFailed, energyWriteFailed;
        private float nextSaveRetry;
        private bool SaveRetryDue => !campaignBlocked && (campaignWriteFailed || energyWriteFailed) &&
            Time.unscaledTime >= nextSaveRetry;
        private EnergySave restoredEnergy;
        private long restoredEnergyAnchorUtc;
        internal bool SaveFailed => campaignBlocked || campaignWriteFailed || energyWriteFailed;
        internal bool ArchivedCampaign { get; private set; }
        internal bool Collected(int index) => (collectedMask & (1L<<index))!=0;
        internal int NextMissing {
            get {
                for(int i=0;i<LevelCatalog.All.Length;i++)if(!Collected(i))return i;
                return -1;
            }
        }
        private int Frontier => NextMissing<0 ? LevelCatalog.All.Length-1 : NextMissing;
        private int Unlocked => Frontier;

        // The album is a validated contiguous prefix. Report it once per session
        // and after a new postcard commits, including after a failed save retries.
        private void ReportAlbum()
        {
            if(campaignBlocked || campaignWriteFailed || collectedMask==reportedCollection)return;
            int firstMissing=NextMissing;
            CrazyPortal.ReportCompletion(firstMissing<0 ? 100 : firstMissing*100/LevelCatalog.All.Length);
            reportedCollection=collectedMask;
        }

        private void ReadAlbum(Snapshot state)
        {
            int count=LevelCatalog.All.Length;
            long mask=state.collection, albumMask=(1L<<count)-1;
            if(mask<0 || mask>albumMask || (mask & (mask+1))!=0)
                throw new ArgumentException("Album");
            collectedMask=mask;
            starLedger=new StarLedger(state.stars,state.starsHigh).Sanitize(collectedMask,count);
            failedMask=state.failedMask & albumMask;
            // A completed older catalog saved its last picture as the frontier, even during a replay.
            int previousSize=state.unlocked+1;
            bool previousAlbumComplete=(previousSize is OriginalAlbumSize or 20 or 30 or 40) &&
                mask==(1L<<previousSize)-1 && state.level<=state.unlocked;
            if((state.unlocked!=Unlocked && !previousAlbumComplete) || state.level<0 || state.level>Frontier)
                throw new ArgumentException("Level");
        }

        // Switching pictures is safe only from a completed or untouched board. Viewing an
        // existing postcard during an active round must never replace that round's save.
        private bool BoardUntouched
        {
            get
            {
                // A player can already have spent a boost or earned a seat before
                // the first card leaves. Neither restart nor Album may discard it.
                if (Tray == null || Progress != 0 || Working || Fast || hintUsed || Tray.BonusSeatMask != 0)
                    return false;
                for (int i = 0; i < Tray.Slots.Length; i++)
                    if (Tray.Slots[i] != null) return false;
                return true;
            }
        }
        internal bool CanStartPicture(int index) =>
            (Cleared || (HasStarted && BoardUntouched)) && index>=0 && index<=Frontier;
        internal void StartPicture(int index)
        {
            if(!CanStartPicture(index))return;
            if(OutOfEnergy){OpenEnergy();return;}
            // Album Play resumes the current uncollected picture. A boost, bonus seat
            // or hint can already be in use before the first card leaves the tray.
            if(index!=LevelIndex || Collected(index))
            {
                failedMask&=~(1L<<index);
                PrepareLevel(index);
            }
            EnterBoard();
            Save();
        }
        internal void NextPicture()
        {
            StartPicture(NextMissing);
        }

        private SavedTrip CaptureTrip(int seat,int order,MosaicRoutes.Delivery d,bool queued,bool carrying,float elapsed)
        {
            var path=new int[d.Path.Length];
            for(int i=0;i<path.Length;i++)path[i]=(d.Path[i].Row+1)*(Width+2)+d.Path[i].Column+1;
            return new SavedTrip{seat=seat,order=order,target=d.Row*Width+d.Column,queued=queued,carrying=carrying,elapsed=elapsed,path=path};
        }

        // Capture gameplay only. The previous move must never become a nested
        // history, and a failed tap must never replace the last successful move.
        private Snapshot CaptureBoard()
        {
            var trips=new List<SavedTrip>(pending.Count+workers.Count);
            foreach(var q in pending)trips.Add(CaptureTrip(q.Seat,Tray.Slots[q.Seat].Order,q.Trip,true,false,0));
            foreach(var w in workers)
            {
                float checkpointElapsed=(waveTime-w.Started)*WalkSpeed/CheckpointWalkSpeed;
                trips.Add(CaptureTrip(w.Slot,w.Order,w.Delivery,false,w.Actor.HasCargo,checkpointElapsed));
            }
            var arrivals=new int[delivered.Count];delivered.CopyTo(arrivals);
            return new Snapshot{
                version=SaveVersion,level=LevelIndex,unlocked=Unlocked,collection=collectedMask,preferred=Tray.Preferred,
                turn=turn,stars=starLedger.Low,starsHigh=starLedger.High,failedMask=failedMask,fast=Fast,tutorialDone=tutorialDone,
                hintUsed=hintUsed,hintsLeft=HintsLeft,speedBoostsLeft=SpeedBoostsLeft,countAtDeparture=true,
                bonusSeatMask=Tray.BonusSeatMask,
                dispatchPlan=Tray.CapturePlan(),
                nextLaunch=Mathf.Max(0,nextDispatch-waveTime),energyAnchorUtc=wallet.AnchorUtc,
                delivered=arrivals,cards=Tray.Capture(),trips=trips.ToArray(),energyState=CaptureEnergy()
            };
        }

        private bool HasCarryingWorker()
        {
            for(int i=0;i<workers.Count;i++)
                if(workers[i].Actor.HasCargo)return true;
            return false;
        }

        private bool RecordSaveResult(bool success, bool campaign)
        {
            if (campaign)
            {
                campaignWriteFailed = !success;
                // The campaign owns the wallet once a round has started.
                energyWriteFailed = false;
            }
            else energyWriteFailed = !success;
            if (!success)
            {
                // An ownership conflict needs a reload. For a transient failure,
                // retry the latest state, never a cached copy of an older round.
                campaignBlocked = ProgressStore.RequiresReload();
                nextSaveRetry = Time.unscaledTime + 2.5f;
            }
            return success;
        }

        private void Save(bool forceRetry = false)
        {
            // Browsing the album, changing settings or blurring a new home
            // screen must not turn the first Play button into Continue.
            if(!HasStarted || !initialized || Tray==null || campaignBlocked)return;
            if(campaignWriteFailed && !forceRetry && !SaveRetryDue)return;
            var data=CaptureBoard();
            if(!RecordSaveResult(ProgressStore.Write(JsonUtility.ToJson(data)), campaign: true))
            {
                dirty=true;
                return;
            }
            MarkCheckpoint();
            ReportAlbum();
        }

        private void MarkCheckpoint()
        {
            dirty=false;saveImmediate=false;deliveriesSinceSave=0;
            savedProgress=Progress;savedCarrying=HasCarryingWorker();
            savedWaveTime=waveTime;
            nextCheckpoint=Time.unscaledTime+2.5f;
        }

        private void FlushCheckpoint()
        {
            if (!HasStarted)
            {
                if (energyWriteFailed) SaveEnergy();
                return;
            }
            // A restored campaign can sit on Home in a second tab. Do not
            // republish it just because the tab lost focus or opened a menu.
            // Ant travel between pickups advances even while dirty is false.
            bool moved = waveTime != savedWaveTime && (workers.Count != 0 || pending.Count != 0);
            if (dirty || moved || campaignWriteFailed) Save(forceRetry: true);
        }

        private void OnApplicationPause(bool paused){if(paused)FlushCheckpoint();}
        private void OnApplicationFocus(bool focused){if(!focused)FlushCheckpoint();}

        private void LoadCampaign()
        {
            try {
                if(!ProgressStore.ReadCampaign(out string json,out bool original))
                    throw new InvalidOperationException("Storage unavailable");
                if(json==null){starLedger=default;failedMask=0;hintUsed=false;restoredEnergyAnchorUtc=0;PrepareLevel(0);return;}
                // Omitted stock gets tutorial defaults only. An explicit zero always stays zero.
                var state=new Snapshot{hintsLeft=-1,speedBoostsLeft=-1};
                JsonUtility.FromJsonOverwrite(json,state);
                if(original && (state.version==1 || state.version==2)){
                    ArchivedCampaign=true;
                    starLedger=default;failedMask=0;hintUsed=false;restoredEnergyAnchorUtc=0;
                    PrepareLevel(0);
                    return;
                }
                if(state.version!=SaveVersion)throw new ArgumentException("Save version");
                ReadAlbum(state);
                PrepareLevel(state.level,state.bonusSeatMask);
                Fast=state.fast;
                Restore(state);
                restoredEnergy=state.energyState;
                restoredEnergyAnchorUtc=state.energyAnchorUtc;
                HasStarted=true;
                // Only publish a compatible checkpoint after validating its album, slots and routes.
                if(original)RecordSaveResult(ProgressStore.Write(json), campaign: true);
            } catch(Exception error) {
                Debug.LogWarning("Invalid PixelHunt checkpoint: "+error.Message);
                // Never replace an unreadable or newer save with an empty board on focus loss.
                campaignBlocked=true;
                collectedMask=0;starLedger=default;failedMask=0;hintUsed=false;restoredEnergyAnchorUtc=0;
                HasStarted=false;
                PrepareLevel(0);
                Notify(()=>Words.RestoreFailed);
            }
            finally { SyncPause(); ReportAlbum(); }
        }

        private void Restore(Snapshot state)
        {
            Tray.Restore(Level,state.cards,state.preferred);
            if(state.turn<0 || state.turn>=Tray.Slots.Length || float.IsNaN(state.nextLaunch) || float.IsInfinity(state.nextLaunch))
                throw new ArgumentException("Dispatch");
            turn=state.turn;nextDispatch=Mathf.Clamp(state.nextLaunch,0,DispatchInterval);
            tutorialDone=state.tutorialDone;hintUsed=state.hintUsed;
            int cellCount=Width*Height;
            var boardCopy=(int[,])tileColors.Clone();
            var remaining=new int[CrewNames.Length];
            foreach(int p in tileColors)if(p>=0)remaining[p]++;
            foreach(int id in state.delivered){
                if(id<0 || id>=cellCount || !delivered.Add(id))throw new ArgumentException("Duplicate arrival");
                int row=id/Width,col=id%Width,color=tileColors[row,col];
                if(color<0)throw new ArgumentException("Empty cell");
                remaining[color]--;boardCopy[row,col]=-1;batches[color].Take(beadIds[row,col]);
            }
            var budget=new Dictionary<int,(int Pigment,int Size)>();
            foreach(var box in Level.Deal)budget.Add(box.Order,(BerryPicture.Symbols.IndexOf(box.Symbol),box.Size));
            foreach(var card in state.cards){
                remaining[card.pigment]-=card.size;
                var original=budget[card.order];
                budget[card.order]=(original.Pigment,original.Size-card.size);
            }
            Progress=delivered.Count;
            autoFast=Tray.SupplyEmpty && !Cleared;
            if(Cleared)LastEarnedStars=Stars(LevelIndex);
            if(Cleared && !Collected(LevelIndex))throw new ArgumentException("Missing postcard");
            var targets=new HashSet<int>();
            var legacyDepartures=new int[Tray.Slots.Length];
            foreach(var t in state.trips){
                if(t.target<0 || t.target>=cellCount || tileColors[t.target/Width,t.target%Width]<0 ||
                    delivered.Contains(t.target) || !targets.Add(t.target) ||
                    !Tray.IsSeatOpen(t.seat) || (t.carrying && t.queued))
                    throw new ArgumentException("Trip");
                int pigment=tileColors[t.target/Width,t.target%Width];
                if(t.queued || !state.countAtDeparture){
                    var slot=Tray.Slots[t.seat];
                    if(slot==null || slot.Pigment!=pigment || (state.countAtDeparture && t.order!=slot.Order))
                        throw new ArgumentException("Trip crate");
                    t.order=slot.Order;
                    if(t.queued)slot.Reserved++;
                    else legacyDepartures[t.seat]++;
                    if(slot.Reserved+legacyDepartures[t.seat]>slot.Left)
                        throw new ArgumentException("Reserved quantity");
                }else{
                    if(!budget.TryGetValue(t.order,out var crate) || crate.Pigment!=pigment || crate.Size<=0)
                        throw new ArgumentException("Departed quantity");
                    budget[t.order]=(crate.Pigment,crate.Size-1);
                    remaining[pigment]--;
                }
                if(t.carrying)boardCopy[t.target/Width,t.target%Width]=-1;
            }
            foreach(int delta in remaining)if(delta!=0)throw new ArgumentException("Bead inventory");
            // Older v3 records included ants already walking in the crate's count.
            for(int seat=0;seat<legacyDepartures.Length;seat++)
                for(int i=0;i<legacyDepartures[seat];i++)Tray.Depart(seat);
            navigation.Reset(boardCopy);
            float savedSpeed=state.countAtDeparture ? CheckpointWalkSpeed : LegacyWalkSpeed;
            foreach(var t in state.trips){
                var path=new (int Row,int Column)[t.path.Length];
                int r=Height,c=Width/2;
                if(path.Length==0 || path.Length>(Width+2)*(Height+2))throw new ArgumentException("Path length");
                for(int i=0;i<path.Length;i++){
                    int y=t.path[i]/(Width+2)-1,x=t.path[i]%(Width+2)-1;
                    if(y< -1 || y>Height || x< -1 || x>Width ||
                        Math.Abs(y-r)+Math.Abs(x-c)!=(i==0?0:1) ||
                        (y>=0 && y<Height && x>=0 && x<Width && boardCopy[y,x]>=0))
                        throw new ArgumentException("Obstructed route");
                    r=y;c=x;path[i]=(r,c);
                }
                int row=t.target/Width,col=t.target%Width;
                if(Math.Abs(row-r)+Math.Abs(col-c)!=1)throw new ArgumentException("Unreachable destination");
                var trip=new MosaicRoutes.Delivery(row,col,tileColors[row,col],path);
                if(!t.carrying)navigation.RestoreReservation(trip);
                if(t.queued){pending.Enqueue((t.seat,trip));continue;}
                // Preserve distance along this exact route, including the return leg.
                float distance=t.elapsed*savedSpeed;
                float elapsed=distance/WalkSpeed;
                var w=Spawn(t.seat,t.order,trip,elapsed);
                float outLen=w.Outbound.Length, totalLen=outLen+w.Inbound.Length;
                if(float.IsNaN(distance) || float.IsInfinity(distance) || distance<0)throw new ArgumentException("Trip time");
                float clamped=t.carrying ? Mathf.Clamp(distance,outLen+outLen*0.000002f,totalLen-totalLen*0.000002f) :
                    Mathf.Min(distance,outLen-outLen*0.000002f);
                if(Mathf.Abs(elapsed*WalkSpeed-clamped)>0.0001f || (elapsed*WalkSpeed>=outLen)!=t.carrying || elapsed*WalkSpeed>=totalLen){
                    w=new Worker(w.Slot,w.Order,w.Delivery,w.Pigment,waveTime-clamped/WalkSpeed,w.Outbound,w.Inbound,w.Actor);
                    workers[workers.Count-1]=w;
                }
                if(t.carrying)AttachCargo(w);
                MoveAnt(w,1,restoring:true);
            }
            // Rebuild the forecast only after restoring the precise queued and airborne targets.
            if(SupportsBonusSeats)Tray.PlanDispatch(navigation,state.dispatchPlan);
            foreach(var batch in batches)batch?.Flush();
            if(tutorialDone)HintLane=-1;else ApplyOpeningHint();
            HintsLeft=UnlimitedHints || (ShowLessons && state.hintsLeft==-1) ?
                FreeHintsPerLevel : Mathf.Clamp(state.hintsLeft,0,FreeHintsPerLevel);
            SpeedBoostsLeft=ShowLessons && state.speedBoostsLeft==-1 ?
                InitialSpeedBoosts : Mathf.Clamp(state.speedBoostsLeft,0,InitialSpeedBoosts);
            MarkCheckpoint();
        }
    }
}
