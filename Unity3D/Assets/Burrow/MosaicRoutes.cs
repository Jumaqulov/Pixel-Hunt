using System;
using System.Collections.Generic;

namespace MosaicBurrow
{
    internal sealed class MosaicRoutes
    {
        private static readonly (int Row, int Column)[] Directions = { (1, 0), (0, -1), (0, 1), (-1, 0) };
        private readonly int width;
        private readonly int height;
        private readonly int stride;
        private readonly int entry;
        private readonly int[] colors;
        private readonly bool[] reserved;
        private readonly int[] predecessor;
        private readonly int[] approach;
        private readonly int[] queue;
        private readonly int[] bestPixel;
        private readonly int[] counts;
        private readonly List<(int Row, int Column)> pathScratch = new(128);
        private bool dirty;
        internal int Revision { get; private set; }

        internal MosaicRoutes(int width, int height, int crewCount)
        {
            this.width = width;
            this.height = height;
            stride = width + 2;
            entry = Index(height, width / 2);
            int size = stride * (height + 2);
            colors = new int[size];
            reserved = new bool[size];
            predecessor = new int[size];
            approach = new int[size];
            queue = new int[size];
            bestPixel = new int[crewCount];
            counts = new int[crewCount];
        }

        internal void Reset(int[,] picture)
        {
            Array.Fill(colors, -1);
            Array.Clear(reserved, 0, reserved.Length);
            for (int row = 0; row < height; row++)
                for (int column = 0; column < width; column++)
                    colors[Index(row, column)] = picture[row, column];
            dirty = true;
            Revision++;
        }

        internal int Available(int crew)
        {
            Refresh();
            return counts[crew];
        }

        internal bool Occupied(int row,int column) => colors[Index(row,column)]>=0;

        // A dispatched or queued target already belongs to its ant, even before pickup.
        internal int[,] UnclaimedBoard()
        {
            var board = new int[height, width];
            for (int r = 0; r < height; r++)
                for (int c = 0; c < width; c++)
                {
                    int cell = Index(r, c);
                    board[r, c] = reserved[cell] ? -1 : colors[cell];
                }
            return board;
        }

        // Used only on a private forecast. Pick exactly the same bead as TryReserve,
        // without building a path that may change before the ant can leave.
        internal bool TakeNext(int crew, out int target)
        {
            Refresh();
            int pixel = bestPixel[crew];
            target = -1;
            if (pixel < 0) return false;
            var cell = Cell(pixel);
            target = cell.Row * width + cell.Column;
            colors[pixel] = -1;
            dirty = true;
            Revision++;
            return true;
        }

        internal bool Open(int row,int column,int pigment)
        {
            Refresh();
            int cell=Index(row,column);
            return colors[cell]==pigment && !reserved[cell] && approach[cell]>=0;
        }
        internal int Remaining(int pigment)
        {
            int n=0;
            foreach(int color in colors)if(color==pigment)n++;
            return n;
        }
        // Restore the precise destination. A new search could pick a different bead after
        // another worker opened a shorter route in the meantime.
        internal void RestoreReservation(Delivery trip)
        {
            if(!Open(trip.Row,trip.Column,trip.Crew))throw new ArgumentException("No valid saved target");
            reserved[Index(trip.Row,trip.Column)]=true;dirty=true;Revision++;
        }
        internal bool TryReserve(int crew, out Delivery delivery)
        {
            Refresh();
            return Reserve(bestPixel[crew], crew, out delivery);
        }
        internal bool TryReserveTarget(int crew, int target, out Delivery delivery)
        {
            delivery = default;
            if ((uint)target >= (uint)(width * height)) return false;
            int row = target / width, column = target % width;
            return Open(row, column, crew) && Reserve(Index(row, column), crew, out delivery);
        }
        private bool Reserve(int pixel, int crew, out Delivery delivery)
        {
            if (pixel < 0)
            {
                delivery = default;
                return false;
            }
            pathScratch.Clear();
            for (int current = approach[pixel]; ; current = predecessor[current])
            {
                pathScratch.Add(Cell(current));
                if (current == entry) break;
            }
            pathScratch.Reverse();
            var target = Cell(pixel);
            delivery = new Delivery(target.Row, target.Column, crew, pathScratch.ToArray());
            reserved[pixel] = true;
            dirty = true;
            Revision++;
            return true;
        }

        internal void Collect(Delivery delivery)
        {
            int pixel = Index(delivery.Row, delivery.Column);
            if (!reserved[pixel] || colors[pixel] != delivery.Crew)
                throw new InvalidOperationException("This ant no longer has a matching reserved pixel.");
            colors[pixel] = -1;
            reserved[pixel] = false;
            dirty = true;
            Revision++;
        }

        private void Refresh()
        {
            if (!dirty) return;
            Array.Fill(predecessor, -1);
            Array.Fill(approach, -1);
            Array.Fill(bestPixel, -1);
            Array.Clear(counts, 0, counts.Length);
            predecessor[entry] = entry;
            queue[0] = entry;
            int length = 1;

            // The padded border is walkable all the way around the picture.
            // A tile becomes eligible only if it borders the same open area as the burrow.
            for (int position = 0; position < length; position++)
            {
                int current = queue[position];
                var cell = Cell(current);
                foreach (var direction in Directions)
                {
                    int row = cell.Row + direction.Row, column = cell.Column + direction.Column;
                    if (row < -1 || row > height || column < -1 || column > width) continue;
                    int adjacent = Index(row, column);
                    int color = colors[adjacent];
                    if (color < 0)
                    {
                        if (predecessor[adjacent] >= 0) continue;
                        predecessor[adjacent] = current;
                        queue[length++] = adjacent;
                    }
                    else if (!reserved[adjacent] && approach[adjacent] < 0)
                    {
                        approach[adjacent] = current;
                        if (counts[color]++ == 0) bestPixel[color] = adjacent;
                    }
                }
            }
            dirty = false;
        }

        private int Index(int row, int column) => (row + 1) * stride + column + 1;
        private (int Row, int Column) Cell(int index) => (index / stride - 1, index % stride - 1);

        internal readonly struct Delivery
        {
            internal readonly int Row, Column, Crew;
            internal readonly (int Row, int Column)[] Path;

            internal Delivery(int row, int column, int crew, (int Row, int Column)[] path) =>
                (Row, Column, Crew, Path) = (row, column, crew, path);
        }
    }
}
