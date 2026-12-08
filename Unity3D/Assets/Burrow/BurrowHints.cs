using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        private bool Tutorial => LevelIndex==0 && !tutorialDone;
        private int recallSeat=-1;
        private ColorTray.Card nextAfterRecall;
        private int recallLane;
        private void ApplyOpeningHint()
        {
            recallSeat=-1;
            nextAfterRecall=null;
            if(Tutorial){HintLane=0;HintDepth=0;hintUntil=float.PositiveInfinity;}
        }
        private int HighlightPigment
        {
            get {
                if(HintLane<0 || HudTime>=hintUntil)return -1;
                if(recallSeat<0 && !Usable(HintLane,HintDepth))return -1;
                return Tray.Peek(HintLane,HintDepth).Pigment;
            }
        }
        internal bool HintOn(int lane,int depth) =>
            lane==HintLane && depth==HintDepth && HighlightPigment>=0;
        internal bool RecallHintOn(int seat) => seat==recallSeat && HighlightPigment>=0;
        // A returned remainder is inserted at the front. Follow the actual
        // card across that insertion, even when two cards share a pigment.
        internal void BeforeRecall(int seat)
        {
            recallLane=HintLane;
            nextAfterRecall=RecallHintOn(seat) ? Tray.Peek(HintLane,HintDepth) : null;
        }
        internal void AfterRecall(int seat)
        {
            var next=nextAfterRecall;
            nextAfterRecall=null;
            if(next==null){
                if(HintLane<0)recallSeat=-1;
                return;
            }
            if(seat!=recallSeat)return;
            recallSeat=-1;
            for(int d=0;d<ColorTray.VisibleRows;d++)
                if(Tray.Peek(recallLane,d)==next && Usable(recallLane,d)){
                    HintLane=recallLane;HintDepth=d;
                    hintUntil=float.PositiveInfinity;
                    messageUntil=0;
                    return;
                }
        }
        internal int DenseHint => Total>=400 && HudTime>=messageUntil ? HighlightPigment : -1;
        internal string CardPreview(int lane,int depth)
        {
            var card=Tray.Peek(lane,depth);
            int open=OpenCount(lane,depth);
            string reason=QueueBlocked(lane,depth)?Words.FrontFirst:
                Tray.FreeSlot<0?(Working?Words.Working:Words.FreeSlot):
                open==0?Words.Closed:open<card.Size?Words.WaitNote:Words.Ready;
            return Words.Preview(card.Size,open)+"\n"+reason;
        }

        internal string Guidance
        {
            get {
                if(HudTime<messageUntil && message!=null)return message();
                int p=HighlightPigment;
                if(p>=0){
                    if(recallSeat>=0)return Words.RecallFirst+"\n"+Words.RecallNext;
                    if(Tutorial)return Words.Tutorial+"\n"+Words.Legend;
                    var card=Tray.Peek(HintLane,HintDepth);
                    string action=Working?Words.Working:OpenCount(HintLane,HintDepth)<card.Size?Words.WaitNote:Words.SendHint;
                    return action+"\n"+Words.BoardCount(navigation.Available(p),navigation.Remaining(p),card.Size);
                }
                string guide;
                if(Working)guide=Words.Working;
                else if(FindRecall(out _,out _,out _))guide=Words.RecallHelp;
                else if(Level.FrontOnly)guide=Words.FrontOnly;
                else if(WaitingForEdge)guide=Words.OpenPath;
                else if(LevelIndex==0)guide=Words.ChooseNext;
                else if(LevelIndex==2 && Progress==0)guide=Words.Alternate;
                else if(LevelIndex==3 && Progress==0)guide=Words.Edges;
                else if(LevelIndex==4 && Progress==0)guide=Words.Spare;
                else if(Total>=400)guide=Words.Inspect;
                else return Words.Legend+"\n"+Words.WaitNote;
                return guide+"\n"+Words.Legend;
            }
        }
        internal void ShowHint()
        {
            recallSeat=-1;
            int best=-1,depth=-1,order=int.MaxValue;
            for(int i=0;i<Level.Columns;i++)for(int j=0;j<ColorTray.VisibleRows;j++){
                var card=Tray.Peek(i,j);
                if(card!=null && card.Order<order && Usable(i,j)){best=i;depth=j;order=card.Order;}
            }
            HintLane=best;HintDepth=depth;hintUntil=Tutorial?float.PositiveInfinity:Time.unscaledTime+6;
            messageUntil=0;
            if(best>=0)return;
            if(!Working && FindRecall(out int seat,out int lane,out int row)){
                recallSeat=seat;HintLane=lane;HintDepth=row;
                // Nothing can change until the player acts. Keep both steps lit.
                hintUntil=float.PositiveInfinity;
            }
        }

        // Orthographic projection is affine. Project three top-face centers once
        // and use their screen strides for both the marks and the pulsing borders.
        private Vector2 ProjectFace(int row,int col)
        {
            var v=gladeCamera.WorldToScreenPoint(board.TransformPoint(BoardCell(row,col,.160f)));
            return new Vector2(v.x,Screen.height-v.y)/Layout.Scale;
        }

        internal void DrawHighlights()
        {
            if(Event.current.type!=EventType.Repaint || (OverlayOpen && !RestartOpen))return;
            int p=HighlightPigment;
            Vector2 first=ProjectFace(0,0),across=ProjectFace(0,1)-first,down=ProjectFace(1,0)-first;
            float width=across.magnitude,height=down.magnitude,size=Mathf.Min(width,height);
            bool marks=size>=13;
            // A seven-pixel Berry bead is too small for a permanent symbol.
            // Holding the board reveals the actual five-by-five neighborhood.
            bool inspect=Total>=400 && !OverlayOpen && Input.GetMouseButton(0);
            if(p<0 && !marks){
                if(inspect)InspectBeads(first,across.x,down.y,p);
                return;
            }
            float pulse=ReducedMotion ? .25f : .5f+.5f*Mathf.Sin(HudTime*4);
            var sun=Color.Lerp(new Color(1,.72f,.015f),Color.white,pulse);
            for(int row=0;row<Height;row++)for(int col=0;col<Width;col++){
                int pigment=tileColors[row,col];
                if(!marks && p!=pigment)continue;
                if(!navigation.Occupied(row,col))continue;
                bool lit=p==pigment && navigation.Open(row,col,p);
                if(!lit && !marks)continue;
                Vector2 center=first+col*across+row*down;
                if(lit){
                    float w=Mathf.Clamp(size*.052f,1.1f,2.1f);
                    var bounds=new Rect(center.x-width*.5f,center.y-height*.5f,width,height);
                    OutlineOpen(bounds,w+(marks ? 1.4f : .7f),new Color(.20f,.08f,.14f,.92f),row,col,p);
                    float inset=marks ? .85f : .25f;
                    OutlineOpen(new Rect(bounds.x+inset,bounds.y+inset,width-2*inset,height-2*inset),w,sun,row,col,p);
                }
                if(marks){
                    float side=Mathf.Clamp(size*.29f,7,14);
                    float shift=Mathf.Max(0,(size-side)*.27f);
                    BurrowHud.DrawMark(new Rect(center.x-shift-side*.5f,center.y+shift-side*.5f,side,side),pigment);
                }
            }
            if(inspect)InspectBeads(first,across.x,down.y,p);
        }
        // Keep internal enamel seams visible inside a highlighted patch.
        private void OutlineOpen(Rect r,float w,Color tint,int row,int col,int pigment)
        {
            bool Lit(int y,int x)=>y>=0 && x>=0 && y<Height && x<Width && navigation.Open(y,x,pigment);
            Color old=GUI.color;
            GUI.color=tint;
            if(!Lit(row-1,col))GUI.DrawTexture(new Rect(r.x,r.y,r.width,w),Texture2D.whiteTexture);
            if(!Lit(row+1,col))GUI.DrawTexture(new Rect(r.x,r.yMax-w,r.width,w),Texture2D.whiteTexture);
            if(!Lit(row,col-1))GUI.DrawTexture(new Rect(r.x,r.y,w,r.height),Texture2D.whiteTexture);
            if(!Lit(row,col+1))GUI.DrawTexture(new Rect(r.xMax-w,r.y,w,r.height),Texture2D.whiteTexture);
            GUI.color=old;
        }

        private void InspectBeads(Vector2 first,float dx,float dy,int hint)
        {
            Vector2 finger=Event.current.mousePosition;
            int col=Mathf.RoundToInt((finger.x-first.x)/dx),row=Mathf.RoundToInt((finger.y-first.y)/dy);
            if(col<0 || col>=Width || row<0 || row>=Height)return;
            const float cell=25,side=5*cell+8;
            Rect stage=Layout.Stage;
            float x=Mathf.Clamp(finger.x-side/2,stage.x+2,stage.xMax-side-2);
            // Keep the entrance and incoming deliveries visible below the picture.
            float bottom=first.y+(Height-.5f)*dy;
            float y=finger.y>(stage.y+bottom)*.5f ? stage.y+5 : bottom-side-3;
            Rect lens=new(x,y,side,side);
            Color old=GUI.color;
            Color ink=new(.23f,.12f,.16f),gold=new(1,.79f,.14f);
            GUI.color=ink;GUI.DrawTexture(lens,Texture2D.whiteTexture);
            Ring(lens,2,gold);
            for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){
                int r=row+j,c=col+i;
                if(r<0 || c<0 || r>=Height || c>=Width || !navigation.Occupied(r,c))continue;
                int pigment=tileColors[r,c];
                Rect face=new(x+4+(i+2)*cell,y+4+(j+2)*cell,cell-1,cell-1);
                GUI.color=Color.white;
                GUI.DrawTextureWithTexCoords(face,picturePaint[Level.Rows[r][c]].mainTexture,new Rect(1,0,-1,1));
                BurrowHud.DrawMark(new Rect(face.center.x-7,face.center.y-7,14,14),pigment);
                if(pigment==hint && navigation.Open(r,c,hint))Ring(face,2,gold);
            }
            Ring(new Rect(lens.center.x-cell/2-1,lens.center.y-cell/2-1,cell+1,cell+1),2,Color.white);
            Ring(Rect.MinMaxRect(first.x+Mathf.Max(-.5f,col-2.5f)*dx,first.y+Mathf.Max(-.5f,row-2.5f)*dy,
                first.x+Mathf.Min(Width-.5f,col+2.5f)*dx,first.y+Mathf.Min(Height-.5f,row+2.5f)*dy),1.5f,gold);
            GUI.color=old;
        }
        private static void Ring(Rect r,float w,Color tint)
        {
            var old=GUI.color;GUI.color=tint;
            GUI.DrawTexture(new Rect(r.x,r.y,r.width,w),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(r.x,r.yMax-w,r.width,w),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(r.x,r.y,w,r.height),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(r.xMax-w,r.y,w,r.height),Texture2D.whiteTexture);
            GUI.color=old;
        }
    }
}
