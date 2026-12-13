using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    // One shared mesh replaces the individually animated parts of CopperAnt
    // in WebGL and on phones. Dimensions and tripod stride follow Art3D/create_ant.py.
    internal sealed class MobileAnt
    {
        private readonly Mesh mesh = Build();
        private readonly Shader shader;
        private readonly Dictionary<Material[], Material> crews = new();
        private static readonly int March = Shader.PropertyToID("_PixelHuntMarch");

        private MobileAnt(Shader shader) => this.shader = shader;

        internal static MobileAnt TryCreate()
        {
            var shader = Resources.Load<Shader>("MobileAnt");
            // Older drivers can fall back to the existing animated model.
            return shader != null && shader.isSupported ? new MobileAnt(shader) : null;
        }

        internal MeshRenderer Attach(Transform pose)
        {
            var body = GladeArt.Shape("Copper ant",pose,mesh,null,Vector3.zero,Vector3.one,!CrazyPortal.MobileRendering);
            var renderer = body.GetComponent<MeshRenderer>();
            renderer.receiveShadows = false;
            return renderer;
        }

        internal Material Paint(Material[] shell)
        {
            if (crews.TryGetValue(shell, out var paint)) return paint;
            var colors = new Vector4[shell.Length];
            for (int i=0; i<colors.Length; i++)
                colors[i] = QualitySettings.activeColorSpace == ColorSpace.Linear ? shell[i].color.linear : shell[i].color;
            paint = new Material(shader) {name="Mobile " + shell[0].name};
            paint.SetVectorArray("_Paint",colors);
            crews.Add(shell,paint);
            return paint;
        }

        // Use the simulation clock. Pausing freezes the feet with the cargo.
        internal void Step(float distance, bool reducedMotion)
        {
            // Match the 0.8 s source clip at the normal 0.9x gait speed.
            float angle = distance * (2f * Mathf.PI * .9f / (.8f * 1.55f));
            Shader.SetGlobalVector(March,new Vector4(-.105f*Mathf.Cos(angle),.106f*Mathf.Sin(angle),
                reducedMotion ? 0 : .018f*Mathf.Sin(2*angle),0));
        }

        internal void Dispose()
        {
            foreach (var paint in crews.Values) Object.Destroy(paint);
            Object.Destroy(mesh);
        }

        private static Mesh Build()
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var weights = new List<Vector3>();
            var indices = new List<int>();

            // Torso, eyes and limb segments use the same ellipsoid topology.
            // UVs encode the paint slot, signed stride and vertical body motion.
            void Part(Vector3 center, Vector3 radius, int color, int sides, int rings,
                Quaternion rotation, float bottom=0, float top=0, bool leg=false)
            {
                int start = points.Count;
                for (int j=0;j<=rings;j++)
                {
                    float a = j*Mathf.PI/rings;
                    float y = Mathf.Cos(a), ring = Mathf.Sin(a);
                    float step = Mathf.Lerp(bottom,top,.5f+.5f*y);
                    for (int k=0;k<sides;k++)
                    {
                        float b = 2*Mathf.PI*k/sides;
                        Vector3 v = new(ring*Mathf.Cos(b),y,ring*Mathf.Sin(b));
                        points.Add(center + rotation*Vector3.Scale(v,radius));
                        normals.Add(rotation*new Vector3(v.x/radius.x,v.y/radius.y,v.z/radius.z).normalized);
                        weights.Add(new Vector3(color,step,leg ? Mathf.Max(0,1-2*Mathf.Abs(step)) : 1));
                        if (j==0) continue;
                        int p = start+(j-1)*sides+k, q = start+(j-1)*sides+(k+1)%sides;
                        if (j>1) {indices.Add(p);indices.Add(q);indices.Add(p+sides);}
                        if (j<rings) {indices.Add(q);indices.Add(q+sides);indices.Add(p+sides);}
                    }
                }
            }

            void Link(Vector3 from, Vector3 to, float width, int paint, float a, float b)
            {
                Vector3 axis = to-from;
                Part((from+to)*.5f,new(width,axis.magnitude*.5f+width*.55f,width),paint,5,4,
                    Quaternion.FromToRotation(Vector3.up,axis),a,b,true);
            }

            var up = Quaternion.identity;
            Vector3 head = new(0,.375f,.30f);
            Part(head,new(.25f,.236f,.233f),0,12,8,up);
            Part(new(0,.267f,.04f),new(.162f,.152f,.184f),2,8,5,up);
            Part(new(0,.305f,-.292f),new(.226f,.212f,.287f),1,12,8,up);
            Part(new(0,.305f,-.358f),new(.223f,.210f,.025f),2,10,4,up);
            for (int side=-1;side<=1;side+=2)
            {
                Part(head+new Vector3(side*.111f,.153f,.077f),new(.099f,.116f,.077f),4,8,5,up);
                Part(head+new Vector3(side*.109f,.238f,.098f),new(.060f,.080f,.065f),5,8,5,up);
                Part(head+new Vector3(side*.109f-.016f,.312f,.113f),new(.022f,.018f,.021f),6,6,3,up);
                Vector3 tip = head+new Vector3(side*.194f,.378f,.164f);
                Link(head+new Vector3(side*.092f,.158f,.032f),tip,.018f,3,0,0);
                Part(tip,new(.041f,.040f,.038f),7,6,4,up);
                for (int j=-1;j<=1;j++)
                {
                    float z = .04f+j*.136f;
                    float phase = j==0 ? -side : side;
                    Vector3 hip = new(side*.113f,.247f,z);
                    Vector3 knee = new(side*(j==0 ? .288f : .257f),.203f,z);
                    Vector3 foot = new(side*(j==0 ? .343f : .302f),.027f,z+j*.127f);
                    Link(hip,knee,.040f,3,0,.45f*phase);
                    Link(knee,foot,.031f,0,.45f*phase,phase);
                }
            }
            var mesh = new Mesh {name="Copper ant with tripod gait"};
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,weights);
            mesh.SetTriangles(indices,0);
            Bounds bounds=mesh.bounds;
            bounds.Expand(new Vector3(0,.24f,.22f));
            mesh.bounds=bounds;
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
