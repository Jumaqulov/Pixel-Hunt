using UnityEngine;

namespace MosaicBurrow
{
    [RequireComponent(typeof(BurrowGame))]
    public sealed class BurrowHud : MonoBehaviour
    {
        private enum Face { Working, Waiting, Available, Closed, Full, Queued }
        private BurrowGame game;
        private GUIStyle display, small;
        private readonly Texture2D[] paints=new Texture2D[BerryPicture.Hex.Length];
        private Texture2D numbers, states, speed, hint, restart, album;
        private static Texture2D marks;
        private readonly Color[] pigments=new Color[BerryPicture.Hex.Length];
        private int rejected=-1;
        private float rejectedAt=-1;
        private const double HoldSeconds=.45;
        private ColorTray.Card pressedCard;
        private int pressedColumn,pressedRow;
        private double pressedAt,previewUntil;

        private static Color Hex(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
        private static readonly Color Ink=Hex("#513441"), Cream=Hex("#FFF2D7"), Wood=Hex("#795135"),
            Rail=Hex("#325854"), SeaGlass=Hex("#7FA99A"), Deep=Hex("#51445F"), Slot=Hex("#E5CEAC"), Glow=Hex("#FFDF49"),
            GoldEdge=Hex("#A75A1A"), Aqua=Hex("#247984"), Rim=Hex("#BE976D"), Red=Hex("#9B3335"),
            PaleAqua=Hex("#AEE1CF"), Paper=Hex("#FFF0CF"), Green=Hex("#318465");

        private void Awake()
        {
            game=GetComponent<BurrowGame>();
            for(int i=0;i<paints.Length;i++)paints[i]=Art("box"+i.ToString("00"));
            numbers=Art("numbers"); marks=Art("pigment-marks"); states=Art("tray-states");
            speed=Art("speed"); hint=Art("hint"); restart=Art("restart"); album=Art("album");
            for(int i=0;i<pigments.Length;i++)pigments[i]=Hex(BerryPicture.Hex[i]);
        }
        private static Texture2D Art(string name)=>Resources.Load<Texture2D>("TrayArt/"+name);

        private void OnDestroy()=>EnamelKey.Dispose();
        private void OnApplicationFocus(bool focused){if(!focused)CancelCard();}
        private void OnApplicationPause(bool paused){if(paused)CancelCard();}
        private void OnDisable()=>CancelCard();

        private void CancelCard(){pressedCard=null;previewUntil=0;}

        // Capture the actual card, not just its rectangle. A keyboard move,
        // recall or restart can put a different card under a stationary finger.
        private void TrackCard(BurrowLayout l)
        {
            if(pressedCard==null)return;
            var e=Event.current;
            double now=Time.realtimeSinceStartupAsDouble;
            if(game.OverlayOpen || game.NoMoves || game.Tray.Peek(pressedColumn,pressedRow)!=pressedCard ||
                e.rawType==EventType.MouseDown || e.rawType==EventType.KeyDown ||
                e.rawType==EventType.Ignore || e.rawType==EventType.MouseLeaveWindow ||
                Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled) ||
                (previewUntil>0 && now>=previewUntil))
            {
                CancelCard();
                return;
            }
            if(previewUntil>0 || e.type!=EventType.MouseUp || e.button!=0)return;
            Rect hit=l.Supply(pressedColumn,pressedRow,game.Level.Columns);
            bool inside=hit.Contains(e.mousePosition);
            e.Use();
            if(!inside){CancelCard();return;}
            // Test again on release even if no frame was painted at the threshold.
            if(now-pressedAt>=HoldSeconds){previewUntil=now+1.6;return;}
            CancelCard();
            rejected=game.Usable(pressedColumn,pressedRow)?-1:pressedColumn*ColorTray.VisibleRows+pressedRow;
            rejectedAt=game.HudTime;
            game.SelectBox(pressedColumn,pressedRow);
        }

        private bool Previewing()
        {
            if(pressedCard==null)return false;
            if(previewUntil>0)return true;
            return Time.realtimeSinceStartupAsDouble-pressedAt>=HoldSeconds &&
                game.Layout.Supply(pressedColumn,pressedRow,game.Level.Columns).Contains(Event.current.mousePosition);
        }

