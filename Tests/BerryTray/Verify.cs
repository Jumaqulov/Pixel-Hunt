using System;
using System.Collections.Generic;
using MosaicBurrow;

internal static class Verify
{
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
        foreach (var level in LevelCatalog.All) Solve(level, level.Seats);
        Solve(LevelCatalog.All[9], 1);
    }
}
