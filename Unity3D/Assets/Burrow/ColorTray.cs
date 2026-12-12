using System;
using System.Collections.Generic;

namespace MosaicBurrow
{
    internal sealed class ColorTray
    {
        internal const int Columns=5, SlotCount=5, VisibleRows=4;
        internal const int BonusSeatCount=2, MaxSlotCount=SlotCount+BonusSeatCount;
        internal readonly Slot[] Slots;
        private readonly bool frontOnly;
        private readonly int baseSeatCount;
        private readonly List<Card>[] lanes=new List<Card>[Columns];
        private DispatchPlan plan;
        internal int Preferred { get; private set; }=-1;
        internal int BonusSeatMask { get; private set; }
        internal int FreeSlot
        {
            get
            {
                for(int i=0;i<Slots.Length;i++)if(Slots[i]==null && IsSeatOpen(i))return i;
                return -1;
            }
        }
        internal int FreePlaces
        {
            get
            {
                int count=0;
                for(int i=0;i<Slots.Length;i++)if(Slots[i]==null && IsSeatOpen(i))count++;
                return count;
            }
        }
        internal bool SupplyEmpty
        {
            get
            {
                for(int i=0;i<Columns;i++)if(lanes[i].Count>0)return false;
                return true;
            }
        }

        internal sealed class Card
        {
            internal readonly int Pigment, Size, Order;
            internal Card(int pigment,int size,int order) => (Pigment,Size,Order)=(pigment,size,order);
        }
        internal sealed class Slot
        {
            internal readonly int Pigment,Lane,Order;
            // Left includes reservations for ants that have not actually launched.
            internal int Left,Reserved;
            // -1 for rounds without a forecast. Planned targets have not reserved a live path yet.
            internal int Planned=-1;
            internal Slot(Card c,int lane) => (Pigment,Left,Lane,Order)=(c.Pigment,c.Size,lane,c.Order);
        }
        internal ColorTray() : this(LevelCatalog.All[^1]) {}
        internal ColorTray(LevelInfo level, int bonusSeatCount=0)
        {
            if(bonusSeatCount<0 || bonusSeatCount>BonusSeatCount)
                throw new ArgumentOutOfRangeException(nameof(bonusSeatCount));
            frontOnly=level.FrontOnly;
            baseSeatCount=level.Seats;
            Slots=new Slot[baseSeatCount+bonusSeatCount];
            for(int i=0;i<Columns;i++) lanes[i]=new List<Card>();
            foreach(var box in level.Deal)
                lanes[box.Lane].Add(new Card(BerryPicture.Symbols.IndexOf(box.Symbol),box.Size,box.Order));
        }
        internal bool IsSeatOpen(int seat) => seat>=0 && seat<Slots.Length &&
            (seat<baseSeatCount || (BonusSeatMask & (1<<(seat-baseSeatCount)))!=0);

        internal bool IsBonusSeatLocked(int seat) => seat>=baseSeatCount && seat<Slots.Length && !IsSeatOpen(seat);

        internal bool UnlockBonusSeat(int seat)
        {
            if(!IsBonusSeatLocked(seat))return false;
            BonusSeatMask |= 1<<(seat-baseSeatCount);
            return true;
        }

