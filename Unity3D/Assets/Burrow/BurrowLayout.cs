using UnityEngine;

namespace MosaicBurrow
{
    // All measurements are in the same logical space as the orthographic camera.
    // Keep hit rectangles larger than their painted faces and stationary as boxes leave.
    internal readonly struct BurrowLayout
    {
        internal readonly float Scale, Width, Height, Header, RowHeight;
        internal readonly Rect Stage, Panel, SeatRow, Notice;
        internal readonly bool Landscape;
        internal readonly int Rows;
        private readonly int baseSeatCount, seatCount;
        private readonly float seatWidth, supplyTop;
        private const int TrayRows=3;
        private const float CardHeight=52f, SupplyWindowHeight=TrayRows*CardHeight+4f, ToolHeight=72f;

        internal static bool IsWide(float w, float h) => w >= h*1.2f;

        // Home and its dialogs retain the original menu scale in both orientations.
        internal BurrowLayout(int w,int h) : this(w,h,null) {}

        internal BurrowLayout(int w,int h,LevelInfo level,int bonusSeatCount=0)
        {
            w=Mathf.Max(1,w); h=Mathf.Max(1,h);
            Landscape=level!=null && IsWide(w,h);
            Scale=Landscape ? Mathf.Min(w/760f,h/436f) : Mathf.Min(w/358f,h/692f);
            Width=w/Scale; Height=h/Scale;
            Rows=TrayRows;
            baseSeatCount=level?.Seats ?? ColorTray.SlotCount;
            seatCount=baseSeatCount+bonusSeatCount;
            float seatHeight=baseSeatCount<=3?56f:52f;
            RowHeight=CardHeight;
            if(Landscape)
            {
                // Keep the ants' departure slots below the mosaic. Only the selection
                // controls move to the right, so active routes still meet the same edge.
                float left=(Width-760f)*.5f+4f, boardHeight=Mathf.Min(Height,480f);
                Stage=new Rect(left,(Height-boardHeight)*.5f+8f,388f,boardHeight-seatHeight-20f);
                const float panelHeight=4f+44f+8f+SupplyWindowHeight+16f+ToolHeight;
                Header=(Height-panelHeight-52f)*.5f+52f;
                Panel=new Rect(Stage.xMax+14f,Header,350f,panelHeight);
                Notice=new Rect(Panel.x+4f,Header+4f,Panel.width-8f,44f);
                supplyTop=Notice.yMax+8f;
            }
            else
            {
                float total=Mathf.Min(Height,Width*2.14f);
                float top=(Height-total)*.5f;
                float col=Mathf.Min(Width-8f,total*.525f);
                float panelHeight=seatHeight+10f+SupplyWindowHeight+6f+ToolHeight;
                Header=top+52f;
                float left=(Width-col)*.5f;
                Panel=new Rect(left,top+total-panelHeight,col,panelHeight);
                Stage=new Rect(left,Header,col,Panel.y-Header);
                Notice=new Rect(left+10f,Stage.yMax-52f,col-20f,44f);
                supplyTop=Panel.y+seatHeight+10f;
            }
            bool expanded=bonusSeatCount>0;
            seatWidth=Mathf.Min(expanded?46f:50f,(Stage.width-(expanded?44f:58f))/seatCount);
            float faceHeight=expanded?seatWidth:seatHeight;
            float rowWidth=seatCount*seatWidth;
            SeatRow=new Rect(Stage.center.x-rowWidth*.5f,Stage.yMax+(seatHeight-faceHeight)*.5f,rowWidth,faceHeight);
        }

        // Keep the capsule and gear artwork unchanged. The surrounding padding
        // belongs to their touch targets, including when the energy timer hides.
        internal static Rect HomeEnergyHit(bool full) => new Rect(full?220:164,8,full?86:142,48);
        internal static Rect HomeGearHit => new Rect(308,8,48,48);
        internal Rect EnergyHit => new Rect(Panel.xMax-80f,Header-50f,80f,48f);
        internal Rect RewardChoice(bool watch) =>
            new Rect(Width*.5f-132f,Height*.5f+(watch?-18f:44f),264f,54f);

        internal Rect Seat(int index)
        {
            int column=index;
            // Keep the saved seat indices and put the bonus seats at the two ends of the row.
            if(seatCount>baseSeatCount)
                column=index<baseSeatCount ? index+1 : index==baseSeatCount ? 0 : seatCount-1;
            return new Rect(SeatRow.x+column*seatWidth,SeatRow.y,seatWidth,SeatRow.height);
        }

        private float ColumnWidth(int count)=>
            count<=3?Mathf.Min(68f,(Panel.width-38f)/count):Mathf.Min(62f,(Panel.width-16f)/count);
        internal Rect SupplyWell(int count)
        {
            float gridW=count*ColumnWidth(count)+14f;
            return new Rect(Panel.center.x-gridW*.5f,supplyTop,gridW,SupplyWindowHeight);
        }
        internal Rect Supply(int col,int row,int count)
        {
            float w=ColumnWidth(count);
            return new Rect(Panel.center.x+(col-count*.5f)*w,supplyTop+2f+row*RowHeight,w,RowHeight);
        }
        internal Rect Tool(int index)
        {
            float w=Panel.width/4;
            return new Rect(Panel.x+index*w,Panel.yMax-ToolHeight,w,ToolHeight);
        }
    }