        private void OnGUI()
        {
            if(game.Tray==null)return;
            if(display==null)
            {
                display=new GUIStyle{clipping=TextClipping.Clip};
                small=new GUIStyle{clipping=TextClipping.Clip};
            }
            display.font=Words.Display;
            Words.Body(small);
            var e=Event.current;
            if(e.type==EventType.KeyDown && (e.keyCode==KeyCode.Escape || e.keyCode==KeyCode.P))
            {
                CancelCard();
                if(e.keyCode==KeyCode.Escape || game.PauseOpen || !game.OverlayOpen)
                {
                    if(game.RestartOpen)game.ResolveRestart(false);
                    else if(game.CollectionOpen)PostcardUI.Back(game);
                    else if(game.SettingsOpen)game.CloseSettings();
                    else if(game.PauseOpen)game.ResumePlay();
                    else if(game.Cleared && !game.HomeOpen)game.GoHome();
                    else if(!game.OverlayOpen)game.OpenPause();
                    e.Use();
                    return;
                }
            }
            var l=game.Layout;
            var original=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(l.Scale,l.Scale,1));
            int view=game.RestartOpen?1:game.CollectionOpen?(PostcardUI.DetailOpen?3:2):
                game.SettingsOpen?4:game.PauseOpen?5:game.HomeOpen?6:game.Cleared?7:game.NoMoves?8:0;
            MenuKeys.Begin(view,game.ReducedMotion);
            try
            {
                TrackCard(l);
                bool confirming=game.RestartOpen;
                if(!confirming && game.OverlayOpen)
                {
                    if(game.CollectionOpen || (game.Cleared && !game.HomeOpen))PostcardUI.Draw(game,l);
                    else MenuUI.Draw(game,l);
                    return;
                }
                game.DrawHighlights();
                Header(l);
                bool stuck=game.NoMoves;
                Seats(l,!stuck);
                Instructions(l.Guidance);
                Supply(l,!stuck);
                Tools(l,!stuck);
                if(stuck && !confirming)Retry(l.Stage);
                if(confirming)RestartDialog(l);
            }
            finally {MenuKeys.End();GUI.matrix=original;}
        }

        private void Header(BurrowLayout l)
        {
            Rect p=l.Panel;float y=l.Header-48;
            Rect pause=new(p.x+2,y,108,48);
            Rect key=EnamelKey.Draw(Inset(pause,4,5),Paper,pause,false,!game.OverlayOpen);
            for(int i=0;i<2;i++)Box(new(key.x+13+i*8,key.center.y-8,5,16),Ink,2);
            Label(new(key.x+29,key.y,65,key.height),Words.Pause,19,Ink);
            if(Tap(pause))game.OpenPause();
            Rect undo=new(p.center.x-61,y,122,48);
            bool canUndo=game.CanUndo && !game.OverlayOpen;
            Rect undoFace=EnamelKey.Draw(Inset(undo,5,5),canUndo?PaleAqua:Slot,undo,false,canUndo);
            Color undoInk=canUndo?Ink:Wood;
            Label(new(undoFace.x,undoFace.y+2,undoFace.width,12),Words.LastMove,11,undoInk);
            Label(new(undoFace.x,undoFace.y+13,undoFace.width,18),Words.Undo,17,undoInk);
            if(canUndo && Tap(undo))game.UndoMove();
            Rect tag=new(p.xMax-110,y+1,107,19);
            if(game.SaveFailed)
            {
                Box(tag,Red,8);
                Label(tag,Words.Unsaved,15,Cream);
            }
            else Label(tag,Words.Level(game.LevelIndex+1),16,Wood);
            // The very same arrival that updates the quantity also lights its enamel chip.
            float pulse=Mathf.Clamp01(game.DeliveryPulse);
            float width=game.Total>=1000?108:game.Total>=100?93:79;
            Rect counter=new(p.xMax-width-3,y+20,width,21);
            Box(counter,Color.Lerp(Rim,GoldEdge,pulse),11);
            Box(Inset(counter,1,1),Color.Lerp(Cream,Glow,pulse),10);
            float bead=10+3*pulse;
            Rect chip=new(counter.x+13-bead/2,counter.center.y-bead/2-pulse,bead,bead);
            Box(chip,Aqua,3);
            Box(Inset(chip,1,1),Color.Lerp(new Color(.20f,.83f,.81f),Color.white,pulse*.7f),2);
            Box(new(chip.x+2,chip.y+2,bead*.43f,1.8f),Color.white,1);
            Label(new(counter.x+19,counter.y-pulse,width-22,22),game.Progress+" / "+game.Total,15,Ink);
            Rect track=new(p.x+6,l.Header-1,p.width-12,2);
            Box(track,Rim,1.5f);
            if(game.Progress>0)Box(new(track.x,track.y,Mathf.Max(3,track.width*game.Progress/game.Total),track.height),Color.Lerp(Green,Aqua,pulse),1.5f);
        }

