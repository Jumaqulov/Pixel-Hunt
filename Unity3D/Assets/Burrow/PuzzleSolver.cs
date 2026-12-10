using System;
using System.Collections.Generic;

namespace MosaicBurrow
{
    internal static class PuzzleSolver
    {
        private readonly struct SolverKey : IEquatable<SolverKey>
        {
            private readonly ulong depths;
            private readonly ulong slots;
            private readonly ulong board;
            private readonly int remaining;

            internal SolverKey(ulong depths, ulong slots, ulong board, int remaining)
            {
                this.depths = depths;
                this.slots = slots;
                this.board = board;
                this.remaining = remaining;
            }

            public bool Equals(SolverKey other) =>
                depths == other.depths && slots == other.slots && board == other.board && remaining == other.remaining;

            public override bool Equals(object obj) => obj is SolverKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    ulong h = depths * 0x9E3779B97F4A7C15UL ^ slots;
                    h = (h ^ (h >> 30)) * 0xBF58476D1CE4E5B9UL ^ board;
                    return (int)(h ^ (h >> 32) ^ (uint)remaining);
                }
            }
        }

        private readonly struct SlotCopy
        {
            internal readonly int Pigment, Lane, Order, Left;
            internal SlotCopy(int pigment, int lane, int order, int left) =>
                (Pigment, Lane, Order, Left) = (pigment, lane, order, left);
        }

        internal static bool TrySolve(LevelInfo level, out int[] winningOrders, out int peakSlots, int slotCap = 5, int maxVisited = 3000)
        {
            int height = level.Rows.Length, width = level.Rows[0].Length;
            var board = new int[height, width];
            for (int r = 0; r < height; r++)
                for (int c = 0; c < width; c++)
                    board[r, c] = level.Rows[r][c] == '.' ? -1 : BerryPicture.Symbols.IndexOf(level.Rows[r][c]);

            var cards = new List<ColorTray.SavedCard>(level.Deal.Length);
            foreach (var box in level.Deal)
                cards.Add(new ColorTray.SavedCard(box.Lane, BerryPicture.Symbols.IndexOf(box.Symbol), box.Size, box.Order, -1));

            return SolveFrom(level, board, cards.ToArray(), slotCap, maxVisited, out winningOrders, out peakSlots);
        }

        internal static int ChooseHintLane(LevelInfo level, int[,] postInflightBoard, ColorTray.SavedCard[] postInflightCards,
            MosaicRoutes liveRoutes, int maxVisited = 2500, bool tryOrderedContinuation = false)
        {
            if (level == null || postInflightBoard == null || postInflightCards == null || liveRoutes == null) return -1;
            int height = level.Rows.Length, width = level.Rows[0].Length;
            int[,] board;
            ColorTray.SavedCard[] cards;
            try
            {
                board = (int[,])postInflightBoard.Clone();
                var tray = new ColorTray(level);
                tray.Restore(level, postInflightCards, -1);
                if (tray.FreeSlot < 0) return -1;

                var routes = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
                routes.Reset(board);
                int remaining = CountRemaining(board, height, width);
                SettleExisting(tray, routes, board, ref remaining);
                if (remaining == 0 && AllEmpty(tray, level.Columns)) return -1;
                cards = tray.Capture();
                if (tryOrderedContinuation)
                {
                    // Keep the settled checkpoint available for search if the ordered replay gets stuck.
                    int orderedLane = ChooseOrderedHintLane(level.Columns, (int[,])board.Clone(), tray, routes, remaining);
                    if (orderedLane >= 0) return orderedLane;
                }
            }
            catch (ArgumentException)
            {
                return -1;
            }

            var startTray = new ColorTray(level);
            startTray.Restore(level, cards, -1);
            if (startTray.FreeSlot < 0) return -1;

            var candidates = new List<(int ReadyTier, int MinUpcomingOrder, int Order, int Lane)>();
            for (int lane = 0; lane < level.Columns; lane++)
            {
                var front = startTray.PeekAll(lane, 0);
                if (front == null) continue;
                int open = Math.Min(front.Size, liveRoutes.Available(front.Pigment));
                int tier = open >= front.Size ? 0 : (open > 0 ? 1 : 2);
                int minOrder = front.Order;
                var d1 = startTray.PeekAll(lane, 1);
                if (d1 != null && d1.Order < minOrder) minOrder = d1.Order;
                candidates.Add((tier, minOrder, front.Order, lane));
            }

            candidates.Sort((a, b) =>
            {
                int cmp = a.ReadyTier.CompareTo(b.ReadyTier);
                if (cmp != 0) return cmp;
                cmp = a.MinUpcomingOrder.CompareTo(b.MinUpcomingOrder);
                if (cmp != 0) return cmp;
                cmp = a.Order.CompareTo(b.Order);
                return cmp != 0 ? cmp : a.Lane.CompareTo(b.Lane);
            });

            int perBranchBudget = Math.Max(400, maxVisited / Math.Max(1, candidates.Count));
            for (int i = 0; i < candidates.Count; i++)
            {
                int lane = candidates[i].Lane;
                var branchBoard = (int[,])board.Clone();
                var branchTray = new ColorTray(level);
                branchTray.Restore(level, cards, -1);
                var branchRoutes = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
                branchRoutes.Reset(branchBoard);
                int remaining = CountRemaining(branchBoard, height, width);
                if (!PlaceThenSettle(branchTray, lane, branchRoutes, branchBoard, ref remaining)) continue;
                if (SolveFrom(level, branchBoard, branchTray.Capture(), level.Seats, perBranchBudget, out _, out _))
                    return lane;
            }
            return -1;
        }

        private static int ChooseOrderedHintLane(int columns, int[,] board, ColorTray tray, MosaicRoutes routes, int remaining)
        {
            int firstLane = -1;
            while (tray.FreeSlot >= 0)
            {
                int lane = -1, order = int.MaxValue;
                for (int c = 0; c < columns; c++)
                {
                    var front = tray.PeekAll(c, 0);
                    if (front == null || front.Order >= order) continue;
                    lane = c;
                    order = front.Order;
                }
                if (lane < 0) break;
                if (firstLane < 0) firstLane = lane;
                if (!PlaceThenSettle(tray, lane, routes, board, ref remaining)) return -1;
            }
            return remaining == 0 && AllEmpty(tray, columns) ? firstLane : -1;
        }

        private static bool PlaceThenSettle(ColorTray tray, int lane, MosaicRoutes routes, int[,] board, ref int remaining)
        {
            if (!tray.TryPlace(lane, 0, routes, out int seat, out var first)) return false;
            if (first.Path != null)
            {
                tray.Depart(seat, reserved: true);
                routes.Collect(first);
                board[first.Row, first.Column] = -1;
                remaining--;
            }
            SettleExisting(tray, routes, board, ref remaining);
            return true;
        }

        internal static bool SolveFrom(LevelInfo level, int[,] initialBoard, ColorTray.SavedCard[] cards, int slotCap, int maxVisited, out int[] winningOrders, out int peakSlots)
        {
            winningOrders = Array.Empty<int>();
            peakSlots = 0;

            int height = level.Rows.Length, width = level.Rows[0].Length;
            int cols = level.Columns;
            var board = (int[,])initialBoard.Clone();
            var tray = new ColorTray(level);
            tray.Restore(level, cards, -1);
            var routes = new MosaicRoutes(width, height, BerryPicture.Symbols.Length);
            routes.Reset(board);

            int remaining = CountRemaining(board, height, width);
            SettleExisting(tray, routes, board, ref remaining);

            var lanes = new List<ColorTray.Card>[cols];
            var depths = new int[cols];
            for (int c = 0; c < cols; c++)
            {
                lanes[c] = new List<ColorTray.Card>();
                int count = tray.LaneCount(c);
                for (int d = 0; d < count; d++) lanes[c].Add(tray.PeekAll(c, d));
            }

            var slots = new ColorTray.Slot[level.Seats];
            int occupied = 0;
            for (int s = 0; s < level.Seats; s++)
            {
                slots[s] = tray.Slots[s];
                if (slots[s] != null) occupied++;
            }
            if (occupied > slotCap) return false;
            if (remaining == 0 && occupied == 0 && AllDone(lanes, depths))
            {
                peakSlots = 0;
                return true;
            }

            var visited = new HashSet<SolverKey>();
            var orders = new List<int>();
            int bestPeak = occupied;
            int[] foundOrders = null;
            int foundPeak = 0;

            bool Search()
            {
                if (remaining == 0 && occupied == 0 && AllDone(lanes, depths))
                {
                    foundPeak = bestPeak;
                    foundOrders = orders.ToArray();
                    return true;
                }
                if (occupied >= slotCap || visited.Count >= maxVisited) return false;

                var key = MakeKey(depths, slots, board, height, width, remaining);
                if (!visited.Add(key)) return false;

                var cands = new List<(int Tier, int MinOrder, int Order, int Lane)>(cols);
                for (int lane = 0; lane < cols; lane++)
                {
                    int d = depths[lane];
                    if (d >= lanes[lane].Count) continue;
                    var front = lanes[lane][d];
                    int avail = routes.Available(front.Pigment);
                    int tier = avail >= front.Size ? 0 : (avail > 0 ? 1 : 2);
                    int minOrd = front.Order;
                    if (d + 1 < lanes[lane].Count && lanes[lane][d + 1].Order < minOrd) minOrd = lanes[lane][d + 1].Order;
                    if (d + 2 < lanes[lane].Count && lanes[lane][d + 2].Order < minOrd) minOrd = lanes[lane][d + 2].Order;
                    cands.Add((tier, minOrd, front.Order, lane));
                }
                cands.Sort((a, b) =>
                {
                    int cmp = a.Tier.CompareTo(b.Tier);
                    if (cmp != 0) return cmp;
                    cmp = a.MinOrder.CompareTo(b.MinOrder);
                    if (cmp != 0) return cmp;
                    cmp = a.Order.CompareTo(b.Order);
                    return cmp != 0 ? cmp : a.Lane.CompareTo(b.Lane);
                });

                for (int ci = 0; ci < cands.Count; ci++)
                {
                    int lane = cands[ci].Lane;
                    int free = Array.IndexOf(slots, null);
                    if (free < 0) continue;

                    var savedSlots = SnapshotSlots(slots);
                    int savedOccupied = occupied;
                    int savedRemaining = remaining;
                    int savedPeak = bestPeak;
                    var changed = new List<(int Row, int Col, int Pig)>();

                    var card = lanes[lane][depths[lane]++];
                    slots[free] = new ColorTray.Slot(card, lane);
                    occupied++;
                    if (occupied > bestPeak) bestPeak = occupied;
                    orders.Add(card.Order);

                    bool advanced;
                    do
                    {
                        advanced = false;
                        for (int s = 0; s < slots.Length; s++)
                        {
                            var sl = slots[s];
                            if (sl == null || !routes.TryReserve(sl.Pigment, out var trip)) continue;
                            changed.Add((trip.Row, trip.Column, board[trip.Row, trip.Column]));
                            board[trip.Row, trip.Column] = -1;
                            routes.Collect(trip);
                            remaining--;
                            if (--sl.Left == 0)
                            {
                                slots[s] = null;
                                occupied--;
                            }
                            advanced = true;
                        }
                    } while (advanced);

                    if (Search()) return true;

                    orders.RemoveAt(orders.Count - 1);
                    bestPeak = savedPeak;
                    depths[lane]--;
                    RestoreSlots(slots, savedSlots);
                    occupied = savedOccupied;
                    remaining = savedRemaining;
                    if (changed.Count > 0)
                    {
                        for (int k = 0; k < changed.Count; k++)
                        {
                            var ch = changed[k];
                            board[ch.Row, ch.Col] = ch.Pig;
                        }
                        routes.Reset(board);
                    }
                }
                return false;
            }

            if (!Search()) return false;
            winningOrders = foundOrders ?? Array.Empty<int>();
            peakSlots = foundPeak;
            return true;
        }

        private static int CountRemaining(int[,] board, int height, int width)
        {
            int count = 0;
            for (int r = 0; r < height; r++)
                for (int c = 0; c < width; c++)
                    if (board[r, c] >= 0) count++;
            return count;
        }

        private static bool AllEmpty(ColorTray tray, int cols)
        {
            for (int c = 0; c < cols; c++) if (tray.LaneCount(c) > 0) return false;
            foreach (var s in tray.Slots) if (s != null) return false;
            return true;
        }

        private static bool AllDone(List<ColorTray.Card>[] lanes, int[] depths)
        {
            for (int c = 0; c < lanes.Length; c++) if (depths[c] < lanes[c].Count) return false;
            return true;
        }

        private static void SettleExisting(ColorTray tray, MosaicRoutes routes, int[,] board, ref int remaining)
        {
            bool advanced;
            do
            {
                advanced = false;
                for (int s = 0; s < tray.Slots.Length; s++)
                {
                    var sl = tray.Slots[s];
                    if (sl == null || !routes.TryReserve(sl.Pigment, out var trip)) continue;
                    tray.Depart(s);
                    routes.Collect(trip);
                    board[trip.Row, trip.Column] = -1;
                    remaining--;
                    advanced = true;
                }
            } while (advanced);
        }

        private static SlotCopy[] SnapshotSlots(ColorTray.Slot[] slots)
        {
            var snap = new SlotCopy[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                var s = slots[i];
                snap[i] = s == null ? default : new SlotCopy(s.Pigment, s.Lane, s.Order, s.Left);
            }
            return snap;
        }

        private static void RestoreSlots(ColorTray.Slot[] slots, SlotCopy[] snap)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                var copy = snap[i];
                slots[i] = copy.Left == 0 ? null : new ColorTray.Slot(new ColorTray.Card(copy.Pigment, copy.Left, copy.Order), copy.Lane);
            }
        }

        private static SolverKey MakeKey(int[] depths, ColorTray.Slot[] slots, int[,] board, int height, int width, int remaining)
        {
            ulong dHash = 0;
            for (int i = 0; i < depths.Length; i++) dHash = (dHash << 8) | (uint)(depths[i] & 0xFF);

            ulong sHash = 14695981039346656037UL;
            for (int i = 0; i < slots.Length; i++)
            {
                var s = slots[i];
                ulong v = s == null ? 0xFFUL : ((ulong)(s.Order + 1) << 16) ^ ((ulong)s.Left << 4) ^ (ulong)s.Pigment;
                sHash = (sHash ^ v) * 1099511628211UL;
            }

            ulong bHash = 14695981039346656037UL;
            for (int r = 0; r < height; r++)
                for (int c = 0; c < width; c++)
                    if (board[r, c] >= 0)
                        bHash = (bHash ^ (ulong)(r * width + c + 1)) * 1099511628211UL;

            return new SolverKey(dHash, sHash, bHash, remaining);
        }
    }
}
