using UnityEngine;

namespace MosaicBurrow
{
    // All hit targets use the same design coordinates as their enamel faces.
    internal static class MenuUI
    {
        private static Color Hex(string s) { ColorUtility.TryParseHtmlString(s,out var c); return c; }
        private static readonly Color Ink=Hex("#48283B"), Cocoa=Hex("#73452B"), Paper=Hex("#FFF4D8"),
            Aqua=Hex("#40E3C7"), Honey=Hex("#FFBC20"), Lilac=Hex("#C6A1FA"), Sky=Hex("#76D9FF"),
            Shade=new Color(.29f,.13f,.07f,.19f);
        private static Texture2D wood, mascot, title, icons;
        private static GUIStyle font;
        private enum Symbol { Play, Album, Settings, Restart, Home, Back, Check }

        private static void Init()
        {
            wood=Resources.Load<Texture2D>("Maple");
            mascot=Resources.Load<Texture2D>("MenuDiorama");
            title=Resources.Load<Texture2D>("MenuTitle");
            icons=Resources.Load<Texture2D>("MenuIcons");
            font=new GUIStyle { font=Words.Display,
                alignment=TextAnchor.MiddleCenter, clipping=TextClipping.Clip };
        }

        internal static void Draw(BurrowGame game,BurrowLayout l)
        {
            if(font==null)Init();
            font.font=Words.Display;
            bool home=game.HomeOpen && !game.SettingsOpen;
            bool wide=home && l.Width>=1.32f*l.Height;
            float w=wide?780:360, h=home&&!wide?620:460;
            float scale=Mathf.Min(l.Width/w,l.Height/h);
            if(Event.current.type==EventType.Repaint)
            {
                Rect screen=new(0,0,l.Width,l.Height);
                Box(screen,Hex("#F4D5A9"),0);
                if(wood!=null)GUI.DrawTextureWithTexCoords(screen,wood,new Rect(0,0,1,l.Height/l.Width));
            }
            var prior=GUI.matrix;
            GUI.matrix=prior*Matrix4x4.TRS(new Vector3((l.Width-w*scale)/2,(l.Height-h*scale)/2,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                if(home)Home(game,wide);
                else
                {
                    Panel(game.SettingsOpen);
                    if(game.SettingsOpen)Settings(game);
                    else Pause(game);
                }
            }
            finally {GUI.matrix=prior;}
        }

        private static void Home(BurrowGame g,bool wide)
        {
            float x=wide?579:180, y=wide?273:458;
            if(Event.current.type==EventType.Repaint)
            {
                GUI.DrawTexture(new Rect(x-154,wide?85:36,308,81),title,ScaleMode.ScaleToFit);
                GUI.DrawTexture(wide?new Rect(1,64,404,325):new Rect(0,111,360,274),mascot,ScaleMode.ScaleToFit);
            }
            int index=g.HomeLevel;
            string caption=Words.Picture(index+1)+"  ·  "+Words.PictureName(index);
            Box(new Rect(x-123,y-80,246,35),new Color(1,.97f,.85f,.83f),17);
            Text(new Rect(x-121,y-81,242,35),caption,20,Cocoa);
            if(Key(new Rect(x-151,y-35,302,71),g.HasStarted?Words.Continue:Words.Play,Honey,31,Symbol.Play))
            { g.PlayFromHome(); return; }
            if(Key(new Rect(x-151,y+53,144,60),Words.Album,Sky,21,Symbol.Album))
            { g.OpenCollection(); return; }
            if(Key(new Rect(x+7,y+53,144,60),Words.Settings,Lilac,19,Symbol.Settings))
            { g.OpenSettings(); return; }
            if(g.SaveFailed)Text(new Rect(x-158,y+118,316,25),Words.GameNotSaved,16,Ink);
        }

        private static void Panel(bool settings)
        {
            float extra=settings?16:0;
            Box(new Rect(13,26-extra,334,417+extra),Shade,30);
            Box(new Rect(13,18-extra,334,419+extra),Cocoa,30);
            Box(new Rect(15,20-extra,330,412+extra),Hex("#DB995A"),28);
            Box(new Rect(16,20-extra,328,407+extra),Color.white,27);
            Box(new Rect(18,24-extra,324,401+extra),Paper,25);
            foreach(float x in Corners)
            {
                Box(new Rect(x,41-extra,9,9),Hex("#C99662"),4.5f);
                Box(new Rect(x+1,43-extra,7,7),Hex("#EACA99"),3.5f);
            }
        }
        private static readonly float[] Corners={37,314};

        private static void Pause(BurrowGame g)
        {
            Text(new Rect(32,29,296,48),Words.Pause,35,Ink);
            Text(new Rect(28,75,304,28),Words.PictureName(g.LevelIndex)+"   ·   "+g.Progress+" / "+g.Total,18,Cocoa);
            Box(new Rect(57,107,246,6),Hex("#E2BE90"),3);
            if(g.Progress>0)Box(new Rect(57,107,Mathf.Max(6,246f*g.Progress/g.Total),6),Hex("#159F99"),3);
            if(Key(new Rect(40,128,280,58),Words.Continue,Honey,25,Symbol.Play)){g.ResumePlay();return;}
            if(Key(new Rect(40,197,280,58),Words.Settings,Lilac,22,Symbol.Settings)){g.OpenSettings();return;}
            if(Key(new Rect(40,266,280,58),Words.Restart,Sky,22,Symbol.Restart)){g.RequestRestart();return;}
            if(Key(new Rect(40,335,280,58),Words.Home,Paper,22,Symbol.Home))g.GoHome();
        }

        private static void Settings(BurrowGame g)
        {
            Text(new Rect(40,8,280,39),Words.Settings,27,Ink);
            LanguageKey(35,Words.Uzbek,"O‘zbekcha");
            LanguageKey(134,Words.English,"English");
            LanguageKey(233,Words.Russian,"Русский");
            Text(new Rect(32,101,96,49),Words.Speed,20,Ink);
            if(Speed(new Rect(134,101,90,49),"1×",!g.Fast) && g.Fast)g.ToggleSpeed();
            if(Speed(new Rect(234,101,90,49),"2×",g.Fast) && !g.Fast)g.ToggleSpeed();
            Volume(g,153,true);
            Volume(g,209,false);
            Rect row=new(35,266,289,52);
            Rect cap=EnamelKey.Draw(row,Hex("#FFE1AB"));
            Stamp(new Rect(41,cap.y,198,cap.height),Words.Motion,20);
            float y=cap.center.y;
            Box(new Rect(245,y-15,66,30),Ink,15);
            Box(new Rect(247,y-13,62,26),g.ReducedMotion?Aqua:Hex("#A48C7C"),13);
            Rect knob=EnamelKey.Draw(new Rect(g.ReducedMotion?279:248,y-14,30,29),Paper,default,false,false);
            if(g.ReducedMotion)Icon(new Rect(knob.center.x-8,knob.center.y-8,16,16),Symbol.Check);
            if(MenuKeys.Button(row))g.ToggleMotion();
            Text(new Rect(23,320,314,29),(g.SettingsFailed || Words.SaveFailed)?Words.SettingsError:Words.MuteTip,15,Cocoa);
            if(Key(new Rect(40,352,280,58),Words.Back,Honey,24,Symbol.Back))g.CloseSettings();
        }

        private static void LanguageKey(float x,string code,string name)
        {
            // Each choice stays readable in its own script before switching.
            Rect hit=new(x,48,91,49);
            bool active=Words.Language==code;
            Rect cap=EnamelKey.Draw(hit,active?Aqua:Paper);
            if(active)
            {
                Icon(new Rect(cap.x+5,cap.center.y-7,14,14),Symbol.Check);
                cap.xMin+=16;
            }
            font.font=Words.Multilingual;
            Stamp(cap,name,16);
            font.font=Words.Display;
            if(MenuKeys.Button(hit))Words.Select(code);
        }

        private static void Volume(BurrowGame g,float y,bool music)
        {
            int level=music?g.MusicLevel:g.EffectsLevel;
            Text(new Rect(32,y,96,52),music?Words.Music:Words.Effects,20,Ink);
            if(SoundKey(new Rect(134,y,52,52),"-",Paper,29))g.SetSound(music,-1);
            if(SoundKey(new Rect(191,y,76,52),level>0?(25*level)+"%":Words.Off,
                level>0?Aqua:Lilac,19))g.SetSound(music,0);
            if(SoundKey(new Rect(272,y,52,52),"+",Paper,28))g.SetSound(music,1);
        }

        private static bool SoundKey(Rect r,string caption,Color color,int size)
        {
            Rect cap=EnamelKey.Draw(r,color);
            Stamp(cap,caption,size);
            return MenuKeys.Button(r);
        }

        private static bool Speed(Rect r,string caption,bool active)
        {
            Rect cap=EnamelKey.Draw(r,active?Aqua:Paper);
            if(active)Icon(new Rect(cap.x+10,cap.center.y-9,18,18),Symbol.Check);
            Stamp(new Rect(cap.x+(active?8:0),cap.y,cap.width,cap.height),caption,23);
            return MenuKeys.Button(r);
        }

        private static bool Key(Rect r,string caption,Color color,int size,Symbol symbol)
        {
            Rect cap=EnamelKey.Draw(r,color);
            if(Event.current.type==EventType.Repaint)
            {
                float icon=size*1.09f, gap=size*.37f;
                float width=Words.Fit(font,caption,size,cap.width-icon-gap-16);
                size=font.fontSize;
                float x=r.center.x-(width+icon+gap)*.5f;
                Icon(new Rect(x,cap.center.y-icon*.5f,icon,icon),symbol);
                Stamp(new Rect(x+icon+gap-2,cap.y,width+4,cap.height),caption,size);
            }
            return MenuKeys.Button(r);
        }

        private static void Stamp(Rect r,string caption,int size)
        {
            r.y+=1.2f;
            Text(r,caption,size,new Color(1,1,.9f,.57f));
            r.y-=1.2f;
            Text(r,caption,size,Ink);
        }

        private static void Icon(Rect r,Symbol symbol)
        {
            if(Event.current.type==EventType.Repaint)
                GUI.DrawTextureWithTexCoords(r,icons,new Rect(((int)symbol+.01f)/7,.01f,.98f/7,.98f));
        }

        private static void Text(Rect r,string caption,int size,Color color)
        {
            if(Event.current.type!=EventType.Repaint)return;
            Words.Fit(font,caption,size,r.width-4);
            font.normal.textColor=color;
            GUI.Label(r,caption,font);
        }

        private static void Box(Rect r,Color color,float radius)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                QualitySettings.activeColorSpace==ColorSpace.Linear?color.linear:color,0,radius);
        }
    }
}
