using System;
using System.Collections.Generic;
using MosaicBurrow;

internal static class Verify
{
    private static readonly int[] StrawberryTrace = {
        0, 1, 6, 12, 3, 7, 2, 8, 11, 13, 9, 4, 5, 10
    };
    private static readonly int[] BerryRemainder = {
        31, 11, 20, 18, 28, 33, 26, 32, 17, 4, 10, 12, 14, 21, 22, 24, 27,
        19, 16, 15, 29, 25, 5, 0, 7, 23
    };
    private static readonly int[] TropicalFork = { 0, 4, 10, 18, 28, 6, 24, 14 };
    private static readonly int[] TropicalWin = {
        9, 30, 3, 1, 2, 5, 8, 11, 15, 19, 12, 22, 27, 26, 31, 32, 33, 16, 17,
        21, 23, 34, 25, 35, 36, 7, 13, 20, 29, 37, 38
    };
    private static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    private static int Pig(char symbol) => BerryPicture.Symbols.IndexOf(symbol);

    private static (ColorTray Tray, MosaicRoutes Routes) Fresh(LevelInfo level = null, int bonusSeats = 0)
    {
        level ??= LevelCatalog.All[9];
        int height = level.Rows.Length, width = level.Rows[0].Length;
        var board = new int[height, width];
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                board[r, c] = Pig(level.Rows[r][c]);
        var nav = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
        nav.Reset(board);
        return (new ColorTray(level, bonusSeats), nav);
    }

