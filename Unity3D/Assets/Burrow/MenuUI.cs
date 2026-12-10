using UnityEngine;

namespace MosaicBurrow
{
    // All hit targets use the same design coordinates as their enamel faces.
    internal static class MenuUI
    {
        private static Color Hex(string s) { ColorUtility.TryParseHtmlString(s,out var c); return c; }
        private static readonly Color Ink=Hex("#102961"), SubInk=Hex("#3B5C9B"), Paper=Hex("#F9FCFF"),
            Navy=Hex("#09245E"), DeepBlue=Hex("#103B96"), Cobalt=Hex("#1D67E4"), Sky=Hex("#2684FF"),
            Gold=Hex("#FFC82C"), GoldRim=Hex("#9E5E06"), PlayGreen=Hex("#28C848"), MutedSlate=Hex("#6C89BC"),
            CardBg=Hex("#D5E6FE"), CardEdge=Hex("#B2CCF3"), Shade=new Color(.03f,.09f,.25f,.42f);
        private static Texture2D backdrop, vignette, mascot, title, icons,
            bottomBar, playTriangle, tabAlbum, tabGear, boltIcon, ctaPlay,
            modalCabinet, modalRibbon, closeBtn;
        private static GUIStyle font;
        private static readonly Vector2[] StrokeOffsets={new(-1,0),new(1,0),new(0,-1),new(0,1),new(0,1.6f)};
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
            Box(screen,Hex("#354D6E"),0);
            if(backdrop!=null)
                GUI.DrawTextureWithTexCoords(screen,backdrop,new Rect(0,0,l.Width/270f,l.Height/270f));
            if(vignette!=null)
                GUI.DrawTexture(screen,vignette,ScaleMode.StretchToFill);
        }

