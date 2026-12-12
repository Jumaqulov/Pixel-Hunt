using UnityEngine;

namespace MosaicBurrow
{
    [RequireComponent(typeof(BurrowGame))]
    public sealed class BurrowHud : MonoBehaviour
    {
        private enum Face { Working, Waiting, Available, Closed, Full, Queued }
        private BurrowGame game;
        private GUIStyle display;
        private readonly Texture2D[] paints=new Texture2D[BerryPicture.Hex.Length];
        private Texture2D numbers, states, speed2x, hint, restart, album, speedRimSweep,
            vignette, medallion, pauseBars, hudPlaque, bolt, modalCabinet, modalRibbon, playTriangle, padlock;
        private readonly Color[] pigments=new Color[BerryPicture.Hex.Length];
        private int rejected=-1, progressLevel=-1;
        private float rejectedAt=-1, shownProgress;
        private ColorTray.Card pressedCard;
        private int guiWidth,guiHeight;
        private int pressedColumn,pressedRow;
        private Rect pressedHit;
        private Vector2 pressedAt;
        private int lastProg=-1, lastTot=-1, lastEnergy=-1, lastMaxEnergy=-1, lastLvl=-1;
        private string lastLang, lastTimerSrc, cachedProgress="", cachedEnergy="", cachedLevel="", cachedHudTimer="";
        private static readonly Vector2[] StrokeOffsets={new(-1,0),new(1,0),new(0,-1),new(0,1),new(0,1.5f)};

