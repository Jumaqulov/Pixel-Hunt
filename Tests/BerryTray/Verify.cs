using System;
using System.Collections.Generic;
using MosaicBurrow;

internal static class Verify
{
    private static void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
    private static int Pig(char symbol) => BerryPicture.Symbols.IndexOf(symbol);
    private static (ColorTray Tray,MosaicRoutes Routes) Fresh(LevelInfo level=null)
    {
        level ??= LevelCatalog.All[5];
        int height=level.Rows.Length, width=level.Rows[0].Length;
        var board=new int[height,width];
        for(int r=0;r<height;r++)for(int c=0;c<width;c++)board[r,c]=Pig(level.Rows[r][c]);
        var nav=new MosaicRoutes(width,height,BerryPicture.Symbols.Length);
        nav.Reset(board);
        return(new ColorTray(level),nav);
    }

    private static void ValidateCatalog()
    {
        var all=LevelCatalog.All;
        Check(all.Length==7 && all[2].Name=="Moon Cat" && all[5].Name=="Berry Swirl" && all[6].Name=="Ruby Cap",
            "The two bridge pictures must follow Moon Cat and precede Berry Swirl.");
        Check(all[3].Rows.Length*all[3].Rows[0].Length is >=200 and <=300,"First bridge size.");
        Check(all[4].Rows.Length*all[4].Rows[0].Length is >=400 and <=550,"Second bridge size.");
        Check(all[5].Rows.Length*all[5].Rows[0].Length==1584,"Original picture size changed.");
        foreach(var level in all)
        {
            Check(level.FrontOnly,"Every level must require the front card.");
            Check(level.Seats>=2 && level.Seats<=5 && level.Columns>=1 && level.Columns<=5,"Invalid tray dimensions.");
            var balance=new int[BerryPicture.Symbols.Length];
            var distinct=new HashSet<char>();
            foreach(var row in level.Rows)
            {
                Check(row.Length==level.Rows[0].Length,"Uneven picture rows.");
                foreach(char symbol in row)
                {
                    Check(Pig(symbol)>=0,"Unknown picture pigment.");
                    balance[Pig(symbol)]++;
                    distinct.Add(symbol);
                }
            }
            var order=new HashSet<int>();
            foreach(var card in level.Deal)
            {
                Check(card.Lane>=0 && card.Lane<level.Columns && card.Size>=1 && card.Size<=39,"Invalid supply card.");
                Check(order.Add(card.Order),"Card identifiers must survive saving.");
                balance[Pig(card.Symbol)]-=card.Size;
            }
            foreach(int n in balance)Check(n==0,"Supply does not match picture.");
            if(level==all[0])Check(level.Seats==2 && distinct.Count>=2 && distinct.Count<=3,"Invalid tutorial difficulty.");
        }
    }

    private static void FirstMove()
    {
        var (wTray,wNav)=Fresh(LevelCatalog.All[0]);
        Check(wTray.CanPlace(0,0,wNav) && wTray.CanPlace(1,0,wNav) && wTray.CanPlace(2,0,wNav),"All front-row boxes should be selectable when a slot is free.");
        Check(wNav.Available(Pig('T'))==24 && wNav.Remaining(Pig('T'))==31,"Unexpected initial highlight.");
        Check(wTray.OpenCount(0,0,wNav)==24 && wTray.OpenCount(1,0,wNav)==0 && wTray.OpenCount(2,0,wNav)==0,"Unexpected initial open counts.");
        Check(wTray.TryPlace(1,0,wNav,out int waitSeat,out var waitTrip) && waitTrip.Path==null && wTray.Slots[waitSeat].Flying==0 && wTray.Slots[waitSeat].Left==9,
            "A zero-open front box should wait in the slot without dispatching.");
        wTray.TapSlot(waitSeat);
        Check(wTray.Slots[waitSeat]!=null && wTray.Slots[waitSeat].Left==9,"Occupied waiting box must stay in its slot.");

        var (tray,nav)=Fresh(LevelCatalog.All[0]);
        Check(tray.TryPlace(0,0,nav,out int seat,out var trip),"First move failed.");
        Check(!nav.Open(trip.Row,trip.Column,trip.Crew) && nav.Available(trip.Crew)==23,"Hint counted an already claimed bead.");
        Check(tray.OpenCount(1,0,nav)==0,"The reserved bead is still solid.");
        nav.Collect(trip);tray.Arrive(seat);
        Check(tray.OpenCount(1,0,nav)>0 && tray.Slots[1]==null,"A new move should open without auto-selection.");
        while(tray.Slots[seat]!=null)
        {
            Check(nav.TryReserve(Pig('T'),out trip),"Opening color should be able to finish.");
            tray.Slots[seat].Flying++;
            nav.Collect(trip);tray.Arrive(seat);
        }
        Check(tray.OpenCount(1,0,nav)>0 && tray.OpenCount(2,0,nav)>0,"Player should have two open choices after clearing the background.");
    }

