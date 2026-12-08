using UnityEngine;

namespace MosaicBurrow
{
    // The album reads the original patterns, independently of removed or travelling beads.
    internal static class PostcardUI
    {
        private static readonly Color Ink = Hex("#49364A"), Cocoa = Hex("#80503C"),
            Paper = Hex("#FFF8E7"), Border = Hex("#CF996B"), Gold = Hex("#FFC559"),
            Aqua = Hex("#84DDE0"), Coral = Hex("#EF686F"), Plum = Hex("#7D688E"),
            Light = Hex("#FFFFF7"), Shadow = new Color(.28f,.15f,.15f,.23f);
        private static GUIStyle title, body;
        private static Texture2D wood, padlock, sheen;
        private static Texture2D[] pictures;
        private static int selected = -1;
        internal static bool DetailOpen => selected>=0;
        internal static void Back(BurrowGame game)
        {
            if(DetailOpen)selected=-1;
            else game.CloseCollection();
        }

        private static Color Hex(string code)
        {
            ColorUtility.TryParseHtmlString(code, out var c);
            return c;
        }

        private static void Init()
        {
            title = new GUIStyle { clipping = TextClipping.Clip };
            body = new GUIStyle {
                fontStyle = FontStyle.Bold, clipping = TextClipping.Clip };
            wood = Resources.Load<Texture2D>("Maple");
            padlock = Resources.Load<Texture2D>("TrayArt/lock");
            pictures = new Texture2D[LevelCatalog.All.Length];
        }

        internal static void Draw(BurrowGame game, BurrowLayout layout)
        {
            if (title == null) Init();
            title.font=Words.Display;
            Words.Body(body);
            Rect viewport = new Rect(0, 0, layout.Width, layout.Height);
            if (Event.current.type == EventType.Repaint)
            {
                Box(viewport, Hex("#F4D5A9"));
                if (wood != null)
                    GUI.DrawTextureWithTexCoords(viewport, wood, new Rect(0,0,1,layout.Height/layout.Width));
            }

            // Same logical postcard size for a phone, an embedded desktop window, and a high-DPI canvas.
            float scale = Mathf.Min(layout.Width / 360f, layout.Height / 680f);
            Matrix4x4 prior = GUI.matrix;
            GUI.matrix = prior * Matrix4x4.TRS(new Vector3((layout.Width - 360*scale)/2,
                (layout.Height - 680*scale)/2, 0), Quaternion.identity, new Vector3(scale,scale,1));
            try
            {
                int count = 0;
                for (int i=0; i<LevelCatalog.All.Length; i++) if (game.Collected(i)) count++;
                if(game.CollectionOpen)
                    Text(new Rect(19,7,140,32), Application.productName, 22, Ink, TextAnchor.MiddleLeft);
                Text(new Rect(159,9,181,29), Words.Postcards(count,LevelCatalog.All.Length), 14, Cocoa,
                    TextAnchor.MiddleRight, true);
                if (game.CollectionOpen)
                {
                    if (selected >= 0 && selected < LevelCatalog.All.Length && game.Collected(selected))
                        Detail(game, selected);
                    else
                        Album(game, count);
                }
                else
                {
                    selected = -1;
                    Complete(game, count);
                }
                if (game.SaveFailed)
                    Text(new Rect(5,641,350,25), Words.DeviceError, 14, Ink, TextAnchor.MiddleCenter, true);
            }
            finally { GUI.matrix = prior; }
        }

        private static void Complete(BurrowGame game, int count)
        {
            bool last = game.NextMissing < 0;
            Heading(count == LevelCatalog.All.Length ? Words.AlbumFull : Words.Complete,
                Words.Added);
            LargeCard(game.LevelIndex, game.PostcardSweep);
            if (Button(new Rect(32,512,296,53), last ? Words.OpenAlbum : Words.Next, Aqua, 23))
            {
                if (last) game.OpenCollection();
                else game.NextPicture();
                return;
            }
            if (!last && Button(new Rect(21,578,150,48), Words.Collection, Gold, 18))
            {
                game.OpenCollection();
                return;
            }
            if (Button(last ? new Rect(70,578,220,48) : new Rect(189,578,150,48), Words.Replay, Paper, 18))
            {
                game.ResetBoard();
                return;
            }
            if (Button(new Rect(14,4,144,44), Words.Home, Paper, 18))game.GoHome();
        }

