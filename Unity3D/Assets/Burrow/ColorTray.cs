using System;
using System.Collections.Generic;

namespace MosaicBurrow
{
    internal sealed class ColorTray
    {
        internal const int Columns=5, SlotCount=5, VisibleRows=4;
        internal readonly Slot[] Slots;
        private readonly bool frontOnly;
        private readonly List<Card>[] lanes=new List<Card>[Columns];
        internal int Preferred { get; private set; }=-1;
        internal int FreeSlot => Array.IndexOf(Slots,null);

        internal sealed class Card
        {
            internal readonly int Pigment, Size, Order;
            internal Card(int pigment,int size,int order) => (Pigment,Size,Order)=(pigment,size,order);
        }
        internal sealed class Slot
        {
            internal readonly int Pigment,Lane,Order;
            internal int Left,Flying;
            internal Slot(Card c,int lane) => (Pigment,Left,Lane,Order,Flying)=(c.Pigment,c.Size,lane,c.Order,1);
        }
        internal ColorTray() : this(LevelCatalog.All[5]) {}
        internal ColorTray(LevelInfo level)
        {
            frontOnly=level.FrontOnly;
            Slots=new Slot[level.Seats];
            for(int i=0;i<Columns;i++) lanes[i]=new List<Card>();
            foreach(var box in level.Deal)
                lanes[box.Lane].Add(new Card(BerryPicture.Symbols.IndexOf(box.Symbol),box.Size,box.Order));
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
            if(preferred < -1 || preferred>=Slots.Length)throw new ArgumentException("Seat");
            foreach(var lane in lanes)lane.Clear();
            Array.Clear(Slots,0,Slots.Length);
            var budget=new Dictionary<int,int>();
            var colors=new Dictionary<int,int>();
            foreach(var box in level.Deal){budget.Add(box.Order,box.Size);colors.Add(box.Order,BerryPicture.Symbols.IndexOf(box.Symbol));}
            foreach(var item in saved){
                if(item.lane<0 || item.lane>=level.Columns || item.seat < -1 || item.seat>=Slots.Length ||
                    !budget.TryGetValue(item.order,out int available) || item.pigment!=colors[item.order] ||
                    item.size<=0 || item.size>available)throw new ArgumentException("Card");
                budget[item.order]-=item.size;
                var card=new Card(item.pigment,item.size,item.order);
                if(item.seat<0)lanes[item.lane].Add(card);
                else {
                    if(Slots[item.seat]!=null)throw new ArgumentException("Duplicate seat");
                    Slots[item.seat]=new Slot(card,item.lane){Flying=0};
                }
            }
            Preferred=preferred;
        }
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
            FreeSlot>=0 && SelectableDepth(depth) && OpenCount(column,depth,routes)>0;

        internal bool HasPlacement(MosaicRoutes routes)
        {
            if(FreeSlot<0)return false;
            for(int lane=0;lane<Columns;lane++)
                for(int d=0;SelectableDepth(d) && d<lanes[lane].Count;d++)
                    if(OpenCount(lane,d,routes)>0)return true;
            return false;
        }

        // Flying includes the reserved first trip even while it waits for dispatch.
        // Between trips a newly exposed target makes this slot active immediately.
        internal static bool IsWorking(Slot slot,MosaicRoutes routes) =>
            slot!=null && (slot.Flying>0 || (slot.Left>0 && routes.Available(slot.Pigment)>0));

        internal bool Working(MosaicRoutes routes)
        {
            foreach(var slot in Slots)
                if(IsWorking(slot,routes))return true;
            return false;
        }

        // Return coordinates in the *current* tray for highlighting. With no
        // workers and no dispatchable slot the returned pigment is blocked.
        // Inserting it at depth zero can hide a previously visible candidate.
        internal bool FindRecall(MosaicRoutes routes,out int seat,out int lane,out int depth)
        {
            seat=lane=depth=-1;
            if(Working(routes) || HasPlacement(routes))return false;
            int best=0,order=int.MaxValue;
            for(int s=0;s<Slots.Length;s++)
            {
                var slot=Slots[s];
                if(slot==null || slot.Flying!=0 || slot.Left<=0)continue;
                for(int c=0;c<Columns;c++)
                    for(int d=0;d<lanes[c].Count && SelectableDepth(d+(c==slot.Lane?1:0));d++)
                    {
                        int available=OpenCount(c,d,routes);
                        var card=lanes[c][d];
                        // Prefer the largest immediate harvest. Break ties by
                        // deal order, retaining earlier active cards when possible.
                        if(available==0 || available<best || (available==best &&
                            (card.Order>order || (card.Order==order && slot.Order<=Slots[seat].Order))))continue;
                        best=available;order=card.Order;seat=s;lane=c;depth=d;
                    }
            }
            return seat>=0;
        }
        internal bool TryPlace(int column,int depth,MosaicRoutes routes,out int seat,out MosaicRoutes.Delivery first)
        {
            seat=-1;first=default;
            var card=Peek(column,depth);
            // The same path search that sends the ant must succeed before the tray changes.
            if(card==null || !SelectableDepth(depth) || FreeSlot<0 || !routes.TryReserve(card.Pigment,out first))return false;
            seat=Preferred>=0 && Slots[Preferred]==null ? Preferred : FreeSlot;
            Preferred=-1; Slots[seat]=new Slot(card,column);
            lanes[column].RemoveAt(depth);
            return true;
        }
        internal void TapSlot(int seat)
        {
            var slot=Slots[seat];
            if(slot==null){Preferred=Preferred==seat?-1:seat;return;}
            int spare=slot.Left-slot.Flying;
            if(spare>0)lanes[slot.Lane].Insert(0,new Card(slot.Pigment,spare,slot.Order));
            slot.Left=slot.Flying;
            if(slot.Left==0)Slots[seat]=null;
        }
        internal void Arrive(int seat)
        {
            var slot=Slots[seat];slot.Flying--;
            if(--slot.Left==0)Slots[seat]=null;
        }
    }
}
