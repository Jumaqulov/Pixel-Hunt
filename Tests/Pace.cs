// Sensitivity experiment, not a browser benchmark. Run Tools/test_rules.ps1 -Pace.
// Use production routing/tray with a fixed 60 Hz clock, the same waypoints as
// BurrowGame.Spawn, and cards 0..N-1 requested every 0.2 seconds when legal.
using System;
using System.Collections.Generic;
using MosaicBurrow;

internal static class Pace
{
    private sealed class Trip
    {
        public int seat;
        public MosaicRoutes.Delivery d;
        public double start, travel;
        public bool carrying;
    }

    static void Run(double gap, int cap, double speed, int multiplier)
    {
        var level = LevelCatalog.All[9];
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
        int order = 0, turn = 0, done = 0, full = 0;
        double next = 0, travel = 0, max = 0;
        for (int frame = 0; frame < 300000; frame++)
        {
            double t = frame * multiplier / 60.0;
            if (frame % 12 == 0 && tray.FreeSlot >= 0)
            {
                for (int lane = 0; lane < level.Columns; lane++)
                {
                    if (tray.Peek(lane, 0)?.Order != order || tray.OpenCount(lane, 0, nav) == 0 ||
                        !tray.TryPlace(lane, 0, nav, out int seat, out var d)) continue;
                    queued.Enqueue(new Trip { seat = seat, d = d });
                    order++;
                    break;
                }
            }
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var w = live[i];
                if (!w.carrying && t >= w.start + w.travel) { nav.Collect(w.d); w.carrying = true; }
                if (t >= w.start + 2 * w.travel) { done++; live.RemoveAt(i); }
            }
            if (done == level.ActiveCount)
            {
                Console.WriteLine($"{multiplier}x gap {gap:F3}, cap {cap}, speed {speed:F2}: {frame / 60.0:F1}s, at cap {100.0 * full / frame:F1}%, mean / max round trip {travel / done:F2} / {max:F2} game seconds.");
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
            double approach = Math.Sqrt(.5 * .5 + .13 * .13) + Math.Sqrt(.1175 * .1175 + .2625 * .2625 + .071 * .071);
            worker.travel = (approach + (worker.d.Path.Length - 1) * .235) / speed;
            travel += 2 * worker.travel;
            max = Math.Max(max, 2 * worker.travel);
            worker.start = t;
            live.Add(worker);
            next = t + gap;
        }
        throw new Exception($"Stalled at {done}, card {order}");
    }

    public static void Main()
    {
        foreach (int x in new[] { 1, 2 })
        {
            Run(.32, 12, 1.55, x);
            Run(.12, 12, 1.55, x);
            Run(.12, 24, 1.55, x);
            Run(.12, 24, 2.10, x);
        }
    }
}
