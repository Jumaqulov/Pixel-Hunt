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
        private static readonly Vector2[] StrokeOffsets = { new(-1,0), new(1,0), new(0,-1), new(0,1), new(0,1.5f) };
        private static Texture2D wood, padlock, sheen, starAtlas, modalRibbon;
        private static readonly Texture2D[] thumbnails = new Texture2D[LevelCatalog.All.Length];
        private static Texture2D largePicture;
        private static int largeIndex = -1;
        private const int BeadCellPx = 18, BeadMarginPx = 10;
        private const int ThumbCellPx = 3, ThumbMarginPx = 2;
        private static Color32[][] thumbStamps;
        private static Color[][] beadColorStamps;
        private static float[] beadAlphaStamp;
        private static float[] beadShadowStamp;
        private static int beadShadowSize;
        private const int PicturesPerPage = AlbumLayout.PicturesPerPage;
        private static int selected = -1, albumPage;
        internal static bool DetailOpen => selected>=0;
        internal static void Open(int levelIndex)
        {
            selected = -1;
            albumPage = levelIndex / PicturesPerPage;
        }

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
            starAtlas = Resources.Load<Texture2D>("TrayArt/star");
            modalRibbon = Resources.Load<Texture2D>("TrayArt/modal_ribbon");
        }

        internal static void ReleasePictures()
        {
            for (int i = 0; i < thumbnails.Length; i++)
            {
                if (thumbnails[i] != null) Object.Destroy(thumbnails[i]);
                thumbnails[i] = null;
            }
            if (largePicture != null) Object.Destroy(largePicture);
            largePicture = null;
            largeIndex = -1;
            if (sheen != null) Object.Destroy(sheen);
            sheen = null;
        }

        private static void DrawStarIcon(Rect r, bool earned)
        {
            if (Event.current.type != EventType.Repaint || starAtlas == null) return;
            Rect uv = earned ? new Rect(0.004f, 0.004f, 0.492f, 0.992f) : new Rect(0.504f, 0.004f, 0.492f, 0.992f);
            GUI.DrawTextureWithTexCoords(r, starAtlas, uv);
        }

        internal static void Draw(BurrowGame game, BurrowLayout layout)
        {
            if (title == null) Init();
            title.font=Words.Display;
            Words.Body(body);

            var page = new AlbumLayout(game.CollectionOpen && !DetailOpen &&
                BurrowLayout.IsWide(Screen.width, Screen.height));
            float scale = Mathf.Min(layout.Width / page.Width, layout.Height / page.Height);
            Matrix4x4 prior = GUI.matrix;
            GUI.matrix = prior * Matrix4x4.TRS(new Vector3((layout.Width - page.Width*scale)/2,
                (layout.Height - page.Height*scale)/2, 0), Quaternion.identity, new Vector3(scale,scale,1));
            try
            {
                int count = 0;
                for (int i=0; i<LevelCatalog.All.Length; i++) if (game.Collected(i)) count++;
                if(game.CollectionOpen)
                    Text(new Rect(19,11,112,30), Application.productName, 22, Gold, TextAnchor.MiddleLeft);
                Rect countR = game.CollectionOpen ? new Rect(page.Width-230,12,130,28) : new Rect(154,12,106,28);
                Text(countR, Words.Postcards(count,LevelCatalog.All.Length), 13, Light,
                    TextAnchor.MiddleRight, true);
                Rect starPill = new Rect(page.Width-94, 12, 80, 29);
                Box(starPill, Gold, 14.5f);
                Box(new Rect(starPill.x+1.5f, starPill.y+1.5f, starPill.width-3, starPill.height-3), Hex("#09235C"), 13f);
                DrawStarIcon(new Rect(starPill.x+5, starPill.y+3.5f, 22, 22), true);
                Text(new Rect(starPill.x+27, starPill.y+1, starPill.width-31, starPill.height-2),
                    game.TotalStars + "/" + game.MaxTotalStars, 14, Light);
                if (game.CollectionOpen)
                {
                    if (selected >= 0 && selected < LevelCatalog.All.Length && game.Collected(selected))
                        Detail(game, selected);
                    else
                        Album(game, count, page);
                }
                else
                {
                    selected = -1;
                    Complete(game, count);
                }
                if (game.SaveFailed)
                    Text(new Rect(5,page.Height-27,page.Width-10,20), Words.DeviceError, 13, Gold, TextAnchor.MiddleCenter, true);
            }
            finally { GUI.matrix = prior; }
        }

        private static void Complete(BurrowGame game, int count)
        {
            bool last = game.NextMissing < 0;
            HeroHeading(count == LevelCatalog.All.Length ? Words.AlbumFull : Words.Complete,
                game.LastEarnedStars, Words.StarNote(game.LastEarnedStars));
            int best = game.Stars(game.LevelIndex);
            if (best > game.LastEarnedStars)
                Text(new Rect(255, 92, 80, 18), Words.Best + " " + best + "/3", 12, Gold);
            LargeCard(game.LevelIndex, game.PostcardSweep);
            if (Button(new Rect(32,515,296,56), last ? Words.OpenAlbum : Words.Next, EnamelKey.Emerald, 22))
            {
                if (last) game.OpenCollection();
                else game.NextPictureWithAd();
                return;
            }
            if (!last && Button(new Rect(21,583,150,52), Words.Collection, EnamelKey.Amber, 18))
            {
                game.OpenCollection();
                return;
            }
            if (Button(last ? new Rect(70,583,220,52) : new Rect(189,583,150,52), Words.Replay, EnamelKey.Sapphire, 18))
            {
                game.ResetBoard();
                return;
            }
            if (Button(new Rect(12,11,138,32), Words.Home, EnamelKey.Sapphire, 15))game.GoHome();
            if (Event.current.type == EventType.Repaint) game.PostcardPainted();
        }

        private static void DrawRoyalCabinet(Rect cab, Rect rib, string ribbonTitle)
        {
            Box(new Rect(cab.x + 3f, cab.y + 8f, cab.width - 6f, cab.height), new Color(0.01f, 0.04f, 0.14f, 0.52f), 25f);
            Box(cab, Hex("#9E5E06"), 24f);
            Box(new Rect(cab.x + 1.8f, cab.y + 1.8f, cab.width - 3.6f, cab.height - 3.6f), Gold, 22.2f);
            Box(new Rect(cab.x + 4.5f, cab.y + 4.5f, cab.width - 9f, cab.height - 9f), Hex("#1D64DC"), 19.5f);
            Box(new Rect(cab.x + 7.5f, cab.y + 7.5f, cab.width - 15f, cab.height - 15f), Hex("#0D265C"), 16.5f);
            if (Event.current.type == EventType.Repaint && modalRibbon != null)
                GUI.DrawTexture(rib, modalRibbon, ScaleMode.StretchToFill);
            StrokedText(new Rect(rib.x + 16f, rib.y + 2f, rib.width - 32f, rib.height - 8f), ribbonTitle.ToUpper(), 19, Light, Hex("#09245E"));
        }

        private static void HeroHeading(string main, int stars, string sub)
        {
            DrawRoyalCabinet(new Rect(10f, 62f, 340f, 606f), new Rect(44f, 46f, 272f, 43f), main);
            Box(new Rect(20f, 504f, 320f, 148f), Hex("#081B45"), 13f);
            Rect bar = new Rect(108f, 92f, 144f, 18f);
            Box(new Rect(bar.x, bar.y + 2.5f, bar.width, bar.height), Hex("#06163C"), 9f);
            Box(bar, Gold, 9f);
            Box(new Rect(bar.x + 1.5f, bar.y + 1.5f, bar.width - 3f, bar.height - 3f), Hex("#09235C"), 7.5f);
            DrawStarIcon(new Rect(120f, 88f, 25f, 25f), stars >= 1);
            DrawStarIcon(new Rect(164.5f, 84f, 31f, 31f), stars >= 2);
            DrawStarIcon(new Rect(215f, 88f, 25f, 25f), stars >= 3);
            Text(new Rect(18f, 112f, 324f, 15f), sub, 12, Hex("#CFE2FF"), TextAnchor.MiddleCenter, true);
        }

        // Long translations can exceed one line even at the smallest readable size.
        // Wrap on word boundaries and leave the full-size postcard caption unchanged.
        internal static void FitAlbumTitle(GUIStyle style, string name, Rect area)
        {
            style.wordWrap = false;
            Words.Fit(style, name, 15, area.width - 4f);
            if (style.fontSize >= 12) return;
            style.wordWrap = true;
            style.fontSize = 12;
            while (style.fontSize > 10 && Words.WrappedHeight(style, name, area.width - 4f) > area.height)
                style.fontSize--;
        }

        private static void AlbumTitle(Rect area, int index)
        {
            if (Event.current.type != EventType.Repaint) return;
            string name = Words.PictureName(index);
            FitAlbumTitle(title, name, area);
            title.alignment = TextAnchor.MiddleCenter;
            title.normal.textColor = Ink;
            GUI.Label(area, name, title);
            title.wordWrap = false;
        }

        private static bool CurrentPicture(BurrowGame game, int index) =>
            index == game.LevelIndex && !game.Cleared;

        private static void PlayPicture(BurrowGame game, int index)
        {
            selected = -1;
            game.CloseCollection();
            // A resumed board can have pending deliveries or earned bonuses before
            // its first arrival. Only switching pictures should prepare a new tray.
            if (!CurrentPicture(game, index)) game.StartPicture(index);
            else if (game.HomeOpen) game.PlayFromHome();
            else if (game.PauseOpen) game.ResumePlay();
        }

        private static void Album(BurrowGame game, int count, AlbumLayout page)
        {
            DrawRoyalCabinet(new Rect(10f, 62f, page.Width-20, page.Height-74),
                new Rect(page.Width*.5f-122, 46f, 244f, 43f), Words.Collection);
            Text(new Rect(18f, 91f, page.Width-36, 19f), count == 0 ? Words.EmptyAlbum : Words.ViewCard, 13, Hex("#CFE2FF"), TextAnchor.MiddleCenter, true);
            int start = albumPage * PicturesPerPage;
            int end = Mathf.Min(start + PicturesPerPage, LevelCatalog.All.Length);
            for (int i=start; i<end; i++)
            {
                Rect r = page.Tile(i-start);
                bool current = CurrentPicture(game, i);
                bool resume = current && game.HasStarted;
                if (game.Collected(i))
                {
                    bool held = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
                    Rect card = new Rect(r.x, r.y + (held ? 1.5f : 0f), r.width, r.height - 3f);
                    Box(new Rect(card.x, card.y + 3.5f, card.width, card.height), Shadow, 12f);
                    Box(card, Gold, 12f);
                    Box(new Rect(card.x + 1.5f, card.y + 1.5f, card.width - 3f, card.height - 3f), Paper, 10.5f);
                    Picture(i, new Rect(card.x+10, card.y+5, card.width-20, card.height-(resume?54:41)), thumbnail: true);
                    if (resume)
                        Text(new Rect(card.x+4,card.yMax-47,card.width-8,14),
                            Words.InProgress+" · "+game.Progress+"/"+game.Total, 11, Cocoa);
                    AlbumTitle(page.Title(card,true), i);
                    int earned = game.Stars(i);
                    Rect sPill = new Rect(card.xMax - 56, card.y + 3, 52, 18);
                    Box(sPill, Gold, 9f);
                    Box(new Rect(sPill.x+1.3f, sPill.y+1.3f, sPill.width-2.6f, sPill.height-2.6f), Hex("#09235C"), 7.7f);
                    for (int s=0; s<3; s++)
                        DrawStarIcon(new Rect(sPill.x+3.5f+s*15.5f, sPill.y+1.5f, 15, 15), s < earned);
                    if (MenuKeys.Button(r)) selected=i;
                }
                else if (current || game.CanStartPicture(i))
                {
                    Frame(r, false);
                    string label = Words.Picture(i+1);
                    if (resume) label += " · "+game.Progress+"/"+game.Total;
                    Rect name = page.Title(r,false);
                    Text(new Rect(r.x+3,name.y-14,r.width-6,14), label, 12, Cocoa);
                    AlbumTitle(name, i);
                    if (Button(page.Play(r),
                        resume ? Words.Continue : Words.Play, EnamelKey.Emerald, 17))
                    {
                        PlayPicture(game, i);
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
            int pageCount = (LevelCatalog.All.Length + PicturesPerPage - 1) / PicturesPerPage;
            Text(new Rect(page.Width*.5f-40,page.Height-85,80,15), (albumPage+1)+" / "+pageCount, 12, Light, plain:true);
            if (albumPage > 0 && Button(page.Previous, "<", EnamelKey.Sapphire, 22)) albumPage--;
            if (albumPage + 1 < pageCount && Button(page.Next, ">", EnamelKey.Sapphire, 22)) albumPage++;
            if (Button(page.Back, Words.Back, EnamelKey.Sapphire, 21)) game.CloseCollection();
        }

        private static void Detail(BurrowGame game, int index)
        {
            int best = game.Stars(index);
            HeroHeading(Words.Collection, best, best < 3 ? Words.StarNote(best) : Words.Picture(index+1));
            LargeCard(index);
            bool resume = CurrentPicture(game, index);
            if ((resume || game.CanStartPicture(index)) && Button(new Rect(47,515,266,52),
                resume ? Words.Continue : Words.Replay, resume ? EnamelKey.Emerald : EnamelKey.Amber, 19))
            {
                PlayPicture(game, index);
                return;
            }
            if (Button(new Rect(47,579,266,56), Words.BackToAlbum, EnamelKey.Emerald, 20)) selected=-1;
        }

        private static void LargeCard(int index, float sweep = 1f)
        {
            Rect card = new Rect(31,128,298,361);
            Frame(card);
            Picture(index, new Rect(47,149,266,257));
            if (Event.current.type == EventType.Repaint && sweep >= 0 && sweep < 1)
                DrawSheen(card, sweep);
            Box(new Rect(48,421,264,1), Hex("#E4D6BA"));
            Text(new Rect(48,426,216,32), Words.PictureName(index), 23, Ink, TextAnchor.MiddleLeft);
            Text(new Rect(48,459,216,20), "PixelHunt", 13, Cocoa, TextAnchor.MiddleLeft, true);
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

        private static void Frame(Rect r, bool envelope = true)
        {
            Box(new Rect(r.x+1,r.y+5,r.width,r.height),Shadow,11);
            Box(r, Border, 10);
            Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-3), Paper, 9);
            if (!envelope) return;
            // Short alternating enamel marks echo an airmail envelope.
            int strips = Mathf.FloorToInt((r.width-18)/15);
            float left = r.center.x - (strips*15-3)/2f;
            for (int i=0;i<strips;i++)
                Box(new Rect(left+i*15,r.y+5,12,4), (i&1)==0 ? Coral : Aqua, 1);
        }

        private static void Picture(int index, Rect area, bool thumbnail = false)
        {
            if (Event.current.type != EventType.Repaint) return;
            Texture2D picture;
            if (thumbnail)
            {
                if (thumbnails[index] == null) thumbnails[index] = MakeThumbnail(index);
                picture = thumbnails[index];
            }
            else
            {
                // Detail and completion share one full-size picture, including on a round trip through the album.
                if (largePicture == null || largeIndex != index)
                {
                    if (largePicture != null) Object.Destroy(largePicture);
                    largePicture = MakePicture(index);
                    largeIndex = index;
                }
                picture = largePicture;
            }
            float k = Mathf.Min(area.width / picture.width, area.height / picture.height);
            float w = picture.width*k, h=picture.height*k;
            Rect dest = new Rect(area.center.x-w/2,area.center.y-h/2,w,h);
            Box(new Rect(dest.x-2,dest.y-2,w+4,h+4),Hex("#2B4878"),4);
            GUI.DrawTexture(dest,picture);
        }

        private static float Bell(float z) => Mathf.Exp(-z * z);

        private static float SdRoundBox(float px, float py, float bx, float by, float r)
        {
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static void EnsureBeadStamps()
        {
            if (beadColorStamps != null) return;
            int n = BerryPicture.Hex.Length;
            beadColorStamps = new Color[n][];
            beadAlphaStamp = new float[BeadCellPx * BeadCellPx];

            var palette = new Color[n];
            for (int i = 0; i < n; i++)
            {
                palette[i] = Hex(BerryPicture.Hex[i]);
                beadColorStamps[i] = new Color[BeadCellPx * BeadCellPx];
            }

            // Build shared 18x18 alpha mask and per-pigment 3D enamel shading matching GladeArt.Enamel().
            for (int py = 0; py < BeadCellPx; py++)
            {
                float ny = 1f - (py + 0.5f) / BeadCellPx; // 0 = top, 1 = bottom
                for (int px = 0; px < BeadCellPx; px++)
                {
                    float nx = (px + 0.5f) / BeadCellPx; // 0 = left, 1 = right
                    int idx = py * BeadCellPx + px;

                    // Outer rounded bead footprint in normalized cell space [-0.5 .. +0.5].
                    float dOuter = SdRoundBox(nx - 0.5f, ny - 0.5f, 0.455f, 0.455f, 0.155f);
                    float alpha = Mathf.Clamp01(0.5f - dOuter * BeadCellPx);
                    beadAlphaStamp[idx] = alpha;

                    // GladeArt.Enamel() lip, softbox shading, curved top-left glint, and sparkle dot.
                    float left = Mathf.Min(nx, 1f - nx), top = Mathf.Min(ny, 1f - ny);
                    float dx = Mathf.Max(0f, 0.17f - left), dy = Mathf.Max(0f, 0.17f - top);
                    float edge = Mathf.Min(Mathf.Min(left, top), 0.17f - Mathf.Sqrt(dx * dx + dy * dy));
                    float lip = Mathf.SmoothStep(0f, 1f, edge / 0.115f);

                    // Slight 3D front-bottom extruded wall + dark rim groove for tactile separation.
                    float wallDark = Mathf.SmoothStep(0.76f, 0.94f, ny) * 0.28f;
                    float rimMask = Mathf.SmoothStep(-1.55f / BeadCellPx, -0.35f / BeadCellPx, dOuter);
                    float shade = (0.72f + 0.30f * lip)
                        * (1f - 0.17f * Bell((ny - 0.91f) / 0.10f) - 0.08f * Bell((nx - 0.94f) / 0.07f))
                        * (1f - wallDark)
                        * Mathf.Lerp(1f, 0.52f, rimMask);

                    float arc = 0.165f + 0.52f * Mathf.Pow(Mathf.Max(0f, 0.35f - nx), 2f);
                    float glint = Bell((nx - 0.30f) / 0.145f) * Bell((ny - arc) / 0.048f);
                    float dot = Bell((nx - 0.17f) / 0.038f) * Bell((ny - 0.285f) / 0.045f);
                    float topWash = Bell((ny - 0.17f) / 0.17f) * (1f - 0.56f * nx);
                    float rimHighlight = Bell((ny - 0.82f) / 0.045f) * Bell((nx - 0.69f) / 0.21f);
                    float shine = Mathf.Clamp01(0.68f * glint + 0.52f * dot + 0.16f * topWash + 0.11f * rimHighlight);

                    // Top bevel edge catches extra directional highlight along upper-left rim.
                    float topBevel = Bell((ny - 0.11f) / 0.055f) * (1f - 0.45f * nx) * (1f - rimMask) * 0.20f;
                    float spec = Mathf.Clamp01(shine * 0.88f + topBevel);

                    for (int p = 0; p < n; p++)
                    {
                        Color baseCol = palette[p];
                        Color c = new Color(
                            Mathf.Clamp01(baseCol.r * shade),
                            Mathf.Clamp01(baseCol.g * shade),
                            Mathf.Clamp01(baseCol.b * shade),
                            1f);
                        // Mix toward white highlight so dark beads also keep crisp enamel sheen.
                        float lumBoost = Mathf.Lerp(spec, spec * 0.62f, baseCol.grayscale);
                        c = Color.Lerp(c, Color.white, Mathf.Clamp01(lumBoost));
                        beadColorStamps[p][idx] = c;
                    }
                }
            }

            // Build soft 3D contact shadow mask padded by 3 px around the cell for offset (+1.6, +2.6).
            beadShadowSize = BeadCellPx + 6;
            beadShadowStamp = new float[beadShadowSize * beadShadowSize];
            for (int sy = 0; sy < beadShadowSize; sy++)
            {
                // Texture Y is bottom-to-top; screen offset +2.6 down shifts shadow -2.6 in texture Y.
                float ny = 1f - ((sy - 3 + 2.6f) + 0.5f) / BeadCellPx;
                for (int sx = 0; sx < beadShadowSize; sx++)
                {
                    float nx = ((sx - 3 - 1.6f) + 0.5f) / BeadCellPx;
                    float d = SdRoundBox(nx - 0.5f, ny - 0.5f, 0.445f, 0.445f, 0.155f);
                    float soft = Mathf.Clamp01(1f - Mathf.Max(0f, d * BeadCellPx + 0.4f) / 2.2f);
                    beadShadowStamp[sy * beadShadowSize + sx] = soft * 0.22f;
                }
            }
        }

        private static Texture2D PictureTexture(int w, int h, string name) =>
            new Texture2D(w, h, TextureFormat.RGBA32, true)
            {
                name = name,
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp,
                mipMapBias = -0.25f
            };

        // Filter the enamel once per pigment, so opening a page never renders ten full-size cards.
        private static Color32[][] MakeThumbStamps(Color paper)
        {
            EnsureBeadStamps();
            const int step = BeadCellPx / ThumbCellPx;
            var stamps = new Color32[beadColorStamps.Length][];
            var shadow = Hex("#102347");
            for (int p = 0; p < stamps.Length; p++)
            {
                var sums = new Color[ThumbCellPx * ThumbCellPx];
                for (int y = 0; y < BeadCellPx; y++)
                for (int x = 0; x < BeadCellPx; x++)
                {
                    int i = y * BeadCellPx + x;
                    float shade = beadShadowStamp[(y + 3) * beadShadowSize + x + 3];
                    var plate = Color.Lerp(paper, shadow, shade);
                    sums[(y / step) * ThumbCellPx + x / step] +=
                        Color.Lerp(plate, beadColorStamps[p][i], beadAlphaStamp[i]).linear;
                }
                stamps[p] = new Color32[sums.Length];
                for (int i = 0; i < sums.Length; i++)
                    stamps[p][i] = (sums[i] / (step * step)).gamma;
            }
            return stamps;
        }

        private static Texture2D MakeThumbnail(int index)
        {
            Color32 paper = Hex("#DBDFEA");
            thumbStamps ??= MakeThumbStamps(paper);
            string[] rows = LevelCatalog.All[index].Rows;
            int width = rows[0].Length * ThumbCellPx + ThumbMarginPx * 2;
            int height = rows.Length * ThumbCellPx + ThumbMarginPx * 2;
            var result = PictureTexture(width, height, "Album thumbnail " + (index + 1));
            var pixels = result.GetPixelData<Color32>(0);
            for (int i = 0; i < pixels.Length; i++) pixels[i] = paper;
            for (int row = 0; row < rows.Length; row++)
            for (int col = 0; col < rows[row].Length; col++)
            {
                int p = BerryPicture.Symbols.IndexOf(rows[row][col]);
                if (p < 0) continue;
                int x = ThumbMarginPx + col * ThumbCellPx;
                int y = ThumbMarginPx + (rows.Length - 1 - row) * ThumbCellPx;
                for (int dy = 0; dy < ThumbCellPx; dy++)
                for (int dx = 0; dx < ThumbCellPx; dx++)
                    pixels[(y + dy) * width + x + dx] = thumbStamps[p][dy * ThumbCellPx + dx];
            }
            result.Apply(true, true);
            return result;
        }

        private static Texture2D MakePicture(int index)
        {
            EnsureBeadStamps();
            string[] rows = LevelCatalog.All[index].Rows;
            int w = rows[0].Length, h = rows.Length;
            int texW = w * BeadCellPx + BeadMarginPx * 2;
            int texH = h * BeadCellPx + BeadMarginPx * 2;
            // Write into the texture's own storage and discard the CPU copy on upload.
            var result = PictureTexture(texW, texH, "Postcard " + (index + 1));
            var pixels = result.GetPixelData<Color32>(0);

            // Pearl-alabaster mosaic plate with gentle edge vignette matching studio floor.
            Color centerCol = Hex("#E2E6EE");
            Color edgeCol = Hex("#CFD7E6");
            Color shadowTint = Hex("#102347");
            float halfW = texW * 0.5f, halfH = texH * 0.5f;
            for (int y = 0; y < texH; y++)
            {
                float dy = (y + 0.5f - halfH) / halfH;
                for (int x = 0; x < texW; x++)
                {
                    float dx = (x + 0.5f - halfW) / halfW;
                    float vig = Mathf.Clamp01((dx * dx + dy * dy) * 0.55f);
                    pixels[y * texW + x] = Color.Lerp(centerCol, edgeCol, vig);
                }
            }

            // Pass 1: Soft 3D contact shadows on the pearl-alabaster plate.
            for (int cy = 0; cy < h; cy++)
            {
                string row = rows[cy];
                int baseY = BeadMarginPx + (h - 1 - cy) * BeadCellPx - 3;
                for (int cx = 0; cx < w; cx++)
                {
                    if (BerryPicture.Symbols.IndexOf(row[cx]) < 0) continue;
                    int baseX = BeadMarginPx + cx * BeadCellPx - 3;
                    for (int sy = 0; sy < beadShadowSize; sy++)
                    {
                        int ty = baseY + sy;
                        if (ty < 0 || ty >= texH) continue;
                        int tRow = ty * texW;
                        int sRow = sy * beadShadowSize;
                        for (int sx = 0; sx < beadShadowSize; sx++)
                        {
                            float a = beadShadowStamp[sRow + sx];
                            if (a <= 0.002f) continue;
                            int tx = baseX + sx;
                            if (tx < 0 || tx >= texW) continue;
                            int ti = tRow + tx;
                            Color dst = pixels[ti];
                            float inv = 1f - a;
                            pixels[ti] = new Color(
                                dst.r * inv + shadowTint.r * a,
                                dst.g * inv + shadowTint.g * a,
                                dst.b * inv + shadowTint.b * a,
                                1f);
                        }
                    }
                }
            }

            // Pass 2: Composite glossy 3D beveled enamel beads per cell.
            for (int cy = 0; cy < h; cy++)
            {
                string row = rows[cy];
                int baseY = BeadMarginPx + (h - 1 - cy) * BeadCellPx;
                for (int cx = 0; cx < w; cx++)
                {
                    int p = BerryPicture.Symbols.IndexOf(row[cx]);
                    if (p < 0) continue;
                    Color[] stamp = beadColorStamps[p];
                    int baseX = BeadMarginPx + cx * BeadCellPx;
                    for (int py = 0; py < BeadCellPx; py++)
                    {
                        int tRow = (baseY + py) * texW + baseX;
                        int sRow = py * BeadCellPx;
                        for (int px = 0; px < BeadCellPx; px++)
                        {
                            int si = sRow + px;
                            float a = beadAlphaStamp[si];
                            if (a <= 0.002f) continue;
                            int ti = tRow + px;
                            if (a >= 0.998f)
                            {
                                pixels[ti] = stamp[si];
                            }
                            else
                            {
                                Color dst = pixels[ti];
                                Color src = stamp[si];
                                float inv = 1f - a;
                                pixels[ti] = new Color(
                                    dst.r * inv + src.r * a,
                                    dst.g * inv + src.g * a,
                                    dst.b * inv + src.b * a,
                                    1f);
                            }
                        }
                    }
                }
            }

            result.Apply(true, true);
            return result;
        }

        private static void StrokedText(Rect r, string caption, int size, Color fill, Color stroke)
        {
            if (Event.current.type != EventType.Repaint) return;
            Words.Fit(title, caption, size, r.width - 4);
            title.alignment = TextAnchor.MiddleCenter;
            title.normal.textColor = stroke;
            foreach (var d in StrokeOffsets)
                GUI.Label(new Rect(r.x + d.x, r.y + d.y, r.width, r.height), caption, title);
            title.normal.textColor = fill;
            GUI.Label(r, caption, title);
        }

        private static bool Button(Rect r, string caption, Color face, int size)
        {
            // Extend short postcard controls into the surrounding padding on small screens.
            float extra = Mathf.Max(0, 60 - r.height) * .5f;
            Rect hit = new(r.x, r.y - extra, r.width, r.height + 2 * extra);
            Rect cap = EnamelKey.Draw(r, face, hit, true, true);
            float padX = Mathf.Max(11f, cap.height * 0.28f);
            Rect labelRect = new(cap.x + padX, cap.y, cap.width - 2 * padX, cap.height);
            StrokedText(labelRect, caption, size, Light, EnamelKey.StrokeFor(face));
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