        private void Seats(BurrowLayout l,bool interactive)
        {
            int seats=game.Tray.Slots.Length;
            // Recess the active row into a single strip of green enamel.
            Rect first=l.Seat(0,seats),last=l.Seat(seats-1,seats);
            Rect rail=Rect.MinMaxRect(first.x-1,first.y-2,last.xMax+1,last.yMax+2);
            Box(rail,Rail,13);
            Box(Inset(rail,1,1),SeaGlass,12);
            for(int i=0;i<seats;i++)
            {
                Rect hit=l.Seat(i,seats),r=Inset(hit,3,2);
                bool picked=game.Tray.Preferred==i;
                Box(r,picked?Glow:Rail,10);
                Box(Inset(r,1.5f,1.5f),picked?PaleAqua:Color.Lerp(Rail,SeaGlass,.38f),9);
                var slot=game.Tray.Slots[i];
                if(slot==null)
                {
                    Rect plus=new(r.center.x-13,r.center.y-13,26,26);
                    plus=EnamelKey.Draw(plus,picked?Glow:PaleAqua,hit,false,interactive&&!game.OverlayOpen);
                    Label(plus,"+",20,Rail);
                }
                else
                {
                    bool recall=game.RecallHintOn(i);
                    if(recall)Highlight(hit);
                    float t=1;
                    for(int j=0;j<game.Level.Columns;j++)
                        if(game.ToSeat[j]==i)t=Mathf.Min(t,Flight(j));
                    // Pop in place. No travelling card crosses the hint or hides a number.
                    float inset=(1-t)*.10f-.018f*Mathf.Sin(t*Mathf.PI);
                    r=Inset(r,r.width*inset,r.height*inset);
                    r.y+=3*(1-t);
                    if(recall)r=Inset(r,2,2);
                    Face state=game.SlotWorking(slot)?Face.Working:Face.Waiting;
                    Rect cap=Piece(r,hit,slot.Pigment,slot.Left,state,interactive,recall:recall);
                    if(recall)Step(cap,1);
                }
                if(interactive && Tap(hit))game.TapWorkSlot(i);
            }
        }

        private void Highlight(Rect hit)
        {
            Box(hit,GoldEdge,10);
            Box(Inset(hit,1,1),Color.Lerp(Glow,Cream,game.ReducedMotion?0:Mathf.PingPong(game.HudTime*1.3f,.76f)),9);
        }

        private void Step(Rect cap,int step)
        {
            Rect chip=new(cap.x-3,cap.y-4,19,19);
            Box(chip,Ink,10);
            Box(Inset(chip,1,1),Glow,9);
            Label(chip,step.ToString(),16,Ink);
        }

        private void Instructions(Rect r)
        {
            if(Event.current.type!=EventType.Repaint)return;
            bool full=game.Tray.FreeSlot<0;
            bool preview=Previewing();
            int pigment=preview?-1:game.DenseHint;
            if(full)
            {
                Box(new(r.x,r.center.y-12,61,24),GoldEdge,8);
                Label(new(r.x,r.center.y-12,61,24),Words.Full,14,Cream);
                r.xMin+=68;
            }
            else if(pigment>=0)
            {
                var chip=new Rect(r.x+1,r.center.y-11,24,22);
                GUI.DrawTexture(chip,paints[pigment]);
                DrawMark(Inset(chip,4,3),pigment);
                r.xMin+=26;
            }
            string text=preview?game.CardPreview(pressedColumn,pressedRow):game.Guidance;
            r=Inset(r,2,2);
            small.alignment=TextAnchor.MiddleCenter;small.wordWrap=true;
            small.normal.textColor=Ink;small.fontSize=14;
            var content=new GUIContent(text);
            while(small.fontSize>11 && small.CalcHeight(content,r.width)>r.height)small.fontSize--;
            GUI.Label(r,content,small);
        }