        private static Color Hex(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
        private static readonly Color Ink=Hex("#102961"), Cream=Hex("#F3F8FF"), SubText=Hex("#DCEAFF"),
            Navy=Hex("#09235C"), DockBlue=Hex("#24487C"), DockRim=Hex("#5E86BC"), SlotWell=Hex("#142747"),
            Deep=Hex("#06173B"), Slot=Hex("#D6E4FA"), Glow=Hex("#FFDF49"), Gold=Hex("#FFC92E"),
            GoldEdge=Hex("#A66006"), Aqua=Hex("#3BE6FF"), Rim=Hex("#36598E"), Red=Hex("#E53E4E"),
            CobaltBtn=Hex("#1B66E6"), CobaltDim=Hex("#123985"), Paper=Hex("#F3F7FF"), Green=Hex("#28C848");

        private void Awake()
        {
            game=GetComponent<BurrowGame>();
            for(int i=0;i<paints.Length;i++)paints[i]=Art("box"+i.ToString("00"));
            numbers=Art("numbers"); states=Art("tray-states");
            speed2x=Art("speed_2x"); hint=Art("hint"); restart=Art("restart"); album=Art("album");
            vignette=Art("vignette"); medallion=Art("medallion"); pauseBars=Art("pause_bars");
            hudPlaque=Art("hud_plaque"); bolt=Art("bolt");
            modalCabinet=Art("modal_cabinet"); modalRibbon=Art("modal_ribbon");
            playTriangle=Art("play_triangle"); padlock=Art("lock");
            for(int i=0;i<pigments.Length;i++)pigments[i]=Hex(BerryPicture.Hex[i]);
        }
        private static Texture2D Art(string name)=>Resources.Load<Texture2D>("TrayArt/"+name);

        private void OnDestroy()
        {
            if(speedRimSweep!=null) Destroy(speedRimSweep);
            EnamelKey.Dispose();
        }
        private void OnApplicationFocus(bool focused){if(!focused)CancelCard();}
        private void OnApplicationPause(bool paused){if(paused)CancelCard();}
        private void OnDisable()=>CancelCard();

        private void Update()
        {
            if(game==null || game.Total<=0)return;
            float target=Mathf.Clamp01((float)game.Progress/game.Total);
            if(progressLevel!=game.LevelIndex || target<shownProgress-.001f || target==0f || game.ReducedMotion)
            {
                progressLevel=game.LevelIndex;
                shownProgress=target;
            }
            else
            {
                shownProgress=Mathf.Lerp(shownProgress,target,1f-Mathf.Exp(-11f*Time.unscaledDeltaTime));
                if(Mathf.Abs(target-shownProgress)<.0005f)shownProgress=target;
            }
        }

        private void CancelCard(){pressedCard=null;}

        // Capture the actual card, not just its rectangle. A keyboard move or
        // restart can put a different card under a stationary finger.
        private void TrackCard(BurrowLayout l)
        {
            if(pressedCard==null)return;
            var e=Event.current;
            if(game.OverlayOpen || game.NoMoves || game.Tray.Peek(pressedColumn,pressedRow)!=pressedCard ||
                e.rawType==EventType.MouseDown || e.rawType==EventType.KeyDown ||
                e.rawType==EventType.Ignore || e.rawType==EventType.MouseLeaveWindow)
            {
                CancelCard();
                return;
            }
            if(e.type!=EventType.MouseUp || e.button!=0)return;
            Rect hit=l.Supply(pressedColumn,pressedRow,game.Level.Columns);
            // During a rise the box can move away from a stationary fingertip.
            bool inside=hit.Contains(e.mousePosition) || (pressedHit.Contains(e.mousePosition) &&
                (e.mousePosition-pressedAt).sqrMagnitude<=12*12);
            e.Use();
            CancelCard();
            if(!inside)return;
            rejected=game.Usable(pressedColumn,pressedRow)?-1:pressedColumn*ColorTray.VisibleRows+pressedRow;
            rejectedAt=game.HudTime;
            game.SelectBox(pressedColumn,pressedRow);
        }

        private void OnGUI()
        {
            if(game.Tray==null)return;
            if(display==null)display=new GUIStyle{clipping=TextClipping.Clip};
            display.font=Words.Display;
            var e=Event.current;
            // A captured press belongs to the original viewport. Do not release
            // it onto a different card or button after rotation or touch cancel.
            int touches=Input.touchCount;
            bool invalidTouch=touches>1 || (touches==1 && Input.GetTouch(0).phase==TouchPhase.Canceled);
            bool resized=guiWidth!=0 && (guiWidth!=Screen.width || guiHeight!=Screen.height);
            guiWidth=Screen.width;
            guiHeight=Screen.height;
            if(resized || invalidTouch)
            {
                CancelCard();
                GUIUtility.hotControl=0;
                if(invalidTouch && e.isMouse)e.Use();
            }
            if(e.type==EventType.KeyDown && (e.keyCode==KeyCode.Escape || e.keyCode==KeyCode.P))
            {
                CancelCard();
                if(game.AdWatching){e.Use();return;}
                if(e.keyCode==KeyCode.Escape || game.PauseOpen || game.RewardOfferOpen || !game.OverlayOpen)
                {
                    if(game.RewardOfferOpen)game.ResolveRewardOffer(false);
                    else if(game.RestartOpen)game.ResolveRestart(false);
                    else if(game.EnergyOpen)game.CloseEnergy();
                    else if(game.CollectionOpen)PostcardUI.Back(game);
                    else if(game.SettingsOpen)game.CloseSettings();
                    else if(game.PauseOpen)game.ResumePlay();
                    else if(game.Cleared && !game.HomeOpen)game.GoHome();
                    else if(!game.OverlayOpen)game.OpenPause();
                    e.Use();
                    return;
                }
            }
            var l=game.HomeOpen ? new BurrowLayout(Screen.width,Screen.height) : game.Layout;
            var original=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(l.Scale,l.Scale,1));
            int view=game.AdWatching?9:game.RewardOfferOpen?11:game.EnergyOpen?10:game.RestartOpen?1:game.CollectionOpen?(PostcardUI.DetailOpen?3:2):
                game.SettingsOpen?4:game.PauseOpen?5:game.HomeOpen?6:game.Cleared?7:game.NoMoves?8:0;
            MenuKeys.Begin(view,game.ReducedMotion);
            try
            {
                TrackCard(l);
                bool confirming=game.RestartOpen, stuck=game.NoMoves;
                bool modalOverGame=!game.HomeOpen && (game.AdWatching || confirming || game.OverlayOpen || stuck);
                if(modalOverGame)
                {
                    DrawBlurredGameplayBackground(l);
                    if(game.AdWatching)MenuUI.DrawAdOverlay(game,l);
                    else if(game.RewardOfferOpen || confirming)ConfirmDialog(l,game.RewardOfferOpen);
                    else if(game.OverlayOpen)
                    {
                        if(game.CollectionOpen || game.Cleared)PostcardUI.Draw(game,l);
                        else MenuUI.Draw(game,l);
                    }
                    else Retry(l);
                    return;
                }
                if(game.HomeOpen && (game.CollectionOpen || game.AdWatching))
                {
                    MenuUI.DrawBlurredHome(game,l);
                    if(game.AdWatching)MenuUI.DrawAdOverlay(game,l);
                    else PostcardUI.Draw(game,l);
                    return;
                }
                if(game.OverlayOpen)
                {
                    MenuUI.Draw(game,l);
                    return;
                }
                if(Event.current.type==EventType.Repaint && vignette!=null)
                {
                    var prevCol=GUI.color;
                    GUI.color=new Color(1,1,1,.45f);
                    GUI.DrawTexture(new Rect(0,0,l.Width,l.Height),vignette,ScaleMode.StretchToFill);
                    GUI.color=prevCol;
                }
                game.DrawHighlights();
                Header(l);
                Supply(l,true);
                Seats(l,true);
                Tools(l,true);
                if(e.type==EventType.Repaint)DrawGuidance(l.Notice);
            }
            finally {MenuKeys.End();GUI.matrix=original;}
        }

        private void DrawGuidance(Rect area)
        {
            var (title,detail)=game.Guidance();
            if(string.IsNullOrEmpty(title))return;
            float w=Words.Fit(display,title,15,area.width-20);
            if(detail!=null)w=Mathf.Max(w,Words.Fit(display,detail,13,area.width-20));
            float width=Mathf.Clamp(w+24,160,area.width),height=detail==null?26:42;
            Rect pill=new(area.center.x-width/2,area.yMax-height,width,height);
            Box(pill,DockRim,12);
            Box(Inset(pill,1.4f,1.4f),Deep,10.6f);
            StrokedLabel(new(pill.x+8,pill.y+1,width-16,detail==null?24:21),title,15,
                detail==null?Color.white:Gold,Navy);
            if(detail!=null)StrokedLabel(new(pill.x+8,pill.y+20,width-16,20),detail,13,Color.white,Navy);
        }

