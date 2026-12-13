using UnityEngine;

namespace MosaicBurrow
{
    // All hit targets use the same design coordinates as their enamel faces.
    internal static class MenuUI
    {
        private static Color Hex(string s) { ColorUtility.TryParseHtmlString(s,out var c); return c; }
        private static readonly Color Ink=Hex("#102961"), SubInk=Hex("#3B5C9B"), Paper=Hex("#F9FCFF"),
            Navy=Hex("#09245E"), DeepBlue=Hex("#103B96"), Gold=Hex("#FFC82C"),
            GoldRim=Hex("#9E5E06"), PlayGreen=Hex("#28C848"),
            CardBg=Hex("#D5E6FE"), CardEdge=Hex("#B2CCF3"), Shade=new Color(.03f,.09f,.25f,.42f);
        private static Texture2D backdrop, vignette, mascot, title, icons,
            bottomBar, playTriangle, tabAlbum, tabGear, boltIcon, ctaPlay,
            modalCabinet, modalRibbon, closeBtn, modalSpotlight;
        private static GUIStyle font;
        private static (int current,int max,string timer) homeMeter;
        private static (int level,bool started,string language) homeAction;
        private static string meterLabel,actionLabel;
        private static readonly Vector2[] StrokeOffsets=CrazyPortal.MobileRendering
            ? new Vector2[]{new(0,1.5f)}
            : new Vector2[]{new(-1,0),new(1,0),new(0,-1),new(0,1),new(0,1.6f)};
        private enum Symbol { Play, Album, Settings, Restart, Home, Back, Check }

        private static void Init()
        {
            backdrop=Resources.Load<Texture2D>("Maple");
            vignette=Resources.Load<Texture2D>("TrayArt/vignette");
            mascot=Resources.Load<Texture2D>("MenuDiorama");
            title=Resources.Load<Texture2D>("MenuTitle");
            icons=Resources.Load<Texture2D>("MenuIcons");
            bottomBar=Resources.Load<Texture2D>("TrayArt/bottom_bar");
            playTriangle=Resources.Load<Texture2D>("TrayArt/play_triangle");
            tabAlbum=Resources.Load<Texture2D>("TrayArt/tab_album");
            tabGear=Resources.Load<Texture2D>("TrayArt/tab_gear");
            boltIcon=Resources.Load<Texture2D>("TrayArt/bolt");
            ctaPlay=Resources.Load<Texture2D>("TrayArt/cta_play");
            modalCabinet=Resources.Load<Texture2D>("TrayArt/modal_cabinet");
            modalRibbon=Resources.Load<Texture2D>("TrayArt/modal_ribbon");
            closeBtn=Resources.Load<Texture2D>("TrayArt/close_btn");
            font=new GUIStyle { font=Words.Display,
                alignment=TextAnchor.MiddleCenter, clipping=TextClipping.Clip };
        }

        internal static void DrawBackdrop(BurrowLayout l)
        {
            if(backdrop==null)Init();
            if(Event.current.type!=EventType.Repaint)return;
            Rect screen=new(0,0,l.Width,l.Height);
            if(backdrop!=null)
                GUI.DrawTextureWithTexCoords(screen,backdrop,new Rect(0,0,l.Width/270f,l.Height/270f),false);
            else Box(screen,Hex("#354D6E"),0);
            if(vignette!=null)
                GUI.DrawTexture(screen,vignette,ScaleMode.StretchToFill);
        }