        private void Supply(BurrowLayout l,bool interactive)
        {
            int cols=game.Level.Columns;
            Rect tray=Rect.MinMaxRect(l.Panel.x,l.Guidance.yMax-1,l.Panel.xMax,l.Tool(0).y+1);
            Box(tray,Rim,13);
            Box(Inset(tray,1,1),Paper,12);
            bool full=game.Tray.FreeSlot<0;
            for(int col=0;col<cols;col++)
            {
                for(int row=l.Rows-1;row>=0;row--)
                {
                    var card=game.Tray.Peek(col,row);
                    if(card==null)continue;
                    Rect hit=l.Supply(col,row,cols),r=Inset(hit,2.4f,2);
                    int id=col*ColorTray.VisibleRows+row;
                    float t=Flight(col);
                    if(t<1 && row>=game.FromDepth[col])r=Inset(r,1-t,2*(1-t));
                    bool ok=game.Usable(col,row),show=game.HintOn(col,row);
                    float age=(game.HudTime-rejectedAt)/.23f;
                    if(rejected==id && age>=0 && age<1)
                    {
                        if(!game.ReducedMotion)r.x+=1.7f*(1-age)*Mathf.Sin(age*Mathf.PI*4);
                        Box(Inset(r,-1.5f,-1.5f),full?GoldEdge:Red,9);
                    }
                    if(show)
                    {
                        Highlight(hit);
                        r=Inset(r,1.4f,1.4f);
                    }
                    var face=game.QueueBlocked(col,row)?Face.Queued:full?Face.Full:ok?Face.Available:Face.Closed;
                    Rect cap=Piece(r,hit,card.Pigment,card.Size,face,interactive,game.OpenCount(col,row));
                    if(show && !ok)Step(cap,2);
                    else if(show)Badge(new(cap.center.x-6,cap.y-4,12,12),3);
                    // Let the enamel key see the down event first. TrackCard owns
                    // release, so a long press can never fall through to GUI.Button.
                    var e=Event.current;
                    if(interactive && !game.OverlayOpen && e.type==EventType.MouseDown && e.button==0 &&
                        Input.touchCount<=1 && hit.Contains(e.mousePosition))
                    {
                        pressedCard=card;pressedColumn=col;pressedRow=row;
                        pressedAt=Time.realtimeSinceStartupAsDouble;
                        e.Use();
                    }
                }
            }
        }

        private void Tools(BurrowLayout l,bool interactive)
        {
            float edge=l.Tool(0).y+4;
            Box(new(l.Panel.x,edge,l.Panel.width,l.Height-edge+16),Rail,15);
            Box(new(l.Panel.x+3,edge+1,l.Panel.width-6,2),SeaGlass,1);
            if(Tool(l.Tool(0),hint,Words.Hint,pigments[5],interactive))game.ShowHint();
            if(Tool(l.Tool(1),speed,Words.Speed+(game.Fast?" 2×":" 1×"),pigments[8],interactive))game.ToggleSpeed();
            if(Tool(l.Tool(2),album,Words.Album,Paper,true))game.OpenCollection();
            if(Tool(l.Tool(3),restart,Words.Retry,pigments[3],true))game.RequestRestart();
        }

