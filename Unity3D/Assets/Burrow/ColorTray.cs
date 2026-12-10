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
            return card==null ? 0 : Math.Min(card.Size,routes.Available(card.Pigment));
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
            slot!=null && (slot.Reserved>0 || routes.Available(slot.Pigment)>0);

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
            bool hasTarget=routes.TryReserve(card.Pigment,out first);
            seat=Preferred>=0 && Slots[Preferred]==null ? Preferred : free;
            Preferred=-1; Slots[seat]=new Slot(card,column){Reserved=hasTarget?1:0};
            lanes[column].RemoveAt(depth);
            return true;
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