        internal static void DrawBlurredSprite(Rect r,Texture tex,float radius=3.8f,float alpha=0.85f)
        {
            if(Event.current.type!=EventType.Repaint || tex==null || alpha<=0.001f)return;
            var old=GUI.color;
            // The modal curtain already dims the background. On small screens
            // a single subdued sprite avoids nine overlapping alpha blends.
            if(CrazyPortal.MobileRendering)
            {
                GUI.color=new Color(old.r,old.g,old.b,old.a*alpha*.72f);
                GUI.DrawTexture(r,tex,ScaleMode.StretchToFill);
                GUI.color=old;
                return;
            }
            GUI.color=new Color(old.r,old.g,old.b,old.a*alpha*0.26f);
            GUI.DrawTexture(r,tex,ScaleMode.StretchToFill);
            GUI.color=new Color(old.r,old.g,old.b,old.a*alpha*0.11f);
            GUI.DrawTexture(new Rect(r.x+radius,r.y,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x-radius,r.y,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x,r.y+radius,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x,r.y-radius,r.width,r.height),tex,ScaleMode.StretchToFill);
            float diag=radius*0.8f;
            GUI.color=new Color(old.r,old.g,old.b,old.a*alpha*0.075f);
            GUI.DrawTexture(new Rect(r.x+diag,r.y+diag,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x-diag,r.y+diag,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x+diag,r.y-diag,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(r.x-diag,r.y-diag,r.width,r.height),tex,ScaleMode.StretchToFill);
            GUI.color=old;
        }

        internal static void DrawBlurredBox(Rect r,Color col,float corner,float radius=3.5f)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(CrazyPortal.MobileRendering){Box(r,col,corner);return;}
            Box(Inset(r,-radius,-radius),new Color(col.r,col.g,col.b,col.a*0.22f),corner+radius);
            Box(Inset(r,-radius*0.45f,-radius*0.45f),new Color(col.r,col.g,col.b,col.a*0.38f),corner+radius*0.45f);
            Box(r,new Color(col.r,col.g,col.b,col.a*0.45f),corner);
        }

        internal static void DrawModalCurtain(BurrowLayout l)
        {
            if(font==null)Init();
            if(Event.current.type!=EventType.Repaint)return;
            Rect screen=new(0,0,l.Width,l.Height);
            Box(screen,new Color(.055f,.115f,.245f,.66f),0);
            if(vignette!=null)
            {
                var old=GUI.color;
                GUI.color=new Color(1f,1f,1f,.50f);
                GUI.DrawTexture(screen,vignette,ScaleMode.StretchToFill);
                GUI.color=old;
            }
            if(modalSpotlight==null)
            {
                const int sz=128;
                modalSpotlight=new Texture2D(sz,sz,TextureFormat.RGBA32,false)
                    { name="ModalSpotlight", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
                var px=new Color32[sz*sz];
                Color tint=Hex("#2E74E8");
                for(int y=0;y<sz;y++)
                {
                    float dy=(y+0.5f)/(sz*0.5f)-1f;
                    for(int x=0;x<sz;x++)
                    {
                        float dx=(x+0.5f)/(sz*0.5f)-1f;
                        float d=Mathf.Clamp01(Mathf.Sqrt(dx*dx+dy*dy));
                        float a=Mathf.Pow(1f-d,2f);
                        px[y*sz+x]=new Color(tint.r,tint.g,tint.b,a);
                    }
                }
                modalSpotlight.SetPixels32(px);
                modalSpotlight.Apply(false,true);
            }
            if(modalSpotlight!=null)
            {
                float spotSize=Mathf.Max(l.Width,l.Height)*0.95f;
                var old=GUI.color;
                GUI.color=new Color(1f,1f,1f,.22f);
                GUI.DrawTexture(new Rect(l.Width*0.5f-spotSize*0.5f,l.Height*0.5f-spotSize*0.5f,spotSize,spotSize),
                    modalSpotlight,ScaleMode.StretchToFill);
                GUI.color=old;
            }
        }

        internal static void DrawBlurredHome(BurrowGame g,BurrowLayout l)
        {
            DrawBackdrop(l);
            if(Event.current.type!=EventType.Repaint)return;
            const float w=360, h=620, barH=74;
            float scale=Mathf.Min(l.Width/w,(l.Height-barH)/h);
            float colW=w*scale, colH=h*scale;
            float ox=(l.Width-colW)/2, oy=(l.Height-barH-colH)/2;
            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                bool full=g.EnergyFull;
                Rect pill=full?new(222,18,84,28):new(166,18,140,28);
                DrawBlurredBox(pill,g.OutOfEnergy?Hex("#5A1428"):Hex("#102754"),14,3.5f);
                DrawBlurredSprite(new Rect(315,16,32,32),tabGear,3.5f,0.85f);
                DrawBlurredSprite(new Rect(18,52,324,96),title,4.2f,0.88f);
                DrawBlurredSprite(new Rect(18,150,324,298),mascot,4.4f,0.90f);
                DrawBlurredSprite(new Rect(32,468,296,76),ctaPlay,4.0f,0.88f);
            }
            finally {GUI.matrix=prior;}
            float barY=l.Height-barH;
            float navW=Mathf.Clamp(l.Width,340f,460f);
            float navX=(l.Width-navW)*0.5f;
            float archRise=18f;
            if(l.Width>navW+2f)
                DrawBlurredBox(new Rect(0,barY+6,l.Width,barH-6),Hex("#0B2A6B"),0,3.5f);
            DrawBlurredSprite(new Rect(navX,barY-archRise,navW,barH+archRise),bottomBar,4.0f,0.88f);
            float tabW=navW/3f;
            for(int t=0;t<3;t++)
            {
                float cx=navX+t*tabW+tabW*0.5f;
                if(t==0)DrawBlurredSprite(new Rect(cx-17,barY+8,34,34),tabAlbum,3.5f,0.85f);
                else if(t==1)DrawBlurredSprite(new Rect(cx-25,barY-16,52,52),playTriangle,3.5f,0.85f);
                else DrawBlurredSprite(new Rect(cx-15,barY+10,30,30),tabGear,3.5f,0.85f);
            }
            DrawModalCurtain(l);
        }

