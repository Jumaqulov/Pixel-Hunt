using System;
using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        // One atomic snapshot holds both the inventory and the trips consuming it.
        // A picked bead is absent from the board but still belongs to its seat until arrival.
        [Serializable] private sealed class Snapshot
        {
            public int version, level, unlocked, collection, preferred, turn;
            public bool fast, tutorialDone;
            public float nextLaunch;
            public int[] delivered;
            public ColorTray.SavedCard[] cards;
            public SavedTrip[] trips;
        }

        [Serializable] private sealed class SavedTrip
        {
            public int seat, target;
            public bool queued, carrying;
            public float elapsed;
            public int[] path;
        }

        private const int SaveVersion=3;
        private readonly HashSet<int> delivered=new();
        private int collectedMask;
        private bool dirty, tutorialDone;
        private float nextCheckpoint;
        internal bool SaveFailed { get; private set; }
        internal bool Collected(int index) => (collectedMask & (1<<index))!=0;
        internal int NextMissing {
            get {
                for(int i=0;i<LevelCatalog.All.Length;i++)if(!Collected(i))return i;
                return -1;
            }
        }
        private int Frontier => NextMissing<0 ? LevelCatalog.All.Length-1 : NextMissing;
        private int Unlocked => Frontier;

        private void ReadAlbum(Snapshot state)
        {
            int mask=state.collection;
            if(mask<0 || mask>=(1<<LevelCatalog.All.Length) || (mask & (mask+1))!=0)
                throw new ArgumentException("Album");
            collectedMask=mask;
            if(state.unlocked!=Unlocked || state.level<0 || state.level>Frontier)
                throw new ArgumentException("Level");
        }

        // Switching pictures is safe only from a completed board. Viewing an
        // existing postcard during a round must never replace that round's save.
        internal bool CanStartPicture(int index) =>
            Cleared && index>=0 && index<=Frontier;
        internal void StartPicture(int index)
        {
            if(!CanStartPicture(index))return;
            if(OutOfEnergy){OpenEnergy();return;}
            PrepareLevel(index);
            EnterBoard();
            Save();
        }
        internal void NextPicture()
        {
            StartPicture(NextMissing);
        }

        private SavedTrip CaptureTrip(int seat,MosaicRoutes.Delivery d,bool queued,bool carrying,float elapsed)
        {
            var path=new int[d.Path.Length];
            for(int i=0;i<path.Length;i++)path[i]=(d.Path[i].Row+1)*(Width+2)+d.Path[i].Column+1;
            return new SavedTrip{seat=seat,target=d.Row*Width+d.Column,queued=queued,carrying=carrying,elapsed=elapsed,path=path};
        }

        // Capture gameplay only. The previous move must never become a nested
        // history, and a failed tap must never replace the last successful move.
        private Snapshot CaptureBoard()
        {
            var trips=new List<SavedTrip>(pending.Count+workers.Count);
            foreach(var q in pending)trips.Add(CaptureTrip(q.Seat,q.Trip,true,false,0));
            foreach(var w in workers)trips.Add(CaptureTrip(w.Slot,w.Delivery,false,w.Actor.Cargo!=null,waveTime-w.Started));
            var arrivals=new int[delivered.Count];delivered.CopyTo(arrivals);
            return new Snapshot{
                version=SaveVersion,level=LevelIndex,unlocked=Unlocked,collection=collectedMask,preferred=Tray.Preferred,
                turn=turn,fast=Fast,tutorialDone=tutorialDone,nextLaunch=Mathf.Max(0,nextDispatch-waveTime),
                delivered=arrivals,cards=Tray.Capture(),trips=trips.ToArray()
            };
        }

        private void Save()
        {
            // Browsing the album, changing settings or blurring a new home
            // screen must not turn the first Play button into Continue.
            if(!HasStarted || !initialized || Tray==null)return;
            var data=CaptureBoard();
            SaveFailed=!ProgressStore.Write(JsonUtility.ToJson(data));
            dirty=false;nextCheckpoint=Time.unscaledTime+1;
        }

        private void OnApplicationPause(bool paused){if(paused)Save();}
        private void OnApplicationFocus(bool focused){if(!focused)Save();}

        private void LoadCampaign()
        {
            string json=ProgressStore.Read();
            try {
                if(string.IsNullOrEmpty(json)){PrepareLevel(0);return;}
                var state=JsonUtility.FromJson<Snapshot>(json);
                if(state!=null && state.version>0 && state.version<SaveVersion){
                    collectedMask=0;HasStarted=false;PrepareLevel(0);ProgressStore.Write("");return;
                }
                if(state==null || state.version!=SaveVersion)throw new ArgumentException("Save version");
                ReadAlbum(state);
                PrepareLevel(state.level);
                Fast=state.fast;
                Restore(state,WalkSpeed);
                HasStarted=true;
            } catch(Exception error) {
                Debug.LogWarning("Invalid PixelHunt checkpoint: "+error.Message);
                PrepareLevel(Frontier);
                HasStarted=collectedMask!=0;
                Notify(()=>Words.RestoreFailed);
                Save();
            }
            finally { SyncPause(); }
        }

        private void Restore(Snapshot state,float savedSpeed)
        {
            Tray.Restore(Level,state.cards,state.preferred);
            if(state.turn<0 || state.turn>=Tray.Slots.Length || float.IsNaN(state.nextLaunch) || float.IsInfinity(state.nextLaunch))
                throw new ArgumentException("Dispatch");
            turn=state.turn;nextDispatch=Mathf.Clamp(state.nextLaunch,0,DispatchInterval);
            tutorialDone=state.tutorialDone;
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
            foreach(var card in state.cards)remaining[card.pigment]-=card.size;
            foreach(int delta in remaining)if(delta!=0)throw new ArgumentException("Bead inventory");
            Progress=delivered.Count;
            if(Cleared && !Collected(LevelIndex))throw new ArgumentException("Missing postcard");
            var targets=new HashSet<int>();
            foreach(var t in state.trips){
                if(t.target<0 || t.target>=cellCount || tileColors[t.target/Width,t.target%Width]<0 ||
                    delivered.Contains(t.target) || !targets.Add(t.target) ||
                    t.seat<0 || t.seat>=Tray.Slots.Length || (t.carrying && t.queued))
                    throw new ArgumentException("Trip");
                var slot=Tray.Slots[t.seat];
                if(slot==null || slot.Pigment!=tileColors[t.target/Width,t.target%Width] || ++slot.Flying>slot.Left)
                    throw new ArgumentException("Reserved quantity");
                if(t.carrying)boardCopy[t.target/Width,t.target%Width]=-1;
            }
            navigation.Reset(boardCopy);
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
                float elapsed=savedSpeed==WalkSpeed ? t.elapsed : distance/WalkSpeed;
                var w=Spawn(t.seat,trip,elapsed);
                float length=w.Path.Length;
                if(float.IsNaN(distance) || float.IsInfinity(distance) || distance<0 || distance>=2*length ||
                    (distance>=length)!=t.carrying)throw new ArgumentException("Trip time");
                // Division by the new speed can round onto the pickup or arrival.
                // Keep the stored cargo phase authoritative until the first real tick.
                if((elapsed*WalkSpeed>=length)!=t.carrying || elapsed*WalkSpeed>=2*length){
                    float epsilon=length*0.000002f;
                    float adjusted=t.carrying ? Mathf.Clamp(distance,length+epsilon,2*length-epsilon) : length-epsilon;
                    w=new Worker(w.Slot,w.Delivery,w.Pigment,waveTime-adjusted/WalkSpeed,w.Path,w.Actor);
                    workers[workers.Count-1]=w;
                }
                if(t.carrying)AttachCargo(w);
                MoveAnt(w,1,restoring:true);
            }
            foreach(var batch in batches)batch?.Flush();
            if(tutorialDone)HintLane=-1;else ApplyOpeningHint();
            nextCheckpoint=Time.unscaledTime+1;
        }
    }
}