        private void DrawBlurredGameplayBackground(BurrowLayout l)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Texture blurred=game.BlurredScene;
            if(blurred!=null)
                GUI.DrawTexture(new Rect(0,0,l.Width,l.Height),blurred,ScaleMode.StretchToFill);
            else
                Box(new(0,0,l.Width,l.Height),Hex("#253752"),0);

            Rect p=l.Panel; float y=l.Header-52;
            Rect pause=new(p.x+6,y+2,48,48);
            MenuUI.DrawBlurredSprite(pause,medallion,3.4f,0.85f);
            Rect epAnchor=new(p.xMax-76,y+12,72,28);
            MenuUI.DrawBlurredBox(epAnchor,Hex("#102754"),14,3.2f);
            float cx=Mathf.Round((pause.xMax+epAnchor.x)*.5f);
            MenuUI.DrawBlurredSprite(new(cx-74,y+2,148,48),hudPlaque,3.4f,0.85f);

            if(game.Tray!=null && game.Level!=null)
            {
                int seats=game.Level.Seats;
                for(int i=seats;i<game.Tray.Slots.Length;i++)
                {
                    if(!game.Tray.IsBonusSeatLocked(i))continue;
                    Rect seat=Inset(l.Seat(i),2.5f,2.5f);
                    MenuUI.DrawBlurredBox(seat,Deep,9f,3.4f);
                    MenuUI.DrawBlurredSprite(LockedSeatIcon(seat),padlock,2.8f,.82f);
                }
                int cols=game.Level.Columns;
                Rect well=l.SupplyWell(cols);
                MenuUI.DrawBlurredBox(well,new Color(.08f,.16f,.30f,.82f),12f,3.6f);
                Rect clip=Inset(well,2f,2f);
                GUI.BeginGroup(clip);
                try
                {
                    for(int col=0;col<cols;col++)
                    for(int row=l.Rows-1;row>=0;row--)
                    {
                        var card=game.Tray.Peek(col,row);
                        if(card==null)continue;
                        Rect hitWorld=l.Supply(col,row,cols);
                        Rect hit=new(hitWorld.x-clip.x,hitWorld.y-clip.y,hitWorld.width,hitWorld.height);
                        if(hit.yMax<=0f || hit.y>=clip.height)continue;
                        float sideW=Mathf.Min(hit.width-5f,hit.height*1.12f);
                        float sideH=hit.height-4f;
                        Rect r=new(hit.center.x-sideW*.5f,hit.center.y-sideH*.5f,sideW,sideH);
                        MenuUI.DrawBlurredSprite(r,paints[card.Pigment],3.4f,0.85f);
                    }
                }
                finally { GUI.EndGroup(); }
            }

            for(int i=0;i<4;i++)
            {
                var icon=i switch { 0=>hint,1=>speed2x,2=>album,_=>restart };
                Rect hit=l.Tool(i);
                Rect ring=new(hit.center.x-28f,hit.y+2f,56f,56f);
                MenuUI.DrawBlurredSprite(ring,medallion,3.6f,0.85f);
                float ico=i==1?34f:30f;
                MenuUI.DrawBlurredSprite(new(ring.center.x-ico*.5f,ring.center.y-ico*.54f,ico,ico),icon,3.2f,0.75f);
            }
            MenuUI.DrawModalCurtain(l);
        }