    private static void RecalledCardRoundTrip()
    {
        var level=LevelCatalog.All[0];
        var (tray,nav)=Fresh(level);
        Check(tray.TryPlace(0,0,nav,out int seat,out var trip),"Could not start snapshot fixture.");
        var saved=tray.Capture();
        var (restored,routes)=Fresh(level);
        restored.Restore(level,saved,tray.Preferred);
        routes.RestoreReservation(trip);
        restored.Slots[seat].Flying++;
        Check(routes.Available(trip.Crew)==23 && !routes.Open(trip.Row,trip.Column,trip.Crew),
            "Restored target was counted as available.");
        Check(restored.Slots[seat].Left==31,"Slot lost units on restore.");
        routes.Collect(trip);
        restored.Arrive(seat);
        Check(restored.Slots[seat].Left==30 && routes.Remaining(trip.Crew)==30,
            "Delivery after restore lost or duplicated a bead.");

        saved[0].size++;
        bool rejected=false;
        try { new ColorTray(level).Restore(level,saved,-1); }
        catch(ArgumentException) { rejected=true; }
        Check(rejected,"Invalid duplicate supply survived a restore.");
    }

    private static void DaisySequence()
    {
        var (tray,nav)=Fresh(LevelCatalog.All[1]);
        Check(tray.Peek(2,0).Size==11 && tray.OpenCount(2,0,nav)==2,"Expected two open targets on the 11-card.");
        Console.WriteLine("Sunny Daisy gold shows 2 open out of 11.");
        Check(tray.TryPlace(2,0,nav,out int seat,out var gold),"Gold corners should be reachable.");
        var yellow=tray.Slots[seat];
        Check(!ColorTray.IsWorking(null,nav),"An empty slot cannot be working.");
        Check(ColorTray.IsWorking(yellow,nav) && tray.Working(nav),"A queued first trip must count as work.");
        nav.Collect(gold);tray.Arrive(seat);
        Check(yellow.Flying==0 && ColorTray.IsWorking(yellow,nav) && tray.Working(nav),
            "The second dispatch is possible even between trips.");
        Check(nav.TryReserve(Pig('H'),out gold),"Second corner missing.");
        yellow.Flying++;
        Check(nav.Available(Pig('H'))==0 && ColorTray.IsWorking(yellow,nav),
            "An outbound reservation is work even with no other targets.");
        nav.Collect(gold);
        Check(ColorTray.IsWorking(yellow,nav),"The returning load keeps its slot active.");
        Check(tray.Working(nav) && !tray.FindRecall(nav,out _,out _,out _),"A returning load is still work.");
        tray.Arrive(seat);
        Check(nav.Available(Pig('H'))==0 && tray.Slots[seat].Left==9,"Early gold should wait for the flower center.");
        Check(!ColorTray.IsWorking(yellow,nav) && !tray.Working(nav) && tray.HasPlacement(nav),
            "The nine remaining yellow beads must wait for the flower center.");
        Check(tray.TryPlace(1,0,nav,out int petals,out var ivory),"The remaining seat should admit petals.");
        while(true)
        {
            Check(tray.Working(nav) && ColorTray.IsWorking(tray.Slots[petals],nav) && !ColorTray.IsWorking(yellow,nav),
                "The ivory worker must not change the waiting yellow slot until a path opens.");
            nav.Collect(ivory);
            if(nav.Available(Pig('H'))>0){
                Check(yellow.Flying==0 && ColorTray.IsWorking(yellow,nav),
                    "The yellow slot must reactivate at pickup, before its next dispatch.");
                tray.Arrive(petals);
                break;
            }
            tray.Arrive(petals);
            Check(nav.TryReserve(Pig('I'),out ivory),"Petals should reveal the center.");
            tray.Slots[petals].Flying++;
        }
        Check(nav.TryReserve(Pig('H'),out _),"Gold should resume as soon as the center is open.");
        Console.WriteLine("Sunny Daisy yellow worked, waited with 9, then resumed when an ivory pickup opened the center.");
    }