        private void Retry(Rect stage)
        {
            bool undo=game.CanUndo;
            float height=undo?178:122;
            Rect pop=new(stage.center.x-142,stage.center.y-height/2,284,height);
            Box(pop,Deep,13);Box(Inset(pop,2,2),Cream,12);
            Label(new(pop.x,pop.y+13,pop.width,32),Words.NoMoves,22,Ink);
            Rect button=new(pop.center.x-124,pop.y+64,248,50);
            if(undo)
            {
                Rect cap=EnamelKey.Draw(button,PaleAqua);
                Label(cap,Words.UndoMove,18,Ink);
                if(MenuKeys.Button(button)){game.UndoMove();return;}
                button.y+=56;
            }
            Rect restartCap=EnamelKey.Draw(button,Slot);
            Label(restartCap,Words.Restart,18,Ink);
            if(MenuKeys.Button(button))game.RequestRestart();
        }

        private void RestartDialog(BurrowLayout l)
        {
            float x=l.Width/2,y=l.Height/2;
            Box(new(0,0,l.Width,l.Height),new Color(.16f,.09f,.19f,.55f),0);
            Rect panel=new(x-155,y-110,310,222);
            Box(new(panel.x,panel.y+5,panel.width,panel.height),Deep,21);
            Box(panel,Ink,21);
            Box(Inset(panel,2,2),Cream,19);
            Label(new(x-140,y-94,280,30),Words.RestartTop,24,Ink);
            Label(new(x-140,y-66,280,30),Words.RestartBottom,24,Ink);
            if(DialogButton(new(x-132,y-24,264,56),Words.Continue,Aqua))
                game.ResolveRestart(false);
            else if(DialogButton(new(x-132,y+40,264,56),Words.StartOver,Red))
                game.ResolveRestart(true);
        }

        private bool DialogButton(Rect r,string title,Color face)
        {
            Rect cap=EnamelKey.Draw(r,face==Red?pigments[3]:pigments[8]);
            Label(cap,title,21,Ink);
            return MenuKeys.Button(r);
        }

        private float Flight(int col)=>game.ReducedMotion?1:Mathf.SmoothStep(0,1,Mathf.Clamp01((game.HudTime-game.RaisedAt[col])/.20f));

        private Rect Piece(Rect r,Rect hit,int pigment,int count,Face face,bool interactive,int open=0,bool recall=false)
        {
            Color color=pigments[pigment];
            if(face==Face.Working)Box(Inset(r,-1,-1),Aqua,9);
            if(face==Face.Waiting)Box(Inset(r,-1,-1),GoldEdge,9);
            if(face==Face.Available)Box(Inset(r,-1,-1),Green,11);
            if(face==Face.Closed)color=Color.Lerp(color,Deep,.38f);
            if(face==Face.Full)color=Color.Lerp(color,Rim,.31f);
            if(face==Face.Queued)color=Color.Lerp(color,Slot,.58f);
            r=EnamelKey.Draw(r,color,hit,false,interactive&&!game.OverlayOpen);
            if(Event.current.type!=EventType.Repaint)return r;
            bool slot=face==Face.Working || face==Face.Waiting;
            // The large, outlined number remains the capacity. Keep its ink
            // clear of the small, live target count even in a five-column tray.
            float center=r.x+r.width*(slot ? .485f : .414f);
            float h=Mathf.Min(r.height*.97f,r.width*(slot ? .48f : .415f)),w=h*1.5f;
            if(count>=0 && count<40)
            {
                Rect dest=new(center-w*.5f,r.center.y-h*.52f,w,h);
                GUI.DrawTextureWithTexCoords(dest,numbers,new Rect((count%10)*.1f,1-((count/10)+1)*.25f,.1f,.25f));
            }
            else Label(new(center-r.width*.18f,r.y,r.width*.36f,r.height),count.ToString(),19,Ink);
            float mark=Mathf.Min(r.height*.47f,r.width*(slot ? .225f : .192f));
            float mx=r.x+r.width*(slot ? .15f : .115f);
            float my=slot && !recall?r.center.y:r.y+r.height*.74f;
            DrawMark(new(mx-mark/2,my-mark/2,mark,mark),pigment);
            if(slot)SlotBadge(r,face==Face.Working);
            else
            {
                float side=Mathf.Min(r.height*.78f,r.width*.331f);
                Rect live=new(r.x+r.width*.798f-side/2,r.center.y-side/2,side,side);
                Box(live,Cream,side/2);
                Box(Inset(live,1,1),open==0?Deep:Rail,side/2-1);
                Label(new(live.x-1,live.y-1,side+2,side+2),open.ToString(),
                    Mathf.Clamp(Mathf.RoundToInt(side*.71f),13,20),Color.white);
                float d=Mathf.Min(r.height*.50f,r.width*.225f);
                Rect badge=new(mx-d/2,r.y+r.height*.25f-d/2,d,d);
                if(face==Face.Queued)
                {
                    // Three stacked lines distinguish queue order from a
                    // closed path. Open targets stay visible on queued cards.
                    Box(badge,Deep,3);
                    for(int i=0;i<3;i++)
                        Box(new(badge.x+d*.21f,badge.y+d*(.22f+i*.22f),d*.58f,d*.11f),Cream,1);
                    return r;
                }
                if(face==Face.Available && !game.ReducedMotion)
                    badge.y+=.7f*Mathf.Sin(game.HudTime*3.3f+pigment*.45f);
                Badge(badge,face==Face.Available?0:face==Face.Closed?1:2);
            }
            return r;
        }