        private void Header(BurrowLayout l)
        {
            Rect p=l.Panel;float y=l.Header-52;
            // Circular gold-rimmed Pause medallion on left.
            Rect pause=new(p.x+6,y+2,48,48);
            bool pDown=!game.OverlayOpen && pause.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            Rect pDraw=pDown?new Rect(pause.x,pause.y+1.8f,pause.width,pause.height):pause;
            if(Event.current.type==EventType.Repaint)
            {
                if(medallion!=null)GUI.DrawTexture(pDraw,medallion);
                if(pauseBars!=null)GUI.DrawTexture(new Rect(pDraw.center.x-13,pDraw.center.y-14,26,26),pauseBars);
            }
            if(Tap(pause))game.OpenPause();

            // Top-right 5/5 Energy Pill matching Main Menu (+ compact regen timer when < 5/5).
            Rect epAnchor=new(p.xMax-76,y+12,72,28);
            bool empty=game.OutOfEnergy, full=game.EnergyFull;
            Rect ep=full?epAnchor:new(p.xMax-76,y+3,72,25);
            Box(ep,empty?Hex("#FF647C"):DockRim,full?14:12.5f);
            Box(Inset(ep,1.5f,1.5f),empty?Hex("#5A1428"):Hex("#102754"),full?12.5f:11f);
            if(lastEnergy!=game.Energy || lastMaxEnergy!=game.MaxEnergy)
            {
                lastEnergy=game.Energy;lastMaxEnergy=game.MaxEnergy;
                cachedEnergy=lastEnergy+"/"+lastMaxEnergy;
            }
            DrawBoltLabel(ep,cachedEnergy,full?15:14,full?19f:17f,4f);
            if(!full)
            {
                string t=game.EnergyTimerText;
                if(lastTimerSrc!=t){lastTimerSrc=t;cachedHudTimer="+1 · "+t;}
                Rect timerChip=new(p.xMax-74,y+30,68,17);
                Box(timerChip,DockRim,8.5f);
                Box(Inset(timerChip,1.3f,1.3f),Deep,7.2f);
                StrokedLabel(timerChip,cachedHudTimer,10,Hex("#FFE066"),Deep);
            }
            if(Tap(l.EnergyHit))game.OpenEnergy();

            // Compact 2-tier Metallic-Gold & Slate-Navy Level + Progress Badge optically centered between Pause & Energy.
            float pulse=Mathf.Clamp01(game.DeliveryPulse);
            float cx=Mathf.Round((pause.xMax+epAnchor.x)*.5f);
            Rect plaque=new(cx-74,y+2,148,48);
            if(Event.current.type==EventType.Repaint && hudPlaque!=null)
                GUI.DrawTexture(plaque,hudPlaque,ScaleMode.StretchToFill);

            Rect tag=new(plaque.x+38f,plaque.y+1.75f,72f,15f);
            if(game.SaveFailed)
            {
                tag=Inset(tag,-6f,0);
                Box(Inset(tag,1f,1f),Red,6.5f);
                Label(tag,Words.Unsaved,11,Color.white);
            }
            else
            {
                if(lastLvl!=game.LevelIndex || lastLang!=Words.Language)
                {
                    lastLvl=game.LevelIndex;lastLang=Words.Language;
                    cachedLevel=Words.Level(lastLvl+1);
                }
                StrokedLabel(tag,cachedLevel,12,Color.white,Deep);
            }

            Rect track=new(plaque.x+8.5f,plaque.y+27f,131f,13f);
            if(Event.current.type==EventType.Repaint && shownProgress>0.0001f)
            {
                float rawW=track.width*shownProgress;
                float clipW=Mathf.Clamp(rawW,3.5f,track.width);
                float pillW=Mathf.Max(track.height,clipW);
                GUI.BeginGroup(new Rect(track.x,track.y,clipW,track.height));
                try
                {
                    Box(new(0,0,pillW,13f),Hex("#B85D04"),6.5f);
                    Box(new(0,0,pillW,11.3f),Color.Lerp(Hex("#F6AD14"),Hex("#FFD330"),.35f+.65f*pulse),5.65f);
                    Box(new(.8f,.7f,pillW-1.6f,5.9f),Color.Lerp(Hex("#FFD43B"),Hex("#FFEC7A"),pulse),2.95f);
                    Box(new(3.2f,1.3f,Mathf.Max(4f,pillW-6.4f),2.4f),new Color(1f,.99f,.86f,.80f),1.2f);
                }
                finally { GUI.EndGroup(); }
            }
            if(lastProg!=game.Progress || lastTot!=game.Total)
            {
                lastProg=game.Progress;lastTot=game.Total;
                cachedProgress=lastProg+"/"+lastTot;
            }
            StrokedLabel(new(plaque.x+12f,plaque.y+24.5f-pulse*.5f,124f,18f),cachedProgress,13,Color.white,Hex("#061539"));
        }

        private void Seats(BurrowLayout l,bool interactive)
        {
            int seats=game.Level.Seats;
            for(int i=0;i<game.Tray.Slots.Length;i++)
            {
                Rect hit=l.Seat(i),dst=Inset(hit,2.5f,2.5f);
                var slot=game.Tray.Slots[i];
                if(slot==null)
                {
                    if(i>=seats)
                    {
                        if(game.Tray.IsBonusSeatLocked(i))DrawLockedSeat(hit,dst,i);
                        if(interactive && !game.Tray.SupplyEmpty && Tap(hit))game.TapWorkSlot(i);
                    }
                    continue;
                }
                if(!game.SeatSettled(i))
                {
                    Rect r=dst;
                    float t=SeatFlight(i);
                    if(game.SeatFromLane[i]>=0)
                    {
                        Rect srcHit=l.Supply(game.SeatFromLane[i],0,game.Level.Columns);
                        float sw=Mathf.Min(srcHit.width-5f,srcHit.height*1.12f),sh=srcHit.height-4f;
                        Rect src=new(srcHit.center.x-sw*.5f,srcHit.center.y-sh*.5f,sw,sh);
                        r=new(Mathf.Lerp(src.x,dst.x,t),Mathf.Lerp(src.y,dst.y,t)-6f*Mathf.Sin(t*Mathf.PI),
                            Mathf.Lerp(src.width,dst.width,t),Mathf.Lerp(src.height,dst.height,t));
                    }
                    Face state=game.SlotWorking(slot)?Face.Working:Face.Waiting;
                    Piece(Inset(r,1f,1f),hit,slot.Pigment,slot.Left,state,false);
                }
                else
                {
                    DrawCrateNumber(Inset(dst,1f,1f),slot.Left);
                    if(Event.current.type==EventType.Repaint)SeatState(dst,game.SlotWorking(slot));
                }
            }
        }