    private static void SameColorHints()
    {
        var level = LevelCatalog.All[1];
        var (tray, routes) = Fresh(level);
        int violet = Pig('V');
        Check(tray.Peek(0,0).Size == 20 && tray.Peek(2,1).Size == 16 &&
              tray.Peek(0,0).Pigment == violet && tray.Peek(2,1).Pigment == violet,
              "Expected two distinct violet capacities.");
        void CheckTargets(int open, int remaining)
        {
            int highlighted = 0;
            for (int row = 0; row < level.Rows.Length; row++)
                for (int column = 0; column < level.Rows[row].Length; column++)
                    if (routes.Open(row, column, violet)) highlighted++;
            Check(routes.Available(violet) == open && highlighted == open &&
                  routes.Remaining(violet) == remaining, "Hint totals disagree with the highlighted targets.");
        }
        CheckTargets(22,36);
        Check(tray.OpenCount(0,0,routes)==20 && tray.OpenCount(2,1,routes)==16,
            "Two violet previews must respect their individual capacities.");
        Check(tray.QueueBlocked(2,1) && !tray.CanPlace(2,1,routes) && !tray.TryPlace(2,1,routes,out _,out _),
            "Rear violet must wait behind the front card in Sunny Daisy.");
        Check(tray.TryPlace(2,0,routes,out _,out _), "Front gold card should clear the way for rear violet.");
        Check(!tray.QueueBlocked(2,0), "Promoted 16-card should not remain queue-blocked.");
        Check(tray.TryPlace(2,0,routes,out int seat,out var second), "Promoted 16-card unavailable.");
        CheckTargets(21,36);
        Check(!routes.Open(second.Row,second.Column,violet), "Another card's reservation was highlighted.");
        for(int i=0;i<2;i++)
        {
            Check(routes.TryReserve(violet,out _),"Expected an unclaimed violet target.");
            tray.Slots[seat].Flying++;
        }
        CheckTargets(19,36);
        Check(tray.OpenCount(0,0,routes)==19,"A competing card counted reserved targets.");
    }

    // Let a single card work until it empties or all remaining targets are buried.
    private static int WorkCard(ColorTray tray, MosaicRoutes routes, int lane, int depth)
    {
        Check(tray.TryPlace(lane,depth,routes,out int seat,out var trip), "Expected a playable card.");
        routes.Collect(trip);
        tray.Arrive(seat);
        while (tray.Slots[seat] != null && routes.TryReserve(trip.Crew,out var next))
        {
            tray.Slots[seat].Flying++;
            routes.Collect(next);
            tray.Arrive(seat);
        }
        return seat;
    }

