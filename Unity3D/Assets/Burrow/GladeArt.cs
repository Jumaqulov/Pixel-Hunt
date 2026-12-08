using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MosaicBurrow
{
    internal sealed class GladeArt
    {
        private readonly Shader shader;
        internal static readonly Vector3 Portal = new(0f, 0.035f, 6.05f);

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
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowDistance = 32;

            var sun = Node("Softbox key", parent, new(-4, 7, -2)).AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48,-42,0);
            sun.color = new Color(1f,.96f,.91f);
            sun.intensity = 1.02f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .52f;
            sun.shadowBias = 0.032f;
            sun.shadowNormalBias = 0.33f;

            var rim = Node("Blue studio bounce", parent, new(3, 4, 1)).AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.transform.rotation = Quaternion.Euler(34, 145, 0);
            rim.color = new Color(0.73f, 0.89f, 1f);
            rim.intensity = .19f;
        }

        internal void CreateEnvironment(Transform stage)
        {
            var maple = Material("Honey maple","#FFF4EC",.09f);
            maple.mainTexture=Resources.Load<Texture2D>("Maple");
            // Each ring is below the previous one. The wooden surface has a real opening.
            float[] radii = { 108f,.73f,.67f,.60f,.55f,.44f,0f };
            float[] depth = { -.025f,-.025f,.005f,-.035f,-.14f,-.40f,-.42f };
            Material[] surfaces={maple,Material("Burnished lip","#C9864F"),Material("Cut maple","#FFCB84"),
                Material("Light in throat","#985831"),Material("Earth in shadow","#542628"),Material("Burrow floor","#30191D")};
            const int segments=80;
            for(int band=0;band<surfaces.Length;band++)
            {
                var verts=new Vector3[(segments+1)*2]; var uvs=new Vector2[verts.Length];
                var tris=new int[segments*6];
                for(int j=0;j<=segments;j++)
                {
                    float a=(j%segments)*Mathf.PI*2/segments;
                    for(int k=0;k<2;k++)
                    {
                        int ring=band+k, i=2*j+k;
                        float r=radii[ring];
                        if(ring==0) r/=Mathf.Max(Mathf.Abs(Mathf.Cos(a)),Mathf.Abs(Mathf.Sin(a)));
                        verts[i]=new Vector3(Mathf.Cos(a)*r,depth[ring],Portal.z+Mathf.Sin(a)*r*(ring==0?1:.57f));
                        uvs[i]=new Vector2(verts[i].x,verts[i].z)/8.4f;
                    }
                    if(j==segments)continue;
                    int t=j*6,i0=j*2;
                    tris[t]=i0+1;tris[t+1]=i0+3;tris[t+2]=i0+2;
                    tris[t+3]=i0+1;tris[t+4]=i0+2;tris[t+5]=i0;
                }
                var mesh=new Mesh{name=surfaces[band].name,vertices=verts,uv=uvs,triangles=tris};
                mesh.RecalculateNormals(); mesh.RecalculateBounds();
                Shape(mesh.name,stage,mesh,surfaces[band],Vector3.zero,Vector3.one,false);
            }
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
                mask[j*FinishSize+i]=new Color(shade,Mathf.Clamp01(shine)*lip,0);
            }
            return mask;
        }

        internal void ConfigureEnamel(Material paint,Color32[] mask)
        {
            Color dye=paint.color;
            var pixels=new Color32[mask.Length];
            for(int i=0;i<mask.Length;i++)
                pixels[i]=Color.Lerp(dye*(mask[i].r/255f),Color.white,mask[i].g/255f);
            paint.color=Color.white;
            paint.mainTexture=Finish(paint.name+" glaze",pixels);
            paint.SetFloat("_Glossiness",.55f);
        }

        internal void ConfigureTray(Material trim,Material inset,Material bed)
        {
            var rail=new Color32[FinishSize*FinishSize];
            var well=new Color32[rail.Length];
            for(int j=0;j<FinishSize;j++)for(int i=0;i<FinishSize;i++)
            {
                float x=(i+.5f)/FinishSize,y=(j+.5f)/FinishSize;
                float edge=Mathf.Min(Mathf.Min(x,1-x),Mathf.Min(y,1-y));
                float grain=.016f*Mathf.Sin(x*132+Mathf.Sin(y*9))+.01f*Mathf.Sin(x*55+y);
                float lip=Mathf.SmoothStep(.66f,1,edge/.042f);
                well[j*FinishSize+i]=new Color(1,.98f,.95f)*(lip+grain);
                float gleam=Bell((x-.66f)/.10f)*Mathf.SmoothStep(0,1,(y-.62f)/.25f);
                Color aqua=Color.Lerp(new Color(.11f,.50f,.74f),new Color(.38f,.82f,.97f),y);
                rail[j*FinishSize+i]=Color.Lerp(aqua,Color.white,.76f*gleam);
            }
            bed.mainTexture=Finish("Satin inset",well);
            inset.color=new Color(.105f,.37f,.53f);
            trim.color=Color.white;
            trim.mainTexture=Finish("Polished rail",rail);
            trim.SetFloat("_Glossiness",.63f);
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

        private static float AxisSize(Vector3 dimensions, Vector3 direction) =>
            Mathf.Abs(Vector3.Dot(dimensions, direction));

        private static float Coordinate(int index, float half, float radius, int bevelSteps)
        {
            return index <= bevelSteps ? -half + index * radius / bevelSteps :
                half - (bevelSteps * 2 + 1 - index) * radius / bevelSteps;
        }
    }
}

