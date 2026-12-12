// Sensitivity experiment, not a browser benchmark. Run Tools/test_rules.ps1 -Pace.
// Replay the same solved deal at 60 Hz with a fixed multiplier and a tap every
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

    static void Run(LevelInfo level, int[] orders, double gap, int cap, double speed, int multiplier)
    {
        int height = level.Rows.Length, width = level.Rows[0].Length;
        var tray = new ColorTray(level);
        var nav = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
        var cells = new int[height, width];
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                cells[r, c] = BerryPicture.Symbols.IndexOf(level.Rows[r][c]);
        nav.Reset(cells);
        var queued = new Queue<Trip>();
        var live = new List<Trip>();
        int move = 0, turn = 0, done = 0, full = 0;
        double next = 0, travel = 0, max = 0;
        for (int frame = 0; frame < 300000; frame++)
        {
            double t = frame * multiplier / 60.0;
            if (frame % 12 == 0 && move < orders.Length && tray.FreeSlot >= 0)
            {
                int lane = 0;
                while (lane < level.Columns && tray.Peek(lane, 0)?.Order != orders[move]) lane++;
                if (!tray.TryPlace(lane, 0, nav, out int seat, out var first))
                    throw new Exception($"Cannot play card {orders[move]} at move {move + 1}");
                // A waiting card occupies a slot but has no queued departure yet.
                if (first.Path != null) queued.Enqueue(new Trip { seat = seat, d = first });
                move++;
            }
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var w = live[i];
                if (!w.carrying && t >= w.pickup) { nav.Collect(w.d); w.carrying = true; }
                if (t >= w.arrival) { done++; live.RemoveAt(i); }
            }
            if (done == level.ActiveCount)
            {
                if (move != orders.Length || tray.Capture().Length != 0 || live.Count != 0 || queued.Count != 0)
                    throw new Exception("Completed before all cards and trips were consumed");
                Console.WriteLine($"{multiplier}x gap {gap:F3}, cap {cap}, speed {speed:F4}: {done} pixels in {frame / 60.0:F1}s, at cap {100.0 * full / frame:F1}%, mean / max round trip {travel / done:F2} / {max:F2} game seconds.");
                return;
            }
            if (live.Count >= cap) { full++; continue; }
            if (t + 1e-8 < next) continue;
            Trip worker = null;
            bool reserved = queued.Count > 0;
            if (reserved) worker = queued.Dequeue();
            else for (int i = 0; i < level.Seats; i++)
            {
                int j = (turn + i) % level.Seats;
                var s = tray.Slots[j];
                if (s == null || s.Left <= s.Reserved || !nav.TryReserve(s.Pigment, out var d)) continue;
                worker = new Trip { seat = j, d = d };
                turn = (j + 1) % level.Seats;
                break;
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
    }
}