    private static void ValidateCatalog()
    {
        var all = LevelCatalog.All;
        Check(all.Length == 50, "Expected 50 mosaic levels.");
        Check(BerryPicture.Symbols.Length == 16 && BerryPicture.Names.Length == 16 && BerryPicture.Hex.Length == 16,
            "Expected unified 16-color palette.");
        Check(all[0].ActiveCount == 322 && all[1].ActiveCount == 316, "Unexpected shaped silhouette active pixel count.");
        for (int i = 2; i < 10; i++)
            Check(all[i].ActiveCount is >= 784 and <= 1024, $"Unexpected pixel count on level {i + 1}.");

        (string Name, int Width, int Height)[] newLevels = {
            ("Lantern Hedgehog", 34, 36), ("Lily Bridge", 34, 38), ("Mushroom Village", 36, 38),
            ("Sunset Windmill", 36, 40), ("Seahorse Grotto", 36, 42), ("Crystal Mine", 38, 42),
            ("Cloudship", 38, 44), ("Clock Garden", 40, 44), ("Star Observatory", 40, 46),
            ("Dragon Tower", 42, 46),
            ("Coral Turtle", 42, 47), ("Autumn Express", 43, 47), ("Aurora Lighthouse", 43, 48),
            ("Desert Caravan", 44, 48), ("Emerald Peacock", 44, 49), ("Hanging Gardens", 45, 49),
            ("Star Whale", 45, 50), ("Lantern Bazaar", 46, 50), ("Lightning Bridge", 46, 51),
            ("Ember Phoenix", 47, 51),
            ("Tulip Balloon", 48, 51), ("Sunflower and Bee", 48, 52), ("Glacier Penguins", 49, 52),
            ("Blue-Tiled Courtyard", 49, 53), ("Rainy Street", 50, 53), ("Waterfall Butterfly", 50, 54),
            ("Moon Robot Workshop", 51, 54), ("Pearl Octopus", 51, 55), ("Hall of Mirrors", 52, 55),
            ("Solar Eclipse", 52, 56),
            ("Ladybug and Maple Leaf", 53, 56), ("Winter Cocoa", 53, 57), ("Riverside Beaver", 54, 57),
            ("Old Map and Compass", 54, 58), ("Lamplit Library", 55, 58), ("Pottery Workshop", 55, 59),
            ("Sunken Sailboat", 56, 59), ("Puppet Theatre", 56, 60), ("Moonlit Greenhouse", 57, 60),
            ("Golden Tree Castle", 57, 61)
        };
        Check(newLevels.Length == all.Length - 10, "Every expansion needs a picture and size check.");
        for (int i = 0; i < newLevels.Length; i++)
        {
            var (name, width, height) = newLevels[i];
            int index = i + 10;
            var level = all[index];
            Check(level.Name == name && level.Rows[0].Length == width && level.Rows.Length == height &&
                level.ActiveCount == width * height, $"Unexpected picture on level {index + 1}.");
            Check(level.ActiveCount > all[index - 1].ActiveCount, $"Level {index + 1} must expand the previous board.");
            if (index >= 40)
                Check(level.Deal.Length > all[index - 1].Deal.Length, $"Level {index + 1} needs more boxes than its predecessor.");
        }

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

        // A zero-open box has no reserved departure while it waits in the slot.
        var ring = new LevelInfo("Locked Center", new[] { "KKK", "KRK", "KKK" }, 5, 3,
            new[] { (0, 'K', 8, 0), (1, 'R', 1, 1) });
        var (wTray, wNav) = Fresh(ring);
        Check(wTray.OpenCount(1, 0, wNav) == 0 && wTray.CanPlace(1, 0, wNav),
            "Any front-row box must be selectable into a free slot even when 0 targets are open.");
        Check(wTray.TryPlace(1, 0, wNav, out int waitSeat, out var none) && none.Path == null &&
              wTray.Slots[waitSeat].Reserved == 0 && wTray.Slots[waitSeat].Left == 1,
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
        int rev0 = routes.Revision;
        Check(rev0 > 0, "MosaicRoutes.Reset must advance Revision.");
        bool okA = routes.TryReserve(trip.Crew, out var seqA);
        bool okB = routes.TryReserve(trip.Crew, out var seqB);
        Check(okA && okB, "Two sequential reservations should succeed on opening pigment.");
        Check(routes.Revision == rev0 + 2 && !ReferenceEquals(seqA.Path, seqB.Path),
            "Scratch path reuse must preserve distinct Delivery.Path arrays.");
        Check((seqA.Row, seqA.Column) != (seqB.Row, seqB.Column),
            "Sequential reservations must target distinct open beads.");
        (restored, routes) = Fresh(level);
        restored.Restore(level, saved, tray.Preferred);
        routes.RestoreReservation(trip);
        restored.Slots[seat].Reserved++;
        Check(!routes.Open(trip.Row, trip.Column, trip.Crew), "Restored reservation still reported open.");
        Check(restored.Slots[seat].Left == card.Size, "Restoring a queued ant charged the crate before launch.");
        restored.Depart(seat, reserved: true);
        Check(restored.Slots[seat].Left == card.Size - 1 && restored.Slots[seat].Reserved == 0,
            "Launching the restored trip must consume one ant and clear its reservation.");
        int revBeforeCollect = routes.Revision;
        routes.Collect(trip);
        Check(routes.Revision == revBeforeCollect + 1, "Collect must advance MosaicRoutes.Revision.");
        Check(restored.Slots[seat].Left == card.Size - 1, "Collecting a bead charged its crate a second time.");

        saved[0].size++;
        bool rejected = false;
        try { new ColorTray(level).Restore(level, saved, -1); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "Tampered card quantity survived restore.");
    }

    private static void DeparturesFreeSlots()
    {
        var level = new LevelInfo("Dispatch", new[] { "RRK" }, 5, 3,
            new[] { (0, 'R', 2, 0), (0, 'K', 1, 1) });
        var (tray, nav) = Fresh(level);
        Check(tray.TryPlace(0, 0, nav, out int seat, out var first) && first.Path != null,
            "The test crate should reserve its first target.");
        Check(tray.Slots[seat].Left == 2 && tray.Slots[seat].Reserved == 1,
            "Reserving a target must leave both ants counted in the crate.");

        tray.Depart(seat, reserved: true);
        Check(tray.Slots[seat].Left == 1 && tray.Slots[seat].Reserved == 0 && nav.Occupied(first.Row, first.Column),
            "The first departure must consume one ant before its target is collected.");
        Check(nav.TryReserve(Pig('R'), out var last), "The last ant should have another matching target.");
        tray.Depart(seat);
        Check(tray.FreeSlot == seat && tray.Slots[seat] == null && nav.Occupied(last.Row, last.Column),
            "The final departure must release the crate's slot while its target remains on the board.");
        Check(tray.TryPlace(0, 0, nav, out int reused, out var replacement) && reused == seat && replacement.Path != null,
            "The next crate should be able to reuse the released slot before either former ant finishes.");
        var next = tray.Slots[seat];
        nav.Collect(first);
        nav.Collect(last);
        Check(tray.Slots[seat] == next && next.Left == 1 && next.Reserved == 1,
            "Collecting former targets must leave the replacement crate and its reservation intact.");
        tray.Depart(seat, reserved: true);
        nav.Collect(replacement);
        Check(tray.SupplyEmpty && tray.Slots[seat] == null && nav.Remaining(Pig('R')) + nav.Remaining(Pig('K')) == 0,
            "Both departing crates must deliver exactly their original inventory.");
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
        Check(!tray.SupplyEmpty, "Fresh tray must not report SupplyEmpty while boxes remain.");
        Check(tray.TryPlace(1, 0, nav, out int vSeat, out var none) && none.Path == null &&
              !ColorTray.IsWorking(tray.Slots[vSeat], nav) && !tray.SupplyEmpty,
            "Buried front box should wait until unlocked and supply still has another card.");
        Check(tray.TryPlace(0, 0, nav, out int kSeat, out var first) && first.Path != null && tray.SupplyEmpty,
            "Outer frame should be immediately reachable and placing the final card must set SupplyEmpty.");
        var emptySupplySnap = tray.Capture();
        var emptyRestored = new ColorTray(lvl);
        emptyRestored.Restore(lvl, emptySupplySnap, -1);
        Check(emptyRestored.SupplyEmpty, "Restoring an all-slotted checkpoint must preserve SupplyEmpty.");
        tray.Depart(kSeat, reserved: true);
        nav.Collect(first);
        while (tray.Slots[kSeat] != null)
        {
            Check(nav.TryReserve(Pig('K'), out var next), "Outer frame stalled.");
            tray.Depart(kSeat);
            nav.Collect(next);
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

        internal SettledRun(LevelInfo level, int capacity, int bonusSeats = 0)
        {
            (Tray, Routes) = Fresh(level, bonusSeats);
            this.capacity = capacity;
        }

        internal SettledRun(LevelInfo level, SettledRun source) :
            this(level, source.capacity, source.Tray.Slots.Length - level.Seats)
        {
            Routes.Reset(source.CopyBoard(level));
            Tray.Restore(level, source.Tray.Capture(), source.Tray.Preferred);
            Delivered = source.Delivered;
            PeakSlots = source.PeakSlots;
        }

        internal int[,] CopyBoard(LevelInfo level)
        {
            var board = new int[level.Rows.Length, level.Rows[0].Length];
            for (int row = 0; row < board.GetLength(0); row++)
                for (int col = 0; col < board.GetLength(1); col++)
                    board[row, col] = Routes.Occupied(row, col) ? Pig(level.Rows[row][col]) : -1;
            return board;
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
            if (first.Path != null) Deliver(seat, first, reserved: true);
            bool advanced;
            do
            {
                advanced = false;
                for (int i = 0; i < Tray.Slots.Length; i++)
                {
                    var slot = Tray.Slots[i];
                    if (slot == null || !Routes.TryReserve(slot.Pigment, out var trip)) continue;
                    Deliver(i, trip);
                    advanced = true;
                }
            } while (advanced);
            Check(!Tray.Working(Routes), "Every reachable bead must settle before the next choice.");
            return true;
        }

        private void Deliver(int seat, MosaicRoutes.Delivery trip, bool reserved = false)
        {
            Tray.Depart(seat, reserved);
            Routes.Collect(trip);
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

    private static (int[,] Board, ColorTray Tray, MosaicRoutes Routes, int Remaining) StartSimulation(LevelInfo level)
    {
        int height = level.Rows.Length, width = level.Rows[0].Length;
        var board = new int[height, width];
        int remaining = 0;
        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                char ch = level.Rows[r][c];
                if (ch == '.')
                {
                    board[r, c] = -1;
                }
                else
                {
                    board[r, c] = BerryPicture.Symbols.IndexOf(ch);
                    remaining++;
                }
            }
        }
        var tray = new ColorTray(level);
        var routes = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
        routes.Reset(board);
        return (board, tray, routes, remaining);
    }

    private static void SettleSimulation(ColorTray tray, MosaicRoutes routes, int[,] board, ref int remaining)
    {
        bool advanced;
        do
        {
            advanced = false;
            for (int s = 0; s < tray.Slots.Length; s++)
            {
                var slot = tray.Slots[s];
                if (slot == null || !routes.TryReserve(slot.Pigment, out var trip)) continue;
                tray.Depart(s);
                board[trip.Row, trip.Column] = -1;
                routes.Collect(trip);
                remaining--;
                advanced = true;
            }
        } while (advanced);
    }

    private static int CountOccupied(ColorTray tray)
    {
        int count = 0;
        for (int s = 0; s < tray.Slots.Length; s++)
            if (tray.Slots[s] != null) count++;
        return count;
    }

    private static (bool Solved, int Delivered, int PeakSlots) SimulatePolicy(LevelInfo level, int mode, int seed = 0)
    {
        var (board, tray, routes, remaining) = StartSimulation(level);
        var rng = new Random(seed);
        int peak = 0;
        var candidates = new List<(int Lane, int Open, int Size, int Rand)>(level.Columns);
        while (remaining > 0)
        {
            candidates.Clear();
            for (int lane = 0; lane < level.Columns; lane++)
            {
                var front = tray.Peek(lane, 0);
                if (front == null) continue;
                int open = routes.Available(front.Pigment);
                candidates.Add((lane, open, front.Size, rng.Next()));
            }
            if (candidates.Count == 0 || tray.FreeSlot < 0) break;

            int chosenLane = -1;
            if (mode == 0) // first-ready
            {
                foreach (var c in candidates)
                    if (c.Open > 0) { chosenLane = c.Lane; break; }
            }
            else if (mode == 1) // most-open
            {
                int bestOpen = 0;
                foreach (var c in candidates)
                    if (c.Open > bestOpen) { bestOpen = c.Open; chosenLane = c.Lane; }
            }
            else if (mode == 2) // largest-ready
            {
                int bestSize = -1;
                foreach (var c in candidates)
                    if (c.Open > 0 && c.Size > bestSize) { bestSize = c.Size; chosenLane = c.Lane; }
            }
            else if (mode == 3) // ready-random
            {
                var ready = candidates.FindAll(c => c.Open > 0);
                if (ready.Count > 0) chosenLane = ready[rng.Next(ready.Count)].Lane;
            }
            else // blind-random
            {
                chosenLane = candidates[rng.Next(candidates.Count)].Lane;
            }

            if (chosenLane < 0) chosenLane = candidates[0].Lane;
            if (!tray.TryPlace(chosenLane, 0, routes, out int seat, out var first)) break;
            if (first.Path != null)
            {
                tray.Depart(seat, reserved: true);
                board[first.Row, first.Column] = -1;
                routes.Collect(first);
                remaining--;
            }
            int occ = CountOccupied(tray);
            if (occ > peak) peak = occ;
            SettleSimulation(tray, routes, board, ref remaining);
            if (tray.FreeSlot < 0 && remaining > 0) break;
        }
        bool emptyTray = true;
        for (int c = 0; c < level.Columns; c++)
            if (tray.Peek(c, 0) != null) { emptyTray = false; break; }
        bool solved = remaining == 0 && CountOccupied(tray) == 0 && emptyTray;
        return (solved, level.ActiveCount - remaining, peak);
    }

    private static void VerifySmartHintSolves(LevelInfo level)
    {
        var (board, tray, routes, remaining) = StartSimulation(level);
        int steps = 0;
        while (remaining > 0 || CountOccupied(tray) > 0)
        {
            int lane = PuzzleSolver.ChooseHintLane(level, board, tray.Capture(), routes);
            Check(lane >= 0, $"{level.Name} ChooseHintLane returned {lane} at step {steps} with {remaining} remaining.");
            Check(tray.TryPlace(lane, 0, routes, out int seat, out var first), $"{level.Name} ChooseHintLane chose invalid lane {lane}.");
            if (first.Path != null)
            {
                tray.Depart(seat, reserved: true);
                board[first.Row, first.Column] = -1;
                routes.Collect(first);
                remaining--;
            }
            SettleSimulation(tray, routes, board, ref remaining);
            steps++;
            Check(steps <= level.Deal.Length + 2, $"{level.Name} ChooseHintLane exceeded expected move count.");
        }
        for (int c = 0; c < level.Columns; c++)
            Check(tray.Peek(c, 0) == null, $"{level.Name} ChooseHintLane left unplaced crate in lane {c}.");
    }

    // Every legal front-card sequence has equal weight here. These are counts of inputs,
    // not estimates of how frequently a player will take a path or finish a picture.
    private static (int Choices, int Losses, int ExposedLosses, int NoProgress, int Blocked, int Taught, int Single)
        OpeningChoices(int index, int length)
    {
        var level = LevelCatalog.All[index];
        int choices = 0, losses = 0, exposedLosses = 0, noProgress = 0;
        int blocked = 0, taught = 0, single = 0;
        void Visit(SettledRun run, int depth)
        {
            var advice = run.Tray.LastSlotAdvice(run.Routes, false, index, run.Delivered);
            if (advice.Blocked) blocked++;
            if (advice.Teach) taught++;
            if (advice.Lane >= 0) single++;
            int escapes = 0;
            for (int lane = 0; lane < level.Columns; lane++)
            {
                if (run.Tray.Peek(lane, 0) == null) continue;
                var next = new SettledRun(level, run);
                Check(next.TrySend(lane), "An opening choice must be legal.");
                if (depth + 1 < length) { Visit(next, depth + 1); continue; }
                bool exposed = run.Tray.OpenCount(lane, 0, run.Routes) > 0;
                bool loss = next.Occupied == level.Seats && next.Delivered < level.ActiveCount;
                choices++;
                if (loss) losses++;
                if (loss && exposed) exposedLosses++;
                if (next.Delivered == 0) noProgress++;
                if (!loss) escapes++;
                if (advice.Blocked) Check(loss, "A blocked notice hid a playable exit.");
                if (advice.Teach) Check(exposed == !loss, "The opening lesson recommended a losing move.");
                if (advice.Lane >= 0) Check((lane == advice.Lane) == !loss, "Incorrect sole escape.");
            }
            if (depth + 1 == length && run.Occupied == 4 && (index == 2 || index == 6))
            {
                Check(advice.Blocked == (escapes == 0) && advice.Teach == (escapes > 0) &&
                    (advice.Lane >= 0) == (escapes == 1), "Missing opening guidance at the last free place.");
                Check(run.Tray.LastSlotAdvice(run.Routes, true, index, run.Delivered) == (false, false, -1),
                    "A worker can still open another path.");
            }
        }
        Visit(new SettledRun(level, level.Seats), 0);
        return (choices, losses, exposedLosses, noProgress, blocked, taught, single);
    }

    private static void VerifyOpeningChoices()
    {
        foreach (var (index, expected) in new[] {
            (0, (243, 0, 0, 0, 0, 0, 0)),
            (1, (232, 0, 0, 0, 0, 0, 0)),
            (2, (243, 32, 0, 32, 0, 16, 16)),
            (6, (3125, 1250, 0, 1250, 12, 358, 140)),
            // Later pictures can lose even with exposed targets. Keep the lesson specific.
            (29, (3125, 420, 24, 360, 0, 0, 0))
        })
        {
            var result = OpeningChoices(index, 5);
            Check(result == expected, $"L{index + 1} five-tap openings changed: {result}.");
            Console.WriteLine($"L{index + 1} five-tap openings: {result.Losses}/{result.Choices} stalled, " +
                $"{result.ExposedLosses} despite exposed targets. Four-tap prefixes: {result.Blocked} blocked, " +
                $"{result.Taught} lessons, {result.Single} with one escape.");
        }
        foreach (var (start, end, expectedWaiting) in new[] { (10, 40, 73), (40, 50, 11) })
        {
            int pairs = 0, waiting = 0;
            for (int index = start; index < end; index++)
            {
                var result = OpeningChoices(index, 2);
                pairs += result.Choices;
                waiting += result.NoProgress;
            }
            Check(pairs == (end - start) * 25 && waiting == expectedWaiting,
                $"Unexpected two-tap openings on pictures {start + 1}–{end}: {waiting}/{pairs}.");
            Console.WriteLine($"L{start + 1}–{end} two-tap openings: {waiting}/{pairs} waiting for the first delivery.");
        }
    }

    private static void VerifyProgressiveDifficultyAndHints()
    {
        // Level 1 remains the 1-slot tutorial; L2, L3, L4, L6..L10 require multi-slot planning.
        Check(PuzzleSolver.TrySolve(LevelCatalog.All[0], out _, out _, 1, 2000), "Level 1 must stay 1-slot solvable.");
        int[] multiSlotLevels = { 1, 2, 3, 5, 6, 7, 8, 9 };
        foreach (int idx in multiSlotLevels)
        {
            var lvl = LevelCatalog.All[idx];
            Check(!PuzzleSolver.TrySolve(lvl, out _, out _, 1, 2000),
                $"{lvl.Name} must not be solvable in 1 slot.");
        }

        // Level 2: StrawberryTrace clears all pixels and first-ready needs >= 3 slots.
        var l2 = LevelCatalog.All[1];
        var l2Run = new SettledRun(l2, l2.Seats);
        PlayOrders(l2, l2Run, StrawberryTrace, "Sweet Strawberry trace");
        CheckClear(l2, l2Run, "Sweet Strawberry trace");
        var l2First = SimulatePolicy(l2, 0);
        Check(l2First.PeakSlots >= 3, $"Sweet Strawberry first-ready peak was {l2First.PeakSlots}, expected >= 3.");

        // Levels 3..10: TrySolve(cap: 5) succeeds, all 3 greedy policies deadlock, report random fail rates.
        for (int idx = 2; idx < 10; idx++)
        {
            var lvl = LevelCatalog.All[idx];
            Check(PuzzleSolver.TrySolve(lvl, out int[] winOrders, out int peakSlots, 5, 3000),
                $"{lvl.Name} must be solvable within 5 slots.");
            Check(winOrders.Length == lvl.Deal.Length,
                $"{lvl.Name} TrySolve returned {winOrders.Length}/{lvl.Deal.Length} moves.");

            var first = SimulatePolicy(lvl, 0);
            var most = SimulatePolicy(lvl, 1);
            var largest = SimulatePolicy(lvl, 2);
            Check(!first.Solved && !most.Solved && !largest.Solved,
                $"{lvl.Name} greedy policies must deadlock (first={first.Solved}@{first.Delivered}, most={most.Solved}@{most.Delivered}, largest={largest.Solved}@{largest.Delivered}).");

            int readyFail = 0, blindFail = 0;
            for (int seed = 1; seed <= 24; seed++)
            {
                if (!SimulatePolicy(lvl, 3, seed).Solved) readyFail++;
                if (!SimulatePolicy(lvl, 4, seed).Solved) blindFail++;
            }
            Console.WriteLine($"L{idx + 1:00} {lvl.Name,-18} peak={peakSlots} greedy=3/3_loss@{first.Delivered} readyFail={readyFail}/24 blindFail={blindFail}/24");
        }

        // All 10 levels must be 100% clearable step-by-step using PuzzleSolver.ChooseHintLane.
        for (int idx = 0; idx < 10; idx++)
            VerifySmartHintSolves(LevelCatalog.All[idx]);
        Console.WriteLine("ChooseHintLane full-clear verified on levels 1–10.");
    }

    private static (int Traps, int ReadyTraps) VerifyFiveSlotRoute(LevelInfo level, int[] moves, bool useOrders = false, int bonusSeats = 0)
    {
        Check(moves.Length == level.Deal.Length, $"{level.Name}: route must send every box.");
        var run = new SettledRun(level, ColorTray.SlotCount, bonusSeats);
        Check(run.Tray.Slots.Length == ColorTray.SlotCount + bonusSeats && run.Tray.BonusSeatMask == 0,
            $"{level.Name}: replay is limited to five base seats.");
        for (int seat = ColorTray.SlotCount; seat < run.Tray.Slots.Length; seat++)
            Check(!run.Tray.IsSeatOpen(seat), $"{level.Name}: a bonus seat was open.");
        var traps = new HashSet<int>();
        var readyTraps = new HashSet<int>();
        bool checkedOpening = false, checkedFifthSlot = false;
        foreach (int move in moves)
        {
            int lane = useOrders ? 0 : move;
            if (useOrders)
                while (lane < level.Columns && run.Tray.Peek(lane, 0)?.Order != move) lane++;
            bool fifthSlot = run.Occupied == ColorTray.SlotCount - 1;
            if (!useOrders && (!checkedOpening || (fifthSlot && !checkedFifthSlot)))
            {
                int hinted = PuzzleSolver.ChooseHintLane(level, run.CopyBoard(level), run.Tray.Capture(), run.Routes,
                    tryOrderedContinuation: true);
                Check(hinted == lane, $"{level.Name}: hint must certify lane {lane} with {run.Occupied} occupied slots.");
                checkedOpening = true;
                checkedFifthSlot |= fifthSlot;
            }
            if (fifthSlot)
            {
                for (int other = 0; other < level.Columns; other++)
                {
                    var card = run.Tray.Peek(other, 0);
                    if (other == lane || card == null) continue;
                    var attempt = new SettledRun(level, run);
                    bool ready = attempt.Tray.OpenCount(other, 0, attempt.Routes) > 0;
                    Check(attempt.TrySend(other), $"{level.Name}: illegal alternative at lane {other}.");
                    if (attempt.Tray.FreeSlot >= 0 || attempt.Delivered == level.ActiveCount) continue;
                    traps.Add(card.Order);
                    if (ready) readyTraps.Add(card.Order);
                }
            }
            Check(run.TrySend(lane), $"{level.Name}: route stalled at move {move}.");
        }
        CheckClear(level, run, level.Name + " five-slot route");
        Check(run.Tray.BonusSeatMask == 0, $"{level.Name}: replay must leave bonus seats locked.");
        Check(run.PeakSlots == ColorTray.SlotCount, $"{level.Name}: expected to use all five slots.");
        return (traps.Count, readyTraps.Count);
    }

    private static void VerifyCampaignDifficulty()
    {
        int[][] wins = { BerryDeck.Win11, BerryDeck.Win12, BerryDeck.Win13, BerryDeck.Win14, BerryDeck.Win15,
            BerryDeck.Win16, BerryDeck.Win17, BerryDeck.Win18, BerryDeck.Win19, BerryDeck.Win20,
            BerryDeck.Win21, BerryDeck.Win22, BerryDeck.Win23, BerryDeck.Win24, BerryDeck.Win25,
            BerryDeck.Win26, BerryDeck.Win27, BerryDeck.Win28, BerryDeck.Win29, BerryDeck.Win30,
            BerryDeck.Win31, BerryDeck.Win32, BerryDeck.Win33, BerryDeck.Win34, BerryDeck.Win35,
            BerryDeck.Win36, BerryDeck.Win37, BerryDeck.Win38, BerryDeck.Win39, BerryDeck.Win40,
            BerryDeck.Win41, BerryDeck.Win42, BerryDeck.Win43, BerryDeck.Win44, BerryDeck.Win45,
            BerryDeck.Win46, BerryDeck.Win47, BerryDeck.Win48, BerryDeck.Win49, BerryDeck.Win50 };
        Check(wins.Length == LevelCatalog.All.Length - 10, "Missing a five-slot expansion route.");
        var tropical = new List<int>(TropicalFork);
        tropical.AddRange(TropicalWin);
        int previous = VerifyFiveSlotRoute(LevelCatalog.All[9], tropical.ToArray(), useOrders: true).Traps;
        Console.WriteLine($"L10 baseline: {previous} losing cards at the fifth slot.");
        for (int i = 0; i < wins.Length; i++)
        {
            var level = LevelCatalog.All[i + 10];
            var (traps, readyTraps) = VerifyFiveSlotRoute(level, wins[i], bonusSeats: ColorTray.BonusSeatCount);
            Check(traps > previous, $"{level.Name}: expected more losing choices than the previous level ({traps} vs {previous}).");
            var first = SimulatePolicy(level, 0);
            var most = SimulatePolicy(level, 1);
            var largest = SimulatePolicy(level, 2);
            int greedyWins = (first.Solved ? 1 : 0) + (most.Solved ? 1 : 0) + (largest.Solved ? 1 : 0);
            previous = traps;
            Console.WriteLine($"L{i + 11}: {traps} losing cards at the fifth slot ({readyTraps} with exposed targets). Greedy wins: {greedyWins}/3.");
        }
    }

    private static void VerifyDispatchPlan()
    {
        var level = LevelCatalog.All[39];
        var (original, live) = Fresh(level, ColorTray.BonusSeatCount);
        original.PlanDispatch(live);
        var queued = new Queue<(int Seat, MosaicRoutes.Delivery Trip)>();
        var expected = new SettledRun(level, 5);
        for (int i = 0; i < 4; i++)
        {
            int lane = BerryDeck.Win40[i];
            Check(expected.TrySend(lane), "Missing settled Solar Eclipse prefix.");
            Check(original.TryPlace(lane, 0, live, out int seat, out var first), "Rapid prefix rejected.");
            if (first.Path != null) queued.Enqueue((seat, first));
        }
        Check(expected.Occupied == 4 && expected.Delivered == 7, "Solar Eclipse must have a fifth-slot fork.");
        Check(queued.Count > 0, "Checkpoint must include queued trips.");
        var plan = original.CapturePlan();
        Check(plan.targets.Length > 0, "Checkpoint must include planned destinations.");

        (ColorTray, MosaicRoutes) Resume(ColorTray.SavedPlan saved, bool departed = false, ColorTray source = null)
        {
            var (tray, routes) = Fresh(level, ColorTray.BonusSeatCount);
            source ??= original;
            tray.RestoreBonusSeats(source.BonusSeatMask);
            tray.Restore(level, source.Capture(), source.Preferred);
            foreach (var q in queued)
            {
                if (departed) tray.Depart(q.Seat);
                else tray.Slots[q.Seat].Reserved++;
                routes.RestoreReservation(q.Trip);
            }
            tray.PlanDispatch(routes, saved);
            return (tray, routes);
        }

        int Finish(ColorTray tray, MosaicRoutes routes)
        {
            foreach (var q in queued)
            {
                if (tray.Slots[q.Seat]?.Reserved > 0) tray.Depart(q.Seat, reserved: true);
                routes.Collect(q.Trip);
            }
            int turn = 0, delivered = queued.Count;
            while (tray.TryDispatch(routes, ref turn, out int seat, out var trip))
            {
                tray.Depart(seat);
                routes.Collect(trip);
                delivered++;
            }
            Check(!tray.Working(routes), "A pending assignment became unreachable.");
            return delivered;
        }

        var (restored, nav) = Resume(plan);
        Check(Finish(restored, nav) == expected.Delivered, "Resuming lost or duplicated a planned bead.");
        for (int r = 0; r < level.Rows.Length; r++)
            for (int c = 0; c < level.Rows[0].Length; c++)
                Check(nav.Occupied(r, c) == expected.Routes.Occupied(r, c), "Resuming changed a destination.");
        for (int seat = 0; seat < level.Seats; seat++)
            Check(restored.ForecastSlot(seat)?.Left == expected.Tray.Slots[seat]?.Left,
                "Logical stock differs from settled play.");

        // A pre-plan save still owns its exact queued and walking targets.
        var (legacy, oldRoutes) = Resume(null, departed: true);
        int delivered = Finish(legacy, oldRoutes);
        int remaining = 0;
        foreach (var card in legacy.Capture()) remaining += card.size;
        Check(remaining + delivered == level.ActiveCount, "Adopting a legacy checkpoint changed stock.");
        foreach (var missing in new[] {
            new ColorTray.SavedPlan(),
            new ColorTray.SavedPlan { seatOrder=Array.Empty<int>(), targets=Array.Empty<ColorTray.PlannedTarget>() }
        })
        {
            var (oldTray, omitted) = Resume(missing, departed: true);
            Check(Finish(oldTray, omitted) == delivered,
                "An omitted JsonUtility plan must behave like a legacy checkpoint.");
        }

        // An ad can open the right seat before the left while the previous box is still queued.
        var (bonus, _) = Resume(plan);
        Check(bonus.UnlockBonusSeat(6), "Could not open the right seat.");
        bonus.TapSlot(6);
        var (upgraded, active) = Resume(bonus.CapturePlan(), source: bonus);
        Check(upgraded.Preferred == 6 && !upgraded.IsSeatOpen(5) &&
            upgraded.TryPlace(BerryDeck.Win40[4], 0, active, out int right, out _) && right == 6,
            "Reload did not preserve the preferred right seat.");
        Check(upgraded.UnlockBonusSeat(5), "Could not open the left seat during dispatch.");
        upgraded.TapSlot(5);
        Check(upgraded.TryPlace(BerryDeck.Win40[5], 0, active, out int left, out _) && left == 5,
            "Preferred left seat was ignored.");
        var reference = new SettledRun(level, expected);
        Check(reference.TrySend(BerryDeck.Win40[4]) && reference.TrySend(BerryDeck.Win40[5]),
            "Missing settled reference after the fork.");
        var forecast = upgraded.ForecastBoard();
        for (int r = 0; r < level.Rows.Length; r++)
            for (int c = 0; c < level.Rows[0].Length; c++)
                Check((forecast[r, c] >= 0) == reference.Routes.Occupied(r, c),
                    "Preferred or newly unlocked seats changed the forecast.");

        var invalid = original.CapturePlan();
        invalid.targets[0].target = -1;
        bool rejected = false;
        try { Resume(invalid); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "Invalid planned destinations must be rejected.");

        int trapLane = -1;
        for (int lane = 0; lane < level.Columns; lane++)
        {
            var branch = new SettledRun(level, expected);
            if (branch.TrySend(lane) && branch.Occupied == 5) { trapLane = lane; break; }
        }
        Check(trapLane >= 0 && trapLane != BerryDeck.Win40[4], "Missing a real fifth-slot trap.");
        Check(original.TryPlace(trapLane, 0, live, out int last, out var extra), "Trap must stay playable.");
        if (extra.Path != null) queued.Enqueue((last, extra));
        Finish(original, live);
        Check(!original.HasPlacement(live) && !original.Working(live) && original.BonusSeatMask == 0,
            "Scheduling must preserve losing choices and keep both bonus seats locked.");

        Console.WriteLine("Solar Eclipse: preserved timed targets, legacy stock, preferred seats and a losing fifth choice.");
    }

    private static void VerifyBonusSeats()
    {
        const int left = ColorTray.SlotCount, right = left + 1;
        var level = LevelCatalog.All[10];
        var (_, routes) = Fresh(level);
        var tray = new ColorTray(level, ColorTray.BonusSeatCount);
        Check(tray.Slots.Length == 7 && tray.BonusSeatMask == 0, "New round must start with both bonus seats locked.");
        tray.TapSlot(right);
        Check(tray.Preferred == -1, "Locked bonus seat cannot receive preference.");
        for (int i = 0; i < ColorTray.SlotCount; i++)
            Check(tray.TryPlace(i, 0, routes, out int seat, out _) && seat == i, "Base slots must fill first.");
        Check(tray.FreeSlot == -1 && !tray.TryPlace(0, 0, routes, out _, out _), "Locked bonus seats must not accept boxes.");
        Check(tray.UnlockBonusSeat(right) && !tray.UnlockBonusSeat(right) && tray.BonusSeatMask == 2 &&
            !tray.IsSeatOpen(left) && tray.FreeSlot == right, "Right reward must unlock only the right seat.");
        Check(tray.TryPlace(0, 0, routes, out int sixth, out _) && sixth == right, "Sixth box must go to the open right seat.");
        var saved = tray.Capture();
        var restored = new ColorTray(level, ColorTray.BonusSeatCount);
        try
        {
            restored.Restore(level, saved, -1);
            throw new Exception("Restore accepted a box in a locked bonus seat.");
        }
        catch (ArgumentException) { }
        restored.RestoreBonusSeats(tray.BonusSeatMask);
        restored.Restore(level, saved, -1);
        Check(restored.Slots[right]?.Order == tray.Slots[right].Order && restored.FreeSlot < 0 &&
            restored.UnlockBonusSeat(left) && restored.BonusSeatMask == 3, "Restored right seat and independent left reward must work.");
        Check(restored.TryPlace(0, 0, routes, out int seventh, out _) && seventh == left, "Seventh box must go to the newly unlocked left seat.");
        Check(new ColorTray(LevelCatalog.All[9]).Slots.Length == 5, "Original levels must use only five seats.");
    }

    private static void VerifyBerryKitty()
    {
        var level = LevelCatalog.All[2];
        var result = OneSlotSearch(level);
        Check(!result.Solved, "Berry Kitty must require at least two simultaneous slots.");
        Console.WriteLine($"Berry Kitty one-slot search exhausted {result.States} reachable decisions.");
        var run = new SettledRun(level, 5);
        PlayOrders(level, run, new[] { 1, 8, 2, 3, 13, 30, 9, 6 }, "Berry Kitty opening");
        PlayOrders(level, run, BerryRemainder, "Berry Kitty full solution");
        CheckClear(level, run, "Berry Kitty full solution");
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
        int hint = PuzzleSolver.ChooseHintLane(level, primary.CopyBoard(level), primary.Tray.Capture(), primary.Routes);
        Check(hint > 0, "The hint must find a continuation and avoid the long Cherry in lane 0.");
        var trap = new SettledRun(level, primary);
        PlayOrders(level, trap, new[] { 32 }, "Tropical Parrot long Cherry trap");
        Check(trap.Occupied == 4, "Long Cherry must consume the fourth slot.");
        Check(trap.Tray.LastSlotAdvice(trap.Routes, false, 9, trap.Delivered).Blocked,
            "Do not offer a rewarded hint when all five remaining fronts are buried.");
        Check(PuzzleSolver.ChooseHintLane(level, trap.CopyBoard(level), trap.Tray.Capture(), trap.Routes) == -1,
            "A free fifth slot cannot justify a hint if every choice loses.");
        for (int lane = 0; lane < level.Columns; lane++)
        {
            Check(trap.Tray.OpenCount(lane, 0, trap.Routes) == 0, "Long Cherry trap has a ready out.");
            var loss = new SettledRun(level, trap);
            Check(loss.TrySend(lane) && loss.Delivered == trap.Delivered && loss.Tray.FreeSlot < 0 && !loss.Tray.Working(loss.Routes),
                "Each remaining legal choice must turn the trap into a full stalling loss.");
        }

        PlayOrders(level, primary, TropicalWin, "Tropical Parrot short Cherry and Sunny escape");
        CheckClear(level, primary, "Tropical Parrot short Cherry solution");

        var alternate = new SettledRun(level, 5);
        PlayOrders(level, alternate, new[] { 6, 24, 9, 30 }, "Tropical Parrot independent opening");
        var alternateSolution = RunGreedy(level, alternate, MinOrder);
        CheckClear(level, alternate, "Tropical Parrot Tan-first solution");
        Console.WriteLine($"Tropical Parrot alternate continuation: {string.Join(",", alternateSolution)}.");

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
                if (s.Reserved < s.Left && pending.Count < simultaneous * 2 && nav.TryReserve(s.Pigment, out var trip))
                {
                    s.Reserved++;
                    pending.Enqueue((i, trip));
                }
            }
            if (pending.Count == 0)
                throw new Exception($"{level.Name}: stalled at {delivered}/{level.ActiveCount}");
            var e = pending.Dequeue();
            var p = e.Trip;
            Check(!seen[p.Row, p.Column] && p.Crew == tray.Slots[e.Seat].Pigment && p.Crew == Pig(level.Rows[p.Row][p.Column]),
                "Duplicate or mismatched delivery.");
            tray.Depart(e.Seat, reserved: true);
            seen[p.Row, p.Column] = true;
            nav.Collect(p);
            delivered++;
        }
        Check(delivered == level.ActiveCount && cards == level.Deal.Length, $"{level.Name}: did not clear all pixels.");
        foreach (var slot in tray.Slots) Check(slot == null, "Occupied slot left after level clear.");
        Console.WriteLine($"{level.Name} cleared {delivered} individual beads from {cards} boxes with up to {simultaneous} occupied slots.");
    }

