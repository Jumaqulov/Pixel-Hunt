using System;
using System.Collections.Generic;
using MosaicBurrow;

internal static class Verify
{
    private static readonly int[] BerryRemainder = {
        0, 4, 5, 19, 7, 10, 12, 16, 14, 15, 17, 31, 20, 22, 24, 26, 27,
        28, 29, 11, 33, 25, 18, 21, 23, 32
    };
    private static readonly int[] TropicalFork = { 0, 4, 10, 18, 28, 6, 24, 14 };
    private static readonly int[] TropicalWin = {
        9, 30, 3, 1, 2, 5, 8, 11, 15, 19, 12, 22, 27, 26, 31, 32, 33, 16, 17,
        21, 23, 34, 25, 35, 36, 7, 13, 20, 29, 37, 38
    };
    private static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    private static int Pig(char symbol) => BerryPicture.Symbols.IndexOf(symbol);

    private static (ColorTray Tray, MosaicRoutes Routes) Fresh(LevelInfo level = null)
    {
        level ??= LevelCatalog.All[^1];
        int height = level.Rows.Length, width = level.Rows[0].Length;
        var board = new int[height, width];
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                board[r, c] = Pig(level.Rows[r][c]);
        var nav = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
        nav.Reset(board);
        return (new ColorTray(level), nav);
    }

    private static void ValidateCatalog()
    {
        var all = LevelCatalog.All;
        Check(all.Length == 10, "Expected 10 new mosaic levels.");
        Check(BerryPicture.Symbols.Length == 16 && BerryPicture.Names.Length == 16 && BerryPicture.Hex.Length == 16,
            "Expected unified 16-color palette.");
        Check(all[0].ActiveCount == 322 && all[1].ActiveCount == 316, "Unexpected shaped silhouette active pixel count.");
        for (int i = 2; i < 10; i++)
            Check(all[i].ActiveCount is >= 784 and <= 1024, $"Unexpected pixel count on level {i + 1}.");

        for (int idx = 0; idx < all.Length; idx++)
        {
            var level = all[idx];
            Check(level.FrontOnly, "Every level must enforce front-row placement.");
            Check(level.Seats == 5, "Every level must use 5 upper slots.");
            int expectedCols = idx < 3 ? 3 : 5;
            Check(level.Columns == expectedCols, $"Unexpected supply columns on level {idx + 1}.");

            var balance = new int[BerryPicture.Symbols.Length];
            int active = 0;
            foreach (var row in level.Rows)
            {
                Check(row.Length == level.Rows[0].Length, "Uneven picture rows.");
                foreach (char symbol in row)
                {
                    if (symbol == '.') continue;
                    int p = Pig(symbol);
                    Check(p >= 0, $"Unknown picture pigment '{symbol}' on level {idx + 1}.");
                    balance[p]++;
                    active++;
                }
            }
            Check(active == level.ActiveCount, "ActiveCount mismatch.");

            var order = new HashSet<int>();
            foreach (var card in level.Deal)
            {
                Check(card.Lane >= 0 && card.Lane < level.Columns && card.Size >= 1 && card.Size <= 39,
                    "Invalid supply card dimensions.");
                Check(order.Add(card.Order), "Duplicate card order identifier.");
                balance[Pig(card.Symbol)] -= card.Size;
            }
            foreach (int n in balance) Check(n == 0, $"Supply does not match picture on level {idx + 1}.");
        }

        var (t0, n0) = Fresh(all[0]);
        Check(t0.OpenCount(0, 0, n0) > 0, "Tutorial opening box (0,0) must have exposed targets.");
        Console.WriteLine($"Catalog validated: {all.Length} levels, 16 pigments, Level 1 open={t0.OpenCount(0, 0, n0)}.");
    }

    private static void ShapedSilhouetteRouting()
    {
        for (int i = 0; i < 2; i++)
        {
            var level = LevelCatalog.All[i];
            var (tray, nav) = Fresh(level);
            int emptyDots = 0;
            for (int r = 0; r < level.Rows.Length; r++)
                for (int c = 0; c < level.Rows[r].Length; c++)
                    if (level.Rows[r][c] == '.')
                    {
                        emptyDots++;
                        Check(!nav.Occupied(r, c), "Empty '.' silhouette cells must remain walkable.");
                    }
            Check(emptyDots > 0, "Shaped level should contain empty border cells.");
            Check(tray.CanPlace(0, 0, nav) && tray.OpenCount(0, 0, nav) > 0,
                "Shaped level opening box must reach silhouette edge through '.' cells.");
        }
    }

