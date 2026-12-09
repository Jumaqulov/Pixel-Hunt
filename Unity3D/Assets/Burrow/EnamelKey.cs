using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    // One rounded plunger mesh for every aspect ratio. Its foot stays on the
    // panel while the cap, inscription and icon move together along the shaft.
    internal static class EnamelKey
    {
        private static Mesh mesh;
        private static Material finish;
        private static Rect held, released;
        private static float upAt=-1;
        private static bool reduced;

        internal static void Begin(bool changed,bool reducedMotion)
        {
            reduced=reducedMotion;
            var e=Event.current;
            if(changed || e.rawType==EventType.Ignore)
            {
                held=released=default;
                upAt=-1;
            }
            if(e.rawType==EventType.MouseUp)
            {
                released=held;
                held=default;
                upAt=Time.unscaledTime;
            }
        }

        private static float Travel(Rect hit,bool menu,bool enabled)
        {
            if(!enabled)return 0;
            var e=Event.current;
            bool inside=hit.Contains(e.mousePosition);
            if(e.type==EventType.MouseDown && e.button==0 && inside)held=hit;
            if((held==hit && inside) || (menu && MenuKeys.Depressed))return 1;
            if(reduced || released!=hit)return 0;
            float t=Mathf.Clamp01((Time.unscaledTime-upAt)/.135f);
            return (1-t)*(1-t)*Mathf.Cos(t*3.8f);
        }

        internal static Rect Draw(Rect r,Color enamel) => Draw(r,enamel,r,true,true);

        internal static Rect Draw(Rect r,Color enamel,Rect hit,bool menu,bool enabled)
        {
            float press=Travel(hit,menu,enabled);
            float depth=Mathf.Clamp(r.height*.157f,4,11);
            float radius=Mathf.Abs(r.width-r.height)<6f?Mathf.Min(r.width,r.height)*.45f:Mathf.Min(Mathf.Min(r.width,r.height)*.31f,21);
            float down=press*(depth-1.3f);
            Rect cap=new(r.x,r.y+down,r.width,r.height-depth);
            if(Event.current.type!=EventType.Repaint)return cap;
            if(mesh==null)
            {
                mesh=Build();
                finish=new Material(Resources.Load<Shader>("EnamelKey")){hideFlags=HideFlags.HideAndDontSave};
            }
            // The contact shadow shrinks as the button sinks into its socket.
            for(int i=3;i>=0;i--)
            {
                float spread=(i+.35f)*(1-.48f*press)*Mathf.Min(1,r.height/55);
                Rect shade=new(r.x-spread*.76f,r.y+depth*.54f+spread*.35f,
                    r.width+spread*1.52f,r.height-depth*.54f+spread+.8f);
                GUI.DrawTexture(shade,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                    new Color(.02f,.08f,.25f,i==0?.34f:.10f),0,radius+spread);
            }
            var m=GUI.matrix;
            Vector3 origin=m.MultiplyPoint3x4(new Vector3(cap.center.x,cap.center.y,0));
            finish.SetVector("_Clip",new Vector4(2*origin.x/Screen.width-1,1-2*origin.y/Screen.height,
                2*m.m00/Screen.width,-2*m.m11/Screen.height));
            finish.SetVector("_Shape",new Vector4(cap.width*.5f,cap.height*.5f,radius,depth-down));
            bool hover=enabled && !Input.touchSupported && hit.Contains(Event.current.mousePosition);
            finish.SetVector("_Tint",new Vector4(enamel.r,enamel.g,enamel.b,press*.10f-(hover?.055f:0)));
            finish.SetPass(0);
            Graphics.DrawMeshNow(mesh,Matrix4x4.identity);
            return cap;
        }

        // XY is a unit arc, UV selects the corner. Z is the physical height.
        // Separate rings give the cap and its wall independent surface normals.
        private static Mesh Build()
        {
            const int steps=12, ring=4*(steps+1);
            var vertices=new List<Vector3>();
            var corners=new List<Vector2>();
            var indices=new List<int>();
            for(int layer=0;layer<3;layer++)
                for(int corner=0;corner<4;corner++)
                    for(int i=0;i<=steps;i++)
                    {
                        float a=(corner+i/(float)steps)*Mathf.PI*.5f;
                        vertices.Add(new Vector3(Mathf.Cos(a),Mathf.Sin(a),layer==0?0:1));
                        corners.Add(new Vector2(corner==0||corner==3?1:-1,corner<2?1:-1));
                    }
            var surface=new List<Vector2>();
            for(int i=0;i<ring;i++)
            {
                int j=(i+1)%ring;
                indices.AddRange(new[]{i,j,ring+j,i,ring+j,ring+i});
            }
            for(int i=1;i<ring-1;i++)
                indices.AddRange(new[]{2*ring,2*ring+i,2*ring+i+1});
            for(int i=0;i<vertices.Count;i++)surface.Add(new Vector2(i>=2*ring?1:0,0));
            var result=new Mesh{name="Enamel push button",hideFlags=HideFlags.HideAndDontSave};
            result.SetVertices(vertices);
            result.SetUVs(0,corners);
            result.SetUVs(1,surface);
            result.SetTriangles(indices,0);
            result.UploadMeshData(true);
            return result;
        }

        internal static void Dispose()
        {
            if(mesh!=null)Object.Destroy(mesh);
            if(finish!=null)Object.Destroy(finish);
            mesh=null;finish=null;
        }
    }
}