    private static void FishEdge()
    {
        var level = LevelCatalog.All[3];
        var (tray, routes) = Fresh(level);
        int lagoon = Pig('T'), outline = Pig('K');
        for (int row = 0; row < level.Rows.Length; row++)
            for (int col = 1; col < level.Rows[row].Length - 1; col++)
                Check(!routes.Open(row,col,lagoon), "The first lagoon entrance must be on a side.");
        Check(routes.Available(outline) == 0, "The fish should start sealed.");
        WorkCard(tray,routes,0,0);
        Check(routes.Available(outline) > 0 && tray.CanPlace(2,0,routes),
            "Removing the side water should open a route to the fish.");
    }

    private static void RocketSeat()
    {
        var (tray, routes) = Fresh(LevelCatalog.All[4]);
        WorkCard(tray,routes,0,0); // First blue sky card.
        WorkCard(tray,routes,1,0); // Gold stars.
        WorkCard(tray,routes,3,0); // Cream stars.
        Check(tray.CanPlace(3,0,routes), "The last seat should admit another blue card.");
        int pink = WorkCard(tray,routes,4,0);
        Check(tray.FreeSlot < 0, "Taking all three star colors should use up the seats.");
        foreach (var slot in tray.Slots)
            Check(routes.Available(slot.Pigment)==0 && !ColorTray.IsWorking(slot,routes),
                "All three star slots should be waiting for a new route.");
        Check(!tray.Working(routes) && !tray.HasPlacement(routes) && !tray.FindRecall(routes,out _,out _,out _),
            "Occupied slots must not offer recall.");
        tray.TapSlot(pink);
        Check(tray.Slots[pink]!=null && tray.FreeSlot<0,"Occupied slots must not return to the tray.");
    }

    private static void RecallWouldHideCard()
    {
        void CheckBlocked(LevelInfo level,int targetDepth)
        {
            var (tray,routes)=Fresh(level);
            int seat=WorkCard(tray,routes,0,0);
            Check(!tray.Working(routes) && !tray.HasPlacement(routes) &&
                tray.OpenCount(0,targetDepth,routes)>0,"Expected a reachable outline with no free seat.");
            Check(!tray.FindRecall(routes,out _,out _,out _),"Occupied slot recall must be disabled.");
            tray.TapSlot(seat);
            Check(tray.Slots[seat]!=null && tray.FreeSlot<0,"Tapping an occupied slot must leave it committed.");
        }
        CheckBlocked(new LevelInfo("Behind front",new[]{"HKK","KHK","KKK"},1,1,
            new[]{(0,'H',2,0),(0,'K',7,1)},frontOnly:true),0);
        CheckBlocked(new LevelInfo("Below visible rows",new[]{"HKKKK","KHIIK","KIIIK","KIIIK","KKKKK"},1,1,
            new[]{(0,'H',2,0),(0,'I',2,1),(0,'I',3,2),(0,'I',3,3),(0,'K',15,4)}),3);
    }

    private static void RubyCapSequence()
    {
        var (tray,routes)=Fresh(LevelCatalog.All[6]);
        var rear=tray.Peek(0,1);
        int open=routes.Available(rear.Pigment);
        Check(open>0 && tray.QueueBlocked(0,1) && !tray.CanPlace(0,1,routes),
            "A rear card must wait even when its pigment is exposed.");
        Check(!tray.TryPlace(0,1,routes,out _,out _) && tray.Peek(0,1)==rear &&
            tray.FreeSlot==0 && routes.Available(rear.Pigment)==open,"A blocked tap altered the queue or reservations.");

        // Fixed taps, no hint, recall, or undo.
        WorkCard(tray,routes,0,0);
        Check(tray.Peek(0,0)==rear && !tray.QueueBlocked(0,0) && tray.CanPlace(0,0,routes),
            "The promoted outline card should now be selectable.");
        foreach(int lane in new[]{1,0,2,1})WorkCard(tray,routes,lane,0);
        Check(tray.Capture().Length==0,"The fixed Ruby Cap solution left cards or active slots.");
        foreach(char symbol in "TKRI")Check(routes.Remaining(Pig(symbol))==0,"Ruby Cap has undelivered beads.");
        Console.WriteLine("Ruby Cap cleared with front taps 0,1,0,2,1 and no hints or undo.");
    }

