using System;
using MosaicBurrow;
using UnityEngine;

// Geometry only. The portable rules suite links the same BurrowLayout.cs as Unity.
namespace UnityEngine
{
    internal readonly struct Rect
    {
        internal readonly float x, y, width, height;
        internal float xMax => x + width;
        internal float yMax => y + height;
        internal (float x, float y) center => (x + width / 2, y + height / 2);
        internal Rect(float x, float y, float w, float h) =>
            (this.x, this.y, width, height) = (x, y, w, h);
    }

    internal static class Mathf
    {
        internal static float Min(float a, float b) => Math.Min(a, b);
        internal static int Max(int a, int b) => Math.Max(a, b);
    }
}

internal static class VerifyLayout
{
    private const float Epsilon = .001f;
    private static bool Contains(Rect outer, Rect inner, float margin = 0) =>
        outer.x + margin <= inner.x + Epsilon && outer.y + margin <= inner.y + Epsilon &&
        outer.xMax - margin >= inner.xMax - Epsilon && outer.yMax - margin >= inner.yMax - Epsilon;

    internal static void Validate()
    {
        (int w, int h)[] sizes = {
            (320,568), (390,740), (390,844), (412,932), (360,640), (1024,1024),
            (1199,1000), (1200,1000), (1024,768), (844,390), (907,510), (1280,720), (1920,1080)
        };
        foreach (var (w,h) in sizes)
        {
            void Check(bool ok, string detail)
            {
                if (!ok) throw new Exception($"Layout {w}x{h}: {detail}");
            }
            var home = new BurrowLayout(w,h);
            Check(!home.Landscape && home.Height >= 692-Epsilon && home.Width >= 358-Epsilon, "home scale");
            bool wide = w * 5 >= h * 6;
            for (int i=0; i<LevelCatalog.All.Length; i++)
            {
                var level = LevelCatalog.All[i];
                int extra = i < 10 ? 0 : ColorTray.BonusSeatCount;
                var l = new BurrowLayout(w,h,level,extra);
                var screen = new Rect(0,0,l.Width,l.Height);
                Check(l.Landscape == wide && Contains(screen,l.Stage) && Contains(screen,l.Panel), "board");
                Check(l.Header >= 52 && l.Stage.height >= 340-Epsilon, "header or mosaic clipped");
                Check(Contains(screen,l.SeatRow) && l.SeatRow.y >= l.Stage.yMax-Epsilon &&
                    Math.Abs(l.SeatRow.center.x-l.Stage.center.x) < Epsilon, "dock alignment");
                for (int seat=0; seat<level.Seats+extra; seat++)
                    Check(Contains(l.SeatRow,l.Seat(seat)), "seat outside dock");
                if (extra > 0)
                    Check(l.Seat(level.Seats).xMax <= l.Seat(0).x+Epsilon &&
                        l.Seat(level.Seats+1).x >= l.Seat(level.Seats-1).xMax-Epsilon, "bonus positions");
                var well = l.SupplyWell(level.Columns);
                Check(Contains(screen,l.Notice) && l.Notice.yMax <= well.y, "notice overlaps supply");
                if (wide) Check(l.Stage.xMax < l.Panel.x && l.Notice.y >= l.Header, "side panel");
                else Check(l.Notice.yMax < l.SeatRow.y, "notice covers dock");
                for (int lane=0; lane<level.Columns; lane++)
                    for (int row=0; row<3; row++)
                        Check(Contains(well,l.Supply(lane,row,level.Columns),2), "clipped supply row");
                for (int tool=0; tool<4; tool++)
                    Check(Contains(screen,l.Tool(tool)) && well.yMax < l.Tool(tool).y, "tool hit rectangle");
            }
            var page = new AlbumLayout(wide);
            var bounds = new Rect(0,0,page.Width,page.Height);
            for (int t=0; t<AlbumLayout.PicturesPerPage; t++)
            {
                var tile = page.Tile(t);
                Check(Contains(bounds,tile) && tile.y >= 110 && tile.yMax < page.Back.y-7, "album tile");
                Check(Contains(tile,page.Title(tile,true)) && Contains(tile,page.Play(tile)) &&
                    page.Title(tile,false).yMax < page.Play(tile).y, "album caption and action");
                if (t > 0) Check(tile.x >= page.Tile(t-1).xMax || tile.y >= page.Tile(t-1).yMax,
                    "album tiles overlap");
            }
            Check(page.Tile(wide ? 4 : 1).y == page.Tile(0).y &&
                page.Tile(wide ? 5 : 2).y > page.Tile(0).y, "album column count");
            Check(Contains(bounds,page.Previous) && Contains(bounds,page.Next) &&
                page.Previous.xMax < page.Back.x && page.Back.xMax < page.Next.x, "album navigation");
        }
        Console.WriteLine($"Layout: {sizes.Length} sizes, {LevelCatalog.All.Length} levels, both album grids.");
    }
}
