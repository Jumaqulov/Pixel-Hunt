using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame : MonoBehaviour
    {
        internal int LevelIndex { get; private set; }
        internal LevelInfo Level => LevelCatalog.All[LevelIndex];
        private bool SupportsBonusSeats => LevelIndex >= OriginalAlbumSize;
        internal int VisibleSeatCount { get; private set; }
        private int Width => Level.Rows[0].Length;
        private int Height => Level.Rows.Length;
        private float Cell => Mathf.Min(8.46f/Width,10.34f/Height);
        // Leave the outside route clear of the raised rail on the dense pictures.
        private float FrameMargin => Mathf.Max(.59f,Cell*.69f);
        private Transform ground;
        private GladeArt art;
        private Material trim,inset,bed;
        private bool initialized;
        // Long return paths dominate the big pictures (see Tests/Pace.cs).
        // The larger pictures can sustain more simultaneous workers and shorter dispatch gaps.
        private int ConcurrentWorkers => Total >= 1000 ? 24 : Total >= 400 ? 20 : Total >= 200 ? 16 : 12;
        private float DispatchInterval => Total >= 1000 ? .12f : Total >= 400 ? .17f : Total >= 200 ? .23f : .32f;
        private float LegacyWalkSpeed => Total >= 1000 ? 2.10f : Total >= 400 ? 1.90f : Total >= 200 ? 1.72f : 1.55f;
        // Departure-count v3 checkpoints measure route progress at this speed.
        private float CheckpointWalkSpeed => LegacyWalkSpeed * 1.12f;
        private float WalkSpeed => CheckpointWalkSpeed * 1.05f;
        // A manual boost and the free final delivery share one multiplier.
        private float SpeedMultiplier => EffectiveFast ? 2f : 1f;
        private float GaitSpeed => .9f * SpeedMultiplier * (WalkSpeed / 1.55f);
        private const float TraySurface = 0.081f;
        public static readonly string[] CrewNames = BerryPicture.Names;
        public static readonly string[] CrewColors = BerryPicture.Hex;
        internal readonly float[] RaisedAt=new float[ColorTray.Columns];
        internal readonly int[] ToSeat=new int[ColorTray.Columns];
        internal readonly ColorTray.Card[] MovedCard=new ColorTray.Card[ColorTray.Columns];
        internal readonly int[] FromDepth=new int[ColorTray.Columns];
        internal readonly float[] SeatPlacedAt=new float[ColorTray.MaxSlotCount];
        internal readonly int[] SeatFromLane=new int[ColorTray.MaxSlotCount];
        private MeshFilter arenaPlateFilter, arenaUndercutFilter, arenaBezelFilter;
        private Mesh arenaPlateMesh, arenaUndercutMesh, arenaBezelMesh;
        private Transform burrowNest, dockRoot;
        private float NestZ => Height * Cell * 0.5f + 1.15f;
        internal bool SeatSettled(int seat) => ReducedMotion || (Time.unscaledTime - SeatPlacedAt[seat]) >= 0.22f;

        private Mesh dockQuadMesh;
        private readonly Texture2D[] crateTextures = new Texture2D[BerryPicture.Hex.Length];
        private Transform dockOuterQuad, dockRimQuad, dockBevelQuad, dockBodyQuad;
        private Material dockOuterMat, dockRimMat, dockBevelMat, dockBodyMat;
        private readonly Transform[] slotRimQuads = new Transform[ColorTray.MaxSlotCount];
        private readonly Transform[] slotWellQuads = new Transform[ColorTray.MaxSlotCount];
        private readonly Transform[] slotGlowQuads = new Transform[ColorTray.MaxSlotCount];
        private readonly Transform[] slotTunnelQuads = new Transform[ColorTray.MaxSlotCount];
        private readonly Transform[] slotCrateQuads = new Transform[ColorTray.MaxSlotCount];
        private readonly Material[] slotRimMats = new Material[ColorTray.MaxSlotCount];
        private readonly Material[] slotWellMats = new Material[ColorTray.MaxSlotCount];
        private readonly Material[] slotGlowMats = new Material[ColorTray.MaxSlotCount];
        private readonly Material[] slotTunnelMats = new Material[ColorTray.MaxSlotCount];
        private readonly Material[] slotCrateMats = new Material[ColorTray.MaxSlotCount];

        private static Color HexCol(string s) { ColorUtility.TryParseHtmlString(s, out var c); return c; }

        private Vector3 HudPointToWorld(float hudX, float hudY, float worldY)
        {
            Vector3 screen = new(hudX * Layout.Scale, Screen.height - hudY * Layout.Scale, 0f);
            Ray ray = gladeCamera.ScreenPointToRay(screen);
            float t = Mathf.Abs(ray.direction.y) > 0.0001f ? (worldY - ray.origin.y) / ray.direction.y : 28f;
            return ray.origin + ray.direction * t;
        }

        private void PositionHudQuad(Transform quad, Material mat, Rect r, float worldY, float radiusPt)
        {
            Vector3 tl = HudPointToWorld(r.x, r.y, worldY);
            Vector3 br = HudPointToWorld(r.xMax, r.yMax, worldY);
            quad.position = new Vector3((tl.x + br.x) * 0.5f, worldY, (tl.z + br.z) * 0.5f);
            quad.localScale = new Vector3(Mathf.Max(0.01f, tl.x - br.x), 1f, Mathf.Max(0.01f, br.z - tl.z));
            mat.SetVector("_Size", new Vector4(r.width, r.height, 0f, 0f));
            mat.SetFloat("_Radius", radiusPt);
        }

        private void BuildDock3D()
        {
            var shader = Resources.Load<Shader>("DockCard");
            if (shader == null) return;
            dockQuadMesh = GladeArt.ScreenAlignedQuad();
            for (int c = 0; c < crateTextures.Length; c++)
                crateTextures[c] = Resources.Load<Texture2D>("TrayArt/box" + c.ToString("00"));
            dockRoot = GladeArt.Node("3D Work Dock", transform, Vector3.zero).transform;
            (Transform, Material) MakeQuad(string name, Color col, Texture tex = null, bool punch = false)
            {
                var mat = new Material(shader) { color = col, mainTexture = tex != null ? tex : Texture2D.whiteTexture };
                if (punch) mat.SetFloat("_PunchHole", 1f);
                var go = GladeArt.Shape(name, dockRoot, dockQuadMesh, mat, Vector3.zero, Vector3.one, false);
                return (go.transform, mat);
            }
            (dockOuterQuad, dockOuterMat) = MakeQuad("Dock outer", HexCol("#0A214E"));
            (dockRimQuad, dockRimMat) = MakeQuad("Dock rim", HexCol("#5E86BC"));
            (dockBevelQuad, dockBevelMat) = MakeQuad("Dock bevel", HexCol("#173059"));
            (dockBodyQuad, dockBodyMat) = MakeQuad("Dock body", HexCol("#24487C"));
            for (int i = 0; i < ColorTray.MaxSlotCount; i++)
            {
                (slotRimQuads[i], slotRimMats[i]) = MakeQuad("Slot rim " + i, HexCol("#36598E"));
                (slotWellQuads[i], slotWellMats[i]) = MakeQuad("Slot well " + i, HexCol("#142747"));
                (slotGlowQuads[i], slotGlowMats[i]) = MakeQuad("Slot glow " + i, HexCol("#3BE6FF"));
                (slotTunnelQuads[i], slotTunnelMats[i]) = MakeQuad("Slot tunnel " + i, HexCol("#050812"));
                (slotCrateQuads[i], slotCrateMats[i]) = MakeQuad("Slot crate " + i, Color.white, crateTextures[0], true);
                slotGlowQuads[i].gameObject.SetActive(false);
                slotTunnelQuads[i].gameObject.SetActive(false);
                slotCrateQuads[i].gameObject.SetActive(false);
            }
        }

        private void LayoutDock3D()
        {
            if (dockRoot == null || Tray == null || Layout.Width <= 0f) return;
            Rect row = Layout.SeatRow;
            Rect rail = new(row.x - 6f, row.y - 5f, row.width + 12f, row.height + 10f);
            PositionHudQuad(dockOuterQuad, dockOuterMat, new(rail.x - 1f, rail.y - .5f, rail.width + 2f, rail.height + 2f), 0.222f, 14.5f);
            PositionHudQuad(dockRimQuad, dockRimMat, rail, 0.225f, 14f);
            PositionHudQuad(dockBevelQuad, dockBevelMat, new(rail.x + 1.5f, rail.y + 2.5f, rail.width - 3f, rail.height - 2.5f), 0.228f, 12.5f);
            PositionHudQuad(dockBodyQuad, dockBodyMat, new(rail.x + 1.8f, rail.y + 2f, rail.width - 3.6f, rail.height - 4f), 0.231f, 12f);
            for (int i = 0; i < VisibleSeatCount; i++)
            {
                Rect hit = Layout.Seat(i);
                Rect r = new(hit.x + 2.5f, hit.y + 2.5f, hit.width - 5f, hit.height - 5f);
                Rect crateR = new(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f);
                PositionHudQuad(slotRimQuads[i], slotRimMats[i], r, 0.234f, 10f);
                PositionHudQuad(slotWellQuads[i], slotWellMats[i], new(r.x + 1.4f, r.y + 1.4f, r.width - 2.8f, r.height - 2.8f), 0.237f, 8.6f);
                PositionHudQuad(slotGlowQuads[i], slotGlowMats[i], new(crateR.x - 2f, crateR.y - 2f, crateR.width + 4f, crateR.height + 4f), 0.244f, 9f);
                PositionHudQuad(slotTunnelQuads[i], slotTunnelMats[i], new(crateR.x + crateR.width * .28f, crateR.y + crateR.height * .03f, crateR.width * .44f, crateR.height * .26f), 0.250f, 3f);
                PositionHudQuad(slotCrateQuads[i], slotCrateMats[i], crateR, 0.720f, 0f);
            }
        }

        // Most frames only the ants move. Cache what each seat actually
        // displayed so the warning pulse and new arrivals still update.
        private readonly (bool open,bool bonus,bool preferred,int pigment,bool working,float pulse)[] dockStates =
            new (bool,bool,bool,int,bool,float)[ColorTray.MaxSlotCount];
        private float dockPulse = -1f;

        private void SyncDock3D()
        {
            if (dockRoot == null || Tray == null) return;
            bool show = initialized && !HomeOpen;
            if (dockRoot.gameObject.activeSelf != show) dockRoot.gameObject.SetActive(show);
            if (!show) return;
            int openSeats = 0, occupied = 0, waiting = 0;
            for (int i = 0; i < VisibleSeatCount; i++)
            {
                if (!Tray.IsSeatOpen(i)) continue;
                openSeats++;
                var slot = Tray.Slots[i];
                if (slot == null) continue;
                occupied++;
                if (!ColorTray.IsWorking(slot, navigation)) waiting++;
            }
            bool critical = !GameplayModalOpen && openSeats > 1 && occupied == openSeats - 1 && waiting > 0;
            float warn = critical ? (ReducedMotion ? 0.72f : 0.40f + 0.60f * (0.5f + 0.5f * Mathf.Sin(HudTime * 6.0f))) : 0f;
            Color rimIdle = HexCol("#5E86BC"), wellRimIdle = HexCol("#36598E"), danger = HexCol("#FF5A4E");
            if (dockPulse != warn)
                dockRimMat.color = critical ? Color.Lerp(rimIdle, danger, warn) : rimIdle;

            Color aqua = HexCol("#3BE6FF"), gold = HexCol("#FFC92E");
            for (int i = 0; i < ColorTray.MaxSlotCount; i++)
            {
                bool open = Tray.IsSeatOpen(i);
                var slot = open ? Tray.Slots[i] : null;
                bool active = slot != null && SeatSettled(i);
                bool working = active && ColorTray.IsWorking(slot, navigation);
                var state = (open, i >= Level.Seats, Tray.Preferred == i, active ? slot.Pigment : -1,
                    working, slot == null ? warn : 0f);
                if (dockPulse >= 0 && dockStates[i] == state) continue;
                dockStates[i] = state;
                slotRimQuads[i].gameObject.SetActive(open);
                slotWellQuads[i].gameObject.SetActive(open);
                Color rim = i >= Level.Seats ? gold : wellRimIdle;
                if (Tray.Preferred == i) rim = aqua;
                slotRimMats[i].color = (critical && slot == null) ? Color.Lerp(rim, danger, warn) : rim;
                slotGlowQuads[i].gameObject.SetActive(active);
                slotTunnelQuads[i].gameObject.SetActive(active);
                slotCrateQuads[i].gameObject.SetActive(active);
                if (!active) continue;
                slotCrateMats[i].mainTexture = crateTextures[slot.Pigment];
                slotGlowMats[i].color = working ? aqua : gold;
            }
            dockPulse = warn;
        }

        private float SlotColumnFloat(int slot)
        {
            int seats = Level != null ? Level.Seats : ColorTray.SlotCount;
            if (slot >= seats) slot = slot == seats ? 0 : seats - 1;
            float u = seats > 1 ? (float)slot / (seats - 1) : 0.5f;
            return Mathf.Lerp(0.5f, Width - 1.5f, u);
        }

        private Vector3 SlotCanonicalApron(int slot)
        {
            float col = SlotColumnFloat(slot);
            Vector3 local = new((Width * 0.5f - col - 0.5f) * Cell, TraySurface, (Height * 0.5f + 0.5f) * Cell);
            return board != null ? board.TransformPoint(local) : local;
        }
        internal int HintDepth {get; private set;}
        internal int HintLane {get; private set;}=-1;
        private float hintUntil;
        private System.Func<string> message;
        private float messageUntil;
        internal bool SlotWorking(ColorTray.Slot slot) => ColorTray.IsWorking(slot,navigation);
        internal bool Working => workers.Count!=0 || pending.Count!=0 || Tray.Working(navigation);
        internal bool FindRecall(out int seat,out int lane,out int depth) =>
            Tray.FindRecall(navigation,out seat,out lane,out depth);
        internal bool NoMoves => Tray!=null && !Cleared && !Working &&
            !Tray.HasPlacement(navigation) && !FindRecall(out _,out _,out _);
        [SerializeField] private GameObject antPrefab;
        [SerializeField] private AnimationClip walkCycle;
        [SerializeField] private Shader worldShader;

        private readonly List<Worker> workers = new();
        private readonly Queue<(int Seat,MosaicRoutes.Delivery Trip)> pending=new();
        private readonly List<Particle> particles = new();
        private readonly List<Vector3> outPtsScratch = new(96), inPtsScratch = new(96);
        private MosaicRoutes navigation;
        private int[,] beadIds;
        private readonly BeadBatch[] batches = new BeadBatch[BerryPicture.Names.Length];
        internal ColorTray Tray { get; private set; }
        internal bool Fast { get; private set; }
        private bool autoFast;
        internal bool AutoFast => autoFast && !Fast && !Cleared && !NoMoves;
        internal bool EffectiveFast => Fast || AutoFast;
        internal bool WaitingForEdge
        {
            get
            {
                if(Tray==null || Working)return false;
                foreach(var slot in Tray.Slots)if(slot!=null)return true;
                return false;
            }
        }
        private int[,] tileColors;
        private readonly Dictionary<char, Material> picturePaint = new();
        private readonly Dictionary<char, Material> cargoPaint = new();
        private readonly Dictionary<char, Material[]> tintedAntPaint = new();
        private readonly Material[] antPaint = new Material[8];
        private Transform board;
        private Transform tileRoot;
        private Transform colony;
        private Mesh tileMesh;
        private float carriedTileScale;
        private Mesh sparkMesh;
        private Camera gladeCamera;
        private float cameraPitch;
        private float waveTime;
        private float nextDispatch;
        private int turn;
        private float antModelScale;
        private Vector3 antModelOffset;
        private int viewportWidth;
        private int viewportHeight;
        private RenderTexture blurFinalRt;
        private Material modalBlurMat;
        private bool blurCached;
        private int blurW, blurH, blurLevel = -1, blurProg = -1;
        internal bool GameplayModalOpen => initialized && !HomeOpen && (OverlayOpen || NoMoves || RestartOpen);
        internal Texture BlurredScene => GameplayModalOpen && blurCached ? blurFinalRt : null;

        public int Progress { get; private set; }
        public bool Ready => antPrefab != null;
        public bool Cleared => Progress == Total;
        public int Total => Level.ActiveCount;
        internal BurrowLayout Layout { get; private set; }

        public void Configure(GameObject model, AnimationClip clip, Shader shader)
        {
            antPrefab = model;
            walkCycle = clip;
            worldShader = shader;
        }

        private void Awake()
        {
            if (!Ready)
            {
                Debug.LogError("Assign the CopperAnt model to the Glade scene.");
                return;
            }
            if (GladeArt.SharedGeometry) mobileAnt = MobileAnt.TryCreate();
            art = new GladeArt(worldShader);
            art.SetLighting(transform);
            ground=GladeArt.Node("Maple and burrow",transform,Vector3.zero).transform;
            art.CreateEnvironment(ground);
            burrowNest=art.CreateBurrowPit(ground);
            trim=art.Material("Cobalt bezel","#FFFFFF",.42f);
            inset=art.Material("Navy shadow","#123A8A",.25f);
            bed=art.Material("Soft ivory well","#F4F8FF",.14f);
            art.ConfigureTray(trim,inset,bed);
            var glaze=GladeArt.Enamel();
            for(int c=0;c<CrewNames.Length;c++)
            {
                var paint=art.Material(CrewNames[c],CrewColors[c],.20f);
                char pigment=BerryPicture.Symbols[c];
                cargoPaint[pigment]=art.ConfigureEnamel(paint,glaze);
                picturePaint[pigment]=paint;
            }
            sparkMesh=GladeArt.RoundedBox(new Vector3(.056f,.056f,.056f),.013f,GladeArt.SharedGeometry?1:3);
            CreateCamera();
            BuildDock3D();
            colony = GladeArt.Node("Animated ant colony", transform, Vector3.zero).transform;
            antPaint[0] = art.Material("Copper carapace", "#D5531D", 0.62f);
            antPaint[1] = art.Material("Honey shell", "#B43C18", 0.60f);
            antPaint[2] = art.Material("Shell seam", "#872C16", 0.46f);
            antPaint[3] = art.Material("Terracotta limbs", "#84301F", 0.48f);
            antPaint[4] = art.Material("Ivory eyes", "#FFEFCC", 0.63f);
            antPaint[5] = art.Material("Espresso details", "#261817", 0.68f);
            antPaint[6] = art.Material("Eye glints", "#FFFFFF", 0.67f);
            antPaint[7] = art.Material("Gold antenna tips", "#F99535", 0.53f);

            Words.Load();
            LoadCampaign();
            LoadEnergy();
            LoadSettings();
            SetupSound();
            Input.simulateMouseWithTouches = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = false;
            if (!CrazyPortal.MobileRendering) WarmBoard();
#endif
        }

        // Compile the board, dock and worker passes while the loader is still
        // visible. Render the real materials once without advancing the round.
        private void WarmBoard()
        {
            Actor preview = mobileAnt != null ? CreateAnt(AntScale, BerryPicture.Symbols[0]) : null;
            if (preview != null) preview.Object.transform.position = board.position + Vector3.up;
            var previous = RenderTexture.active;
            var target = RentBlurRt(64, 64, 16);
            try
            {
                gladeCamera.enabled = false;
                gladeCamera.targetTexture = target;
                gladeCamera.Render();
            }
            finally
            {
                gladeCamera.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Retire(preview);
            }
        }

        private void CreateTray(GladeArt art)
        {
            // Set the view before the batch strips faces hidden from this camera.
            cameraPitch=Application.absoluteURL.Contains("view=overhead") ? 86f :
                Mathf.Lerp(72f,57f,Mathf.InverseLerp(8.6f,10.34f,Height*Cell));
            gladeCamera.transform.rotation=Quaternion.Euler(cameraPitch,180,0);
            board = GladeArt.Node("Maple picture loom", transform, new(0,.015f,0)).transform;
            beadIds=new int[Height,Width];tileColors=new int[Height,Width];
            navigation=new MosaicRoutes(Width,Height,CrewNames.Length);
            // UpdateViewport builds all three meshes once the final aspect is known.
            arenaPlateFilter=GladeArt.Shape("Arena plate",board,arenaPlateMesh,bed,new(0,-.020f,0),Vector3.one,false).GetComponent<MeshFilter>();
            arenaUndercutFilter=GladeArt.Shape("Arena undercut",board,arenaUndercutMesh,inset,new(0,.025f,0),Vector3.one,false).GetComponent<MeshFilter>();
            arenaBezelFilter=GladeArt.Shape("Arena cobalt bezel",board,arenaBezelMesh,trim,new(0,.095f,0),Vector3.one).GetComponent<MeshFilter>();
            bool compact=CrazyPortal.MobileRendering || (GladeArt.SharedGeometry && Cell < .24f);
            float side=compact ? Cell : Cell*.963f;
            // Keep the rim readable on dense mosaics, aiming for .25 world units
            // without ever exceeding 1.7 tiles, even on future smaller grids.
            carriedTileScale=Mathf.Clamp(.25f/side,1.4f,1.7f);
            const float thickness=.12f;
            tileMesh=GladeArt.RoundedBox(new Vector3(side,thickness,side),Mathf.Min(.052f,Cell*.13f),GladeArt.SharedGeometry?1:2);
            tileRoot=GladeArt.Node("Individual mosaic pieces",board,Vector3.zero).transform;
            var groups = new List<Vector3>[CrewNames.Length];
            for(int c=0;c<groups.Length;c++)groups[c]=new List<Vector3>();
            for (int r=0;r<Height;r++) for(int c=0;c<Width;c++)
            {
                int pigment=BerryPicture.Symbols.IndexOf(Level.Rows[r][c]);
                tileColors[r,c]=pigment;
                if(pigment<0){beadIds[r,c]=-1;continue;}
                beadIds[r,c]=groups[pigment].Count;
                groups[pigment].Add(BoardCell(r,c,.100f));
            }
            // Let adjacent caps meet. Subpixel gaps expose whole columns of the
            // pale board without MSAA. The beveled rims still separate the tiles.
            var surface=compact
                ? BeadBatch.MobileSurface(side,thickness)
                : BeadBatch.VisibleSurface(tileMesh,-gladeCamera.transform.forward);
            for(int c=0;c<groups.Length;c++)
                batches[c]=groups[c].Count==0 ? null : new BeadBatch(tileRoot,surface,picturePaint[BerryPicture.Symbols[c]],groups[c]);
            Destroy(surface);
        }

        private void CreateCamera()
        {
            gladeCamera = GladeArt.Node("Glade camera", transform, new(0, 16.6f, 9.4f)).AddComponent<Camera>();
            gladeCamera.orthographic = true;
            gladeCamera.backgroundColor = new Color(0.18f, 0.26f, 0.38f);
            gladeCamera.clearFlags = CameraClearFlags.SolidColor;
            gladeCamera.allowHDR = false;
#if UNITY_WEBGL || UNITY_ANDROID || UNITY_IOS
            gladeCamera.allowMSAA = false;
#else
            gladeCamera.allowMSAA = true;
#endif
            gladeCamera.nearClipPlane = 0.1f;
            gladeCamera.farClipPlane = 80;
        }

        private void RebuildArenaFrame(float halfW, float minZ, float maxZ)
        {
            if (arenaPlateFilter == null) return;
            if (arenaPlateMesh != null) Destroy(arenaPlateMesh);
            if (arenaUndercutMesh != null) Destroy(arenaUndercutMesh);
            if (arenaBezelMesh != null) Destroy(arenaBezelMesh);
            arenaPlateMesh = GladeArt.ArenaPlate(halfW, minZ, maxZ, NestZ, .70f, .70f * .48f, .56f);
            arenaUndercutMesh = GladeArt.ClosedFrameRail(halfW, minZ, maxZ, .56f, .18f, .085f);
            arenaBezelMesh = GladeArt.ClosedFrameRail(halfW, minZ, maxZ, .56f, .165f, .095f);
            arenaPlateFilter.sharedMesh = arenaPlateMesh;
            arenaUndercutFilter.sharedMesh = arenaUndercutMesh;
            arenaBezelFilter.sharedMesh = arenaBezelMesh;
        }

        private void UpdateViewport()
        {
            viewportWidth = Screen.width;
            viewportHeight = Screen.height;
            Layout = new BurrowLayout(viewportWidth, viewportHeight, Level, VisibleSeatCount - Level.Seats);
            ground.localPosition = Vector3.zero;
            if (burrowNest != null) burrowNest.localPosition = new Vector3(0f, 0.015f, NestZ);
            Rect stage = Layout.Stage;
            float w = Width * Cell, h = Height * Cell;
            float arenaHalfW = Mathf.Max(w * 0.5f + FrameMargin + 0.65f, 5.65f);
            float arenaMinZ = -h * 0.5f - FrameMargin - 0.22f;
            float top = arenaMinZ - 0.20f;
            float minBottom = h * 0.5f + 2.15f;
            float sin = Mathf.Sin(cameraPitch * Mathf.Deg2Rad), cos = Mathf.Cos(cameraPitch * Mathf.Deg2Rad);
            float minHeight = (minBottom - top) * sin + 0.26f * cos;
            float arenaOuterW = 2f * (arenaHalfW + 0.22f);
            float pxPerUnit = Mathf.Min(stage.width / arenaOuterW, stage.height / minHeight);
            float fullHeight = stage.height / pxPerUnit;
            float bottom = top + (fullHeight - 0.26f * cos) / sin;
            float dockTuck = 18f / Mathf.Max(1f, pxPerUnit * sin);
            RebuildArenaFrame(arenaHalfW, arenaMinZ, bottom + dockTuck);
            gladeCamera.rect = new Rect(0, 0, 1, 1);
            gladeCamera.aspect = Layout.Width / Layout.Height;
            gladeCamera.orthographicSize = Layout.Height / (2f * pxPerUnit);
            var cam = gladeCamera.transform;
            Vector3 center = new(0f, .085f, (top + bottom) * .5f);
            cam.position = center - cam.forward * 28f + cam.right * ((Layout.Width * .5f - stage.center.x) / pxPerUnit)
                + cam.up * ((stage.center.y - Layout.Height * .5f) / pxPerUnit);
            LayoutDock3D();
            InvalidateHighlights();
        }

        private void PrepareLevel(int index, int savedBonusSeats = 0)
        {
            foreach(Worker worker in workers)Retire(worker.Actor);
            workers.Clear();pending.Clear();delivered.Clear();
            ClearParticles();
            if(!initialized || index!=LevelIndex)
            {
                if(board!=null)
                {
                    board.gameObject.SetActive(false);
                    var old=new HashSet<Mesh>();
                    foreach(var f in board.GetComponentsInChildren<MeshFilter>(true))old.Add(f.sharedMesh);
                    foreach(var mesh in old)Destroy(mesh);
                    Destroy(tileMesh);Destroy(board.gameObject);
                    arenaPlateMesh=arenaUndercutMesh=arenaBezelMesh=null;
                    arenaPlateFilter=arenaUndercutFilter=arenaBezelFilter=null;
                }
                LevelIndex=index;CreateTray(art);initialized=true;
            }
            else foreach(var batch in batches)batch?.Reset();
            Tray=new ColorTray(Level,bonusSeatCount:SupportsBonusSeats?ColorTray.BonusSeatCount:0);
            // Keep saved seat indices and dispatch order intact even when ads are off.
            Tray.RestoreBonusSeats(savedBonusSeats);
            bool showBonus=Tray.BonusSeatMask!=0 || (SupportsBonusSeats &&
                adAvailability==AdAvailability.Available && CrazyPortal.CanRequestRewardedAd());
            VisibleSeatCount=showBonus ? Tray.Slots.Length : Level.Seats;
            if(ShowLessons){
                HintsLeft=FreeHintsPerLevel;
                SpeedBoostsLeft=InitialSpeedBoosts;
            }
            for(int i=0;i<ColorTray.Columns;i++){RaisedAt[i]=-100;ToSeat[i]=-1;MovedCard[i]=null;}
            for(int i=0;i<SeatPlacedAt.Length;i++){SeatPlacedAt[i]=-100;SeatFromLane[i]=-1;}
            HintLane=-1;messageUntil=0;slotHintUntil=0;tutorialDone=false;hintUsed=false;
            adErrorUntil=rewardAdNoticeUntil=-10f;
            Fast=false;autoFast=false;
            dirty=false;saveImmediate=false;deliveriesSinceSave=0;savedProgress=0;savedCarrying=false;
            Progress=0;waveTime=0;nextDispatch=0;turn=0;
            art.ApplyMood(LevelIndex,gladeCamera,trim,inset);
            ResetDeliveryPulse();InvalidateHighlights();lossPenalized=false;
            navigation.Reset(tileColors);
            if(SupportsBonusSeats)Tray.PlanDispatch(navigation);
            UpdateViewport();ApplyOpeningHint();
        }
        public void ResetBoard(){PrepareLevel(LevelIndex);Save();}
        internal bool Usable(int lane,int depth) => Tray.CanPlace(lane,depth,navigation);
        internal bool QueueBlocked(int lane,int depth) => Tray.QueueBlocked(lane,depth);
        internal int OpenCount(int lane,int depth) => Tray.OpenCount(lane,depth,navigation);
        internal void SelectBox(int lane,int depth)
        {
            var card=Tray?.Peek(lane,depth);
            if(card==null || OverlayOpen)return;
            if(QueueBlocked(lane,depth)){Notify(()=>Words.FrontFirst);return;}
            if(Tray.FreeSlot<0)return;
            if(!Usable(lane,depth))
            {
                Notify(()=>Words.Blocked);return;
            }
            if(!Tray.TryPlace(lane,depth,navigation,out int seat,out var first))return;
            // Hold the first target immediately when one is open, even if every worker is currently busy.
            if(first.Path!=null)pending.Enqueue((seat,first));
            RaisedAt[lane]=Time.unscaledTime; FromDepth[lane]=depth;
            ToSeat[lane]=seat;MovedCard[lane]=card;
            if(seat>=0 && seat<SeatPlacedAt.Length){SeatPlacedAt[seat]=Time.unscaledTime;SeatFromLane[seat]=lane;}
            HintLane=-1;messageUntil=0;tutorialDone=true;
            if(Tray.SupplyEmpty && !Cleared){autoFast=true;SyncGait();}
            Save();
        }
        internal void TapWorkSlot(int index)
        {
            if(OverlayOpen || NoMoves || index>=VisibleSeatCount)return;
            if(Tray.IsBonusSeatLocked(index))
            {
                RequestRewardedAd(AdPurpose.BonusSeat,index);
                return;
            }
            if(!Tray.IsSeatOpen(index) || Tray.Slots[index]!=null)return;
            Tray.TapSlot(index);
            Save();
        }
        private void Notify(System.Func<string> text){message=text;messageUntil=Time.unscaledTime+2.5f;}

        private Vector3 BoardCell(int row, int column, float height) =>
            new((Width * 0.5f - column - 0.5f) * Cell, height, (row - Height * 0.5f + 0.5f) * Cell);

        private void Dispatch(int slot, MosaicRoutes.Delivery delivery,bool reserved=false)
        {
            bool checkpoint = reserved || workers.Count == 0;
            Spawn(slot,Tray.Slots[slot].Order,delivery,0);
            Tray.Depart(slot,reserved);
            nextDispatch=waveTime+DispatchInterval;
            dirty=true;
            if(checkpoint || Tray.Slots[slot]==null)saveImmediate=true;
        }

        private Worker Spawn(int slot, int order, MosaicRoutes.Delivery delivery, float elapsed)
        {
            char pigment = Level.Rows[delivery.Row][delivery.Column];
            float slotCol = SlotColumnFloat(slot);
            int lastBottom = 0;
            while (lastBottom + 1 < delivery.Path.Length && delivery.Path[lastBottom + 1].Row == Height)
                lastBottom++;
            int bestIdx = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i <= lastBottom; i++)
            {
                float d = Mathf.Abs(delivery.Path[i].Column - slotCol);
                if (d < bestDist) { bestDist = d; bestIdx = i; }
            }
            int tailLen = delivery.Path.Length - bestIdx;
            float floorY = board != null ? board.position.y + TraySurface : TraySurface;

            Vector3 p0, p1, p2, p2b, p3;
            if (Layout.Width > 0f && gladeCamera != null)
            {
                Rect seat = Layout.Seat(slot);
                Rect crateRect = new(seat.x + 3.5f, seat.y + 3.5f, seat.width - 7f, seat.height - 7f);
                p0 = HudPointToWorld(crateRect.center.x, crateRect.y + crateRect.height * 0.27f, 0.260f);
                p1 = HudPointToWorld(crateRect.center.x, crateRect.y + crateRect.height * 0.15f, 0.440f);
                p2 = HudPointToWorld(crateRect.center.x, crateRect.y + crateRect.height * 0.02f, 0.735f);
                p2b = HudPointToWorld(crateRect.center.x, crateRect.y - 7f, 0.260f);
                p3 = HudPointToWorld(crateRect.center.x, crateRect.y - 22f, floorY);
            }
            else
            {
                Vector3 apron = SlotCanonicalApron(slot);
                p0 = apron + new Vector3(0f, 0.25f, 1.55f);
                p1 = apron + new Vector3(0f, 0.44f, 1.38f);
                p2 = apron + new Vector3(0f, 0.73f, 1.22f);
                p2b = apron + new Vector3(0f, 0.25f, 0.95f);
                p3 = apron + new Vector3(0f, 0f, 0.65f);
            }

            outPtsScratch.Clear();
            outPtsScratch.Add(p0); outPtsScratch.Add(p1); outPtsScratch.Add(p2); outPtsScratch.Add(p2b); outPtsScratch.Add(p3);
            if (Mathf.Abs(p3.x) < 0.85f && p3.z > NestZ - 0.25f)
                outPtsScratch.Add(new Vector3(p3.x >= 0f ? 0.88f : -0.88f, floorY, NestZ));
            outPtsScratch.Add(SlotCanonicalApron(slot));
            for (int i = 0; i < tailLen; i++)
            {
                var cell = delivery.Path[bestIdx + i];
                outPtsScratch.Add(board.TransformPoint(BoardCell(cell.Row, cell.Column, TraySurface)));
            }

            inPtsScratch.Clear();
            for (int i = delivery.Path.Length - 1; i >= 0; i--)
            {
                var cell = delivery.Path[i];
                inPtsScratch.Add(board.TransformPoint(BoardCell(cell.Row, cell.Column, TraySurface)));
            }
            inPtsScratch.Add(new Vector3(0f, floorY, NestZ - 0.36f));
            inPtsScratch.Add(new Vector3(0f, -0.20f, NestZ + 0.04f));

            Actor actor = CreateAnt(AntScale, pigment);
            actor.Object.transform.position = p0;
            if (elapsed <= 0f)
            {
                Vector3 exitDir = Vector3.ProjectOnPlane(p3 - p0, Vector3.up);
                actor.Object.transform.rotation = exitDir.sqrMagnitude > .000001f
                    ? Quaternion.LookRotation(exitDir.normalized)
                    : Quaternion.LookRotation(Vector3.back);
                actor.Object.transform.localScale = Vector3.one * (AntScale * .76f);
            }
            var worker = new Worker(slot, order, delivery, pigment, waveTime - elapsed, new Route(outPtsScratch.ToArray()), new Route(inPtsScratch.ToArray()), actor);
            workers.Add(worker);
            return worker;
        }

        private float redrawUntil = .5f;
        private void UpdateMenuRendering()
        {
            // Keep polling input at full speed. Idle only on static screens,
            // never during a move, the postcard sweep, or an ad transition.
            bool staticMenu = (HomeOpen || PauseOpen) && !AdWatching;
            if (!staticMenu || Input.touchCount > 0 || Input.anyKey || Input.anyKeyDown ||
                Input.GetMouseButtonUp(0) || MenuKeys.NeedsLayout ||
                Screen.width != viewportWidth || Screen.height != viewportHeight)
                redrawUntil = Time.unscaledTime + .4f;
            int interval = Time.unscaledTime > redrawUntil ? 4 : 1;
            if (UnityEngine.Rendering.OnDemandRendering.renderFrameInterval != interval)
                UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = interval;
        }

        private void Update()
        {
            if (!Ready) return;
            if (CrazyPortal.MobileRendering) UpdateMenuRendering();
            UpdateSound();
            if (Screen.width != viewportWidth || Screen.height != viewportHeight) UpdateViewport();
            TickRewardedAd();
            TickEnergyRegen();
            CheckLossEnergy();
            CrazyPortal.SyncGameplay(initialized && !OverlayOpen && !NoMoves && !AdWatching);
            if(OverlayOpen)return;
            PollShortcuts();
            if(OverlayOpen)return;
            float delta = Time.deltaTime * SpeedMultiplier;
            waveTime += delta;
            if (mobileAnt != null && workers.Count > 0)
                mobileAnt.Step(waveTime * WalkSpeed, ReducedMotion);
            for(int i=workers.Count-1;i>=0;i--)
                if(MoveAnt(workers[i],delta)) workers.RemoveAt(i);
            if(workers.Count < ConcurrentWorkers && waveTime >= nextDispatch)
            {
                if(pending.Count>0){
                    var first=pending.Dequeue();Dispatch(first.Seat,first.Trip,true);
                }
                else if(Tray.TryDispatch(navigation,ref turn,out int index,out var target))
                    Dispatch(index,target);
            }
            TickParticles(delta);
            foreach(var batch in batches)batch?.Flush();
            if(dirty && (saveImmediate || (workers.Count==0 && pending.Count==0) ||
                deliveriesSinceSave>=20 || Time.unscaledTime>=nextCheckpoint))Save();
        }
        private void LateUpdate()
        {
            if (!Ready) return;
            // The cached modal does not render the scene. Avoid updating the dock's
            // renderers and materials again until the scene is needed or resized.
            bool modal = GameplayModalOpen;
            if (modal && blurCached && blurW == Screen.width && blurH == Screen.height &&
                blurLevel == LevelIndex && blurProg == Progress && blurFinalRt != null &&
                blurFinalRt.IsCreated()) return;
            blurCached = false;
            SyncDock3D();
            // Home and its child dialogs draw an opaque full-screen backdrop.
            if (HomeOpen)
            {
                if (gladeCamera != null && gladeCamera.enabled) gladeCamera.enabled = false;
                return;
            }
            if (!modal)
            {
                if (gladeCamera != null && !gladeCamera.enabled)
                {
                    gladeCamera.targetTexture = null;
                    gladeCamera.enabled = true;
                }
                return;
            }
            if (gladeCamera == null) return;
            int w2 = Mathf.Max(64, Screen.width / 2), h2 = Mathf.Max(64, Screen.height / 2);
            int w4 = Mathf.Max(32, Screen.width / 4), h4 = Mathf.Max(32, Screen.height / 4);
            if (gladeCamera.enabled) gladeCamera.enabled = false;
            EnsureBlurFinal(w4, h4);
            if (modalBlurMat == null)
            {
                var sh = Resources.Load<Shader>("ModalBlur");
                if (sh != null) modalBlurMat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            }
            var prevActive = RenderTexture.active;
            // Only the final quarter-resolution image must outlive this pass.
            RenderTexture capture = null, temp = null;
            try
            {
                capture = RentBlurRt(w2, h2, 16);
                gladeCamera.targetTexture = capture;
                gladeCamera.Render();
                gladeCamera.targetTexture = null;
                if (modalBlurMat != null)
                {
                    temp = RentBlurRt(w4, h4, 0);
                    modalBlurMat.SetVector("_BlurDir", new Vector4(1f / w2, 0f, 0f, 0f));
                    Graphics.Blit(capture, temp, modalBlurMat);
                    modalBlurMat.SetVector("_BlurDir", new Vector4(0f, 1f / h4, 0f, 0f));
                    Graphics.Blit(temp, blurFinalRt, modalBlurMat);
                    modalBlurMat.SetVector("_BlurDir", new Vector4(1.6f / w4, 0f, 0f, 0f));
                    Graphics.Blit(blurFinalRt, temp, modalBlurMat);
                    modalBlurMat.SetVector("_BlurDir", new Vector4(0f, 1.6f / h4, 0f, 0f));
                    Graphics.Blit(temp, blurFinalRt, modalBlurMat);
                }
                else
                {
                    Graphics.Blit(capture, blurFinalRt);
                }
            }
            finally
            {
                gladeCamera.targetTexture = null;
                RenderTexture.active = prevActive;
                if (temp != null) RenderTexture.ReleaseTemporary(temp);
                if (capture != null) RenderTexture.ReleaseTemporary(capture);
            }
            blurCached = true;
            blurW = Screen.width; blurH = Screen.height;
            blurLevel = LevelIndex; blurProg = Progress;
        }

        private static RenderTexture RentBlurRt(int w, int h, int depth)
        {
            var rt = RenderTexture.GetTemporary(w, h, depth, RenderTextureFormat.ARGB32);
            rt.filterMode = FilterMode.Bilinear;
            rt.wrapMode = TextureWrapMode.Clamp;
            return rt;
        }

        private void EnsureBlurFinal(int w, int h)
        {
            if (blurFinalRt != null && blurFinalRt.width == w && blurFinalRt.height == h)
            {
                if (!blurFinalRt.IsCreated()) blurFinalRt.Create();
                return;
            }
            if (blurFinalRt != null) { blurFinalRt.Release(); Destroy(blurFinalRt); }
            blurFinalRt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32)
            {
                name = "ModalBlurFinal",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            blurFinalRt.Create();
        }

        private void ReleaseSceneBlur()
        {
            blurCached = false;
            if (gladeCamera != null) gladeCamera.targetTexture = null;
            if (blurFinalRt != null) { blurFinalRt.Release(); Destroy(blurFinalRt); blurFinalRt = null; }
            if (modalBlurMat != null) { Destroy(modalBlurMat); modalBlurMat = null; }
        }

        private void OnDestroy()
        {
            if (CrazyPortal.MobileRendering) UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = 1;
            mobileAnt?.Dispose();
            ReleaseSceneBlur();
            ReleaseHighlights();
            PostcardUI.ReleasePictures();
            CrazyPortal.SyncGameplay(false);
        }
        private void OnApplicationQuit()
        {
            FlushCheckpoint();
            CrazyPortal.SyncGameplay(false);
        }

        private void PollShortcuts()
        {
            if(NoMoves || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) ||
                Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt) ||
                Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand))return;
            if(Input.GetKeyDown(KeyCode.H)){ShowHint();return;}
            if(Input.GetKeyDown(KeyCode.F)){UseSpeedBoost();return;}
            if(Input.GetKeyDown(KeyCode.A)){OpenCollection();return;}
            if(Input.GetKeyDown(KeyCode.R)){RequestRestart();return;}
            if(Input.GetKeyDown(KeyCode.E)){OpenEnergy();return;}
            if(VisibleSeatCount>Level.Seats && (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.W)))
            {
                int seat=Level.Seats+(Input.GetKeyDown(KeyCode.W)?1:0);
                if(!Tray.SupplyEmpty)TapWorkSlot(seat);
                return;
            }
            for(int i=0;i<Level.Columns;i++) if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) SelectBox(i,0);
        }

        private sealed class Route
        {
            private readonly Vector3[] points;
            private readonly float[] distance;
            internal float Length => distance[^1];

            internal Route(params Vector3[] waypoints)
            {
                points = waypoints;
                distance = new float[points.Length];
                for (int index = 1; index < points.Length; index++)
                    distance[index] = distance[index - 1] + Vector3.Distance(points[index - 1], points[index]);
            }

            internal Vector3 Sample(float t)
            {
                if (t <= 0f) return points[0];
                if (t >= distance[^1]) return points[^1];
                int lo = 0, hi = points.Length - 1;
                while (hi - lo > 1)
                {
                    int mid = (lo + hi) >> 1;
                    if (distance[mid] < t) lo = mid;
                    else hi = mid;
                }
                float fraction = Mathf.InverseLerp(distance[lo], distance[hi], t);
                return Vector3.Lerp(points[lo], points[hi], fraction);
            }
        }
    }
}