        private static void Heading(string main, string sub)
        {
            Text(new Rect(5,48,350,39), main, 31, Ink);
            Text(new Rect(5,88,350,24), sub, 14, Cocoa, TextAnchor.MiddleCenter, true);
        }

        private static void Album(BurrowGame game, int count)
        {
            Heading(Words.Collection, count == 0 ? Words.EmptyAlbum : Words.ViewCard);
            for (int i=0; i<LevelCatalog.All.Length; i++)
            {
                bool single = i==LevelCatalog.All.Length-1 && i%2==0;
                Rect r = new Rect(single ? 107 : 26+(i%2)*162, 119+(i/2)*110, 146, 101);
                if (game.Collected(i))
                {
                    Rect cap=EnamelKey.Draw(r,Paper);
                    Picture(i, new Rect(cap.x+10,cap.y+7,cap.width-20,57));
                    Text(new Rect(cap.x+3,cap.y+66,cap.width-6,23), Words.PictureName(i), 17, Ink);
                    if (MenuKeys.Button(r)) selected=i;
                }
                else if (game.CanStartPicture(i))
                {
                    Frame(r);
                    Text(new Rect(r.x,r.y+10,r.width,18), Words.Picture(i+1), 13, Cocoa);
                    Text(new Rect(r.x+3,r.y+27,r.width-6,19), Words.PictureName(i), 17, Ink);
                    if (Button(new Rect(r.x+12,r.y+49,r.width-24,44),Words.Play,Aqua,18))
                    {
                        game.StartPicture(i);
                        return;
                    }
                }
                else
                {
                    Box(r, Border, 11);
                    Box(new Rect(r.x+1,r.y+3,r.width-2,r.height-4), Hex("#E7C69F"), 10);
                    Box(new Rect(r.center.x-23,r.center.y-39,46,46), Hex("#F6DAB3"), 23);
                    if (Event.current.type == EventType.Repaint && padlock != null)
                        GUI.DrawTexture(new Rect(r.center.x-13,r.center.y-32,26,31),padlock);
                    Text(new Rect(r.x,r.center.y+14,r.width,24), Words.Picture(i+1), 18, Cocoa);
                }
            }
            if (Button(new Rect(47,573,266,54), Words.Back, Aqua, 22)) { selected=-1; game.CloseCollection(); }
        }

        private static void Detail(BurrowGame game, int index)
        {
            Heading(Words.Collection, Words.Picture(index+1));
            LargeCard(index);
            if (game.CanStartPicture(index) && Button(new Rect(47,512,266,47),Words.Replay,Gold,19))
            {
                selected=-1;
                game.StartPicture(index);
                return;
            }
            if (Button(new Rect(47,573,266,54), Words.BackToAlbum, Aqua, 20)) selected=-1;
        }

        private static void LargeCard(int index, float sweep = 1f)
        {
            Rect card = new Rect(31,128,298,361);
            Frame(card);
            Picture(index, new Rect(47,149,266,257));
            if (Event.current.type == EventType.Repaint && sweep >= 0 && sweep < 1)
                DrawSheen(card, sweep);
            Box(new Rect(48,421,264,1), Hex("#E4D6BA"));
            Text(new Rect(48,426,216,37), Words.PictureName(index), 24, Ink, TextAnchor.MiddleLeft);
            Text(new Rect(48,457,210,19), "PixelHunt", 13, Cocoa, TextAnchor.MiddleLeft, true);
            Box(new Rect(268,431,43,43), Plum, 22);
            Box(new Rect(270,433,39,39), Paper, 20);
            Text(new Rect(270,433,39,39), (index+1).ToString("00"), 19, Plum);
        }