        // Campaign restoration applies the mask before loading the saved cards.
        internal void RestoreBonusSeats(int mask)
        {
            int validMask=(1<<(Slots.Length-baseSeatCount))-1;
            if((mask & ~validMask)!=0)throw new ArgumentException("Bonus seats");
            BonusSeatMask=mask;
        }
        [Serializable]
        internal sealed class SavedCard
        {
            public int lane, pigment, size, order, seat;
            public SavedCard(int lane,int pigment,int size,int order,int seat)
            {
                this.lane=lane;this.pigment=pigment;this.size=size;this.order=order;this.seat=seat;
            }
        }
        internal SavedCard[] Capture()
        {
            var all=new List<SavedCard>();
            for(int i=0;i<Columns;i++)
                foreach(var c in lanes[i])all.Add(new SavedCard(i,c.Pigment,c.Size,c.Order,-1));
            for(int i=0;i<Slots.Length;i++){
                var s=Slots[i];
                if(s!=null)all.Add(new SavedCard(s.Lane,s.Pigment,s.Left,s.Order,i));
            }
            return all.ToArray();
        }
        internal void Restore(LevelInfo level,SavedCard[] saved,int preferred)
        {
            if(preferred < -1 || (preferred>=0 && !IsSeatOpen(preferred)))throw new ArgumentException("Seat");
            foreach(var lane in lanes)lane.Clear();
            Array.Clear(Slots,0,Slots.Length);
            plan=null;
            var budget=new Dictionary<int,int>();
            var colors=new Dictionary<int,int>();
            foreach(var box in level.Deal){budget.Add(box.Order,box.Size);colors.Add(box.Order,BerryPicture.Symbols.IndexOf(box.Symbol));}
            foreach(var item in saved){
                if(item.lane<0 || item.lane>=level.Columns || item.seat < -1 || (item.seat>=0 && !IsSeatOpen(item.seat)) ||
                    !budget.TryGetValue(item.order,out int available) || item.pigment!=colors[item.order] ||
                    item.size<=0 || item.size>available)throw new ArgumentException("Card");
                budget[item.order]-=item.size;
                var card=new Card(item.pigment,item.size,item.order);
                if(item.seat<0)lanes[item.lane].Add(card);
                else {
                    if(Slots[item.seat]!=null)throw new ArgumentException("Duplicate seat");
                    Slots[item.seat]=new Slot(card,item.lane);
                }
            }
            Preferred=preferred;
        }
        internal int LaneCount(int column) => column>=0 && column<Columns ? lanes[column].Count : 0;
        internal Card PeekAll(int column,int depth) =>
            column>=0 && column<Columns && depth>=0 && depth<lanes[column].Count ? lanes[column][depth] : null;
        internal Card Peek(int column,int depth)
        {
            if(column<0 || column>=Columns || depth<0 || depth>=VisibleRows)return null;
            return depth<lanes[column].Count?lanes[column][depth]:null;
        }
        internal bool QueueBlocked(int column,int depth) =>
            frontOnly && depth>0 && Peek(column,depth)!=null;

        // A preview describes the exposed part of this card independently of
        // seat/queue eligibility. Available already excludes reserved beads.
        internal int OpenCount(int column,int depth,MosaicRoutes routes)
        {
            var card=Peek(column,depth);
            return card==null ? 0 : Math.Min(card.Size,(plan?.Forecast ?? routes).Available(card.Pigment));
        }

        // With no work in flight and only one place left, a buried front cannot open
        // a path or leave room to play the card behind it. Never generalize the reverse:
        // exposed targets need not be enough to clear a box on the later pictures.
        internal (bool Blocked,bool Teach,int Lane) LastSlotAdvice(MosaicRoutes routes,bool working,int levelIndex,int delivered)
        {
            if(working || !frontOnly || FreePlaces!=1 || SupplyEmpty)return (false,false,-1);
            int ready=0,lane=-1;
            for(int i=0;i<Columns;i++)
                if(OpenCount(i,0,routes)>0){ready++;lane=i;}
            if(ready==0)return (true,false,-1);
            // Only the first five choices on Berry Kitty and Sunny Duckling have
            // the verified property that any exposed front avoids immediate loss.
            bool teach=delivered==0 && (levelIndex==2 || levelIndex==6);
            return (false,teach,teach && ready==1 ? lane : -1);
        }

        private bool SelectableDepth(int depth) => depth>=0 && depth<VisibleRows && (!frontOnly || depth==0);
        internal bool CanPlace(int column,int depth,MosaicRoutes routes) =>
            FreeSlot>=0 && SelectableDepth(depth) && Peek(column,depth)!=null;

        internal bool HasPlacement(MosaicRoutes routes)
        {
            if(FreeSlot<0)return false;
            for(int lane=0;lane<Columns;lane++)
                if(lanes[lane].Count>0 && SelectableDepth(0))return true;
            return false;
        }

        // A reserved first trip stays active while it waits for dispatch.
        internal static bool IsWorking(Slot slot,MosaicRoutes routes) =>
            slot!=null && (slot.Reserved>0 || (slot.Planned>=0 ? slot.Planned>0 : routes.Available(slot.Pigment)>0));

