// Sensitivity experiment, not a browser benchmark. Run Tools/test_rules.ps1 -Pace.
// Replay the same solved deal at 60 Hz with a tap every
// 0.2 seconds when legal. Use Spawn's canonical crate exit (no camera or HUD).
using System;
using System.Collections.Generic;
using MosaicBurrow;

internal static class Pace
{
    private sealed class Trip
    {
        public int seat;
        public MosaicRoutes.Delivery d;
        public double pickup, arrival;
        public bool carrying;
    }

    static (double Outbound, double Inbound) Distances(Trip worker, int width, int height, int seats)
    {
        // Spawn joins the bottom row next to the sending crate. The return trip
        // follows the entire reserved path to the centre, then dives into the nest.
        static double Length(double a, double b) => Math.Sqrt(a*a + b*b);
        double cell = Math.Min(8.46 / width, 10.34 / height);
        double column = seats > 1 ? .5 + (width - 2.0) * worker.seat / (seats - 1) : (width - 1) * .5;
        var path = worker.d.Path;
        int join = 0;
        for (int i = 1; i < path.Length && path[i].Row == height; i++)
            if (Math.Abs(path[i].Column - column) < Math.Abs(path[join].Column - column)) join = i;
        double exit = Length(.19, .17) + Length(.29, .16) + Length(.48, .27) + Length(.25, .30) + .65;
        double outbound = exit + (Math.Abs(path[join].Column - column) + path.Length - 1 - join) * cell;
        double entryX = (width * .5 - path[0].Column - .5) * cell;
        double inbound = (path.Length - 1) * cell + Length(entryX, 1.15 - .36 - cell * .5)
                         + Length(.015 + .081 + .20, .40);
        return (outbound, inbound);
    }

    // Restore stock before reserving the exact airborne targets, as the game does on reload.
    static void Reload(LevelInfo level, ref ColorTray tray, ref MosaicRoutes nav, Queue<Trip> queued, List<Trip> live)
    {
        int height = level.Rows.Length, width = level.Rows[0].Length;
        var cells = new int[height, width];
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                cells[r, c] = nav.Occupied(r, c) ? BerryPicture.Symbols.IndexOf(level.Rows[r][c]) : -1;
        var saved = tray.CapturePlan();
        var restored = new ColorTray(level, ColorTray.BonusSeatCount);
        restored.RestoreBonusSeats(tray.BonusSeatMask);
        restored.Restore(level, tray.Capture(), tray.Preferred);
        nav = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
        nav.Reset(cells);
        foreach (var trip in queued)
        {
            restored.Slots[trip.seat].Reserved++;
            nav.RestoreReservation(trip.d);
        }
        foreach (var trip in live)
            if (!trip.carrying) nav.RestoreReservation(trip.d);
        restored.PlanDispatch(nav, saved);
        tray = restored;
    }