        private static void DrawSheen(Rect card, float phase)
        {
            // Slide the UVs of one soft ivory reflection. Transparent clamped
            // edges keep the draw inside the paper, below the caption and seal.
            if (sheen == null)
            {
                const int size = 160;
                sheen = new Texture2D(size, size, TextureFormat.RGBA32, false)
                    { name="Postcard sheen", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
                var pixels = new Color32[size*size];
                for (int y=0; y<size; y++)
                for (int x=0; x<size; x++)
                {
                    float d = (x - .44f*y) / (size-1) - .28f;
                    Color tint = Light;
                    tint.a = .25f * Mathf.SmoothStep(1,0,Mathf.Abs(d)/.18f)
                           + .14f * Mathf.SmoothStep(1,0,Mathf.Abs(d)/.047f)
                           + .10f * Mathf.SmoothStep(1,0,Mathf.Abs(d+.16f)/.024f);
                    pixels[y*size+x] = tint;
                }
                sheen.SetPixels32(pixels);
                sheen.Apply(false, true);
            }
            Rect paper = new Rect(card.x+5,card.y+5,card.width-10,card.height-11);
            GUI.DrawTextureWithTexCoords(paper, sheen, new Rect(Mathf.Lerp(.91f,-.91f,phase),0,1,1));
        }

        private static void Frame(Rect r)
        {
            Box(new Rect(r.x+1,r.y+5,r.width,r.height),Shadow,11);
            Box(r, Border, 10);
            Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-3), Paper, 9);
            // Short alternating enamel marks echo an airmail envelope.
            int strips = Mathf.FloorToInt((r.width-18)/15);
            float left = r.center.x - (strips*15-3)/2f;
            for (int i=0;i<strips;i++)
                Box(new Rect(left+i*15,r.y+5,12,4), (i&1)==0 ? Coral : Aqua, 1);
        }

        private static void Picture(int index, Rect area)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (pictures[index] == null) pictures[index] = MakePicture(index);
            var picture = pictures[index];
            float k = Mathf.Min(area.width / picture.width, area.height / picture.height);
            float w = picture.width*k, h=picture.height*k;
            Rect dest = new Rect(area.center.x-w/2,area.center.y-h/2,w,h);
            Box(new Rect(dest.x-2,dest.y-2,w+4,h+4),Ink,2);
            GUI.DrawTexture(dest,picture);
        }

        private static Texture2D MakePicture(int index)
        {
            string[] rows = LevelCatalog.All[index].Rows;
            int w=rows[0].Length, h=rows.Length;
            var palette = new Color[BerryPicture.Hex.Length];
            for(int i=0;i<palette.Length;i++) palette[i]=Hex(BerryPicture.Hex[i]);
            var pixels = new Color[w*h];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++)
                pixels[(h-1-y)*w+x]=palette[BerryPicture.Symbols.IndexOf(rows[y][x])];
            var result=new Texture2D(w,h,TextureFormat.RGB24,false)
                { name="Postcard "+(index+1), filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp };
            result.SetPixels(pixels);
            result.Apply(false,true);
            return result;
        }

        private static bool Button(Rect r,string caption,Color face,int size)
        {
            // Extend short postcard controls into the surrounding padding on small screens.
            float extra=Mathf.Max(0,60-r.height)*.5f;
            Rect hit=new(r.x,r.y-extra,r.width,r.height+2*extra);
            Rect cap=EnamelKey.Draw(r,face,hit,true,true);
            cap.y+=1;
            Text(cap,caption,size,Light);
            cap.y-=1;
            Text(cap,caption,size,Ink);
            return MenuKeys.Button(hit);
        }

        private static void Text(Rect r,string text,int size,Color c,TextAnchor anchor=TextAnchor.MiddleCenter,bool plain=false)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var style=plain ? body : title;
            Words.Fit(style,text,size,r.width-4);
            style.alignment=anchor;
            style.normal.textColor=c;
            GUI.Label(r,text,style);
        }

        private static void Box(Rect r,Color c,float radius=0)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                QualitySettings.activeColorSpace==ColorSpace.Linear ? c.linear : c,0,radius);
        }
    }
}