        internal static void Draw(BurrowGame game,BurrowLayout l)
        {
            if(font==null)Init();
            font.font=Words.Display;
            DrawBackdrop(l);
            bool home=game.HomeOpen && !game.SettingsOpen && !game.EnergyOpen;
            if(home)
            {
                Home(game,l);
                return;
            }
            Box(new(0,0,l.Width,l.Height),new Color(.05f,.09f,.16f,.40f),0);
            const float w=360, h=500;
            float scale=Mathf.Min(l.Width/w,l.Height/h);
            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3((l.Width-w*scale)/2,(l.Height-h*scale)/2,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                if(game.EnergyOpen)
                {
                    Panel(game.OutOfEnergy?Words.OutOfEnergyTitle:Words.EnergyTitle,game.OutOfEnergy && game.CanWatchRewardedAd);
                    Energy(game);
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
                Rect pill=new(222,18,84,28);
                bool empty=g.OutOfEnergy;
                Box(pill,empty?Hex("#FF647C"):Hex("#5E86BC"),14);
                Box(Inset(pill,1.5f,1.5f),empty?Hex("#5A1428"):Hex("#102754"),12.5f);
                DrawBoltLabel(pill,g.Energy+"/"+g.MaxEnergy,15,19f,4f,Color.white,Navy);
                if(MenuKeys.Button(pill)){g.OpenEnergy();return;}

                Rect gearHit=new(313,14,36,36);
                if(Event.current.type==EventType.Repaint && tabGear!=null)
                    GUI.DrawTexture(new Rect(gearHit.x+2,gearHit.y+2,32,32),tabGear);
                if(MenuKeys.Button(gearHit)){g.OpenSettings();return;}

                // Arched sparkled PixelHunt title logo.
                if(Event.current.type==EventType.Repaint && title!=null)
                    GUI.DrawTexture(new Rect(18,52,324,96),title,ScaleMode.ScaleToFit);

                // Studio 3D Pixel Corgi on lush floating grassy island with ants (or live mosaic on level > 0).
                if(Event.current.type==EventType.Repaint && mascot!=null)
                    GUI.DrawTexture(new Rect(18,150,324,298),mascot,ScaleMode.ScaleToFit);

                int index=g.HomeLevel;

                // Gold-framed Emerald-Green primary CTA ("LEVEL X · PLAY").
                Rect ctaRect=new(32,468,296,76);
                bool ctaDown=(Event.current.type==EventType.MouseDown || Input.GetMouseButton(0)) && ctaRect.Contains(Event.current.mousePosition);
                Rect drawCta=ctaDown?new Rect(ctaRect.x,ctaRect.y+2.5f,ctaRect.width,ctaRect.height):ctaRect;
                if(Event.current.type==EventType.Repaint && ctaPlay!=null)
                    GUI.DrawTexture(drawCta,ctaPlay,ScaleMode.StretchToFill);
                string playText=(Words.Level(index+1)+" · "+(g.HasStarted?Words.Continue:Words.Play)).ToUpper();
                Rect txtR=new(drawCta.x+16,drawCta.y+3,drawCta.width-32,drawCta.height-8);
                StrokedText(txtR,playText,22,Color.white,Hex("#0B4F1A"));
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
                string label=t==0?Words.Album:t==1?Words.Play:Words.Settings;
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
            foreach(var d in StrokeOffsets)
            {
                font.normal.textColor=stroke;
                GUI.Label(new Rect(r.x+d.x,r.y+d.y,r.width,r.height),caption,font);
            }
            font.normal.textColor=fill;
            GUI.Label(r,caption,font);
        }

        private static void Panel(string headerTitle,bool settings)
        {
            Rect cab=settings?new Rect(10,24,340,464):new Rect(10,38,340,426);
            Rect rib=settings?new Rect(66,2,228,56):new Rect(66,16,228,56);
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
            if(CloseButton(new(310,28,40,40))){g.ResumePlay();return;}
            Text(new(40,82,280,26),Words.PictureName(g.LevelIndex)+"   ·   "+g.Progress+" / "+g.Total,18,Ink);
            Box(new(54,114,252,10),Hex("#C7DBF9"),5);
            if(g.Progress>0)Box(new(54,114,Mathf.Max(10,252f*g.Progress/g.Total),10),PlayGreen,5);
            if(Key(new(40,136,280,58),Words.Continue,PlayGreen,24,Symbol.Play)){g.ResumePlay();return;}
            if(Key(new(40,206,280,58),Words.Settings,Cobalt,22,Symbol.Settings)){g.OpenSettings();return;}
            if(Key(new(40,276,280,58),Words.Restart,Sky,22,Symbol.Restart)){g.RequestRestart();return;}
            if(Key(new(40,346,280,58),Words.Home,Gold,22,Symbol.Home))g.GoHome();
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

        private static void Energy(BurrowGame g)
        {
            if(CloseButton(new(310,28,40,40))){g.CloseEnergy();return;}
            bool empty=g.OutOfEnergy;
            Rect meter=new(88,82,184,54);
            Box(meter,empty?Hex("#FF647C"):Hex("#5E86BC"),18);
            Box(Inset(meter,2f,2f),empty?Hex("#5A1428"):Hex("#102754"),16);
            DrawBoltLabel(meter,g.Energy+" / "+g.MaxEnergy,28,34f,7f,Color.white,Navy);

            Card(new(40,156,280,86));
            Text(new(54,163,252,26),empty?Words.FreeRetryPrompt:Words.EnergyReady,15,Ink);
            NoteText(new(54,191,252,42),empty && g.AdErrorNotice?Words.AdFailed:Words.EnergyRule,13,empty && g.AdErrorNotice?Hex("#C92A42"):SubInk);

            if(empty)
            {
                if(Key(new(40,270,280,60),Words.FreeRetry,PlayGreen,21,Symbol.Restart))
                {
                    g.FreeRetry();
                    return;
                }
                bool offerAd=g.CanWatchRewardedAd;
                if(offerAd && Key(new(40,338,280,60),Words.WatchAdBtn,PlayGreen,21,Symbol.Play))
                {
                    g.StartRewardedAd();
                    return;
                }
                if(Key(new(40,offerAd?406:338,280,54),Words.Back,Gold,21,Symbol.Back))g.CloseEnergy();
            }
            else
            {
                if(Key(new(40,318,280,62),Words.Back,Gold,23,Symbol.Back))g.CloseEnergy();
            }
        }

        internal static void DrawAdOverlay(BurrowGame g,BurrowLayout l)
        {
            if(font==null)Init();
            font.font=Words.Display;
            Box(new(0,0,l.Width,l.Height),new Color(.02f,.07f,.22f,.78f),0);
            const float w=360, h=500;
            float scale=Mathf.Min(l.Width/w,l.Height/h);
            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3((l.Width-w*scale)/2,(l.Height-h*scale)/2,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                Rect card=new(24,136,312,226);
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
                    if(g.HintAdReward)StrokedText(new Rect(card.x+24,card.y+156,card.width-48,38),Words.Hint+" +"+BurrowGame.AdHintGrant,20,Gold,Navy);
                    else DrawBoltLabel(new Rect(card.x+24,card.y+156,card.width-48,38),"+2",20,24f,5f,Gold,Navy);
                }
            }
            finally {GUI.matrix=prior;}
        }

        private static void Settings(BurrowGame g)
        {
            if(CloseButton(new(310,14,40,40))){g.CloseSettings();return;}
            Card(new(28,66,304,58));
            LanguageKey(34,Words.Uzbek,"O‘zbekcha");
            LanguageKey(133,Words.English,"English");
            LanguageKey(232,Words.Russian,"Русский");

            Card(new(28,130,304,56));
            Text(new(38,130,96,56),Words.Speed,19,Ink);
            if(Speed(new(140,135,86,46),"1×",!g.Fast) && g.Fast)g.ToggleSpeed();
            if(Speed(new(236,135,86,46),"2×",g.Fast) && !g.Fast)g.ToggleSpeed();

            Volume(g,192,true);
            Volume(g,254,false);

            Rect row=new(28,316,304,52);
            Card(row);
            Text(new(40,row.y,190,row.height),Words.Motion,19,Ink);
            float y=row.center.y;
            Box(new(246,y-16,68,32),Navy,16);
            Box(new(248,y-14,64,28),g.ReducedMotion?PlayGreen:Hex("#86A3D4"),14);
            Rect knob=EnamelKey.Draw(new(g.ReducedMotion?282:249,y-14.5f,29,29),Paper,default,false,false);
            if(g.ReducedMotion)TintedIcon(new(knob.center.x-8,knob.center.y-8,16,16),Symbol.Check,PlayGreen);
            if(MenuKeys.Button(row))g.ToggleMotion();

            Text(new(40,373,280,24),(g.SettingsFailed || Words.SaveFailed)?Words.SettingsError:Words.MuteTip,14,SubInk);
            if(Key(new(42,402,276,58),Words.Back,Gold,23,Symbol.Back))g.CloseSettings();
        }

        private static void LanguageKey(float x,string code,string name)
        {
            Rect hit=new(x,71,94,48);
            bool active=Words.Language==code;
            Rect cap=EnamelKey.Draw(hit,active?Sky:Paper);
            if(active)
            {
                TintedIcon(new(cap.x+6,cap.center.y-7,14,14),Symbol.Check,Color.white);
                cap.xMin+=16;
            }
            font.font=Words.Multilingual;
            Stamp(cap,name,15,active);
            font.font=Words.Display;
            if(MenuKeys.Button(hit))Words.Select(code);
        }

        private static void Volume(BurrowGame g,float y,bool music)
        {
            int level=music?g.MusicLevel:g.EffectsLevel;
            Card(new(28,y,304,56));
            Text(new(38,y,96,56),music?Words.Music:Words.Effects,19,Ink);
            if(SoundKey(new(140,y+5,48,46),"-",Paper,26))g.SetSound(music,-1);
            if(SoundKey(new(194,y+5,76,46),level>0?(25*level)+"%":Words.Off,
                level>0?Sky:MutedSlate,18))g.SetSound(music,0);
            if(SoundKey(new(276,y+5,46,46),"+",Paper,26))g.SetSound(music,1);
        }

        private static bool SoundKey(Rect r,string caption,Color color,int size)
        {
            Rect cap=EnamelKey.Draw(r,color);
            bool light=color==Sky || color==MutedSlate;
            Stamp(cap,caption,size,light);
            return MenuKeys.Button(r);
        }

        private static bool Speed(Rect r,string caption,bool active)
        {
            Rect cap=EnamelKey.Draw(r,active?PlayGreen:Paper);
            if(active)TintedIcon(new(cap.x+10,cap.center.y-9,18,18),Symbol.Check,Color.white);
            Stamp(new(cap.x+(active?8:0),cap.y,cap.width,cap.height),caption,22,active);
            return MenuKeys.Button(r);
        }

        private static bool Key(Rect r,string caption,Color color,int size,Symbol symbol)
        {
            bool darkBg=color==PlayGreen || color==Cobalt || color==Sky;
            Rect cap=EnamelKey.Draw(r,color);
            if(Event.current.type==EventType.Repaint)
            {
                float icon=size*1.09f, gap=size*.37f;
                float width=Words.Fit(font,caption,size,cap.width-icon-gap-16);
                size=font.fontSize;
                float x=r.center.x-(width+icon+gap)*.5f;
                TintedIcon(new(x,cap.center.y-icon*.5f,icon,icon),symbol,darkBg?Color.white:Ink);
                Stamp(new(x+icon+gap-2,cap.y,width+4,cap.height),caption,size,darkBg);
            }
            return MenuKeys.Button(r);
        }

        private static void Stamp(Rect r,string caption,int size,bool lightText=false)
        {
            r.y+=1.2f;
            Text(r,caption,size,lightText?Navy:new Color(1,1,1,.6f));
            r.y-=1.2f;
            Text(r,caption,size,lightText?Color.white:Ink);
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
            if(font.CalcSize(new GUIContent(caption)).x>r.width-4)
            {
                font.wordWrap=true;
                while(font.fontSize>11 && font.CalcHeight(new GUIContent(caption),r.width-4)>r.height)
                    font.fontSize--;
            }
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