    private static void FrontRowAndWaitingSlots()
    {
        var level = LevelCatalog.All[0];
        var (tray, nav) = Fresh(level);
        var front = tray.Peek(0, 0);
        var behind = tray.Peek(0, 1);
        Check(tray.QueueBlocked(0, 1) && !tray.CanPlace(0, 1, nav) && !tray.TryPlace(0, 1, nav, out _, out _),
            "Rear box must be blocked behind the front row.");

        // Synthetic test ensuring zero-open front box enters slot waiting with Flying == 0.
        var ring = new LevelInfo("Locked Center", new[] { "KKK", "KRK", "KKK" }, 5, 3,
            new[] { (0, 'K', 8, 0), (1, 'R', 1, 1) });
        var (wTray, wNav) = Fresh(ring);
        Check(wTray.OpenCount(1, 0, wNav) == 0 && wTray.CanPlace(1, 0, wNav),
            "Any front-row box must be selectable into a free slot even when 0 targets are open.");
        Check(wTray.TryPlace(1, 0, wNav, out int waitSeat, out var none) && none.Path == null &&
              wTray.Slots[waitSeat].Flying == 0 && wTray.Slots[waitSeat].Left == 1,
            "Zero-open front box should enter slot in waiting state.");
        wTray.TapSlot(waitSeat);
        Check(wTray.Slots[waitSeat] != null && !wTray.FindRecall(wNav, out _, out _, out _),
            "Occupied slot must remain committed and non-recallable.");

        // Clearing front box promotes behind box cleanly.
        Check(tray.TryPlace(0, 0, nav, out int seat, out var first) && first.Crew == front.Pigment &&
              tray.Peek(0, 0) == behind && !tray.QueueBlocked(0, 0),
            "Placing front box must promote the next card in that column.");
        Check(nav.Available(front.Pigment) >= 0 && seat >= 0, "Unexpected state after front placement.");
    }

    private static void RoundTripAndPreferences()
    {
        var level = LevelCatalog.All[0];
        var (tray, nav) = Fresh(level);
        var card = tray.Peek(0, 0);
        tray.TapSlot(3);
        Check(tray.Preferred == 3, "Preferred empty slot selection lost.");
        Check(tray.TryPlace(0, 0, nav, out int seat, out var trip) && seat == 3, "Card skipped preferred empty slot.");
        tray.TapSlot(3);
        Check(tray.Slots[3] != null && tray.Slots[3].Left == card.Size, "Tapping occupied slot altered committed card.");

        var saved = tray.Capture();
        var (restored, routes) = Fresh(level);
        restored.Restore(level, saved, tray.Preferred);
        routes.RestoreReservation(trip);
        restored.Slots[seat].Flying++;
        Check(!routes.Open(trip.Row, trip.Column, trip.Crew), "Restored reservation still reported open.");
        routes.Collect(trip);
        restored.Arrive(seat);
        Check(restored.Slots[seat].Left == card.Size - 1, "Delivery after restore lost or duplicated a bead.");

        saved[0].size++;
        bool rejected = false;
        try { new ColorTray(level).Restore(level, saved, -1); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "Tampered card quantity survived restore.");
    }

    private static void FullSlots()
    {
        var (tray, nav) = Fresh(LevelCatalog.All[9]);
        int used = 0;
        for (int pass = 0; pass < ColorTray.VisibleRows && used < 5; pass++)
            for (int c = 0; c < 5 && used < 5; c++)
                if (tray.TryPlace(c, 0, nav, out _, out _)) used++;
        Check(used == 5 && tray.FreeSlot < 0, "All five bays should be full.");
        for (int i = 0; i < 5; i++)
            Check(!tray.TryPlace(i, 0, nav, out _, out _), "Full slots admitted an extra box.");
    }

