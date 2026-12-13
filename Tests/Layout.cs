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
        // Portal iframes, phones including inset-reduced areas, tablets and
        // both sides of the wide-layout breakpoint. Rotate every rectangle.
        (int w, int h)[] sizes = {
            (907,510), (1216,684), (1077,606), (821,462), (1366,768), (1920,1080),
            (1536,864), (1280,720), (800,450), (1080,607),
            (320,480), (320,568), (360,640), (375,812), (390,740), (390,844), (412,932),
            (390,763), (844,369), (1024,1024), (1199,1000), (1200,1000), (1024,768),
            (393,695), (820,1180), (1917,976)
        };
        int tested=0;
        foreach (var (width,height) in sizes)
        for (int turn=0; turn<(width==height ? 1 : 2); turn++)
        {
            int w=turn==0 ? width : height, h=turn==0 ? height : width;
            tested++;
            void Check(bool ok, string detail)
            {
                if (!ok) throw new Exception($"Layout {w}x{h}: {detail}");
            }
            var home = new BurrowLayout(w,h);
            Check(!home.Landscape && home.Height >= 692-Epsilon && home.Width >= 358-Epsilon, "home scale");
            var gear = BurrowLayout.HomeGearHit;
            var full = BurrowLayout.HomeEnergyHit(true);
            var timer = BurrowLayout.HomeEnergyHit(false);
            Check(Contains(new Rect(0,0,360,620),gear) && Contains(gear,new Rect(315,16,32,32)) &&
                gear.width >= 48 && gear.height >= 48, "home settings hit area");
            Check(Contains(timer,full) && Contains(full,new Rect(222,18,84,28)) &&
                Contains(timer,new Rect(166,18,140,28)) && full.height >= 48 && timer.xMax < gear.x,
                "home energy and settings overlap or miss their icon");
            // Check the artwork's inner paper, not the shadow around the cabinet.
            var paper = new Rect(34,50,292,424);
            var rows = new[] { SettingsLayout.Languages, SettingsLayout.Speed,
                SettingsLayout.Music, SettingsLayout.Effects, SettingsLayout.Motion };
            var back = SettingsLayout.Back;
            for (int i=0; i<rows.Length; i++)
            {
                var row = rows[i];
                Check(Contains(paper,row,8) && row.x == back.x && row.width == back.width,
                    "settings row crosses the cabinet frame");
                if (i>0) Check(rows[i-1].yMax+6 <= row.y, "settings rows overlap");
            }
            for (int i=0; i<3; i++)
            {
                var key = SettingsLayout.Language(i);
                Check(Contains(SettingsLayout.Languages,key,4) && key.height >= 44 &&
                    (i==0 || SettingsLayout.Language(i-1).xMax+5 <= key.x), "language button spacing");
            }
            foreach (var row in new[] { SettingsLayout.Music, SettingsLayout.Effects })
            {
                var minus = SettingsLayout.Minus(row);
                var volume = SettingsLayout.Volume(row);
                var plus = SettingsLayout.Plus(row);
                Check(Contains(row,minus,5) && Contains(row,volume,5) && Contains(row,plus,5) &&
                    minus.xMax+6 <= volume.x && volume.xMax+6 <= plus.x, "volume controls overlap");
            }
            bool wide = w * 5 >= h * 6;
            for (int i=0; i<LevelCatalog.All.Length; i++)
            for (int extra=0; extra<=(i<10 ? 0 : ColorTray.BonusSeatCount); extra+=ColorTray.BonusSeatCount)
            {
                var level = LevelCatalog.All[i];
                var l = new BurrowLayout(w,h,level,extra);
                var screen = new Rect(0,0,l.Width,l.Height);
                Check(l.Landscape == wide && Contains(screen,l.Stage) && Contains(screen,l.Panel), "board");
                Check(l.Header >= 52 && l.Stage.height >= 340-Epsilon, "header or mosaic clipped");
                Check(Contains(screen,l.EnergyHit) && l.EnergyHit.height >= 48 && l.EnergyHit.yMax < l.Header &&
                    Contains(l.EnergyHit,new Rect(l.Panel.xMax-76,l.Header-49,72,45)), "energy hit area");
                var watch = l.RewardChoice(true);
                var skip = l.RewardChoice(false);
                Check(Contains(screen,watch) && Contains(screen,skip) && watch.yMax < skip.y &&
                    watch.x == skip.x && watch.width == skip.width && watch.height == skip.height &&
                    watch.height >= 48, "unequal or clipped reward choices");
                Check(Contains(screen,l.SeatRow) && l.SeatRow.y >= l.Stage.yMax-Epsilon &&
                    Math.Abs(l.SeatRow.center.x-l.Stage.center.x) < Epsilon, "dock alignment");
                for (int seat=0; seat<level.Seats+extra; seat++)
                    Check(Contains(l.SeatRow,l.Seat(seat)), "seat outside dock");
                if (extra > 0)
                    Check(l.Seat(level.Seats).xMax <= l.Seat(0).x+Epsilon &&
                        l.Seat(level.Seats+1).x >= l.Seat(level.Seats-1).xMax-Epsilon, "bonus positions");
                var well = l.SupplyWell(level.Columns);
                Check(l.Rows == 3 && l.Rows <= ColorTray.VisibleRows, "supply window and card rows disagree");
                Check(Contains(screen,l.Notice) && l.Notice.yMax <= well.y, "notice overlaps supply");
                if (wide) Check(l.Stage.xMax < l.Panel.x && l.Notice.y >= l.Header, "side panel");
                else Check(l.Notice.yMax < l.SeatRow.y, "notice covers dock");
                for (int lane=0; lane<level.Columns; lane++)
                    for (int row=0; row<l.Rows; row++)
                        Check(Contains(well,l.Supply(lane,row,level.Columns),2), "clipped supply row");
                for (int tool=0; tool<4; tool++)
                    Check(Contains(screen,l.Tool(tool)) && well.yMax < l.Tool(tool).y, "tool hit rectangle");
            }
            var page = new AlbumLayout(wide);
            var detail = new AlbumLayout(wide, grid: false);
            Check(!detail.Wide && detail.Width == 360 && detail.Height == 680, "postcard size");
            var bounds = new Rect(0,0,page.Width,page.Height);
            Rect number = page.PageNumber;
            // Include the five-unit card shadow and the taller touch area of Back.
            Check(page.Tile(AlbumLayout.PicturesPerPage-1).yMax + 5 + 4 <= number.y &&
                number.yMax + 8 <= page.Back.y && number.center.x == page.Back.center.x,
                "album page number touches a card or Back");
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
        Console.WriteLine($"Layout: {tested} sizes, {LevelCatalog.All.Length} levels, both album grids.");
    }
}