        internal bool Working(MosaicRoutes routes)
        {
            foreach(var slot in Slots)
                if(IsWorking(slot,routes))return true;
            return false;
        }

        internal bool FindRecall(MosaicRoutes routes,out int seat,out int lane,out int depth)
        {
            seat=lane=depth=-1;
            return false;
        }
        internal bool TryPlace(int column,int depth,MosaicRoutes routes,out int seat,out MosaicRoutes.Delivery first)
        {
            seat=-1;first=default;
            var card=Peek(column,depth);
            int free=FreeSlot;
            if(card==null || !SelectableDepth(depth) || free<0)return false;
            seat=Preferred>=0 && Slots[Preferred]==null ? Preferred : free;
            Preferred=-1; Slots[seat]=new Slot(card,column);
            bool hasTarget=plan==null ? routes.TryReserve(card.Pigment,out first) : plan.Place(seat,routes,out first);
            if(hasTarget)Slots[seat].Reserved++;
            lanes[column].RemoveAt(depth);
            return true;
        }

        internal bool TryDispatch(MosaicRoutes routes,ref int turn,out int seat,out MosaicRoutes.Delivery delivery)
        {
            if(plan!=null)return plan.TryDispatch(routes,out seat,out delivery);
            for(int i=0;i<Slots.Length;i++)
            {
                seat=(turn+i)%Slots.Length;
                var slot=Slots[seat];
                if(slot==null || slot.Left<=slot.Reserved || !routes.TryReserve(slot.Pigment,out delivery))continue;
                turn=(seat+1)%Slots.Length;
                return true;
            }
            seat=-1;delivery=default;
            return false;
        }

        internal void PlanDispatch(MosaicRoutes routes,SavedPlan saved=null) => plan=new DispatchPlan(this,routes,saved);
        internal SavedPlan CapturePlan() => plan?.Capture();
        internal int[,] ForecastBoard() => plan?.Forecast.UnclaimedBoard();
        internal Slot ForecastSlot(int logicalSeat) => plan.GetSlot(logicalSeat);

        [Serializable] internal struct PlannedTarget
        {
            public int seat,target;
        }
        [Serializable] internal sealed class SavedPlan
        {
            public int[] seatOrder;
            public PlannedTarget[] targets;

            // JsonUtility can materialize an omitted inline object as two empty
            // arrays. Even a new game with no jobs has one order entry per seat.
            internal bool Empty => (seatOrder==null || seatOrder.Length==0) &&
                                   (targets==null || targets.Length==0);
        }

        // Forecast the settled result of each tap in solver order. Ants can still travel in
        // parallel, but a faster arrival cannot change which bead another box will take.
        private sealed class DispatchPlan
        {
            internal readonly MosaicRoutes Forecast;
            private readonly Slot[] slots;
            private readonly List<PlannedTarget> targets=new();
            // A logically finished box keeps its physical seat until its last departure.
            // Reuse the first free logical seat regardless of which physical seat frees first.
            private readonly int[] seatOrder;

            internal DispatchPlan(ColorTray tray,MosaicRoutes live,SavedPlan saved)
            {
                slots=tray.Slots;
                seatOrder=new int[slots.Length];
                Array.Fill(seatOrder,-1);
                var board=live.UnclaimedBoard();
                Forecast=new MosaicRoutes(board.GetLength(1),board.GetLength(0),BerryPicture.Symbols.Length);
                Forecast.Reset(board);
                int open=0;
                for(int i=0;i<slots.Length;i++)
                {
                    if(tray.IsSeatOpen(i))open++;
                    if(slots[i]!=null)slots[i].Planned=0;
                }
                if(saved!=null && !saved.Empty)
                {
                    Restore(saved,open);
                    return;
                }
                // Older saves already own all queued and walking trips. Forecast only unsent stock.
                int logical=0;
                for(int i=0;i<slots.Length;i++)
                    if(slots[i]!=null && slots[i].Left>slots[i].Reserved)seatOrder[logical++]=i;
                Settle();
            }