    private static void Admission()
    {
        var (vTray,vNav)=Fresh();
        var inside=vTray.Peek(4,0);Check(inside.Pigment==Pig('V'),"fixture should be violet");
        Check(vTray.TryPlace(4,0,vNav,out int vSeat,out var vTrip) && vTrip.Path==null && vTray.Slots[vSeat].Flying==0 && vTray.Slots[vSeat].Pigment==inside.Pigment,
            "Buried front box should be placeable in waiting state.");
        vTray.TapSlot(vSeat);
        Check(vTray.Slots[vSeat]!=null,"Occupied waiting box must remain in its slot.");

        var (tray,nav)=Fresh();
        var front=tray.Peek(0,0);var deeper=tray.Peek(0,1);var behind=tray.Peek(0,2);
        Check(tray.QueueBlocked(0,1) && !tray.CanPlace(0,1,nav) && !tray.TryPlace(0,1,nav,out _,out _),
            "Lower row box must wait until the front box leaves.");
        Check(tray.TryPlace(0,0,nav,out int seat,out var first),
            "The front box should be playable.");
        Check(deeper==tray.Peek(0,0) && behind==tray.Peek(0,1) && seat==0 && first.Crew==front.Pigment,
            "Promoting the second row moved the wrong box.");
    }
    private static void Return()
    {
        var(t,n)=Fresh();var card=t.Peek(0,0);
        t.TapSlot(3);Check(t.Preferred==3,"Empty seat selection lost.");
        Check(t.TryPlace(0,0,n,out int seat,out var reserved) && seat==3,"Wrong preferred seat.");
        t.TapSlot(3);Check(t.Slots[3]!=null && t.Slots[3].Left==card.Size,"Occupied slot returned units.");
        n.Collect(reserved);t.Arrive(3);
        while(t.Slots[3]!=null)
        {
            Check(n.TryReserve(card.Pigment,out var next),"Expected remaining beads for slot.");
            t.Slots[3].Flying++;n.Collect(next);t.Arrive(3);
        }
        Check(t.Slots[3]==null,"Seat should release only after all beads arrive.");
    }
    private static void LastTarget()
    {
        var tray=new ColorTray(new LevelInfo("Two blush",new[]{"KKK","KKK","KBK"},2,2,new[]{(0,'B',5,0),(1,'B',5,1)}));
        var dummy=new int[3,3];
        for(int r=0;r<3;r++)for(int c=0;c<3;c++)dummy[r,c]=Pig('K');
        dummy[2,1]=Pig('B');
        var nav=new MosaicRoutes(3,3,BerryPicture.Symbols.Length);nav.Reset(dummy);
        Check(tray.TryPlace(0,0,nav,out _,out var one) && one.Path!=null,"One exposed target should permit the first box.");
        Check(tray.TryPlace(1,0,nav,out int seat2,out var two) && two.Path==null && tray.Slots[seat2].Flying==0,"Second box waited without double-reserving the single pixel.");
        nav.Collect(one);
        Check(!ColorTray.IsWorking(tray.Slots[seat2],nav),"A color absent from the board stayed waiting.");
    }
    private static void OpensAfterPickup()
    {
        var tray=new ColorTray();var a=new int[3,3];for(int r=0;r<3;r++)for(int c=0;c<3;c++)a[r,c]=Pig('B');
        a[1,1]=Pig('V');var nav=new MosaicRoutes(3,3,BerryPicture.Symbols.Length);nav.Reset(a);
        Check(tray.OpenCount(4,0,nav)==0,"Sealed center should have 0 open targets.");
        Check(tray.TryPlace(4,0,nav,out int vSeat,out var none) && none.Path==null && !ColorTray.IsWorking(tray.Slots[vSeat],nav),"Buried color should enter slot in waiting state.");
        Check(tray.TryPlace(0,0,nav,out _,out var first),"Outside must be available.");
        Check(!ColorTray.IsWorking(tray.Slots[vSeat],nav),"Reserved pixels stay solid until they are picked up.");
        nav.Collect(first);
        Check(ColorTray.IsWorking(tray.Slots[vSeat],nav) && nav.TryReserve(Pig('V'),out var now) && now.Row==1 && now.Column==1,"Newly exposed center did not unlock waiting slot.");
    }
    private static void FullSlots()
    {
        var (tray,nav)=Fresh();int used=0;
        for(int pass=0;pass<ColorTray.VisibleRows&&used<5;pass++)for(int c=0;c<5&&used<5;c++)
            if(tray.TryPlace(c,0,nav,out _,out _))used++;
        Check(used==5 && tray.FreeSlot<0,"All five bays should be full.");
        for(int i=0;i<5;i++)Check(!tray.TryPlace(i,0,nav,out _,out _),"Full slots consumed a box.");
    }
    private static void Solve(LevelInfo level,int simultaneous)
    {
        var(tray,nav)=Fresh(level);var seen=new bool[level.Rows.Length,level.Rows[0].Length];
        var pending=new Queue<(int Seat,MosaicRoutes.Delivery Trip)>();int delivered=0,cards=0;
        for(int step=0;step<8000 && delivered<seen.Length;step++)
        {
            int active=0;foreach(var s in tray.Slots)if(s!=null)active++;
            if(active<simultaneous) {
                int best=int.MaxValue,col=-1,depth=-1;
                for(int c=0;c<level.Columns;c++)for(int d=0;d<ColorTray.VisibleRows;d++){
                    var card=tray.Peek(c,d);
                    if(card!=null && card.Order<best && tray.CanPlace(c,d,nav) && tray.OpenCount(c,d,nav)>0) {best=card.Order;col=c;depth=d;}
                }
                if(col>=0 && tray.TryPlace(col,depth,nav,out int seat,out var first)){
                    cards++;pending.Enqueue((seat,first));
                }
            }
            for(int i=0;i<tray.Slots.Length;i++){
                var s=tray.Slots[i];if(s==null)continue;
                if(s.Flying<s.Left && pending.Count<simultaneous*2 && nav.TryReserve(s.Pigment,out var trip)){
                    s.Flying++;pending.Enqueue((i,trip));
                }
            }
            if(pending.Count==0)throw new Exception("No legal move under tested schedule; beads delivered "+delivered);
            var e=pending.Dequeue();var p=e.Trip;
            Check(!seen[p.Row,p.Column] && p.Crew==tray.Slots[e.Seat].Pigment && p.Crew==Pig(level.Rows[p.Row][p.Column]),"Duplicate or wrong delivery.");
            seen[p.Row,p.Column]=true;nav.Collect(p);tray.Arrive(e.Seat);delivered++;
        }
        Check(delivered==seen.Length && cards==level.Deal.Length,"Level did not clear exactly.");
        foreach(var slot in tray.Slots)Check(slot==null,"Occupied seat at end.");
        Console.WriteLine($"{level.Name} cleared {delivered} individual beads from {cards} boxes with up to {simultaneous} occupied slots.");
    }
    public static void Main()
    {
        ValidateCatalog();FirstMove();DaisySequence();RecalledCardRoundTrip();
        SameColorHints();FishEdge();RocketSeat();RecallWouldHideCard();RubyCapSequence();
        Admission();Return();LastTarget();OpensAfterPickup();FullSlots();
        foreach(var level in LevelCatalog.All)Solve(level,level.Seats);
        Solve(LevelCatalog.All[5],1);
    }
}