    private static void LastTargetAndUnlock()
    {
        var lvl = new LevelInfo("Unlock", new[] { "KKK", "KVK", "KKK" }, 5, 3,
            new[] { (0, 'K', 8, 0), (1, 'V', 1, 1) });
        var (tray, nav) = Fresh(lvl);
        Check(tray.TryPlace(1, 0, nav, out int vSeat, out var none) && none.Path == null &&
              !ColorTray.IsWorking(tray.Slots[vSeat], nav),
            "Buried front box should wait until unlocked.");
        Check(tray.TryPlace(0, 0, nav, out int kSeat, out var first) && first.Path != null,
            "Outer frame should be immediately reachable.");
        nav.Collect(first);
        tray.Arrive(kSeat);
        while (tray.Slots[kSeat] != null)
        {
            Check(nav.TryReserve(Pig('K'), out var next), "Outer frame stalled.");
            tray.Slots[kSeat].Flying++;
            nav.Collect(next);
            tray.Arrive(kSeat);
            if (nav.Available(Pig('V')) > 0) break;
        }
        Check(ColorTray.IsWorking(tray.Slots[vSeat], nav) && nav.TryReserve(Pig('V'), out var unlocked) &&
              unlocked.Row == 1 && unlocked.Column == 1,
            "Opening outer layer did not activate waiting slot.");
    }

    // Resolve every reachable delivery between choices. This models a player
    // waiting for all walking ants before choosing another front card.
    private sealed class SettledRun
    {
        internal readonly ColorTray Tray;
        internal readonly MosaicRoutes Routes;
        internal int Delivered { get; private set; }
        internal int PeakSlots { get; private set; }
        private readonly int capacity;

        internal SettledRun(LevelInfo level, int capacity)
        {
            (Tray, Routes) = Fresh(level);
            this.capacity = capacity;
        }

        internal int Occupied
        {
            get
            {
                int count = 0;
                foreach (var slot in Tray.Slots) if (slot != null) count++;
                return count;
            }
        }

        internal bool TrySend(int lane)
        {
            if (Occupied >= capacity || !Tray.TryPlace(lane, 0, Routes, out int seat, out var first)) return false;
            PeakSlots = Math.Max(PeakSlots, Occupied);
            if (first.Path != null) Deliver(seat, first);
            bool advanced;
            do
            {
                advanced = false;
                for (int i = 0; i < Tray.Slots.Length; i++)
                {
                    var slot = Tray.Slots[i];
                    if (slot == null || !Routes.TryReserve(slot.Pigment, out var trip)) continue;
                    slot.Flying++;
                    Deliver(i, trip);
                    advanced = true;
                }
            } while (advanced);
            Check(!Tray.Working(Routes), "Every reachable bead must settle before the next choice.");
            return true;
        }

        private void Deliver(int seat, MosaicRoutes.Delivery trip)
        {
            Routes.Collect(trip);
            Tray.Arrive(seat);
            Delivered++;
        }
    }

    private static (bool Solved, int States) OneSlotSearch(LevelInfo level)
    {
        var visited = new HashSet<string>();
        var prefix = new List<int>();
        bool Search()
        {
            var run = new SettledRun(level, 1);
            foreach (int lane in prefix) Check(run.TrySend(lane), "Single-slot prefix must be playable.");
            if (run.Delivered == level.ActiveCount) return true;
            if (run.Occupied != 0) return false;

            // With no occupied slots the visible fronts uniquely identify the
            // remaining tray. Include occupied pixels because routes can differ.
            var key = new System.Text.StringBuilder();
            for (int lane = 0; lane < level.Columns; lane++) key.Append(run.Tray.Peek(lane, 0)?.Order ?? -1).Append('/');
            for (int row = 0; row < level.Rows.Length; row++)
                for (int col = 0; col < level.Rows[row].Length; col++) key.Append(run.Routes.Occupied(row, col) ? '1' : '0');
            if (!visited.Add(key.ToString())) return false;

            for (int lane = 0; lane < level.Columns; lane++)
            {
                if (run.Tray.OpenCount(lane, 0, run.Routes) == 0) continue;
                prefix.Add(lane);
                if (Search()) return true;
                prefix.RemoveAt(prefix.Count - 1);
            }
            return false;
        }
        bool solved = Search();
        return (solved, visited.Count);
    }