    static void Run(LevelInfo level, int[] orders, double gap, int cap, double speed, int multiplier,
        int[] laneTrace = null, bool waitForIdle = false, bool report = true, bool reload = false,
        bool campaign = false, bool measure = false)
    {
        int height = level.Rows.Length, width = level.Rows[0].Length;
        var tray = new ColorTray(level, laneTrace == null ? 0 : ColorTray.BonusSeatCount);
        var nav = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
        var cells = new int[height, width];
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                cells[r, c] = BerryPicture.Symbols.IndexOf(level.Rows[r][c]);
        nav.Reset(cells);
        if (laneTrace != null) tray.PlanDispatch(nav);
        var queued = new Queue<Trip>();
        var live = new List<Trip>();
        int move = 0, turn = 0, done = 0, full = 0;
        double next = 0, travel = 0, max = 0, t = 0;
        int lastMove = 0, maxWait = 0;
        for (int frame = 0; frame < 300000; frame++)
        {
            bool idle = live.Count == 0 && queued.Count == 0 && !tray.Working(nav);
            if (idle && tray.FreeSlot < 0 && done < level.ActiveCount)
                throw new Exception($"Stalled at {done}/{level.ActiveCount} pixels after {move}/{orders.Length} cards");
            if (frame % 12 == 0 && move < orders.Length && tray.FreeSlot >= 0 && (!waitForIdle || idle))
            {
                int lane = 0;
                while (lane < level.Columns && tray.Peek(lane, 0)?.Order != orders[move]) lane++;
                if (laneTrace != null && lane != laneTrace[move])
                    throw new Exception($"Wrong lane {lane} at move {move + 1}, expected {laneTrace[move]}");
                if (!tray.TryPlace(lane, 0, nav, out int seat, out var first))
                    throw new Exception($"Cannot play card {orders[move]} at move {move + 1}");
                // A waiting card occupies a slot but has no queued departure yet.
                if (first.Path != null) queued.Enqueue(new Trip { seat = seat, d = first });
                maxWait = Math.Max(maxWait, frame - lastMove);
                lastMove = frame;
                move++;
                if (reload && move == orders.Length / 2)
                {
                    Reload(level, ref tray, ref nav, queued, live);
                }
            }
            bool fast = multiplier == 2 || (campaign && tray.SupplyEmpty);
            if (campaign && tray.SupplyEmpty != (move == orders.Length))
                throw new Exception("Automatic 2x must start with the last box");
            t += (fast ? 2.0 : 1.0) / 60.0;
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var w = live[i];
                if (!w.carrying && t >= w.pickup) { nav.Collect(w.d); w.carrying = true; }
                if (t >= w.arrival) { done++; live.RemoveAt(i); }
            }
            if (done == level.ActiveCount)
            {
                if (move != orders.Length || tray.Capture().Length != 0 || live.Count != 0 || queued.Count != 0 ||
                    tray.BonusSeatMask != 0)
                    throw new Exception("Completed before all cards and trips were consumed");
                if (report)
                    Console.WriteLine($"{multiplier}x gap {gap:F3}, cap {cap}, speed {speed:F4}: {done} pixels in {frame / 60.0:F1}s, at cap {100.0 * full / frame:F1}%, mean / max round trip {travel / done:F2} / {max:F2} game seconds.");
                if (measure)
                    Console.WriteLine($"{level.Name}: {frame / 60.0:F1}s, longest tap gap {maxWait / 60.0:F1}s.");
                return;
            }
            if (live.Count >= cap) { full++; continue; }
            if (t + 1e-8 < next) continue;
            Trip worker = null;
            bool reserved = queued.Count > 0;
            if (reserved) worker = queued.Dequeue();
            else if (tray.TryDispatch(nav, ref turn, out int seatIndex, out var d))
            {
                worker = new Trip { seat = seatIndex, d = d };
            }
            if (worker == null) continue;
            tray.Depart(worker.seat, reserved);
            var (outbound, inbound) = Distances(worker, width, height, level.Seats);
            double duration = (outbound + inbound) / speed;
            worker.pickup = t + outbound / speed;
            worker.arrival = t + duration;
            travel += duration;
            max = Math.Max(max, duration);
            live.Add(worker);
            next = t + gap;
        }
        throw new Exception($"Stalled at {done}/{level.ActiveCount} pixels after {move}/{orders.Length} cards");
    }

    // Preserve the exact winning taps even when a new box is placed while earlier ants are walking.
    static void ReplayCampaign()
    {
        int[][] lanes = { BerryDeck.Win11, BerryDeck.Win12, BerryDeck.Win13, BerryDeck.Win14, BerryDeck.Win15,
            BerryDeck.Win16, BerryDeck.Win17, BerryDeck.Win18, BerryDeck.Win19, BerryDeck.Win20,
            BerryDeck.Win21, BerryDeck.Win22, BerryDeck.Win23, BerryDeck.Win24, BerryDeck.Win25,
            BerryDeck.Win26, BerryDeck.Win27, BerryDeck.Win28, BerryDeck.Win29, BerryDeck.Win30,
            BerryDeck.Win31, BerryDeck.Win32, BerryDeck.Win33, BerryDeck.Win34, BerryDeck.Win35,
            BerryDeck.Win36, BerryDeck.Win37, BerryDeck.Win38, BerryDeck.Win39, BerryDeck.Win40,
            BerryDeck.Win41, BerryDeck.Win42, BerryDeck.Win43, BerryDeck.Win44, BerryDeck.Win45,
            BerryDeck.Win46, BerryDeck.Win47, BerryDeck.Win48, BerryDeck.Win49, BerryDeck.Win50 };
        int passed = 0, resumes = 0;
        for (int i = 0; i < LevelCatalog.All.Length; i++)
        {
            var level = LevelCatalog.All[i];
            int[] trace = i < 10 ? null : lanes[i - 10];
            int[] orders;
            if (trace != null)
            {
                orders = new int[trace.Length];
                for (int j = 0; j < orders.Length; j++) orders[j] = j;
            }
            else if (!PuzzleSolver.TrySolve(level, out orders, out _))
                throw new Exception($"Missing complete solution for {level.Name}");

            int total = level.ActiveCount;
            int cap = total >= 1000 ? 24 : total >= 400 ? 20 : 16;
            double gap = total >= 1000 ? .12 : total >= 400 ? .17 : .23;
            double speed = (total >= 1000 ? 2.10 : total >= 400 ? 1.90 : 1.72) * 1.12 * 1.05;
            foreach (int x in new[] { 1, 2 })
                foreach (bool wait in new[] { false, true })
                {
                    bool measure = x == 1 && !wait && (i == 0 || i == 10 || i == 49);
                    try { Run(level, orders, gap, cap, speed, x, trace, wait, report: false, campaign: true, measure: measure); }
                    catch (Exception ex)
                    {
                        throw new Exception($"L{i + 1} {level.Name} {x}x wait={wait}: {ex.Message}", ex);
                    }
                    passed++;
                }
            if (trace != null)
            {
                Run(level, orders, gap, cap, speed, 2, trace, report: false, reload: true, campaign: true);
                resumes++;
            }
        }
        Console.WriteLine($"Campaign: {passed} timed routes cleared with five slots (rapid/idle at 1x/2x).");
        Console.WriteLine($"Campaign: {resumes} additional timed routes cleared after a mid-level reload.");
    }

    public static void Main()
    {
        var level = LevelCatalog.All[9];
        if (!PuzzleSolver.TrySolve(level, out var orders, out _, level.Seats) || orders.Length != level.Deal.Length)
            throw new Exception($"Missing complete solution for {level.Name}");
        Console.WriteLine($"{level.Name}: {orders.Length} cards, fixed clock, canonical crate exit");
        foreach (int x in new[] { 1, 2 })
        {
            Run(level, orders, .32, 12, 1.55, x);
            Run(level, orders, .12, 12, 1.55, x);
            Run(level, orders, .12, 24, 1.55, x);
            Run(level, orders, .12, 24, 2.10, x);
            Run(level, orders, .12, 24, 2.10 * 1.12 * 1.05, x);
        }
        ReplayCampaign();
    }
}
