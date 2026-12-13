using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MosaicBurrow
{
    internal sealed class GladeArt
    {
        // Rendering many FBX children is expensive in WebGL even with a mouse.
        // Keep this separate from the mobile UI, DPR and idle redraw policies.
        internal static bool SharedGeometry => Application.platform == RuntimePlatform.WebGLPlayer || CrazyPortal.MobileRendering;

        private readonly Shader shader;
        private Light rimLight;
        private Material floorMaterial;

        internal GladeArt(Shader worldShader) =>
            shader = worldShader != null ? worldShader : Shader.Find("Standard");

        internal Material Material(string name, string hex, float gloss = 0.20f)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            var material = new Material(shader) { name = name, color = color, enableInstancing = true };
            material.SetFloat("_Glossiness", gloss);
            return material;
        }

        internal static GameObject Node(string name, Transform parent, Vector3 position)
        {
            var node = new GameObject(name);
            node.transform.SetParent(parent, false);
            node.transform.localPosition = position;
            return node;
        }

        internal static GameObject Shape(string name, Transform parent, Mesh mesh,
            Material material, Vector3 position, Vector3 scale, bool shadow = true)
        {
            GameObject node = Node(name, parent, position);
            node.transform.localScale = scale;
            node.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = node.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return node;
        }

        internal void Box(string name, Transform parent, Vector3 position, Vector3 size,
            float bevel, Material material, bool shadow = true) =>
            Shape(name, parent, RoundedBox(size, bevel), material, position, Vector3.one, shadow);

        internal void SetLighting(Transform parent)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.65f,.73f,.84f);
            RenderSettings.ambientEquatorColor = new Color(.46f,.43f,.48f);
            RenderSettings.ambientGroundColor = new Color(.48f,.34f,.25f);
            RenderSettings.ambientIntensity = 1.03f;
            RenderSettings.fog = false;
#if UNITY_WEBGL || UNITY_ANDROID || UNITY_IOS
            QualitySettings.antiAliasing = 0;
#else
            QualitySettings.antiAliasing = 4;
