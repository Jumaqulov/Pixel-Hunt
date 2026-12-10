using UnityEngine;

namespace MosaicBurrow
{
    // The album reads the original patterns, independently of removed or travelling beads.
    internal static class PostcardUI
    {
        private static readonly Color Ink = Hex("#102961"), Cocoa = Hex("#4E6EA8"),
            Paper = Hex("#F4F8FF"), Border = Hex("#F5BD28"), Gold = Hex("#FFC82C"),
            Aqua = Hex("#28C848"), Coral = Hex("#3298FF"), Plum = Hex("#1959CA"),
            Light = Hex("#FFFFFF"), Shadow = new Color(.03f,.09f,.25f,.42f);
        private static GUIStyle title, body;
        private static Texture2D wood, padlock, sheen, starGold, starEmpty;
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
            starGold = MakeStarTexture(true);
            starEmpty = MakeStarTexture(false);
        }

        private static Texture2D MakeStarTexture(bool filled)
        {
            const int size = 64;
            var poly = new Vector2[10];
            for (int k = 0; k < 10; k++)
            {
                float a = Mathf.PI * 0.5f + k * (Mathf.PI / 5f);
                float r = (k & 1) == 0 ? 0.43f : 0.195f;
                poly[k] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            var pixels = new Color32[size * size];
            Color rimCol = filled ? Hex("#9E5A04") : Hex("#6B88BA");
            Color botCol = filled ? Hex("#FFB814") : Hex("#B8CAE8");
            Color topCol = filled ? Hex("#FFF08A") : Hex("#DCE8FB");
            for (int y = 0; y < size; y++)
            {
                float py = (y + 0.5f) / size - 0.46f;
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) / size - 0.5f;
                    bool inside = false;
                    float minD2 = float.MaxValue;
                    for (int i = 0, j = 9; i < 10; j = i++)
                    {
                        Vector2 a = poly[j], b = poly[i], ab = b - a;
                        if ((a.y > py) != (b.y > py) && px < (b.x - a.x) * (py - a.y) / (b.y - a.y) + a.x)
                            inside = !inside;
                        float t = Mathf.Clamp01(Vector2.Dot(new Vector2(px, py) - a, ab) / ab.sqrMagnitude);
                        Vector2 diff = new Vector2(px, py) - (a + ab * t);
                        float d2 = diff.sqrMagnitude;
                        if (d2 < minD2) minD2 = d2;
                    }
                    float distPx = Mathf.Sqrt(minD2) * size;
                    float sd = inside ? distPx : -distPx;
                    float alpha = Mathf.Clamp01(sd + 1.0f);
                    float rimT = Mathf.Clamp01(sd - 1.9f);
                    Color grad = Color.Lerp(botCol, topCol, Mathf.Clamp01((py + 0.35f) / 0.75f));
                    Color c = Color.Lerp(rimCol, grad, rimT);
                    c.a = alpha;
                    pixels[y * size + x] = c;
                }
            }
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = filled ? "StarGold" : "StarEmpty", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            return tex;
        }

        internal static void Draw(BurrowGame game, BurrowLayout layout)
        {
            if (title == null) Init();
            title.font=Words.Display;
            Words.Body(body);
            MenuUI.DrawBackdrop(layout);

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
                    Text(new Rect(19,7,112,32), Application.productName, 22, Gold, TextAnchor.MiddleLeft);
                Rect countR = game.CollectionOpen ? new Rect(132,9,134,29) : new Rect(162,9,104,29);
                Text(countR, Words.Postcards(count,LevelCatalog.All.Length), 13, Light,
                    TextAnchor.MiddleRight, true);
                Rect starPill = new Rect(272, 10, 74, 26);
                Box(starPill, Gold, 13);
                Box(new Rect(starPill.x+1.5f, starPill.y+1.5f, starPill.width-3, starPill.height-3), Hex("#09235C"), 11.5f);
                if (Event.current.type == EventType.Repaint && starGold != null)
                    GUI.DrawTexture(new Rect(starPill.x+7, starPill.y+5, 16, 16), starGold);
                Text(new Rect(starPill.x+24, starPill.y+1, starPill.width-28, starPill.height-2),
                    game.TotalStars + "/" + game.MaxTotalStars, 13, Light);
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
                Words.StarNote(game.LastEarnedStars));
            LargeCard(game, game.LevelIndex, game.PostcardSweep);
            if (Button(new Rect(32,512,296,53), last ? Words.OpenAlbum : Words.Next, Aqua, 23))
            {
                if (last) game.OpenCollection();
                else game.NextPictureWithAd();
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
            Text(new Rect(5,49,350,39), main, 31, Hex("#081C4A"));
            Text(new Rect(5,48,350,39), main, 31, Light);
            Text(new Rect(5,88,350,24), sub, 14, Hex("#CFE2FF"), TextAnchor.MiddleCenter, true);
        }

        private static void Album(BurrowGame game, int count)
        {
            Heading(Words.Collection, count == 0 ? Words.EmptyAlbum : Words.ViewCard);
            for (int i=0; i<LevelCatalog.All.Length; i++)
            {
                bool single = i==LevelCatalog.All.Length-1 && i%2==0;
                Rect r = new Rect(single ? 107 : 26+(i%2)*162, 115+(i/2)*97, 146, 89);
                if (game.Collected(i))
                {
                    Rect cap=EnamelKey.Draw(r,Paper);
                    Picture(i, new Rect(cap.x+10,cap.y+5,cap.width-20,49));
                    Text(new Rect(cap.x+6,cap.y+56,cap.width-12,22), Words.PictureName(i), 15, Ink);
                    int earned = game.Stars(i);
                    Rect sPill = new Rect(cap.xMax-45, cap.y+4, 41, 14);
                    Box(sPill, Gold, 7);
                    Box(new Rect(sPill.x+1, sPill.y+1, sPill.width-2, sPill.height-2), Hex("#09235C"), 6);
                    if (Event.current.type == EventType.Repaint)
                        for (int s=0; s<3; s++)
                            GUI.DrawTexture(new Rect(sPill.x+3+s*12, sPill.y+1.5f, 11, 11), s < earned ? starGold : starEmpty);
                    if (MenuKeys.Button(r)) selected=i;
                }
                else if (game.CanStartPicture(i))
                {
                    Frame(r);
                    Text(new Rect(r.x,r.y+7,r.width,16), Words.Picture(i+1), 12, Cocoa);
                    Text(new Rect(r.x+3,r.y+22,r.width-6,18), Words.PictureName(i), 16, Ink);
                    if (Button(new Rect(r.x+12,r.y+42,r.width-24,39),Words.Play,Aqua,17))
                    {
                        game.StartPicture(i);
                        return;
                    }
                }
                else
                {
                    Box(r, Hex("#2966D6"), 11);
                    Box(new Rect(r.x+1,r.y+3,r.width-2,r.height-4), Hex("#103B96"), 10);
                    Box(new Rect(r.center.x-20,r.center.y-34,40,40), Hex("#1D56C4"), 20);
                    if (Event.current.type == EventType.Repaint && padlock != null)
                        GUI.DrawTexture(new Rect(r.center.x-11,r.center.y-28,22,27),padlock);
                    Text(new Rect(r.x,r.center.y+10,r.width,22), Words.Picture(i+1), 16, Hex("#CFE2FF"));
                }
            }
            if (Button(new Rect(47,608,266,50), Words.Back, Coral, 22)) { selected=-1; game.CloseCollection(); }
        }

        private static void Detail(BurrowGame game, int index)
        {
            Heading(Words.Collection, Words.Picture(index+1));
            LargeCard(game, index);
            if (game.CanStartPicture(index) && Button(new Rect(47,512,266,47),Words.Replay,Gold,19))
            {
                selected=-1;
                game.StartPicture(index);
                return;
            }
            if (Button(new Rect(47,573,266,54), Words.BackToAlbum, Aqua, 20)) selected=-1;
        }

        private static void LargeCard(BurrowGame game, int index, float sweep = 1f)
        {
            Rect card = new Rect(31,128,298,361);
            Frame(card);
            Picture(index, new Rect(47,149,266,257));
            if (Event.current.type == EventType.Repaint && sweep >= 0 && sweep < 1)
                DrawSheen(card, sweep);
            Box(new Rect(48,421,264,1), Hex("#E4D6BA"));
            Text(new Rect(48,426,216,37), Words.PictureName(index), 24, Ink, TextAnchor.MiddleLeft);
            int stars = game.Stars(index);
            if (Event.current.type == EventType.Repaint)
                for (int s = 0; s < 3; s++)
                    GUI.DrawTexture(new Rect(48 + s * 19, 459, 16, 16), s < stars ? starGold : starEmpty);
            Text(new Rect(109,458,149,19), "PixelHunt", 13, Cocoa, TextAnchor.MiddleLeft, true);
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
            Color bg=Hex("#E6EEFC");
            var pixels = new Color[w*h];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++)
            {
                int p=BerryPicture.Symbols.IndexOf(rows[y][x]);
                pixels[(h-1-y)*w+x]=p>=0?palette[p]:bg;
            }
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
            bool dark=face==Aqua || face==Coral;
            cap.y+=1;
            Text(cap,caption,size,dark?Hex("#082054"):Light);
            cap.y-=1;
            Text(cap,caption,size,dark?Light:Ink);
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