            internal Slot GetSlot(int index) => seatOrder[index]<0 ? null : slots[seatOrder[index]];
            internal SavedPlan Capture() => new SavedPlan{seatOrder=(int[])seatOrder.Clone(),targets=targets.ToArray()};

            private void Restore(SavedPlan saved,int open)
            {
                if(saved.seatOrder==null || saved.seatOrder.Length!=slots.Length || saved.targets==null)
                    throw new ArgumentException("Dispatch plan");
                foreach(var job in saved.targets)
                {
                    if((uint)job.seat>=(uint)slots.Length || slots[job.seat]==null)
                        throw new ArgumentException("Planned seat");
                    var slot=slots[job.seat];
                    if(slot.Planned+slot.Reserved>=slot.Left || !Forecast.TryReserveTarget(slot.Pigment,job.target,out var trip))
                        throw new ArgumentException("Planned target");
                    Forecast.Collect(trip);
                    slot.Planned++;
                    targets.Add(job);
                }
                var assigned=new bool[slots.Length];
                for(int i=0;i<seatOrder.Length;i++)
                {
                    int seat=saved.seatOrder[i];
                    if(seat==-1)continue;
                    if(i>=open || (uint)seat>=(uint)slots.Length || slots[seat]==null || assigned[seat])
                        throw new ArgumentException("Planned order");
                    assigned[seat]=true;
                    seatOrder[i]=seat;
                }
                for(int i=0;i<slots.Length;i++)
                {
                    var slot=slots[i];
                    if(slot==null)continue;
                    if(assigned[i]!=(slot.Left>slot.Reserved+slot.Planned) ||
                        (assigned[i] && Forecast.Available(slot.Pigment)>0))
                        throw new ArgumentException("Unfinished dispatch plan");
                }
            }

            internal bool Place(int seat,MosaicRoutes live,out MosaicRoutes.Delivery first)
            {
                first=default;
                int logical=Array.IndexOf(seatOrder,-1);
                seatOrder[logical]=seat;
                slots[seat].Planned=0;
                // Match TryPlace followed by the solver's full passes over all occupied seats.
                int start=targets.Count;
                bool hasFirst=Allocate(logical);
                Settle();
                return hasFirst && Reserve(start,live,out first);
            }

            private void Settle()
            {
                bool advanced;
                do
                {
                    advanced=false;
                    for(int i=0;i<seatOrder.Length;i++)if(Allocate(i))advanced=true;
                }while(advanced);
            }

            private bool Allocate(int index)
            {
                var slot=GetSlot(index);
                if(slot==null || !Forecast.TakeNext(slot.Pigment,out int target))return false;
                targets.Add(new PlannedTarget{seat=seatOrder[index],target=target});
                slot.Planned++;
                if(slot.Planned+slot.Reserved==slot.Left)seatOrder[index]=-1;
                return true;
            }

            private bool Reserve(int index,MosaicRoutes live,out MosaicRoutes.Delivery trip)
            {
                var job=targets[index];
                var slot=slots[job.seat];
                if(!live.TryReserveTarget(slot.Pigment,job.target,out trip))return false;
                targets.RemoveAt(index);
                slot.Planned--;
                return true;
            }

            internal bool TryDispatch(MosaicRoutes live,out int seat,out MosaicRoutes.Delivery trip)
            {
                // A nearer planned bead may be hidden behind a worker's target. Other open
                // destinations can launch now, but only by their originally assigned boxes.
                for(int i=0;i<targets.Count;i++)
                {
                    seat=targets[i].seat;
                    if(Reserve(i,live,out trip))return true;
                }
                seat=-1;trip=default;
                return false;
            }
        }

        internal void TapSlot(int seat)
        {
            if(!IsSeatOpen(seat) || Slots[seat]!=null)return;
            Preferred=Preferred==seat?-1:seat;
        }
        internal void Depart(int seat,bool reserved=false)
        {
            var slot=Slots[seat];
            if(slot==null || (reserved ? slot.Reserved<=0 : slot.Left<=slot.Reserved))
                throw new InvalidOperationException("No ant to dispatch from this slot.");
            if(reserved)slot.Reserved--;
            if(--slot.Left==0)Slots[seat]=null;
        }
    }
}