    // The cabinet texture includes its own frame and shadow. Align the rows
    // with the Back key, inset from the inner edge of the frame.
    internal static class SettingsLayout
    {
        internal static Rect Row(float y, float height = 56) => new Rect(42, y, 276, height);
        internal static Rect Languages => Row(66, 58);
        internal static Rect Speed => Row(130);
        internal static Rect Music => Row(192);
        internal static Rect Effects => Row(254);
        internal static Rect Motion => Row(316, 52);
        internal static Rect Back => Row(406, 58);

        internal static Rect Language(int index)
        {
            const float padding = 4, gap = 5;
            Rect row = Languages;
            float width = (row.width - 2 * (padding + gap)) / 3;
            return new Rect(row.x + padding + index * (width + gap), row.y + 5, width, row.height - 10);
        }

        internal static Rect Plus(Rect row) => new Rect(row.xMax - 52, row.y + 5, 46, 46);
        internal static Rect Volume(Rect row) => new Rect(Plus(row).x - 82, row.y + 5, 76, 46);
        internal static Rect Minus(Rect row) => new Rect(Volume(row).x - 52, row.y + 5, 46, 46);
    }

    // Album pages retain their ten picture IDs through rotation. Result and detail
    // keep the upright postcard size, including the area sampled by the sheen.
    internal readonly struct AlbumLayout
    {
        internal const int PicturesPerPage = 10;
        internal readonly bool Wide;
        internal readonly float Width, Height;
        internal AlbumLayout(bool wide, bool grid = true)
        {
            Wide=grid && wide;
            Width=Wide?864f:360f;
            // Leave 33 units between the last row and navigation on both grids.
            // A single postcard keeps its original 360 x 680 layout.
            Height=grid ? (Wide?460f:698f) : 680f;
        }
        internal Rect Tile(int tile)
        {
            int columns=Wide?5:2;
            return new Rect(26+(tile%columns)*(Wide?164:162),
                (Wide?112:115)+(tile/columns)*(Wide?126:97),Wide?156:146,Wide?116:89);
        }
        internal Rect Title(Rect card, bool collected) => collected
            ? new Rect(card.x+6,card.yMax-33,card.width-12,30)
            : new Rect(card.x+4,card.y+(Wide?27:18),card.width-8,30);
        internal Rect Play(Rect r) => new Rect(r.x+9,r.y+(Wide?66:49),r.width-18,Wide?42:34);
        internal Rect PageNumber => new Rect(Back.center.x-40,Back.y-24,80,16);
        internal Rect Previous => new Rect(Width*.5f-154,Height-73,60,47);
        internal Rect Back => new Rect(Width*.5f-82,Height-73,164,47);
        internal Rect Next => new Rect(Width*.5f+94,Height-73,60,47);
    }
}
