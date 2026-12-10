using UnityEngine;

namespace MosaicBurrow
{
    // All measurements are in the same logical space as the orthographic camera.
    // Keep hit rectangles larger than their painted faces and stationary as boxes leave.
    internal readonly struct BurrowLayout
    {
        internal readonly float Scale, Width, Height, Header, RowHeight;
        internal readonly Rect Stage, Panel, SeatRow;
        internal readonly int Rows;
        private readonly int baseSeatCount, seatCount;
        private readonly float seatWidth, seatHeight;
        private const float GapHeight=10f, SupplyWindowHeight=143f, ToolGap=6f, ToolHeight=72f;

        internal BurrowLayout(int w,int h) : this(w,h,null) {}

        internal BurrowLayout(int w,int h,LevelInfo level,int bonusSeatCount=0)
        {
            w=Mathf.Max(1,w); h=Mathf.Max(1,h);
            Scale=Mathf.Min(w/358f,h/692f);
            Width=w/Scale; Height=h/Scale;
            float total=Mathf.Min(Height,Width*2.14f);
            float top=(Height-total)/2;
            float col=Mathf.Min(Width-8,total*.525f);
            Rows=ColorTray.VisibleRows;
            baseSeatCount=level?.Seats ?? ColorTray.SlotCount;
            seatCount=baseSeatCount+bonusSeatCount;
            seatHeight=baseSeatCount<=3?56f:52f;
            RowHeight=52f;
            float panelHeight=seatHeight+GapHeight+SupplyWindowHeight+ToolGap+ToolHeight;
            Header=top+52f;
            float left=(Width-col)/2f;
            Panel=new Rect(left,top+total-panelHeight,col,panelHeight);
            Stage=new Rect(left,Header,col,Panel.y-Header);
            bool expanded=bonusSeatCount>0;
            seatWidth=Mathf.Min(expanded?46f:50f,(col-(expanded?44f:58f))/seatCount);
            float faceHeight=expanded?seatWidth:seatHeight;
            float rowWidth=seatCount*seatWidth;
            SeatRow=new Rect((Width-rowWidth)*.5f,Panel.y+(seatHeight-faceHeight)*.5f,rowWidth,faceHeight);
        }

        internal Rect Seat(int index)
        {
            int column=index;
            // Keep the saved seat indices and put the bonus seats at the two ends of the row.
            if(seatCount>baseSeatCount)
                column=index<baseSeatCount ? index+1 : index==baseSeatCount ? 0 : seatCount-1;
            return new Rect(SeatRow.x+column*seatWidth,SeatRow.y,seatWidth,SeatRow.height);
        }

        internal Rect Guidance=>new Rect(Panel.x+3,Panel.y+seatHeight,Panel.width-6,GapHeight);
        private float ColumnWidth(int count)=>
            count<=3?Mathf.Min(68f,(Panel.width-38f)/count):Mathf.Min(62f,(Panel.width-16f)/count);
        internal Rect SupplyWell(int count)
        {
            float gridW=count*ColumnWidth(count)+14f;
            return new Rect(Panel.center.x-gridW*.5f,Guidance.yMax,gridW,SupplyWindowHeight);
        }
        internal Rect Supply(int col,int row,int count)
        {
            float w=ColumnWidth(count);
            return new Rect(Panel.center.x+(col-count*.5f)*w,Guidance.yMax+2f+row*RowHeight,w,RowHeight);
        }
        internal Rect Tool(int index)
        {
            float w=Panel.width/4;
            return new Rect(Panel.x+index*w,Panel.yMax-ToolHeight,w,ToolHeight);
        }
    }
}