    private static SettledRun BerryOpening()
    {
        var run = new SettledRun(LevelCatalog.All[2], 2);
        foreach (int order in new[] { 1, 8, 2, 3, 13, 30 })
        {
            var intro = run.Tray.Peek(0, 0);
            Check(intro?.Order == order && run.TrySend(0) && run.Occupied == 0,
                $"Berry Kitty Lime card {order} must settle completely.");
        }
        int before = run.Delivered;
        Check(before == 137, "Berry Kitty Lime opening must deliver 137 beads.");
        var yellow = run.Tray.Peek(0, 0);
        Check(yellow?.Order == 9 && run.TrySend(0) && run.Delivered == before + 10,
            "Berry Kitty Yellow must collect ten beads before it waits.");
        var waiting = run.Tray.Slots[0];
        Check(waiting?.Order == 9 && waiting.Left == 2 && !ColorTray.IsWorking(waiting, run.Routes),
            "Berry Kitty Yellow must retain its committed slot for the last two beads.");
        var red = run.Tray.Peek(0, 0);
        Check(red?.Order == 6 && run.Tray.OpenCount(0, 0, run.Routes) > 0,
            "Berry Kitty Red must be the ready follow-up in the same lane.");
        for (int c = 1; c < LevelCatalog.All[2].Columns; c++)
            Check(run.Tray.OpenCount(c, 0, run.Routes) == 0, "The intended Berry Kitty follow-up must be uniquely ready.");
        Check(run.TrySend(0) && run.Occupied == 0 && run.PeakSlots == 2 && run.Delivered == before + yellow.Size + red.Size,
            "The second slot must free the last two Yellow beads while resolving Red.");
        return run;
    }

    private static void PlayOrders(LevelInfo level, SettledRun run, int[] orders, string label)
    {
        foreach (int order in orders)
        {
            int lane = 0;
            while (lane < level.Columns && run.Tray.Peek(lane, 0)?.Order != order) lane++;
            Check(lane < level.Columns && run.TrySend(lane), $"{label}: card {order} is not a playable front.");
        }
    }

    private static void CheckClear(LevelInfo level, SettledRun run, string label)
    {
        Check(run.Delivered == level.ActiveCount && run.Occupied == 0 && run.Tray.Capture().Length == 0,
            $"{label}: settled at {run.Delivered}/{level.ActiveCount}, with {run.Occupied} cards still in slots.");
        Console.WriteLine($"{label}: {run.Delivered} beads, {run.PeakSlots} peak occupied slots.");
    }

    private static void VerifyBerryKitty()
    {
        var level = LevelCatalog.All[2];
        var result = OneSlotSearch(level);
        Check(!result.Solved, "Berry Kitty must require at least two simultaneous slots.");
        Console.WriteLine($"Berry Kitty one-slot search exhausted {result.States} reachable decisions.");
        var run = BerryOpening();
        PlayOrders(level, run, BerryRemainder, "Berry Kitty full two-slot solution");
        CheckClear(level, run, "Berry Kitty full two-slot solution");
    }

    private static List<int> RunGreedy(LevelInfo level, SettledRun run, Func<SettledRun, List<int>, int> choose)
    {
        var sent = new List<int>();
        while (run.Occupied < level.Seats && run.Delivered < level.ActiveCount)
        {
            var fronts = new List<int>();
            var ready = new List<int>();
            for (int lane = 0; lane < level.Columns; lane++)
            {
                if (run.Tray.Peek(lane, 0) != null) fronts.Add(lane);
                if (run.Tray.OpenCount(lane, 0, run.Routes) > 0) ready.Add(lane);
            }
            if (fronts.Count == 0) break;
            int choice = ready.Count == 0 ? fronts[0] : choose(run, ready);
            sent.Add(run.Tray.Peek(choice, 0).Order);
            Check(run.TrySend(choice), "Greedy policy selected an unplayable card.");
        }
        return sent;
    }

    private static int MinOrder(SettledRun run, List<int> ready)
    {
        int choice = ready[0];
        foreach (int lane in ready)
            if (run.Tray.Peek(lane, 0).Order < run.Tray.Peek(choice, 0).Order) choice = lane;
        return choice;
    }