        internal static void Draw(BurrowGame game,BurrowLayout l)
        {
            if(font==null)Init();
            font.font=Words.Display;
            bool home=game.HomeOpen && !game.SettingsOpen && !game.EnergyOpen;
            if(home)
            {
                DrawBackdrop(l);
                Home(game,l);
                return;
            }
            if(game.HomeOpen) DrawBlurredHome(game,l);
            const float w=360, h=500;
            float scale=Mathf.Min(l.Width/w,l.Height/h);
            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3((l.Width-w*scale)/2,(l.Height-h*scale)/2,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                if(game.EnergyOpen)
                {
                    bool offer=game.CanWatchRewardedAd;
                    Panel(game.OutOfEnergy?Words.OutOfEnergyTitle:Words.EnergyTitle,offer);
                    Energy(game,offer);
                }
                else
                {
                    Panel(game.SettingsOpen?Words.Settings:Words.Pause,game.SettingsOpen);
                    if(game.SettingsOpen)Settings(game);
                    else Pause(game);
                }
            }
            finally {GUI.matrix=prior;}
        }

        private static void Home(BurrowGame g,BurrowLayout l)
        {
            const float w=360, h=620, barH=74;
            float scale=Mathf.Min(l.Width/w,(l.Height-barH)/h);
            float colW=w*scale, colH=h*scale;
            float ox=(l.Width-colW)/2, oy=(l.Height-barH-colH)/2;

            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                // Top-right dark-navy capsule with centered 3D golden lightning bolt + silver 3D gear.
                bool full=g.EnergyFull;
                Rect pill=full?new(222,18,84,28):new(166,18,140,28);
                bool empty=g.OutOfEnergy;
                Box(pill,empty?Hex("#FF647C"):Hex("#5E86BC"),14);
                Box(Inset(pill,1.5f,1.5f),empty?Hex("#5A1428"):Hex("#102754"),12.5f);
                if(Event.current.type==EventType.Repaint)
                {
                    var meter=(g.Energy,g.MaxEnergy,full?null:g.EnergyTimerText);
                    if(homeMeter!=meter || meterLabel==null)
                    {
                        homeMeter=meter;
                        meterLabel=homeMeter.current+"/"+homeMeter.max+(full?"":" · "+homeMeter.timer);
                    }
                    DrawBoltLabel(pill,meterLabel,full?15:14,19f,4f,Color.white,Navy);
                }
                if(MenuKeys.Button(BurrowLayout.HomeEnergyHit(full))){g.OpenEnergy();return;}

                if(Event.current.type==EventType.Repaint && tabGear!=null)
                    GUI.DrawTexture(new Rect(315,16,32,32),tabGear);
                if(MenuKeys.Button(BurrowLayout.HomeGearHit)){g.OpenSettings();return;}

                // Arched sparkled PixelHunt title logo.
                if(Event.current.type==EventType.Repaint && title!=null)
                    GUI.DrawTexture(new Rect(18,52,324,96),title,ScaleMode.ScaleToFit);

                // Studio 3D Pixel Corgi on lush floating grassy island with ants (or live mosaic on level > 0).
                if(Event.current.type==EventType.Repaint && mascot!=null)
                    GUI.DrawTexture(new Rect(18,150,324,298),mascot,ScaleMode.ScaleToFit);

                // Gold-framed Emerald-Green primary CTA ("LEVEL X · PLAY").
                Rect ctaRect=new(32,468,296,76);
                if(Event.current.type==EventType.Repaint)
                {
                    bool ctaDown=Input.GetMouseButton(0) && ctaRect.Contains(Event.current.mousePosition);
                    Rect drawCta=ctaDown?new Rect(ctaRect.x,ctaRect.y+2.5f,ctaRect.width,ctaRect.height):ctaRect;
                    if(ctaPlay!=null)GUI.DrawTexture(drawCta,ctaPlay,ScaleMode.StretchToFill);
                    var action=(g.HomeLevel,g.HasStarted,Words.Language);
                    if(homeAction!=action || actionLabel==null)
                    {
                        homeAction=action;
                        actionLabel=(Words.Level(homeAction.level+1)+" · "+(homeAction.started?Words.Continue:Words.Play)).ToUpper();
                    }
                    Rect txtR=new(drawCta.x+16,drawCta.y+3,drawCta.width-32,drawCta.height-8);
                    StrokedText(txtR,actionLabel,22,Color.white,Hex("#0B4F1A"));
                }
                if(MenuKeys.Button(ctaRect)){g.PlayFromHome();return;}

                if(g.SaveFailed)Text(new(22,556,316,24),Words.GameNotSaved,15,Gold);
                else if(g.ArchivedCampaign && !g.HasStarted)
                {
                    Box(new(8,550,344,55),Hex("#102754"),12);
                    Text(new(12,553,336,23),Words.ArchiveNotice,15,Color.white);
                    Text(new(12,576,336,23),Words.NewCatalog,15,Gold);
                }
            }
            finally {GUI.matrix=prior;}

