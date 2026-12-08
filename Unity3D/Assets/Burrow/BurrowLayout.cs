using UnityEngine;

namespace MosaicBurrow
{
    // All measurements are in the same logical space as the orthographic camera.
    // Keep hit rectangles larger than their painted faces and stationary as boxes leave.
    internal readonly struct BurrowLayout
    {
        internal readonly float Scale, Width, Height, Header;
        internal readonly Rect Stage, Panel;
        internal readonly int Rows;
        private readonly float seatHeight, rowHeight;
        private const float GuidanceHeight=33, ToolHeight=58;

        internal BurrowLayout(int w,int h) : this(w,h,null) {}

        internal BurrowLayout(int w,int h,LevelInfo level)
        {
            w=Mathf.Max(1,w); h=Mathf.Max(1,h);
            Scale=Mathf.Min(w/358f,h/692f);
            Width=w/Scale; Height=h/Scale;
            float total=Mathf.Min(Height,Width*2.14f);
            float top=(Height-total)/2;
            float col=Mathf.Min(Width-8,total*.525f);
            int columns=level?.Columns ?? ColorTray.Columns;
            Rows=ColorTray.VisibleRows;
            if(level!=null)
            {
                var counts=new int[columns];
                int max=1;
                foreach(var card in level.Deal)max=Mathf.Max(max,++counts[card.Lane]);
                Rows=Mathf.Min(max,ColorTray.VisibleRows);
            }
            seatHeight=columns<=3?52:44;
            rowHeight=columns<=3 && Rows<4?57:42;
            float panelHeight=seatHeight+GuidanceHeight+Rows*rowHeight+ToolHeight;
            Header=top+64;
            float left=(Width-col)/2;
            Panel=new Rect(left,top+total-panelHeight,col,panelHeight);
            Stage=new Rect(left,Header,col,Panel.y-Header-1);
        }

        internal Rect Seat(int index,int count)
        {
            float w=Mathf.Min(102,(Panel.width-6)/count);
            return new Rect(Panel.center.x+(index-count*.5f)*w,Panel.y,w,seatHeight);
        }
        internal Rect Guidance=>new Rect(Panel.x+3,Panel.y+seatHeight,Panel.width-6,GuidanceHeight);
        internal Rect Supply(int col,int row,int count)
        {
            float w=Mathf.Min(111,(Panel.width-6)/count);
            return new Rect(Panel.center.x+(col-count*.5f)*w,Guidance.yMax+row*rowHeight,w,rowHeight);
        }
        internal Rect Tool(int index)
        {
            float w=Panel.width/4;
            return new Rect(Panel.x+index*w,Panel.yMax-ToolHeight,w,ToolHeight);
        }
    }
}
