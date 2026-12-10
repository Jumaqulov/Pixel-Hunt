using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        internal const int FreeHintsPerLevel = 3, AdHintGrant = 2;
        private bool Tutorial => LevelIndex==0 && !tutorialDone;
        private int recallSeat=-1;
        private float slotHintUntil, noHintsUntil;
        internal int HintsLeft { get; private set; } = FreeHintsPerLevel;
        internal bool UnlimitedHints => LevelIndex == 0;
        internal bool CanWatchHintAd => !UnlimitedHints && HintsLeft <= 0 && CrazyPortal.CanRequestRewardedAd();
        internal string CardHintText
        {
            get {
                if(Tray.FreeSlot<0 && HudTime<slotHintUntil)return Words.WaitForFreeSlot;
                if(!UnlimitedHints && HintsLeft<=0 && HudTime<noHintsUntil)
                    return AdErrorNotice ? Words.AdFailed : Words.NoHintsLeft;
                return null;
            }
        }
        private ColorTray.Card nextAfterRecall;
        private int recallLane;
        private bool inspectingBoard;
        private void ApplyOpeningHint()
        {
            recallSeat=-1;
            nextAfterRecall=null;
            inspectingBoard=false;
            HintsLeft=FreeHintsPerLevel;
            noHintsUntil=0f;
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

        internal string Guidance
        {
            get {
                if(HudTime<messageUntil && message!=null)return message();
                int p=HighlightPigment;
                if(p>=0){
                    if(recallSeat>=0)return Words.RecallFirst+"\n"+Words.RecallNext;
                    if(Tutorial)return Words.Tutorial;
                    return Working?Words.Working:Words.SendHint;
                }
                if(Working)return Words.Working;
                if(FindRecall(out _,out _,out _))return Words.RecallHelp;
                if(WaitingForEdge)return Words.OpenPath;
                if(LevelIndex==0)return Words.ChooseNext;
                return Words.FrontOnly;
            }
        }
        internal void GrantAdHints()
        {
            HintsLeft += AdHintGrant;
            noHintsUntil = 0f;
            ShowHint();
        }

        internal void ShowHint()
        {
            recallSeat=-1;
            if(Tray.FreeSlot<0){
                HintLane=-1;
                slotHintUntil=HudTime+4;
                return;
            }
            if(HighlightPigment>=0){
                hintUntil=Tutorial?float.PositiveInfinity:Time.unscaledTime+6;
                messageUntil=0;
                return;
            }
            if(!UnlimitedHints && HintsLeft<=0){
                if(CrazyPortal.CanRequestRewardedAd()) StartHintRewardedAd();
                else noHintsUntil=HudTime+3.5f;
                return;
            }
            int[,] futureBoard=(int[,])tileColors.Clone();
            foreach(int id in delivered)futureBoard[id/Width,id%Width]=-1;
            foreach(var w in workers)futureBoard[w.Delivery.Row,w.Delivery.Column]=-1;
            foreach(var item in pending)futureBoard[item.Trip.Row,item.Trip.Column]=-1;
            var snapshot=new System.Collections.Generic.List<ColorTray.SavedCard>();
            for(int c=0;c<Level.Columns;c++)
                for(int d=0;d<Tray.LaneCount(c);d++){
                    var card=Tray.PeekAll(c,d);
                    snapshot.Add(new ColorTray.SavedCard(c,card.Pigment,card.Size,card.Order,-1));
                }
            for(int i=0;i<Tray.Slots.Length;i++){
                var s=Tray.Slots[i];
                if(s!=null && s.Left-s.Flying>0)
                    snapshot.Add(new ColorTray.SavedCard(s.Lane,s.Pigment,s.Left-s.Flying,s.Order,i));
            }
            int solvedLane=PuzzleSolver.ChooseHintLane(Level,futureBoard,snapshot.ToArray(),navigation);
            if(solvedLane>=0 && Usable(solvedLane,0)){
                if(!UnlimitedHints)HintsLeft--;
                noHintsUntil=0f;
                HintLane=solvedLane;HintDepth=0;hintUntil=Tutorial?float.PositiveInfinity:Time.unscaledTime+6;
                messageUntil=0;
                return;
            }
            int best=-1,depth=-1,order=int.MaxValue;
            for(int i=0;i<Level.Columns;i++)for(int j=0;j<ColorTray.VisibleRows;j++){
                var card=Tray.Peek(i,j);
                if(card!=null && card.Order<order && Usable(i,j) && OpenCount(i,j)>0){best=i;depth=j;order=card.Order;}
            }
            if(best<0){
                for(int i=0;i<Level.Columns;i++){
                    var card=Tray.Peek(i,0);
                    if(card!=null && Usable(i,0)){
                        int nextOrder=Tray.Peek(i,1)?.Order ?? card.Order;
                        if(nextOrder<order){best=i;depth=0;order=nextOrder;}
                    }
                }
            }
            if(best>=0){
                if(!UnlimitedHints)HintsLeft--;
                noHintsUntil=0f;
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
            var ev=Event.current;
            if(OverlayOpen || NoMoves || !Input.GetMouseButton(0))inspectingBoard=false;
            else if(ev.type==EventType.MouseDown && ev.button==0 && Layout.Stage.Contains(ev.mousePosition))
                inspectingBoard=true;

            if(ev.type!=EventType.Repaint || NoMoves || (OverlayOpen && !RestartOpen))return;
            int p=HighlightPigment;
            Vector2 first=ProjectFace(0,0),across=ProjectFace(0,1)-first,down=ProjectFace(1,0)-first;
            float width=across.magnitude,height=down.magnitude,size=Mathf.Min(width,height);
            bool large=size>=13;
            bool inspect=Total>=400 && !OverlayOpen && inspectingBoard;
            if(p<0){
                if(inspect)InspectBeads(first,across.x,down.y,p);
                return;
            }
            float pulse=ReducedMotion ? .25f : .5f+.5f*Mathf.Sin(HudTime*4);
            var sun=Color.Lerp(new Color(1,.72f,.015f),Color.white,pulse);
            for(int row=0;row<Height;row++)for(int col=0;col<Width;col++){
                int pigment=tileColors[row,col];
                if(p!=pigment || !navigation.Occupied(row,col) || !navigation.Open(row,col,p))continue;
                Vector2 center=first+col*across+row*down;
                float w=Mathf.Clamp(size*.052f,1.1f,2.1f);
                var bounds=new Rect(center.x-width*.5f,center.y-height*.5f,width,height);
                OutlineOpen(bounds,w+(large ? 1.4f : .7f),new Color(.20f,.08f,.14f,.92f),row,col,p);
                float inset=large ? .85f : .25f;
                OutlineOpen(new Rect(bounds.x+inset,bounds.y+inset,width-2*inset,height-2*inset),w,sun,row,col,p);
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