    private static void VerifyTropicalParrot()
    {
        var level = LevelCatalog.All[9];
        var primary = new SettledRun(level, 5);
        PlayOrders(level, primary, TropicalFork, "Tropical Parrot shared opening");
        Check(primary.Occupied == 3 && primary.Tray.Peek(0, 0)?.Order == 32 &&
              primary.Tray.Peek(2, 0)?.Order == 9 && primary.Tray.OpenCount(0, 0, primary.Routes) > 0 &&
              primary.Tray.OpenCount(2, 0, primary.Routes) > 0,
            "Tropical Parrot fork must offer two ready Cherry cards with two slots left.");
        PlayOrders(level, primary, TropicalWin, "Tropical Parrot short Cherry and Sunny escape");
        CheckClear(level, primary, "Tropical Parrot short Cherry solution");

        var alternate = new SettledRun(level, 5);
        PlayOrders(level, alternate, new[] { 6, 24, 9, 30 }, "Tropical Parrot independent opening");
        var alternateSolution = RunGreedy(level, alternate, MinOrder);
        CheckClear(level, alternate, "Tropical Parrot Tan-first solution");
        Console.WriteLine($"Tropical Parrot alternate continuation: {string.Join(",", alternateSolution)}.");

        for (int lane = 0; lane < level.Columns; lane++)
        {
            var trap = new SettledRun(level, 5);
            PlayOrders(level, trap, TropicalFork, "Tropical Parrot shared opening");
            PlayOrders(level, trap, new[] { 32 }, "Tropical Parrot long Cherry trap");
            Check(trap.Occupied == 4, "Long Cherry must consume the fourth slot.");
            for (int c = 0; c < level.Columns; c++)
                Check(trap.Tray.OpenCount(c, 0, trap.Routes) == 0, "Long Cherry trap has a ready out.");
            int before = trap.Delivered;
            Check(trap.TrySend(lane) && trap.Delivered == before && trap.Tray.FreeSlot < 0 && !trap.Tray.Working(trap.Routes),
                "Each remaining legal choice must turn the trap into a full stalling loss.");
        }

        var first = new SettledRun(level, 5);
        RunGreedy(level, first, (_, ready) => ready[0]);
        var largest = new SettledRun(level, 5);
        RunGreedy(level, largest, (run, ready) =>
        {
            int choice = ready[0];
            foreach (int lane in ready)
                if (run.Tray.Peek(lane, 0).Size > run.Tray.Peek(choice, 0).Size) choice = lane;
            return choice;
        });
        Check(first.Occupied == 5 && largest.Occupied == 5 && first.Delivered < level.ActiveCount && largest.Delivered < level.ActiveCount,
            "First-ready and largest-ready policies must reach deadlocks.");
        var mostOpen = new SettledRun(level, 5);
        var mostOpenOrders = RunGreedy(level, mostOpen, (run, ready) =>
        {
            int choice = ready[0];
            foreach (int lane in ready)
                if (run.Tray.OpenCount(lane, 0, run.Routes) > run.Tray.OpenCount(choice, 0, run.Routes)) choice = lane;
            return choice;
        });
        Check(mostOpen.Occupied == 5 && mostOpen.Delivered < level.ActiveCount,
            "The most-open policy must reach a deadlock.");
        const int seeds = 24;
        int failed = 0;
        for (int seed = 1; seed <= seeds; seed++)
        {
            var random = new Random(seed);
            var run = new SettledRun(level, 5);
            RunGreedy(level, run, (_, ready) => ready[random.Next(ready.Count)]);
            if (run.Occupied == 5 && run.Delivered < level.ActiveCount) failed++;
        }
        Check(failed >= seeds / 2, "At least half of the fixed random seeds must reach deadlocks.");
        Console.WriteLine($"Tropical Parrot greedy failures: first-ready {first.Delivered}, largest-ready {largest.Delivered}; {failed}/{seeds} seeds deadlocked.");
        Console.WriteLine($"Tropical Parrot most-open policy: {mostOpen.Delivered}/{level.ActiveCount}, {mostOpen.Occupied} occupied; {string.Join(",", mostOpenOrders)}.");
    }