        private static Rect BonusPlayIcon(Rect r) => new(r.center.x-10.5f,r.y+2f,21f,21f);
        private static Rect LockedSeatIcon(Rect r) => new(r.center.x-10f,r.center.y-10f,20f,20f);

        private static void SeatState(Rect face,bool active)
        {
            Rect mark=new(face.xMax-13,face.y-3,15,15);
            Box(mark,Deep,7.5f);
            if(active)
            {
                // Arrow for a moving load, pause bars for a waiting box.
                for(int i=0;i<5;i++)Box(new(mark.x+5+i,mark.y+3+i,1.5f,9-2*i),Aqua,0);
            }
            else
            {
                Box(new(mark.x+4,mark.y+4,2.5f,7),Gold,0);
                Box(new(mark.x+8.5f,mark.y+4,2.5f,7),Gold,0);
            }
        }

        private void DrawLockedSeat(Rect hit,Rect face,int seat)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(hit.Contains(Event.current.mousePosition) && Input.GetMouseButton(0)) face.y+=1f;
            Box(new Rect(face.x,face.y+2f,face.width,face.height),Deep,9f);
            bool offered=game.CanOfferBonusSeatAd(seat);
            Box(face,offered?Glow:DockRim,9f);
            Box(Inset(face,1.4f,1.4f),SlotWell,7.6f);
            if(!offered)
            {
                if(padlock!=null)GUI.DrawTexture(LockedSeatIcon(face),padlock);
                return;
            }
            if(playTriangle!=null)GUI.DrawTexture(BonusPlayIcon(face),playTriangle);
            if(padlock!=null)GUI.DrawTexture(new Rect(face.xMax-15f,face.y+3f,13f,13f),padlock);
            StrokedLabel(new Rect(face.x+1f,face.yMax-17f,face.width-2f,15f),"+1",12,Color.white,Deep);
        }

        private void Highlight(Rect hit)
        {
            Box(hit,GoldEdge,11);
            Box(Inset(hit,1.5f,1.5f),Color.Lerp(Glow,Cream,game.ReducedMotion?0:Mathf.PingPong(game.HudTime*1.3f,.76f)),9.5f);
        }

        private void Step(Rect cap,int step)
        {
            Rect chip=new(cap.x-3,cap.y-4,19,19);
            Box(chip,Ink,10);
            Box(Inset(chip,1,1),Glow,9);
            Label(chip,step.ToString(),16,Ink);
        }

        private void Supply(BurrowLayout l,bool interactive)
        {
            int cols=game.Level.Columns;
            Rect well=l.SupplyWell(cols);
            Box(new(well.x,well.y+3f,well.width,well.height),new Color(.02f,.07f,.20f,.42f),12f);
            Box(well,new Color(.24f,.38f,.58f,.70f),12f);
            Box(Inset(well,1.5f,1.5f),new Color(.08f,.16f,.30f,.82f),10.5f);
            Rect clip=Inset(well,2f,2f);
            GUI.BeginGroup(clip);
            try
            {
                // Supply cards are painted manually. Only a new press needs a
                // hit test here. TrackCard handles release outside the group.
                var e=Event.current;
                bool paint=e.type==EventType.Repaint;
                if(!paint && (!interactive || game.OverlayOpen || e.type!=EventType.MouseDown || e.button!=0 ||
                    e.mousePosition.x<0 || e.mousePosition.x>=clip.width ||
                    e.mousePosition.y<0 || e.mousePosition.y>=clip.height))return;
                bool full=paint && game.Tray.FreeSlot<0;
                int lesson=paint?game.LessonLane:-1;
                for(int col=0;col<cols;col++)
                {
                    float t=Flight(col);
                    for(int row=l.Rows-1;row>=0;row--)
                    {
                        var card=game.Tray.Peek(col,row);
                        if(card==null)continue;
                        Rect hitWorld=l.Supply(col,row,cols);
                        if(t<1f && row>=game.FromDepth[col])
                            hitWorld.y+=(1f-t)*l.RowHeight;
                        Rect hit=new(hitWorld.x-clip.x,hitWorld.y-clip.y,hitWorld.width,hitWorld.height);
                        if(hit.yMax<=0f || hit.y>=clip.height)continue;
                        if(!paint)
                        {
                            if(!hit.Contains(e.mousePosition))continue;
                            pressedCard=card;pressedColumn=col;pressedRow=row;
                            pressedAt=e.mousePosition+clip.position;pressedHit=hitWorld;
                            e.Use();
                            return;
                        }
                        float sideW=Mathf.Min(hit.width-5f,hit.height*1.12f);
                        float sideH=hit.height-4f;
                        Rect r=new(hit.center.x-sideW*.5f,hit.center.y-sideH*.5f,sideW,sideH);
                        int id=col*ColorTray.VisibleRows+row;
                        bool ok=game.Usable(col,row),show=game.HintOn(col,row) || (row==0 && col==lesson);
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
                        Rect cap=Piece(r,hit,card.Pigment,card.Size,face,interactive);
                        if(show && !ok)Step(cap,2);
                        else if(show)Badge(new(cap.center.x-6,cap.y-4,12,12),3);
                    }
                }
            }
            finally { GUI.EndGroup(); }
        }

        private void Tools(BurrowLayout l,bool interactive)
        {
            int? hintStock=game.UnlimitedHints?null:game.HintsLeft;
            if(Tool(l.Tool(0),hint,Words.Hint,interactive && !game.Tray.SupplyEmpty,hintStock))game.ShowHint();
            if(Tool(l.Tool(1),speed2x,game.EffectiveFast?Words.Active:Words.Speed,interactive,game.SpeedBoostsLeft,highlightRim:game.EffectiveFast))
                game.UseSpeedBoost();
            if(Tool(l.Tool(2),album,Words.Album,true))game.OpenCollection();
            if(Tool(l.Tool(3),restart,Words.Retry,true))game.RequestRestart();
        }

        private void Retry(BurrowLayout l)
        {
            float cx=l.Width*0.5f, cy=l.Height*0.5f;
            bool empty=game.OutOfEnergy, offerAd=empty && game.CanWatchRewardedAd;
            float cabH=offerAd?280f:222f;
            float topY=cy-(20f+cabH)*0.5f;
            Rect rib=new(cx-116f,topY,232f,52f);
            Rect cab=new(cx-160f,topY+20f,320f,cabH);
            Box(new(cab.x+4f,cab.y+8f,cab.width-8f,cab.height),new Color(.01f,.04f,.14f,.48f),26f);
            if(Event.current.type==EventType.Repaint)
            {
                if(modalCabinet!=null)GUI.DrawTexture(cab,modalCabinet,ScaleMode.StretchToFill);
                else Box(cab,Paper,24f);
                if(modalRibbon!=null)GUI.DrawTexture(rib,modalRibbon,ScaleMode.StretchToFill);
            }
            StrokedLabel(new(rib.x+16f,rib.y+2f,rib.width-32f,rib.height-8f),Words.NoMoves.ToUpper(),19,Color.white,Navy);

            Rect card=new(cx-132f,cab.y+34f,264f,54f);
            Box(card,Hex("#B2CCF3"),13f);
            Box(Inset(card,1.2f,1.2f),Hex("#D5E6FE"),11.8f);
            Label(new(cx-127f,cab.y+35f,254f,20f),Words.SlotsStuck,13,Ink);
            Rect ePill=new(cx-118f,cab.y+56f,236f,27f);
            Box(ePill,empty?Hex("#FF647C"):DockRim,14);
            Box(Inset(ePill,1.5f,1.5f),empty?Hex("#5A1428"):Hex("#102754"),12.5f);
            if(empty && (game.SaveFailed || game.AdErrorNotice))
                StrokedLabel(Inset(ePill,6,0),game.SaveFailed?Words.SaveBeforeAd:game.AdErrorText,13,Color.white,Deep);
            else
                DrawBoltLabel(ePill,"-1   ·   "+game.Energy+"/"+game.MaxEnergy,14,18f,5f);

            Rect button=new(cx-128f,cab.y+94f,256f,50f);
            Color pCol=empty?EnamelKey.Emerald:EnamelKey.Amber;
            Rect cap=EnamelKey.Draw(button,pCol);
            StrokedLabel(Inset(cap,14f,0f),empty?Words.FreeRetry:Words.Restart,18,Color.white,EnamelKey.StrokeFor(pCol));
            if(MenuKeys.Button(button))
            {
                if(empty)game.FreeRetry();
                else game.RestartAfterLoss();
                return;
            }
            if(offerAd)
            {
                Rect ad=new(button.x,cab.y+154f,button.width,button.height);
                Rect adCap=EnamelKey.Draw(ad,EnamelKey.Emerald);
                StrokedLabel(Inset(adCap,14f,0f),Words.WatchAdBtn,18,Color.white,EnamelKey.StrokeFor(EnamelKey.Emerald));
                if(MenuKeys.Button(ad)){game.StartRewardedAd();return;}
            }

            Rect homeBtn=new(cx-128f,cab.y+(offerAd?212f:154f),256f,48f);
            Rect homeCap=EnamelKey.Draw(homeBtn,EnamelKey.Sapphire);
            StrokedLabel(Inset(homeCap,14f,0f),Words.Home,17,Color.white,EnamelKey.StrokeFor(EnamelKey.Sapphire));
            if(MenuKeys.Button(homeBtn))game.GoHome();
        }

        private void ConfirmDialog(BurrowLayout l,bool reward)
        {
            float x=l.Width*0.5f,y=l.Height*0.5f;
            Rect cab=new(x-162f,y-110f,324f,240f);
            Rect rib=new(x-114f,y-130f,228f,52f);
            Box(new(cab.x+4f,cab.y+8f,cab.width-8f,cab.height),new Color(.01f,.04f,.14f,.48f),26f);
            if(Event.current.type==EventType.Repaint)
            {
                if(modalCabinet!=null)GUI.DrawTexture(cab,modalCabinet,ScaleMode.StretchToFill);
                else Box(cab,Paper,24f);
                if(modalRibbon!=null)GUI.DrawTexture(rib,modalRibbon,ScaleMode.StretchToFill);
            }
            StrokedLabel(new(rib.x+16f,rib.y+2f,rib.width-32f,rib.height-8f),(reward?Words.AdTitle:Words.Restart).ToUpper(),20,Color.white,Navy);

            Rect card=new(x-134f,y-72f,268f,46f);
            Box(card,Hex("#B2CCF3"),13f);
            Box(Inset(card,1.2f,1.2f),Hex("#D5E6FE"),11.8f);
            if(reward)
            {
                string grant=game.HintAdReward?Words.Hint+" +"+BurrowGame.AdHintGrant:
                    game.SpeedAdReward?Words.SpeedBoost+" +"+BurrowGame.AdSpeedGrant:Words.BonusSlot+" +1";
                string when=game.SpeedAdReward ? (game.EffectiveFast?Words.NextRound:Words.SpeedStock) : Words.ThisRound;
                Label(new(x-128f,y-70f,256f,22f),grant,18,Ink);
                Label(new(x-128f,y-49f,256f,22f),when,15,Ink);
                // Equal visual emphasis. Focus Skip first so Enter cannot start an ad by default.
                if(DialogButton(l.RewardChoice(false),Words.Skip,EnamelKey.Sapphire))
                    game.ResolveRewardOffer(false);
                else if(DialogButton(l.RewardChoice(true),Words.Watch,EnamelKey.Sapphire))
                    game.ResolveRewardOffer(true);
                return;
            }
            string loss=game.Fast?"2×":"";
            if(game.Tray.BonusSeatMask!=0)loss+=(loss.Length>0?" + ":"")+Words.BonusSlot;
            if(game.HintsLeft>BurrowGame.FreeHintsPerLevel)loss+=(loss.Length>0?" + ":"")+Words.Hint;
            Label(new(x-128f,y-70f,256f,22f),loss.Length>0?Words.RestartQuestion:Words.RestartTop,18,Ink);
            Label(new(x-128f,y-49f,256f,22f),loss.Length>0?Words.ResetCost(loss):Words.RestartBottom,16,Ink);
            if(DialogButton(new(x-132f,y-18f,264f,54f),Words.Continue,EnamelKey.Emerald))
                game.ResolveRestart(false);
            else if(DialogButton(new(x-132f,y+44f,264f,54f),Words.StartOver,EnamelKey.Ruby))
                game.ResolveRestart(true);
        }

        private bool DialogButton(Rect r,string title,Color face)
        {
            Rect cap=EnamelKey.Draw(r,face);
            StrokedLabel(Inset(cap,16f,0f),title,20,Color.white,EnamelKey.StrokeFor(face));
            return MenuKeys.Button(r);
        }

        private float Flight(int col)=>game.ReducedMotion?1:Mathf.SmoothStep(0,1,Mathf.Clamp01((game.HudTime-game.RaisedAt[col])/.26f));
        private float SeatFlight(int seat)=>game.ReducedMotion?1:Mathf.SmoothStep(0,1,Mathf.Clamp01((game.HudTime-game.SeatPlacedAt[seat])/.22f));

        private Rect Piece(Rect r,Rect hit,int pigment,int count,Face face,bool interactive)
        {
            bool down=interactive && !game.OverlayOpen && pressedCard!=null && hit.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            if(down)r.y+=2f;
            if(face==Face.Working)Box(Inset(r,-2f,-2f),Aqua,9);
            if(face==Face.Waiting)Box(Inset(r,-2f,-2f),Gold,9);
            if(Event.current.type!=EventType.Repaint)return r;
            var prevCol=GUI.color;
            if(face==Face.Full)GUI.color=new Color(.88f,.88f,.92f,1f);
            if(paints[pigment]!=null)GUI.DrawTexture(r,paints[pigment],ScaleMode.StretchToFill);
            else Box(r,pigments[pigment],8);
            GUI.color=prevCol;
            DrawCrateNumber(r,count);
            return r;
        }

        private void DrawCrateNumber(Rect r,int count)
        {
            if(Event.current.type!=EventType.Repaint)return;
            float center=r.center.x;
            float h=Mathf.Min(r.height*.50f,r.width*.43f),w=h*1.48f;
            if(count>=0 && count<50)
            {
                Rect dest=new(center-w*.5f,r.center.y-h*.34f,w,h);
                GUI.DrawTextureWithTexCoords(dest,numbers,new Rect((count%10)*.1f,1-((count/10)+1)*.2f,.1f,.2f));
            }
            else StrokedLabel(new(center-r.width*.24f,r.y+r.height*.14f,r.width*.48f,r.height*.86f),count.ToString(),20,Color.white,Ink);
        }

        private void Badge(Rect r,int id)
        {
            if(Event.current.type==EventType.Repaint)GUI.DrawTextureWithTexCoords(r,states,new Rect(id*.25f,0,.25f,1));
        }

        private bool Tool(Rect hit,Texture2D icon,string text,bool enabled,int? stock=null,bool highlightRim=false)
        {
            const float size=56;
            Rect ring=new(hit.center.x-size/2,hit.y+2,size,size);
            bool down=enabled && !game.OverlayOpen && hit.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            Rect rDraw=down?new Rect(ring.x,ring.y+1.8f,size,size):ring;
            if(Event.current.type==EventType.Repaint)
            {
                var prevCol=GUI.color;
                if(!enabled)GUI.color=new Color(.75f,.82f,.95f,.75f);
                if(medallion!=null)GUI.DrawTexture(rDraw,medallion);
                if(highlightRim)DrawSpeedRim(rDraw);
                if(icon!=null)
                {
                    float ico=icon==speed2x?34f:30f;
                    GUI.DrawTexture(new Rect(rDraw.center.x-ico*.5f,rDraw.center.y-ico*.54f,ico,ico),icon);
                }
                GUI.color=prevCol;
                if(enabled && stock is int count)
                {
                    bool offer=count==0 && (icon==hint?game.CanOfferHintAd:game.CanOfferSpeedAd);
                    Rect chip=new(rDraw.xMax-17f,rDraw.y-1f,20f,16.5f);
                    Box(chip,Gold,8.25f);
                    Box(Inset(chip,1.3f,1.3f),offer?Green:CobaltBtn,7f);
                    StrokedLabel(chip,offer?"+":count.ToString(),10,Color.white,Deep);
                }
            }
            if(!string.IsNullOrEmpty(text))
                StrokedLabel(new(hit.x,rDraw.yMax-13,hit.width,18),text,13,enabled?Color.white:SubText,Deep);
            return enabled && Tap(hit);
        }

        private void DrawSpeedRim(Rect ring)
        {
            if(speedRimSweep==null) speedRimSweep=CreateSpeedRimSweep();
            float angle=game.ReducedMotion ? 62f : Mathf.Repeat(game.HudTime*200f,360f);
            Matrix4x4 previous=GUI.matrix;
            Vector3 center=ring.center;
            Quaternion rotation=Quaternion.Euler(0f,0f,angle);
            // Keep the pivot in the same layout coordinates as the scaled toolbar.
            GUI.matrix=previous*Matrix4x4.TRS(center,rotation,Vector3.one)*Matrix4x4.Translate(-center);
            GUI.DrawTexture(ring,speedRimSweep);
            GUI.matrix=previous;
        }

        private static Texture2D CreateSpeedRimSweep()
        {
            const int size=96;
            // Match the radius and thickness of the gold rim in the medallion sprite.
            const float radius=.419f, halfWidth=.026f, arc=.92f;
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                float dx=(x+.5f)/size-.5f, dy=(y+.5f)/size-.5f;
                float distance=Mathf.Sqrt(dx*dx+dy*dy);
                float band=Mathf.SmoothStep(0f,1f,1f-Mathf.Abs(distance-radius)/halfWidth);
                float sweep=Mathf.SmoothStep(0f,1f,1f-Mathf.Abs(Mathf.Atan2(dy,dx))/arc);
                pixels[y*size+x]=new Color32(255,245,171,(byte)Mathf.RoundToInt(238f*band*sweep));
            }
            var highlight=new Texture2D(size,size,TextureFormat.RGBA32,false)
            {
                name="Speed rim highlight",
                hideFlags=HideFlags.HideAndDontSave,
                filterMode=FilterMode.Bilinear,
                wrapMode=TextureWrapMode.Clamp
            };
            highlight.SetPixels32(pixels);
            highlight.Apply(false,true);
            return highlight;
        }

        private void DrawBoltLabel(Rect box,string label,int fontSize,float iconSize,float gap)
        {
            if(Event.current.type!=EventType.Repaint)return;
            float tw=Words.Fit(display,label,fontSize,box.width-iconSize-gap-10f);
            int actual=display.fontSize;
            float startX=Mathf.Round(box.center.x-(iconSize+gap+tw)*.5f);
            if(bolt!=null)
                GUI.DrawTexture(new Rect(startX,Mathf.Round(box.center.y-iconSize*.5f),iconSize,iconSize),bolt);
            StrokedLabel(new Rect(startX+iconSize+gap-4f,box.y,tw+8f,box.height),label,actual,Color.white,Deep);
        }

        private void StrokedLabel(Rect r,string text,int size,Color fill,Color stroke)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(text.Length>3)Words.Fit(display,text,size,r.width-2);else display.fontSize=size;
            display.alignment=TextAnchor.MiddleCenter;
            display.normal.textColor=stroke;
            foreach(var d in StrokeOffsets)
                GUI.Label(new Rect(r.x+d.x,r.y+d.y,r.width,r.height),text,display);
            display.normal.textColor=fill;
            GUI.Label(r,text,display);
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