    private static void EnergyEconomy()
    {
        var ads = new AdCadence();
        Check(!ads.Ready(false, 900) && ads.Ready(true, 900),
            "First-time players must finish a picture before any ad is offered.");
        ads.EndOffer(900);
        Check(!ads.Ready(true, 959) && ads.Ready(true, 960), "Offer spacing must be at least a minute.");
        ads.EndOffer(980);
        Check(!ads.Ready(true, 1039) && ads.Ready(true, 1040), "A new offer starts its own cooldown.");
        for (int i = 0; i < LevelCatalog.All.Length; i++)
        {
            var level = LevelCatalog.All[i];
            Check(DeliveryRewards.InTutorial(i, (1L << i) - 1) == (i < 3),
                $"Wrong tutorial allowance on first play of {level.Name}.");
            Check(!DeliveryRewards.InTutorial(i, 7) && !DeliveryRewards.InTutorial(i, (1L << 50) - 1),
                $"A replay of {level.Name} restored free rewards after the third picture.");
            if (i >= 3)
            {
                Check(!DeliveryRewards.InTutorial(i, 0), "Later levels must never grant tutorial stock.");
                continue;
            }
            int count = 0;
            for (int n = 0; n <= level.ActiveCount; n++)
            {
                int mark = DeliveryRewards.Milestone(n, level.ActiveCount);
                if (mark == 0) continue;
                Check(mark == ++count && n == Math.Ceiling(level.ActiveCount * mark / 4.0),
                    $"A free bonus must arrive once at each quarter on {level.Name}.");
            }
            Check(count == 3, $"Missing quarter reward on {level.Name}.");
        }
        Console.WriteLine("Rewards: first-picture gate, 60-second cooldown, nine tutorial milestones and replay cutoff passed.");

        var wallet = new EnergyWallet();
        Check(wallet.Current == 5 && EnergyWallet.Max == 5 && wallet.CanPlay && !wallet.CanWatchAd,
            "Fresh wallet must start at 5/5 energy.");
        for (int expected = 4; expected >= 0; expected--)
            Check(wallet.LoseOne() && wallet.Current == expected, $"Loss deduction expected {expected}/5.");
        Check(!wallet.LoseOne() && wallet.Current == 0, "Energy must clamp at 0/5.");
        Check(!wallet.CanPlay && wallet.CanWatchAd, "0/5 energy must block play and enable rewarded ad.");
        Check(wallet.ClaimFreeRetry() && wallet.Current == 1 && wallet.CanPlay && !wallet.CanWatchAd,
            "A free retry at 0/5 must restore 1/5 energy.");
        Check(!wallet.ClaimFreeRetry() && wallet.Current == 1,
            "Free retry is available only at 0/5 energy.");
        Check(wallet.LoseOne() && wallet.Current == 0, "The next loss must return the wallet to 0/5.");
        wallet.GrantAdReward();
        Check(wallet.Current == 2, "An optional rewarded ad at 0/5 must restore 2/5 energy.");
        wallet.Restore(99);
        Check(wallet.Current == 5, "Invalid saved energy should reset safely to 5/5.");
        wallet.Restore(3);
        Check(wallet.Current == 3, "Valid saved energy 3/5 should restore cleanly.");

        // Real-time automatic regeneration (10 minutes per +1 up to 5/5).
        long t0 = 1_796_900_000L;
        var regen = new EnergyWallet();
        Check(regen.IsFull && regen.AnchorUtc == 0 && regen.SecondsUntilNext(t0) == 0,
            "Full 5/5 wallet must have no active regen anchor.");
        Check(regen.LoseOne(t0) && regen.Current == 4 && regen.AnchorUtc == t0,
            "Dropping from 5/5 to 4/5 must start the 10-minute regen anchor.");
        Check(regen.SecondsUntilNext(t0) == EnergyWallet.RegenSeconds,
            "Freshly started interval must report full 600s remaining.");
        Check(regen.LoseOne(t0 + 250) && regen.Current == 3 && regen.AnchorUtc == t0,
            "Losing another energy while timer is running must preserve the ongoing anchor.");
        Check(!regen.Advance(t0 + EnergyWallet.RegenSeconds - 1) && regen.Current == 3 && regen.SecondsUntilNext(t0 + 599) == 1,
            "599s elapsed must not grant energy prematurely.");
        Check(regen.Advance(t0 + EnergyWallet.RegenSeconds) && regen.Current == 4 && regen.AnchorUtc == t0 + EnergyWallet.RegenSeconds,
            "Exactly 600s elapsed must grant +1 energy and advance anchor by one interval.");
        Check(regen.Advance(t0 + EnergyWallet.RegenSeconds * 4) && regen.Current == 5 && regen.AnchorUtc == 0,
            "Elapsed intervals beyond cap must clamp cleanly to 5/5 with anchor cleared.");

        var offline = new EnergyWallet();
        offline.Restore(1, t0, t0 + 1500); // 25 min -> +2 energy (3/5) with 300s remainder toward 4/5.
        Check(offline.Current == 3 && offline.AnchorUtc == t0 + 1200 && offline.SecondsUntilNext(t0 + 1500) == 300,
            "Offline catch-up must grant multiple intervals and preserve sub-interval remainder.");
        offline.Restore(2, t0 + 9999, t0); // Future clock skew must re-anchor safely instead of granting negative time.
        Check(offline.Current == 2 && offline.AnchorUtc == t0 && offline.SecondsUntilNext(t0) == 600,
            "Future clock skew on anchor must re-anchor cleanly.");

        long regenDue = t0 + EnergyWallet.RegenSeconds;
        var rewarded = new EnergyWallet();
        rewarded.Restore(0, t0, t0);
        Check(rewarded.Advance(regenDue) && rewarded.Current == 1,
            "An active ad must not prevent the timer from restoring 1/5 energy.");
        rewarded.GrantAdReward(regenDue + 20);
        Check(rewarded.Current == 3 && rewarded.AnchorUtc == regenDue && rewarded.SecondsUntilNext(regenDue + 20) == 580,
            "The reward must add 2 to regenerated energy and preserve the ongoing interval.");

        rewarded.Restore(0, t0, t0);
        rewarded.GrantAdReward(regenDue);
        Check(rewarded.Current == 3 && rewarded.AnchorUtc == regenDue,
            "An ad finishing on the regeneration boundary must credit both gains.");

        rewarded.Restore(4, t0, t0);
        rewarded.GrantAdReward(t0 + 20);
        Check(rewarded.Current == 5 && rewarded.AnchorUtc == 0,
            "The reward must respect the wallet cap and stop the timer when full.");

        // Deterministic NoMoves deadlock verification on Level 3's buried decoy lane.
        var (dTray, dNav) = Fresh(LevelCatalog.All[2]);
        for (int s = 0; s < 5; s++)
            Check(dTray.TryPlace(2, 0, dNav, out _, out var first) && first.Path == null,
                $"Level 3 decoy box {s + 1} must stall in slot.");
        Check(!dTray.Working(dNav) && !dTray.HasPlacement(dNav),
            "5 buried boxes on Level 3 must trigger exact NoMoves stall.");
    }