            // Anchored curved 3-Tab Bottom Bar (Album | Play | Settings).
            float barY=l.Height-barH;
            float navW=Mathf.Clamp(l.Width,340f,460f);
            float navX=(l.Width-navW)*0.5f;
            float archRise=18f;
            if(Event.current.type==EventType.Repaint)
            {
                if(l.Width>navW+2f)
                {
                    Box(new Rect(0,barY+6,l.Width,barH-6),Hex("#0B2A6B"),0);
                    Box(new Rect(0,barY+4,l.Width,2),Hex("#4FA6FF"),0);
                }
                if(bottomBar!=null)
                    GUI.DrawTexture(new Rect(navX,barY-archRise,navW,barH+archRise),bottomBar,ScaleMode.StretchToFill);
            }
            float tabW=navW/3f;
            for(int t=0;t<3;t++)
            {
                Rect tab=new(navX+t*tabW,barY-archRise,tabW,barH+archRise);
                if(Event.current.type==EventType.Repaint)
                {
                    if(t==0 && tabAlbum!=null)
                        GUI.DrawTexture(new Rect(tab.center.x-17,barY+8,34,34),tabAlbum);
                    else if(t==1 && playTriangle!=null)
                        GUI.DrawTexture(new Rect(tab.center.x-25,barY-16,52,52),playTriangle);
                    else if(t==2 && tabGear!=null)
                        GUI.DrawTexture(new Rect(tab.center.x-15,barY+10,30,30),tabGear);
                }
                string label=t==0?Words.Album:t==1?(g.HasStarted?Words.Continue:Words.Play):Words.Settings;
                Color capCol=t==1?Hex("#FFD946"):Hex("#DCEBFF");
                StrokedText(new Rect(tab.x+4,l.Height-25,tab.width-8,20),label,14,capCol,Hex("#071D4E"));
                if(MenuKeys.Button(tab))
                {
                    if(t==0)g.OpenCollection();
                    else if(t==1)g.PlayFromHome();
                    else g.OpenSettings();
                    return;
                }
            }
        }