        private void SlotBadge(Rect cap,bool working)
        {
            float d=Mathf.Clamp(cap.width*.29f,18,26);
            Rect badge=new(cap.xMax-d+1,cap.center.y-d/2,d,d);
            Box(badge,Ink,d/2);
            Box(Inset(badge,1,1),Cream,d/2-1);
            Box(Inset(badge,2,2),working?Aqua:Ink,d/2-2);
            Vector2 c=badge.center;
            if(working)
            {
                for(int i=0;i<3;i++)
                {
                    float wave=game.ReducedMotion?0:Mathf.Max(0,Mathf.Sin(game.HudTime*7-i*1.1f));
                    float size=d*.145f;
                    Box(new(c.x+(i-1)*d*.21f-size/2,c.y-size/2-wave*d*.09f,size,size),Cream,size/2);
                }
                return;
            }
            // A solid, stepped hourglass stays legible even at small WebGL
            // sizes and does not depend on emoji or the installed font.
            float unit=d/12;
            for(int row=-3;row<=3;row++)
            {
                float width=(1+2*Mathf.Abs(row))*unit;
                Box(new(c.x-width/2,c.y+(row-.5f)*unit,width,unit+.25f),
                    Mathf.Abs(row)==3?Cream:Glow,0);
            }
        }

        internal static void DrawMark(Rect r,int pigment)
        {
            if(Event.current.type!=EventType.Repaint || marks==null || pigment<0 || pigment>=15)return;
            GUI.DrawTextureWithTexCoords(r,marks,new Rect((pigment%4)*.25f,1-((pigment/4)+1)*.25f,.25f,.25f));
        }

        private void Badge(Rect r,int id)
        {
            if(Event.current.type==EventType.Repaint)GUI.DrawTextureWithTexCoords(r,states,new Rect(id*.25f,0,.25f,1));
        }

        private bool Tool(Rect hit,Texture2D icon,string text,Color color,bool enabled)
        {
            Rect face=Inset(hit,3,3);face.yMin+=5;
            Rect cap=EnamelKey.Draw(face,enabled?color:Slot,hit,false,enabled&&!game.OverlayOpen);
            if(Event.current.type==EventType.Repaint)GUI.DrawTexture(new Rect(cap.center.x-13,cap.y+1,26,27),icon);
            Label(new(cap.x+2,cap.yMax-18,cap.width-4,17),text,15,Ink);
            return enabled && Tap(hit);
        }

        private bool Tap(Rect r)=>!game.OverlayOpen && GUI.Button(r,GUIContent.none,GUIStyle.none);
        private static Rect Inset(Rect r,float x,float y)=>new(r.x+x,r.y+y,r.width-2*x,r.height-2*y);
        private void Label(Rect r,string text,int size,Color c,TextAnchor alignment=TextAnchor.MiddleCenter)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(text.Length>3)Words.Fit(display,text,size,r.width-2);else display.fontSize=size;
            display.alignment=alignment;display.normal.textColor=c;
            GUI.Label(r,text,display);
        }
        private static void Box(Rect r,Color c,float corner)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                QualitySettings.activeColorSpace==ColorSpace.Linear?c.linear:c,0,corner);
        }
    }
}