    private static void Solve(LevelInfo level, int simultaneous)
    {
        var (tray, nav) = Fresh(level);
        var seen = new bool[level.Rows.Length, level.Rows[0].Length];
        var pending = new Queue<(int Seat, MosaicRoutes.Delivery Trip)>();
        int delivered = 0, cards = 0;
        for (int step = 0; step < 12000 && delivered < level.ActiveCount; step++)
        {
            int active = 0;
            foreach (var s in tray.Slots) if (s != null) active++;
            if (active < simultaneous)
            {
                int best = int.MaxValue, col = -1;
                for (int c = 0; c < level.Columns; c++)
                {
                    var card = tray.Peek(c, 0);
                    if (card != null && card.Order < best && tray.CanPlace(c, 0, nav) && tray.OpenCount(c, 0, nav) > 0)
                    {
                        best = card.Order;
                        col = c;
                    }
                }
                if (col >= 0 && tray.TryPlace(col, 0, nav, out int seat, out var first))
                {
                    cards++;
                    pending.Enqueue((seat, first));
                }
            }
            for (int i = 0; i < tray.Slots.Length; i++)
            {
                var s = tray.Slots[i];
                if (s == null) continue;
                if (s.Flying < s.Left && pending.Count < simultaneous * 2 && nav.TryReserve(s.Pigment, out var trip))
                {
                    s.Flying++;
                    pending.Enqueue((i, trip));
                }
            }
            if (pending.Count == 0)
                throw new Exception($"{level.Name}: stalled at {delivered}/{level.ActiveCount}");
            var e = pending.Dequeue();
            var p = e.Trip;
            Check(!seen[p.Row, p.Column] && p.Crew == tray.Slots[e.Seat].Pigment && p.Crew == Pig(level.Rows[p.Row][p.Column]),
                "Duplicate or mismatched delivery.");
            seen[p.Row, p.Column] = true;
            nav.Collect(p);
            tray.Arrive(e.Seat);
            delivered++;
        }
        Check(delivered == level.ActiveCount && cards == level.Deal.Length, $"{level.Name}: did not clear all pixels.");
        foreach (var slot in tray.Slots) Check(slot == null, "Occupied slot left after level clear.");
        Console.WriteLine($"{level.Name} cleared {delivered} individual beads from {cards} boxes with up to {simultaneous} occupied slots.");
    }

    private static void EnergyEconomy()
    {
        var wallet = new EnergyWallet();
        Check(wallet.Current == 5 && EnergyWallet.Max == 5 && wallet.CanPlay && !wallet.CanWatchAd,
            "Fresh wallet must start at 5/5 energy.");
        for (int expected = 4; expected >= 0; expected--)
            Check(wallet.LoseOne() && wallet.Current == expected, $"Loss deduction expected {expected}/5.");
        Check(!wallet.LoseOne() && wallet.Current == 0, "Energy must clamp at 0/5.");
        Check(!wallet.CanPlay && wallet.CanWatchAd, "0/5 energy must block play and enable rewarded ad.");
        Check(wallet.ClaimFreeRetry() && wallet.Current == 1 && wallet.CanPlay && !wallet.CanWatchAd,
            "A free retry at 0/5 must restore 1/5 energy.");
        Check(!wallet.ClaimFreeRetry() && !wallet.ClaimAdReward() && wallet.Current == 1,
            "An active wallet cannot claim either recovery twice.");
        Check(wallet.LoseOne() && wallet.ClaimAdReward() && wallet.Current == 2,
            "An optional rewarded ad at 0/5 must restore 2/5 energy.");
        wallet.Restore(99);
        Check(wallet.Current == 5, "Invalid saved energy should reset safely to 5/5.");
        wallet.Restore(3);
        Check(wallet.Current == 3, "Valid saved energy 3/5 should restore cleanly.");

        // Deterministic NoMoves deadlock verification on Level 3's buried decoy lane.
        var (dTray, dNav) = Fresh(LevelCatalog.All[2]);
        for (int s = 0; s < 5; s++)
            Check(dTray.TryPlace(2, 0, dNav, out _, out var first) && first.Path == null,
                $"Level 3 decoy box {s + 1} must stall in slot.");
        Check(!dTray.Working(dNav) && !dTray.HasPlacement(dNav),
            "5 buried boxes on Level 3 must trigger exact NoMoves stall.");
    }

    public static void Main()
    {
        ValidateCatalog();
        ShapedSilhouetteRouting();
        FrontRowAndWaitingSlots();
        RoundTripAndPreferences();
        FullSlots();
        LastTargetAndUnlock();
        EnergyEconomy();
        for (int i = 0; i < LevelCatalog.All.Length; i++)
            if (i != 2 && i != 9) Solve(LevelCatalog.All[i], LevelCatalog.All[i].Seats);
        VerifyBerryKitty();
        VerifyTropicalParrot();
    }
}