        private static void StrokedText(Rect r,string caption,int size,Color fill,Color stroke)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Words.Fit(font,caption,size,r.width-4);
            font.normal.textColor=stroke;
            foreach(var d in StrokeOffsets)
                GUI.Label(new Rect(r.x+d.x,r.y+d.y,r.width,r.height),caption,font);
            font.normal.textColor=fill;
            GUI.Label(r,caption,font);
        }

        private static void Panel(string headerTitle,bool tall)
        {
            Rect cab=tall?new Rect(10,29,340,464):new Rect(10,58,340,406);
            Rect rib=tall?new Rect(66,7,228,56):new Rect(66,36,228,56);
            if(Event.current.type==EventType.Repaint)
            {
                if(modalCabinet!=null)GUI.DrawTexture(cab,modalCabinet,ScaleMode.StretchToFill);
                else Box(cab,Paper,26);
                if(modalRibbon!=null)GUI.DrawTexture(rib,modalRibbon,ScaleMode.StretchToFill);
            }
            StrokedText(new Rect(rib.x+16,rib.y+2,rib.width-32,rib.height-8),headerTitle.ToUpper(),22,Color.white,Navy);
        }

        private static bool CloseButton(Rect r)
        {
            bool down=r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            Rect d=down?new Rect(r.x,r.y+1.5f,r.width,r.height):r;
            if(Event.current.type==EventType.Repaint && closeBtn!=null)
                GUI.DrawTexture(d,closeBtn,ScaleMode.ScaleToFit);
            return MenuKeys.Button(r);
        }

        private static void Card(Rect r)
        {
            Box(r,CardEdge,14);
            Box(Inset(r,1.2f,1.2f),CardBg,12.8f);
        }

        private static void Pause(BurrowGame g)
        {
            if(CloseButton(new(310,48,40,40))){g.ResumePlay();return;}
            Text(new(40,100,280,26),Words.PictureName(g.LevelIndex)+"   ·   "+g.Progress+" / "+g.Total,18,Ink);
            Box(new(54,132,252,10),Hex("#C7DBF9"),5);
            if(g.Progress>0)Box(new(54,132,Mathf.Max(10,252f*g.Progress/g.Total),10),PlayGreen,5);
            if(Key(new(40,154,280,58),Words.Continue,EnamelKey.Emerald,22,Symbol.Play)){g.ResumePlay();return;}
            if(Key(new(40,223,280,58),Words.Settings,EnamelKey.Sapphire,21,Symbol.Settings)){g.OpenSettings();return;}
            if(Key(new(40,292,280,58),Words.Restart,EnamelKey.Sapphire,21,Symbol.Restart)){g.RequestRestart();return;}
            if(Key(new(40,361,280,58),Words.Home,EnamelKey.Amber,21,Symbol.Home))g.GoHome();
            Text(new(34,422,292,22),g.SaveFailed?Words.GameNotSaved:Words.StarNote(0),14,
                g.SaveFailed?Hex("#AE1836"):SubInk);
        }

        private static void DrawBoltLabel(Rect box,string label,int fontSize,float iconSize,float gap,Color fill,Color stroke)
        {
            if(Event.current.type!=EventType.Repaint)return;
            float tw=Words.Fit(font,label,fontSize,box.width-iconSize-gap-10f);
            int actual=font.fontSize;
            float startX=Mathf.Round(box.center.x-(iconSize+gap+tw)*.5f);
            if(boltIcon!=null)
                GUI.DrawTexture(new Rect(startX,Mathf.Round(box.center.y-iconSize*.5f),iconSize,iconSize),boltIcon);
            StrokedText(new Rect(startX+iconSize+gap-4f,box.y,tw+8f,box.height),label,actual,fill,stroke);
        }

        private static void Energy(BurrowGame g,bool tall)
        {
            bool empty=g.OutOfEnergy, full=g.EnergyFull;
            if(CloseButton(new(310,tall?19:48,40,40))){g.CloseEnergy();return;}
            float dy=tall?6f:20f;
            Rect meter=full?new(88,82+dy,184,54):new(88,76+dy,184,50);
            Box(meter,empty?Hex("#FF647C"):Hex("#5E86BC"),18);
            Box(Inset(meter,2f,2f),empty?Hex("#5A1428"):Hex("#102754"),16);
            DrawBoltLabel(meter,g.Energy+" / "+g.MaxEnergy,full?28:26,full?34f:31f,7f,Color.white,Navy);

            if(!full)
            {
                Rect timer=new(76,131+dy,208,24);
                Box(timer,PlayGreen,12);
                Box(Inset(timer,1.5f,1.5f),Hex("#0D2452"),10.5f);
                StrokedText(timer,Words.NextEnergy(g.EnergyTimerText),13,Hex("#FFE066"),Navy);
            }

            Rect card=full?new(40,156+dy,280,92):new(40,162+dy,280,92);
            Card(card);
            Text(new(54,card.y+7,252,24),empty?Words.FreeRetryPrompt:Words.EnergyReady,15,Ink);
            bool warn=empty && (g.SaveFailed || g.AdErrorNotice);
            NoteText(new(54,card.y+33,252,52),warn?(g.SaveFailed?Words.GameNotSaved:g.AdErrorText):Words.EnergyRule,13,warn?Hex("#C92A42"):SubInk);

            if(empty)
            {
                if(tall)
                {
                    if(Key(new(40,274,280,60),Words.FreeRetry,EnamelKey.Emerald,20,Symbol.Restart))
                    {
                        g.FreeRetry();
                        return;
                    }
                    if(Key(new(40,342,280,60),Words.WatchAdBtn,EnamelKey.Emerald,20,Symbol.Play))
                    {
                        g.StartRewardedAd();
                        return;
                    }
                    if(Key(new(40,410,280,54),Words.Back,EnamelKey.Amber,20,Symbol.Back))g.CloseEnergy();
                }
                else
                {
                    if(Key(new(40,286,280,58),Words.FreeRetry,EnamelKey.Emerald,20,Symbol.Restart))
                    {
                        g.FreeRetry();
                        return;
                    }
                    if(Key(new(40,354,280,56),Words.Back,EnamelKey.Amber,20,Symbol.Back))g.CloseEnergy();
                }
            }
            else
            {
                if(Key(new(40,330,280,62),Words.Back,EnamelKey.Amber,22,Symbol.Back))g.CloseEnergy();
            }
        }

        internal static void DrawAdOverlay(BurrowGame g,BurrowLayout l)
        {
            if(font==null)Init();
            font.font=Words.Display;
            Box(new(0,0,l.Width,l.Height),new Color(.02f,.06f,.16f,.22f),0);
            const float w=360, h=500;
            float scale=Mathf.Min(l.Width/w,l.Height/h);
            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3((l.Width-w*scale)/2,(l.Height-h*scale)/2,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                Rect card=new(24,137,312,226);
                Box(new(card.x,card.y+6,card.width,card.height),Navy,26);
                Box(card,GoldRim,24);
                Box(Inset(card,2.5f,2.5f),Gold,22);
                Box(Inset(card,6,6),DeepBlue,19);
                if(Event.current.type==EventType.Repaint && boltIcon!=null)
                    GUI.DrawTexture(new Rect(card.center.x-26,card.y+22,52,52),boltIcon);
                string status=g.AdIsPlaying
                    ? (g.MidgameBreak?Words.CommercialBreak:Words.AdPlaying)
                    : Words.AdWaiting;
                StrokedText(new Rect(card.x+16,card.y+82,card.width-32,34),status,21,Color.white,Navy);
                Rect bar=new(card.x+32,card.y+126,card.width-64,20);
                Box(bar,Navy,10);
                Box(Inset(bar,2,2),Hex("#071D4E"),8);
                float wMax=bar.width-4;
                float seg=wMax*.34f;
                float xOff=(g.ReducedMotion?.5f:Mathf.PingPong(Time.unscaledTime*1.3f,1f))*(wMax-seg);
                Box(new(bar.x+2+xOff,bar.y+2,seg,bar.height-4),PlayGreen,8);
                if(!g.MidgameBreak)
                {
                    Rect reward=new(card.x+24,card.y+156,card.width-48,38);
                    if(g.HintAdReward)StrokedText(reward,Words.Hint+" +"+BurrowGame.AdHintGrant,20,Gold,Navy);
                    else if(g.SpeedAdReward)StrokedText(reward,Words.SpeedBoost+" +"+BurrowGame.AdSpeedGrant,20,Gold,Navy);
                    else if(g.BonusSeatAdReward)StrokedText(reward,Words.BonusSlot+" +1",20,Gold,Navy);
                    else DrawBoltLabel(reward,"+2",20,24f,5f,Gold,Navy);
                }
            }
            finally {GUI.matrix=prior;}
        }

        private static void Settings(BurrowGame g)
        {
            if(CloseButton(new(310,19,40,40))){g.CloseSettings();return;}
            Card(SettingsLayout.Languages);
            LanguageKey(0,Words.Uzbek,"O‘zbekcha");
            LanguageKey(1,Words.English,"English");
            LanguageKey(2,Words.Russian,"Русский");

            Rect speed=SettingsLayout.Speed;
            Card(speed);
            Text(new(speed.x+6,speed.y,174,speed.height),Words.CurrentSpeed,19,Ink);
            Text(new(speed.xMax-94,speed.y,88,speed.height),g.EffectiveFast?"2×":"1×",23,SubInk);

            Volume(g,SettingsLayout.Music,true);
            Volume(g,SettingsLayout.Effects,false);

            Rect row=SettingsLayout.Motion;
            Card(row);
            Text(new(row.x+6,row.y,174,row.height),Words.Motion,19,Ink);
            float y=row.center.y;
            Rect track=new(row.xMax-84,y-16,68,32);
            Box(track,Navy,16);
            Box(Inset(track,2,2),g.ReducedMotion?PlayGreen:Hex("#86A3D4"),14);
            Rect knob=new(g.ReducedMotion?track.xMax-31:track.x+3,y-14f,28,28);
            Box(knob,GoldRim,14);
            Box(Inset(knob,1.2f,1.2f),Gold,12.8f);
            Box(Inset(knob,3f,3f),Paper,11f);
            if(g.ReducedMotion)TintedIcon(new(knob.center.x-8,knob.center.y-8,16,16),Symbol.Check,PlayGreen);
            if(MenuKeys.Button(row))g.ToggleMotion();

            Text(new(40,373,280,24),(g.SettingsFailed || Words.SaveFailed)?Words.SettingsError:Words.MuteTip,14,SubInk);
            if(Key(SettingsLayout.Back,Words.Back,EnamelKey.Amber,22,Symbol.Back))g.CloseSettings();
        }

        private static void LanguageKey(int index,string code,string name)
        {
            Rect hit=SettingsLayout.Language(index);
            bool active=Words.Language==code;
            Color face=active?EnamelKey.Sapphire:EnamelKey.Slate;
            Rect cap=EnamelKey.Draw(hit,face);
            Color stroke=EnamelKey.StrokeFor(face);
            Rect txtRect=Inset(cap,6f,0f);
            if(active)
            {
                TintedIcon(new(cap.x+6,cap.center.y-6.5f,13,13),Symbol.Check,Color.white);
                txtRect.xMin+=14f;
            }
            font.font=Words.Multilingual;
            StrokedText(txtRect,name,14,Color.white,stroke);
            font.font=Words.Display;
            if(MenuKeys.Button(hit))Words.Select(code);
        }

        private static void Volume(BurrowGame g,Rect row,bool music)
        {
            int level=music?g.MusicLevel:g.EffectsLevel;
            Card(row);
            Rect minus=SettingsLayout.Minus(row);
            Text(new(row.x+4,row.y,minus.x-row.x-8,row.height),music?Words.Music:Words.Effects,19,Ink);
            if(SoundKey(minus,"-",EnamelKey.Slate,24))g.SetSound(music,-1);
            Rect toggle=SettingsLayout.Volume(row);
            var tint=level>0?EnamelKey.Sapphire:EnamelKey.Slate;
            var cap=EnamelKey.Draw(toggle,tint);
            if(Event.current.type==EventType.Repaint)
            {
                float x=cap.x+9,cy=cap.center.y;
                Box(new(x,cy-3,4,6),Color.white,1);
                for(int i=0;i<5;i++)Box(new(x+3+i,cy-3-i,1.3f,6+2*i),Color.white,0);
                if(level>0)Box(new(x+10,cy-4,2,8),Color.white,1);
                else Box(new(x-1,cy-1,14,2),Hex("#FC5F73"),1);
                StrokedText(new(cap.x+23,cap.y,cap.width-31,cap.height),level>0?(25*level)+"%":Words.Off,15,Color.white,EnamelKey.StrokeFor(tint));
            }
            if(MenuKeys.Button(toggle))g.SetSound(music,0);
            if(SoundKey(SettingsLayout.Plus(row),"+",EnamelKey.Slate,24))g.SetSound(music,1);
        }

        private static bool SoundKey(Rect r,string caption,Color color,int size)
        {
            Rect cap=EnamelKey.Draw(r,color);
            StrokedText(Inset(cap,8f,0f),caption,size,Color.white,EnamelKey.StrokeFor(color));
            return MenuKeys.Button(r);
        }

        private static bool Key(Rect r,string caption,Color color,int size,Symbol symbol)
        {
            Rect cap=EnamelKey.Draw(r,color);
            if(Event.current.type==EventType.Repaint)
            {
                Color stroke=EnamelKey.StrokeFor(color);
                float icon=size*1.05f, gap=size*.34f;
                float width=Words.Fit(font,caption,size,cap.width-icon-gap-34f);
                size=font.fontSize;
                float x=cap.center.x-(width+icon+gap)*.5f;
                TintedIcon(new(x,cap.center.y-icon*.5f+1.4f,icon,icon),symbol,stroke);
                TintedIcon(new(x,cap.center.y-icon*.5f,icon,icon),symbol,Color.white);
                StrokedText(new(x+icon+gap-2,cap.y,width+6,cap.height),caption,size,Color.white,stroke);
            }
            return MenuKeys.Button(r);
        }

        private static void TintedIcon(Rect r,Symbol symbol,Color tint)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var old=GUI.color;
            GUI.color=tint;
            GUI.DrawTextureWithTexCoords(r,icons,new Rect(((int)symbol+.01f)/7,.01f,.98f/7,.98f));
            GUI.color=old;
        }

        private static void Text(Rect r,string caption,int size,Color color)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Words.Fit(font,caption,size,r.width-4);
            font.normal.textColor=color;
            GUI.Label(r,caption,font);
        }

        private static void NoteText(Rect r,string caption,int size,Color color)
        {
            if(Event.current.type!=EventType.Repaint)return;
            bool prevWrap=font.wordWrap;
            font.fontSize=size;
            font.wordWrap=true;
            while(font.fontSize>11 && Words.WrappedHeight(font,caption,r.width-4)>r.height)
                font.fontSize--;
            font.normal.textColor=color;
            GUI.Label(r,caption,font);
            font.wordWrap=prevWrap;
        }

        private static Rect Inset(Rect r,float x,float y)=>new(r.x+x,r.y+y,r.width-2*x,r.height-2*y);

        private static void Box(Rect r,Color color,float radius)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                QualitySettings.activeColorSpace==ColorSpace.Linear?color.linear:color,0,radius);
        }
    }
}