#endif
            QualitySettings.shadowDistance = 32;

            var sun = Node("Softbox key", parent, new(-4, 7, -2)).AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48,-42,0);
            sun.color = new Color(1f,.96f,.91f);
            sun.intensity = 1.02f;
            sun.shadows = CrazyPortal.MobileRendering ? LightShadows.None : LightShadows.Soft;
            sun.shadowStrength = .52f;
            sun.shadowBias = 0.032f;
            sun.shadowNormalBias = 0.33f;

            var rim = Node("Blue studio bounce", parent, new(3, 4, 1)).AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.transform.rotation = Quaternion.Euler(34, 145, 0);
            rim.color = new Color(0.73f, 0.89f, 1f);
            rim.intensity = .19f;
            if(SharedGeometry)
            {
                // One pixel light and one shadow region cover the fixed camera.
                // Phones keep shadows disabled, desktop keeps soft shadows.
                if (!CrazyPortal.MobileRendering) QualitySettings.shadowCascades = 0;
                QualitySettings.pixelLightCount = 1;
                sun.renderMode = LightRenderMode.ForcePixel;
                rim.renderMode = LightRenderMode.ForceVertex;
            }
            rimLight = rim;
        }

        internal void CreateEnvironment(Transform stage)
        {
            var maple = Material("Muted slate backdrop", "#DDD8D0", 0f);
            maple.mainTexture = Resources.Load<Texture2D>("Maple");
            floorMaterial = maple;
            // Explicit flat +Y quad (avoid RoundedBox(radius=0) NaN normals), large soft 45-deg diamond scale.
            var backdrop = new Mesh
            {
                name = "Cobalt floor",
                vertices = new[] { new Vector3(-120f, 0f, -120f), new Vector3(120f, 0f, -120f), new Vector3(120f, 0f, 120f), new Vector3(-120f, 0f, 120f) },
                normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                uv = new[] { new Vector2(-4.8f, -4.8f), new Vector2(4.8f, -4.8f), new Vector2(4.8f, 4.8f), new Vector2(-4.8f, 4.8f) },
                triangles = new[] { 0, 2, 1, 0, 3, 2 },
            };
            backdrop.RecalculateBounds();
            Shape("Cobalt floor", stage, backdrop, maple, new Vector3(0, -.55f, 0), Vector3.one, false);
        }

        internal Transform CreateBurrowPit(Transform parent)
        {
            var pit = Node("Central burrow nest", parent, Vector3.zero).transform;
            float[] radii = { .72f, .67f, .59f, .49f, .33f, 0f };
            float[] depth = { -.020f, -.005f, -.035f, -.16f, -.36f, -.38f };
            Material[] surfaces = {
                Material("Earth lip", "#7C5234", .14f),
                Material("Earth throat", "#4B2B17", .10f),
                Material("Earth shadow", "#2D180E", .06f),
                Material("Burrow throat", "#1C0E08", .04f),
                Material("Burrow deep", "#120805", .02f)
            };
            const int segments = 64;
            for (int band = 0; band < surfaces.Length; band++)
            {
                var verts = new Vector3[(segments + 1) * 2]; var uvs = new Vector2[verts.Length];
                var tris = new int[segments * 6];
                for (int j = 0; j <= segments; j++)
                {
                    float a = (j % segments) * Mathf.PI * 2 / segments;
                    for (int k = 0; k < 2; k++)
                    {
                        int ring = band + k, i = 2 * j + k;
                        float r = radii[ring];
                        verts[i] = new Vector3(Mathf.Cos(a) * r, depth[ring], Mathf.Sin(a) * r * .48f);
                        uvs[i] = new Vector2(verts[i].x, verts[i].z) / 8.4f;
                    }
                    if (j == segments) continue;
                    int t = j * 6, i0 = j * 2;
                    tris[t] = i0 + 1; tris[t + 1] = i0 + 3; tris[t + 2] = i0 + 2;
                    tris[t + 3] = i0 + 1; tris[t + 4] = i0 + 2; tris[t + 5] = i0;
                }
                var mesh = new Mesh { name = surfaces[band].name, vertices = verts, uv = uvs, triangles = tris };
                mesh.RecalculateNormals(); mesh.RecalculateBounds();
                Shape(mesh.name, pit, mesh, surfaces[band], Vector3.zero, Vector3.one, false);
            }
            Box("Burrow pebble A", pit, new Vector3(.84f, .02f, .12f), new Vector3(.20f, .075f, .14f), .035f, Material("Pebble light", "#C8B08F", .25f), false);
            Box("Burrow pebble B", pit, new Vector3(1.01f, .01f, .01f), new Vector3(.13f, .06f, .10f), .028f, Material("Pebble dark", "#9F8466", .22f), false);
            return pit;
        }

        private const int FinishSize=64;

        private static Texture2D Finish(string name,Color32[] pixels)
        {
            var t=new Texture2D(FinishSize,FinishSize,TextureFormat.RGB24,true) {
                name=name,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,mipMapBias=-.3f
            };
            t.SetPixels32(pixels);t.Apply(true,true);return t;
        }

        private static float Bell(float d)=>Mathf.Exp(-d*d);

        // A broad softbox, a short curved glint and a darker rolled lip. Bake the
        // reflection into albedo so even cocoa has a pale glint at seven pixels.
        // Generate the masks once. Each Standard material still samples only one map.
        internal static Color32[] Enamel()
        {
            var mask=new Color32[FinishSize*FinishSize];
            for(int j=0;j<FinishSize;j++)for(int i=0;i<FinishSize;i++)
            {
                // The overhead camera looks along -Z. On the top face +U points left.
                float x=1-(i+.5f)/FinishSize,y=1-(j+.5f)/FinishSize;
                float left=Mathf.Min(x,1-x),top=Mathf.Min(y,1-y);
                float dx=Mathf.Max(0,.17f-left),dy=Mathf.Max(0,.17f-top);
                float edge=Mathf.Min(Mathf.Min(left,top),.17f-Mathf.Sqrt(dx*dx+dy*dy));
                float lip=Mathf.SmoothStep(0,1,edge/.115f);
                float shade=(.70f+.30f*lip)*(1-.17f*Bell((y-.91f)/.10f)-.08f*Bell((x-.94f)/.07f));
                float arc=.155f+.55f*Mathf.Pow(Mathf.Max(0,.34f-x),2);
                float glint=Bell((x-.30f)/.15f)*Bell((y-arc)/.043f);
                float dot=Bell((x-.17f)/.035f)*Bell((y-.285f)/.042f);
                float shine=.74f*glint+.55f*dot+.17f*Bell((y-.15f)/.17f)*(1-.56f*x)
                    +.12f*Bell((y-.82f)/.045f)*Bell((x-.69f)/.21f);
                mask[j*FinishSize+i]=new Color(shade,Mathf.Clamp01(shine)*lip,Mathf.Clamp01(edge));
            }
            return mask;
        }

        internal Material ConfigureEnamel(Material paint,Color32[] mask)
        {
            Color dye=paint.color;
            var pixels=new Color32[mask.Length];
            for(int i=0;i<mask.Length;i++)
                pixels[i]=Color.Lerp(dye*(mask[i].r/255f),Color.white,mask[i].g/255f);
            paint.color=Color.white;
            paint.mainTexture=Finish(paint.name+" glaze",pixels);
            paint.SetFloat("_Glossiness",.55f);

            // The blue channel stores distance to the rounded edge. Only carried
            // tiles get a two-tone rim, baked once per pigment into the same draw.
            var cargo=new Material(paint) { name=paint.name+" cargo" };
            // Give more of the narrow rim to whichever band contrasts with the dye.
            float outline=dye.grayscale>=.5f ? .095f : .06f;
            for(int i=0;i<mask.Length;i++)
            {
                float edge=mask[i].b/255f;
                if(edge<outline) pixels[i]=new Color32(15,12,35,255);
                else if(edge<.155f) pixels[i]=new Color32(255,252,240,255);
            }
            cargo.mainTexture=Finish(cargo.name+" glaze",pixels);
            return cargo;
        }

        internal void ConfigureTray(Material trim,Material inset,Material bed)
        {
            var rail=new Color32[FinishSize*FinishSize];
            var well=new Color32[rail.Length];
            for(int j=0;j<FinishSize;j++)for(int i=0;i<FinishSize;i++)
            {
                float x=(i+.5f)/FinishSize,y=(j+.5f)/FinishSize;
                float edge=Mathf.Min(Mathf.Min(x,1-x),Mathf.Min(y,1-y));
                float lip=Mathf.SmoothStep(0,1,edge/.075f);
                // Matte warm pearl-alabaster center with calm slate shadow & bezel rail.
                Color inner=new Color(.795f,.796f,.782f), cushion=new Color(.695f,.712f,.726f);
                well[j*FinishSize+i]=Color.Lerp(cushion,inner,lip);
                float gleam=Bell((x-.66f)/.12f)*Mathf.SmoothStep(0,1,(y-.55f)/.30f);
                Color cobalt=Color.Lerp(new Color(.19f,.29f,.44f),new Color(.35f,.49f,.67f),y);
                rail[j*FinishSize+i]=Color.Lerp(cobalt,new Color(.86f,.90f,.95f),.24f*gleam);
            }
            bed.color=Color.white;
            bed.mainTexture=Finish("Satin inset",well);
            bed.SetFloat("_Glossiness",.03f);
            inset.color=new Color(.08f,.14f,.24f);
            trim.color=Color.white;
            trim.mainTexture=Finish("Polished rail",rail);
            trim.SetFloat("_Glossiness",.28f);
        }

        private static List<Vector2> RoundedPerimeter(float halfW, float minZ, float maxZ, float cornerRadius)
        {
            var path = new List<Vector2>();
            void Arc(float cx, float cz, float startAngle)
            {
                for (int i = 0; i <= 12; i++)
                {
                    float a = startAngle + i * Mathf.PI * .5f / 12f;
                    path.Add(new Vector2(cx + Mathf.Cos(a) * cornerRadius, cz + Mathf.Sin(a) * cornerRadius));
                }
            }
            void Edge(Vector2 a, Vector2 b, int steps)
            {
                for (int i = 1; i < steps; i++)
                    path.Add(Vector2.Lerp(a, b, i / (float)steps));
            }
            Arc(-halfW + cornerRadius, maxZ - cornerRadius, Mathf.PI * .5f);
            Edge(path[^1], new(-halfW, minZ + cornerRadius), 8);
            Arc(-halfW + cornerRadius, minZ + cornerRadius, Mathf.PI);
            Edge(path[^1], new(halfW - cornerRadius, minZ), 8);
            Arc(halfW - cornerRadius, minZ + cornerRadius, Mathf.PI * 1.5f);
            Edge(path[^1], new(halfW, maxZ - cornerRadius), 8);
            Arc(halfW - cornerRadius, maxZ - cornerRadius, 0f);
            Edge(path[^1], path[0], 8);
            return path;
        }

        internal static Mesh ArenaPlate(float halfW, float minZ, float maxZ, float holeZ, float holeRx, float holeRz, float cornerRadius)
        {
            var outer = RoundedPerimeter(halfW, minZ, maxZ, cornerRadius);
            int n = outer.Count;
            var verts = new Vector3[(n + 1) * 2];
            var uvs = new Vector2[verts.Length];
            var tris = new int[n * 6];
            for (int j = 0; j <= n; j++)
            {
                Vector2 p = outer[j % n];
                float a = Mathf.Atan2(p.y - holeZ, p.x);
                verts[2 * j] = new Vector3(p.x, 0, p.y);
                uvs[2 * j] = new Vector2(Mathf.InverseLerp(-halfW, halfW, p.x), Mathf.InverseLerp(minZ, maxZ, p.y));
                verts[2 * j + 1] = new Vector3(Mathf.Cos(a) * holeRx, 0, holeZ + Mathf.Sin(a) * holeRz);
                uvs[2 * j + 1] = new Vector2(Mathf.InverseLerp(-halfW, halfW, verts[2 * j + 1].x), Mathf.InverseLerp(minZ, maxZ, verts[2 * j + 1].z));
                if (j == n) continue;
                int t = j * 6, i0 = j * 2;
                tris[t] = i0 + 1; tris[t + 1] = i0 + 3; tris[t + 2] = i0 + 2;
                tris[t + 3] = i0 + 1; tris[t + 4] = i0 + 2; tris[t + 5] = i0;
            }
            var mesh = new Mesh { name = "Arena floor", vertices = verts, uv = uvs, triangles = tris };
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;
        }

        internal static Mesh ScreenAlignedQuad()
        {
            var mesh = new Mesh
            {
                name = "Screen aligned quad",
                vertices = new[] { new Vector3(.5f,0,-.5f), new Vector3(-.5f,0,-.5f), new Vector3(-.5f,0,.5f), new Vector3(.5f,0,.5f) },
                normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                uv = new[] { new Vector2(0,1), new Vector2(1,1), new Vector2(1,0), new Vector2(0,0) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        internal static Mesh ClosedFrameRail(float halfW, float minZ, float maxZ, float cornerRadius, float rx, float ry)
        {
            var path = RoundedPerimeter(halfW, minZ, maxZ, cornerRadius);
            const int ring = 16;
            int nPts = path.Count;
            var v = new Vector3[nPts * ring]; var n = new Vector3[v.Length]; var uv = new Vector2[v.Length];
            Vector3 lightSide = new Vector3(1, 0, -1).normalized;
            var idx = new List<int>();
            for (int i = 0; i < nPts; i++)
            {
                var tangent = (path[(i + 1) % nPts] - path[(i - 1 + nPts) % nPts]).normalized;
                var side = new Vector3(tangent.y, 0, -tangent.x); var center = new Vector3(path[i].x, 0, path[i].y);
                int nextI = (i + 1) % nPts;
                for (int j = 0; j < ring; j++)
                {
                    float a = j * Mathf.PI * 2 / ring, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                    int k = i * ring + j, kn = i * ring + (j + 1) % ring;
                    int kNext = nextI * ring + j, knNext = nextI * ring + (j + 1) % ring;
                    v[k] = center + rx * cs * side + ry * sn * Vector3.up;
                    n[k] = (ry * cs * side + rx * sn * Vector3.up).normalized;
                    uv[k] = new Vector2(.5f + .5f * Vector3.Dot(n[k], lightSide), Mathf.Max(0, n[k].y));
                    idx.AddRange(new[] { k, kn, kNext, kn, knNext, kNext });
                }
            }
            var mesh = new Mesh { name = "Arena frame rail", vertices = v, normals = n, uv = uv };
            mesh.SetTriangles(idx, 0); mesh.RecalculateBounds(); return mesh;
        }

        internal static Mesh FrameRail(float width,float height,float rx,float ry)
        {
            float x=width/2+.36f, top=-height/2-.27f, bottom=height/2+.24f;
            var path=new List<Vector2>();
            void Round(Vector2 a,Vector2 b,Vector2 c)
            {
                for(int i=1;i<=12;i++){
                    float t=i/12f, u=1-t; path.Add(u*u*a+2*u*t*b+t*t*c);
                }
            }
            path.Add(new(-x-.53f,bottom));path.Add(new(-x-.34f,bottom));
            Round(path[^1],new(-x,bottom),new(-x,bottom-.42f));
            path.Add(new(-x,top+.29f));
            Round(path[^1],new(-x,top),new(-x+.29f,top));
            path.Add(new(x-.29f,top));
            Round(path[^1],new(x,top),new(x,top+.29f));
            path.Add(new(x,bottom-.42f));
            Round(path[^1],new(x,bottom),new(x+.34f,bottom));
            path.Add(new(x+.53f,bottom));
            const int ring=16;
            var v=new Vector3[path.Count*ring];var n=new Vector3[v.Length];var uv=new Vector2[v.Length];
            Vector3 lightSide=new Vector3(1,0,-1).normalized;
            var idx=new List<int>();
            for(int i=0;i<path.Count;i++){
                var tangent=(path[Mathf.Min(i+1,path.Count-1)]-path[Mathf.Max(0,i-1)]).normalized;
                var side=new Vector3(tangent.y,0,-tangent.x);var center=new Vector3(path[i].x,0,path[i].y);
                for(int j=0;j<ring;j++){
                    float a=j*Mathf.PI*2/ring, cs=Mathf.Cos(a),sn=Mathf.Sin(a);
                    int k=i*ring+j,kn=i*ring+(j+1)%ring;
                    v[k]=center+rx*cs*side+ry*sn*Vector3.up;n[k]=(ry*cs*side+rx*sn*Vector3.up).normalized;
                    uv[k]=new Vector2(.5f+.5f*Vector3.Dot(n[k],lightSide),Mathf.Max(0,n[k].y));
                    if(i+1<path.Count)idx.AddRange(new[]{k,kn,k+ring,kn,kn+ring,k+ring});
                }
            }
            var mesh=new Mesh{name="Continuous bent rail",vertices=v,normals=n,uv=uv};
            mesh.SetTriangles(idx,0);mesh.RecalculateBounds();return mesh;
        }

        internal static Mesh RoundedBox(Vector3 size, float radius, int bevelSteps = 3)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            Vector3 half = size * 0.5f;
            Vector3 core = half - Vector3.one * radius;
            Vector3[] faces = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            int line = (bevelSteps + 1) * 2;

            foreach (Vector3 normal in faces)
            {
                Vector3 u = Mathf.Abs(normal.y) > 0.5f ? Vector3.right : Vector3.up;
                Vector3 v = Vector3.Cross(normal, u);
                float uHalf = AxisSize(half, u), vHalf = AxisSize(half, v);
                int offset = vertices.Count;
                for (int row = 0; row < line; row++)
                {
                    for (int column = 0; column < line; column++)
                    {
                        Vector3 position = normal * AxisSize(half, normal)
                            + u * Coordinate(column, uHalf, radius, bevelSteps)
                            + v * Coordinate(row, vHalf, radius, bevelSteps);
                        Vector3 pivot = new(Mathf.Clamp(position.x, -core.x, core.x),
                            Mathf.Clamp(position.y, -core.y, core.y), Mathf.Clamp(position.z, -core.z, core.z));
                        Vector3 outward = (position - pivot).normalized;
                        vertices.Add(pivot + outward * radius);
                        normals.Add(outward);
                        uv.Add(new Vector2(Mathf.InverseLerp(-uHalf, uHalf, Vector3.Dot(position, u)),
                            Mathf.InverseLerp(-vHalf, vHalf, Vector3.Dot(position, v))));
                        if (row == 0 || column == 0) continue;
                        int end = offset + row * line + column;
                        triangles.AddRange(new[] { end - line - 1, end - line, end, end - line - 1, end, end - 1 });
                    }
                }
            }
            var mesh = new Mesh { name = "Rounded " + size };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        internal void ApplyMood(int levelIndex, Camera cam, Material bezel, Material undercut)
        {
            int theme = ((levelIndex / 2) % 5 + 5) % 5;
            string camHex, floorHex, rimHex, bezelHex, underHex;
            switch (theme)
            {
                case 0:
                    camHex = "#2E4261"; floorHex = "#DDD6D2"; rimHex = "#FFD6E0"; bezelHex = "#FFFFFF"; underHex = "#153985";
                    break;
                case 2:
                    camHex = "#264452"; floorHex = "#D3DFDD"; rimHex = "#BFF5E4"; bezelHex = "#F2FCF9"; underHex = "#0F446E";
                    break;
                case 3:
                    camHex = "#333E5C"; floorHex = "#DFD8CE"; rimHex = "#FFE3B3"; bezelHex = "#FFFDF7"; underHex = "#1D377E";
                    break;
                case 4:
                    camHex = "#2B3B5E"; floorHex = "#D7D7E4"; rimHex = "#D0D8FF"; bezelHex = "#F7F8FF"; underHex = "#183282";
                    break;
                default:
                    camHex = "#2C4363"; floorHex = "#D6DDE3"; rimHex = "#BAE4FF"; bezelHex = "#F6FAFF"; underHex = "#123A8A";
                    break;
            }
            if (cam != null && ColorUtility.TryParseHtmlString(camHex, out var cc)) cam.backgroundColor = cc;
            if (floorMaterial != null && ColorUtility.TryParseHtmlString(floorHex, out var fc)) floorMaterial.color = fc;
            if (rimLight != null && ColorUtility.TryParseHtmlString(rimHex, out var rc)) rimLight.color = rc;
            if (bezel != null && ColorUtility.TryParseHtmlString(bezelHex, out var bc)) bezel.color = bc;
            if (undercut != null && ColorUtility.TryParseHtmlString(underHex, out var uc)) undercut.color = uc;
        }

        private static float AxisSize(Vector3 dimensions, Vector3 direction) =>
            Mathf.Abs(Vector3.Dot(dimensions, direction));

        private static float Coordinate(int index, float half, float radius, int bevelSteps)
        {
            return index <= bevelSteps ? -half + index * radius / bevelSteps :
                half - (bevelSteps * 2 + 1 - index) * radius / bevelSteps;
        }
    }
}

