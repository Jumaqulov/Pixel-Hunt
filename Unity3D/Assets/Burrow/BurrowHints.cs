using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        internal const int FreeHintsPerLevel = 3, AdHintGrant = 1;
        private bool Tutorial => LevelIndex==0 && !tutorialDone;
        private int recallSeat=-1;
        private float slotHintUntil;
        internal int HintsLeft { get; private set; } = FreeHintsPerLevel;
        internal bool UnlimitedHints => LevelIndex == 0;
        internal string CardHintText => Tray.FreeSlot<0 && HudTime<slotHintUntil ? Words.WaitForFreeSlot : null;
        private ColorTray.Card nextAfterRecall;
        private int recallLane;
        private bool inspectingBoard;
        private Texture2D highlightShadowTex, highlightGlowTex;
        private Color32[] highlightShadowBuf, highlightGlowBuf;
        private int cachedHintPigment = -1, cachedHintNavRev = -1, cachedHintTexW, cachedHintTexH;

        internal void InvalidateHighlights() { cachedHintPigment = -1; }
        private void ReleaseHighlights()
        {
            if (highlightShadowTex != null) Destroy(highlightShadowTex);
            if (highlightGlowTex != null) Destroy(highlightGlowTex);
            highlightShadowTex = null;
            highlightGlowTex = null;
            cachedHintPigment = -1;
        }
        private void ApplyOpeningHint()
        {
            recallSeat=-1;
            nextAfterRecall=null;
            inspectingBoard=false;
            HintsLeft=FreeHintsPerLevel;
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
        private void GrantAdHints()
        {
            HintsLeft += AdHintGrant;
            HintLane = -1;
            recallSeat = -1;
            Save();
        }

        internal void ShowHint()
        {
            if(!HasStarted || OverlayOpen || NoMoves)return;
            if(!UnlimitedHints && HintsLeft==0){
                slotHintUntil=0;
                if(CrazyPortal.CanRequestRewardedAd())BeginAd(AdPurpose.Hint);
                return;
            }
            if(TryShowHint())Save();
        }

        private void ApplyHint(int lane,int depth)
        {
            if(!UnlimitedHints)HintsLeft--;
            hintUsed=true;
            HintLane=lane;HintDepth=depth;hintUntil=Tutorial?float.PositiveInfinity:Time.unscaledTime+6;
            messageUntil=0;
        }

        private bool TryShowHint()
        {
            recallSeat=-1;
            if(Tray.FreeSlot<0){
                HintLane=-1;
                slotHintUntil=HudTime+4;
                return false;
            }
            if(HighlightPigment>=0){
                hintUntil=Tutorial?float.PositiveInfinity:Time.unscaledTime+6;
                messageUntil=0;
                return false;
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
            int openSeats=0;
            for(int i=0;i<Tray.Slots.Length;i++){
                if(!Tray.IsSeatOpen(i))continue;
                var s=Tray.Slots[i];
                // The future board already excludes queued targets. Live workers have used their stock.
                if(s!=null && s.Left>s.Reserved)
                    snapshot.Add(new ColorTray.SavedCard(s.Lane,s.Pigment,s.Left-s.Reserved,s.Order,openSeats));
                openSeats++;
            }
            var level=Level;
            if(openSeats!=level.Seats)
                level=new LevelInfo(level.Name,level.Rows,openSeats,level.Columns,level.Deal,level.FrontOnly);
            int solvedLane=PuzzleSolver.ChooseHintLane(level,futureBoard,snapshot.ToArray(),navigation,
                tryOrderedContinuation:SupportsBonusSeats);
            if(solvedLane>=0 && Usable(solvedLane,0)){
                ApplyHint(solvedLane,0);
                return true;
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
                ApplyHint(best,depth);
                return true;
            }
            HintLane=best;HintDepth=depth;hintUntil=Tutorial?float.PositiveInfinity:Time.unscaledTime+6;
            messageUntil=0;
            if(!Working && FindRecall(out int seat,out int lane,out int row)){
                recallSeat=seat;HintLane=lane;HintDepth=row;
                // Nothing can change until the player acts. Keep both steps lit.
                hintUntil=float.PositiveInfinity;
            }
            return false;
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
            float w=Mathf.Clamp(size*.052f,1.1f,2.1f);
            float inset=large ? .85f : .25f;
            float shadowW=w+(large ? 1.4f : .7f);
            Rect boardRect=new(first.x-width*.5f-3f,first.y-height*.5f-3f,
                Mathf.Max(4f,Width*width+6f),Mathf.Max(4f,Height*height+6f));
            int texW=Mathf.Clamp(Mathf.CeilToInt(boardRect.width*2f),32,768);
            int texH=Mathf.Clamp(Mathf.CeilToInt(boardRect.height*2f),32,768);
            if (highlightShadowTex==null || cachedHintPigment!=p || cachedHintNavRev!=navigation.Revision ||
                cachedHintTexW!=texW || cachedHintTexH!=texH)
            {
                RebuildHighlightStamps(p,first,across,down,width,height,shadowW,inset,w,boardRect,texW,texH);
            }
            var oldCol=GUI.color;
            GUI.color=new Color(.20f,.08f,.14f,.92f);
            GUI.DrawTexture(boardRect,highlightShadowTex,ScaleMode.StretchToFill);
            GUI.color=sun;
            GUI.DrawTexture(boardRect,highlightGlowTex,ScaleMode.StretchToFill);
            GUI.color=oldCol;
            if(inspect)InspectBeads(first,across.x,down.y,p);
        }

        private void RebuildHighlightStamps(int p,Vector2 first,Vector2 across,Vector2 down,
            float width,float height,float shadowW,float inset,float w,Rect boardRect,int texW,int texH)
        {
            if(highlightShadowTex==null || highlightShadowTex.width!=texW || highlightShadowTex.height!=texH)
            {
                if(highlightShadowTex!=null)Destroy(highlightShadowTex);
                if(highlightGlowTex!=null)Destroy(highlightGlowTex);
                highlightShadowTex=new Texture2D(texW,texH,TextureFormat.RGBA32,false)
                    { name="HintHighlightShadow", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
                highlightGlowTex=new Texture2D(texW,texH,TextureFormat.RGBA32,false)
                    { name="HintHighlightGlow", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
            }
            int len=texW*texH;
            if(highlightShadowBuf==null || highlightShadowBuf.Length!=len)highlightShadowBuf=new Color32[len];
            else System.Array.Clear(highlightShadowBuf,0,len);
            if(highlightGlowBuf==null || highlightGlowBuf.Length!=len)highlightGlowBuf=new Color32[len];
            else System.Array.Clear(highlightGlowBuf,0,len);

            float sx=texW/boardRect.width, sy=texH/boardRect.height;
            bool Lit(int y,int x)=>y>=0 && x>=0 && y<Height && x<Width && navigation.Open(y,x,p);
            for(int row=0;row<Height;row++)for(int col=0;col<Width;col++)
            {
                if(tileColors[row,col]!=p || !navigation.Occupied(row,col) || !navigation.Open(row,col,p))continue;
                Vector2 center=first+col*across+row*down;
                var bounds=new Rect(center.x-width*.5f,center.y-height*.5f,width,height);
                var glowR=new Rect(bounds.x+inset,bounds.y+inset,width-2f*inset,height-2f*inset);
                bool top=!Lit(row-1,col),bot=!Lit(row+1,col),left=!Lit(row,col-1),right=!Lit(row,col+1);
                StampPerimeter(highlightShadowBuf,boardRect,texW,texH,sx,sy,bounds,shadowW,top,bot,left,right);
                StampPerimeter(highlightGlowBuf,boardRect,texW,texH,sx,sy,glowR,w,top,bot,left,right);
            }
            highlightShadowTex.SetPixels32(highlightShadowBuf);
            highlightShadowTex.Apply(false,false);
            highlightGlowTex.SetPixels32(highlightGlowBuf);
            highlightGlowTex.Apply(false,false);
            cachedHintPigment=p;
            cachedHintNavRev=navigation.Revision;
            cachedHintTexW=texW;
            cachedHintTexH=texH;
        }

        private static void StampPerimeter(Color32[] buf,Rect board,int texW,int texH,float sx,float sy,
            Rect r,float edgeW,bool top,bool bot,bool left,bool right)
        {
            if(top)FillTexRect(buf,board,texW,texH,sx,sy,r.x,r.y,r.width,edgeW);
            if(bot)FillTexRect(buf,board,texW,texH,sx,sy,r.x,r.yMax-edgeW,r.width,edgeW);
            if(left)FillTexRect(buf,board,texW,texH,sx,sy,r.x,r.y,edgeW,r.height);
            if(right)FillTexRect(buf,board,texW,texH,sx,sy,r.xMax-edgeW,r.y,edgeW,r.height);
        }

        private static void FillTexRect(Color32[] buf,Rect board,int texW,int texH,float sx,float sy,
            float rx,float ry,float rw,float rh)
        {
            int x0=Mathf.Clamp(Mathf.FloorToInt((rx-board.x)*sx),0,texW-1);
            int x1=Mathf.Clamp(Mathf.CeilToInt((rx+rw-board.x)*sx),x0+1,texW);
            int y0=Mathf.Clamp(Mathf.FloorToInt((ry-board.y)*sy),0,texH-1);
            int y1=Mathf.Clamp(Mathf.CeilToInt((ry+rh-board.y)*sy),y0+1,texH);
            var white=new Color32(255,255,255,255);
            for(int iy=y0;iy<y1;iy++)
            {
                int rowStart=(texH-1-iy)*texW;
                for(int ix=x0;ix<x1;ix++)buf[rowStart+ix]=white;
            }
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
