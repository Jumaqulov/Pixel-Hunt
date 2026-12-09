using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame : MonoBehaviour
    {
        internal int LevelIndex { get; private set; }
        internal LevelInfo Level => LevelCatalog.All[LevelIndex];
        private int Width => Level.Rows[0].Length;
        private int Height => Level.Rows.Length;
        private float Cell => Mathf.Min(8.46f/Width,10.34f/Height);
        // Leave the outside route clear of the raised rail on the dense pictures.
        private float FrameMargin => Mathf.Max(.59f,Cell*.69f);
        private Transform ground;
        // Only stretch the visible approach. Route lengths and saved travel times
        // remain in board coordinates, including on a mid-trip restore.
        private float ApproachSpace => Mathf.Clamp(Height*Cell*.5f-4.12f,0,1.12f);
        private Vector3 DisplayPosition(Vector3 point)
        {
            point.z+=ApproachSpace*Mathf.InverseLerp(Height*Cell*.5f,GladeArt.Portal.z,point.z);
            return point;
        }
        private GladeArt art;
        private Material trim,inset,bed;
        private bool initialized;
        // Long return paths dominate the big pictures (see Tests/Pace.cs).
        // Grow the crew gradually. Keep the three starter boards at their original pace.
        private int ConcurrentWorkers => Total >= 1000 ? 24 : Total >= 400 ? 20 : Total >= 200 ? 16 : 12;
        private float DispatchInterval => Total >= 1000 ? .12f : Total >= 400 ? .17f : Total >= 200 ? .23f : .32f;
        private float WalkSpeed => Total >= 1000 ? 2.10f : Total >= 400 ? 1.90f : Total >= 200 ? 1.72f : 1.55f;
        private float GaitSpeed => (Fast ? 1.8f : .9f) * (WalkSpeed / 1.55f);
        private const float TraySurface = 0.081f;
        private static readonly Vector3 TunnelApproach = new(0, 0.025f, 5.55f);
        public static readonly string[] CrewNames = BerryPicture.Names;
        public static readonly string[] CrewColors = BerryPicture.Hex;
        internal readonly float[] RaisedAt=new float[ColorTray.Columns];
        internal readonly int[] ToSeat=new int[ColorTray.Columns];
        internal readonly ColorTray.Card[] MovedCard=new ColorTray.Card[ColorTray.Columns];
        internal readonly int[] FromDepth=new int[ColorTray.Columns];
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
        private MosaicRoutes navigation;
        private int[,] beadIds;
        private readonly BeadBatch[] batches = new BeadBatch[BerryPicture.Names.Length];
        internal ColorTray Tray { get; private set; }
        internal bool Fast { get; private set; }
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
        private readonly Dictionary<char, Material[]> tintedAntPaint = new();
        private readonly Material[] antPaint = new Material[8];
        private Transform board;
        private Transform tileRoot;
        private Transform colony;
        private Mesh tileMesh;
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
            art = new GladeArt(worldShader);
            art.SetLighting(transform);
            ground=GladeArt.Node("Maple and burrow",transform,Vector3.zero).transform;
            art.CreateEnvironment(ground);
            trim=art.Material("Cobalt bezel","#FFFFFF",.42f);
            inset=art.Material("Navy shadow","#123A8A",.25f);
            bed=art.Material("Soft ivory well","#F4F8FF",.14f);
            art.ConfigureTray(trim,inset,bed);
            var glaze=GladeArt.Enamel();
            for(int c=0;c<CrewNames.Length;c++)
            {
                var paint=art.Material(CrewNames[c],CrewColors[c],.20f);
                art.ConfigureEnamel(paint,glaze);
                picturePaint[BerryPicture.Symbols[c]]=paint;
            }
            sparkMesh=GladeArt.RoundedBox(new Vector3(.056f,.056f,.056f),.013f);
            CreateCamera();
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
#endif
        }

        private void CreateTray(GladeArt art)
        {
            // Set the view before the batch strips faces hidden from this camera.
            cameraPitch=Application.absoluteURL.Contains("view=overhead") ? 86f :
                Mathf.Lerp(72f,57f,Mathf.InverseLerp(8.6f,10.34f,Height*Cell));
            gladeCamera.transform.rotation=Quaternion.Euler(cameraPitch,180,0);
            board = GladeArt.Node("Maple picture loom", transform, new(0,.015f,0)).transform;
            float w = Width*Cell, h = Height*Cell;
            beadIds=new int[Height,Width];tileColors=new int[Height,Width];
            navigation=new MosaicRoutes(Width,Height,CrewNames.Length);
            float arenaHalfW=Mathf.Max(w*0.5f+FrameMargin+1.05f,6.35f);
            float arenaMinZ=-h*0.5f-FrameMargin-0.22f;
            float arenaMaxZ=GladeArt.Portal.z+ApproachSpace+1.72f;
            GladeArt.Shape("Arena plate",board,GladeArt.ArenaPlate(arenaHalfW,arenaMinZ,arenaMaxZ,GladeArt.Portal.z+ApproachSpace,.90f,.90f*.48f,.56f),bed,new(0,-.020f,0),Vector3.one,false);
            GladeArt.Shape("Arena undercut",board,GladeArt.ClosedFrameRail(arenaHalfW,arenaMinZ,arenaMaxZ,.56f,.18f,.085f),inset,new(0,.025f,0),Vector3.one,false);
            GladeArt.Shape("Arena cobalt bezel",board,GladeArt.ClosedFrameRail(arenaHalfW,arenaMinZ,arenaMaxZ,.56f,.165f,.095f),trim,new(0,.095f,0),Vector3.one);
            tileMesh=GladeArt.RoundedBox(new Vector3(Cell*.963f,.12f,Cell*.963f),Mathf.Min(.052f,Cell*.13f),2);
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
            var surface=BeadBatch.VisibleSurface(tileMesh,-gladeCamera.transform.forward);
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
            gladeCamera.allowMSAA = true;
            gladeCamera.nearClipPlane = 0.1f;
            gladeCamera.farClipPlane = 80;
        }

        private void UpdateViewport()
        {
            viewportWidth = Screen.width;
            viewportHeight = Screen.height;
            Layout = new BurrowLayout(viewportWidth, viewportHeight, Level);
            ground.localPosition=Vector3.forward*ApproachSpace;
            Rect stage=Layout.Stage;
            float top=-Height*Cell*.5f-FrameMargin-.42f;
            float bottom=GladeArt.Portal.z+ApproachSpace+.92f;
            // Both views share the same physical playfield and paths. Fit the projected
            // top of the rail and bottom of the entrance between the HUD and the seats.
            float sin=Mathf.Sin(cameraPitch*Mathf.Deg2Rad),cos=Mathf.Cos(cameraPitch*Mathf.Deg2Rad);
            float height=(bottom-top)*sin+.26f*cos;
            float arenaOuterW=2f*(Mathf.Max(Width*Cell*0.5f+FrameMargin+1.05f,6.35f)+0.22f);
            float pxPerUnit=Mathf.Min(stage.width/arenaOuterW,stage.height/height);
            gladeCamera.rect=new Rect(0,0,1,1);
            gladeCamera.aspect=Layout.Width/Layout.Height;
            gladeCamera.orthographicSize=Layout.Height/(2*pxPerUnit);
            var cam=gladeCamera.transform;
            Vector3 center=new(0,.085f,(top+bottom)*.5f);
            cam.position=center-cam.forward*28+cam.right*((Layout.Width*.5f-stage.center.x)/pxPerUnit)
                +cam.up*((stage.center.y-Layout.Height*.5f)/pxPerUnit);
        }

        private void PrepareLevel(int index)
        {
            foreach(Worker worker in workers)Retire(worker.Actor);
            workers.Clear();pending.Clear();delivered.Clear();
            foreach(Particle p in particles){p.Object.SetActive(false);Destroy(p.Object);}
            particles.Clear();
            if(!initialized || index!=LevelIndex)
            {
                if(board!=null)
                {
                    board.gameObject.SetActive(false);
                    var old=new HashSet<Mesh>();
                    foreach(var f in board.GetComponentsInChildren<MeshFilter>(true))old.Add(f.sharedMesh);
                    foreach(var mesh in old)Destroy(mesh);
                    Destroy(tileMesh);Destroy(board.gameObject);
                }
                LevelIndex=index;CreateTray(art);initialized=true;
            }
            else foreach(var batch in batches)batch?.Reset();
            Tray=new ColorTray(Level);
            for(int i=0;i<ColorTray.Columns;i++){RaisedAt[i]=-100;ToSeat[i]=-1;MovedCard[i]=null;}
            HintLane=-1;messageUntil=0;tutorialDone=false;
            Progress=0;waveTime=0;nextDispatch=0;turn=0;
            ResetDeliveryPulse();ClearLossPenaltyForNewBoard();
            navigation.Reset(tileColors);UpdateViewport();ApplyOpeningHint();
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
            HintLane=-1;messageUntil=0;tutorialDone=true;Save();
        }
        internal void TapWorkSlot(int index)
        {
            if(Tray.Slots[index]!=null)return;
            Tray.TapSlot(index);
            Save();
        }
        private void Notify(System.Func<string> text){message=text;messageUntil=Time.unscaledTime+2.5f;}

        private Vector3 BoardCell(int row, int column, float height) =>
            new((Width * 0.5f - column - 0.5f) * Cell, height, (row - Height * 0.5f + 0.5f) * Cell);

        private void Dispatch(int slot, MosaicRoutes.Delivery delivery,bool first=false)
        {
            Spawn(slot,delivery,0);
            if(!first)Tray.Slots[slot].Flying++;
            nextDispatch=waveTime+DispatchInterval;
            dirty=true;
        }

        private Worker Spawn(int slot,MosaicRoutes.Delivery delivery,float elapsed)
        {
            char pigment = Level.Rows[delivery.Row][delivery.Column];
            Vector3[] points = new Vector3[delivery.Path.Length + 2];
            points[0] = GladeArt.Portal - Vector3.up * 0.14f;
            points[1] = TunnelApproach;
            for (int index = 0; index < delivery.Path.Length; index++)
            {
                var cell = delivery.Path[index];
                points[index + 2] = board.TransformPoint(BoardCell(cell.Row, cell.Column, TraySurface));
            }
            Actor actor = CreateAnt(AntScale, pigment);
            actor.Object.transform.position = points[0];
            var worker=new Worker(slot,delivery,pigment,waveTime-elapsed,new Route(points),actor);
            workers.Add(worker);return worker;
        }

        private void Update()
        {
            if (!Ready) return;
            UpdateSound();
            if (Screen.width != viewportWidth || Screen.height != viewportHeight) UpdateViewport();
            TickRewardedAd();
            CheckLossEnergy();
            CrazyPortal.SyncGameplay(initialized && !OverlayOpen && !NoMoves && !AdWatching);
            if(OverlayOpen)return;
            PollShortcuts();
            float delta = Time.deltaTime * (Fast ? 2f : 1f);
            waveTime += delta;
            for(int i=workers.Count-1;i>=0;i--)
                if(MoveAnt(workers[i],delta)) workers.RemoveAt(i);
            if(workers.Count < ConcurrentWorkers && waveTime >= nextDispatch)
            {
                if(pending.Count>0){
                    var first=pending.Dequeue();Dispatch(first.Seat,first.Trip,true);
                }
                else for(int i=0;i<Tray.Slots.Length;i++)
                {
                    int index=(turn+i)%Tray.Slots.Length;
                    var slot=Tray.Slots[index];
                    if(slot==null || slot.Left<=slot.Flying || !navigation.TryReserve(slot.Pigment,out var target)) continue;
                    Dispatch(index,target);
                    turn=(index+1)%Tray.Slots.Length;
                    break;
                }
            }
            TickParticles(delta);
            foreach(var batch in batches)batch?.Flush();
            if(dirty || (workers.Count>0 && Time.unscaledTime>=nextCheckpoint))Save();
        }
        private void OnDestroy() => CrazyPortal.SyncGameplay(false);
        private void OnApplicationQuit() => CrazyPortal.SyncGameplay(false);

        private void PollShortcuts()
        {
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
                for (int index = 1; index < points.Length; index++)
                {
                    if (t > distance[index]) continue;
                    float fraction = Mathf.InverseLerp(distance[index - 1], distance[index], t);
                    return Vector3.Lerp(points[index - 1], points[index], fraction);
                }
                return points[^1];
            }
        }
    }
}