    private static void VerifyStarLedger()
    {
        Check(StarLedger.ComputeEarned(false, false) == 3, "Clean win without hint or energy loss must earn 3 stars.");
        Check(StarLedger.ComputeEarned(false, true) == 2, "Win using hint must earn 2 stars.");
        Check(StarLedger.ComputeEarned(true, false) == 2, "Win after energy loss without hint must earn 2 stars.");
        Check(StarLedger.ComputeEarned(true, true) == 1, "Win with both energy loss and hint must earn 1 star.");

        const long collected = (1L << 0) | (1L << 2) | (1L << 15) | (1L << 19) | (1L << 25) | (1L << 26) |
            (1L << 29) | (1L << 30) | (1L << 31) | (1L << 32) | (1L << 39) |
            (1L << 40) | (1L << 41) | (1L << 42) | (1L << 49);
        var empty = default(StarLedger);
        Check(empty.Get(collected, 0) == 1 && empty.Get(collected, 1) == 0 && empty.Get(collected, 39) == 1 &&
            empty.Get(collected, 49) == 1,
            "Collected legacy bits without star data must default to 1 star, uncollected to 0.");

        var stars = empty.RecordClear(0, 2);
        Check(stars.Get(collected, 0) == 2, "2-star clear should record 2 stars.");
        stars = stars.RecordClear(0, 1);
        Check(stars.Get(collected, 0) == 2, "Lower star replay must never overwrite higher best stars.");
        (int Index, int Stars)[] wins = {
            (0, 3), (2, 2), (15, 2), (19, 3), (25, 3), (26, 2), (29, 3), (30, 1), (31, 2), (32, 3), (39, 3),
            (40, 2), (41, 3), (42, 1), (49, 3)
        };
        foreach (var (index, count) in wins) stars = stars.RecordClear(index, count);
        stars = stars.RecordClear(39, 1).RecordClear(49, 1);
        var dirty = new StarLedger(stars.Low | (3L << 2) | (3L << 36), stars.High | (3L << 4) | (3L << 24) | (3L << 42));
        var clean = dirty.Sanitize(collected, LevelCatalog.All.Length);
        Check(clean.Low == stars.Low && clean.High == stars.High, "Uncollected paintings cannot store stars.");
        foreach (var (index, count) in wins)
            Check(clean.Get(collected, index) == count, $"Level {index + 1} must retain its best stars.");
        Check(clean.Total(collected, LevelCatalog.All.Length) == 36, "Mixed ratings in both fields must add up.");

        const long expectedLow = 3L | (2L << 4) | (2L << 30) | (3L << 38) | (3L << 50);
        const long expectedHigh = 2L | (3L << 6) | (1L << 8) | (2L << 10) | (3L << 12) | (3L << 26) |
            (2L << 28) | (3L << 30) | (1L << 32) | (3L << 46);
        Check(clean.Low == expectedLow && clean.High == expectedHigh,
            "Levels 1–26 use the original low field and levels 27–50 use the high field.");

        const long fullLow = (1L << 52) - 1;
        const long album30 = (1L << 30) - 1, album40 = (1L << 40) - 1, fullAlbum = (1L << 50) - 1;
        Check(new StarLedger(fullLow, 255).Total(album30, LevelCatalog.All.Length) == 90,
            "A completed 30-level album must keep all 90 old stars.");
        var expanded = new StarLedger(fullLow, (1 << 28) - 1).Sanitize(album40, LevelCatalog.All.Length);
        Check(expanded.Total(album40, LevelCatalog.All.Length) == 120 && expanded.Get(album40, 40) == 0,
            "A completed 40-level album must keep 120 stars with level 41 uncollected.");
        for (int i = 40; i < 50; i++) expanded = expanded.RecordClear(i, 3);
        Check(expanded.Low == fullLow && expanded.High == (1L << 48) - 1 &&
            expanded.Total(fullAlbum, LevelCatalog.All.Length) == 150, "A complete album holds 150 stars.");
    }

    public static void Main()
    {
        ValidateCatalog();
        VerifyLayout.Validate();
        ShapedSilhouetteRouting();
        FrontRowAndWaitingSlots();
        RoundTripAndPreferences();
        DeparturesFreeSlots();
        FullSlots();
        LastTargetAndUnlock();
        VerifyDispatchPlan();
        EnergyEconomy();
        VerifyStarLedger();
        Solve(LevelCatalog.All[0], LevelCatalog.All[0].Seats);
        Solve(LevelCatalog.All[1], LevelCatalog.All[1].Seats);
        VerifyBerryKitty();
        VerifyTropicalParrot();
        VerifyOpeningChoices();
        VerifyProgressiveDifficultyAndHints();
        VerifyCampaignDifficulty();
        VerifyBonusSeats();
    }
}
