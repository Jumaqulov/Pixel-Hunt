using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace MosaicBurrow
{
    // One mesh per pigment makes the intact mosaic as cheap to draw as a small palette.
    // Pickup swaps one block of indices out. The travelling bead uses the same bevel mesh.
    internal sealed class BeadBatch
    {
        // Stationary beads never rotate or cast shadows. Strip the triangles that
        // would be back-face culled on every frame, before replicating the mesh.
        // The ant still carries the original closed mesh, which can turn freely.
        internal static Mesh VisibleSurface(Mesh bead,Vector3 towardCamera)
        {
            var v=bead.vertices;var n=bead.normals;var uv=bead.uv;var tris=bead.triangles;
            var points=new List<Vector3>();var normals=new List<Vector3>();
            var coords=new List<Vector2>();var indices=new List<int>();
            var remap=new int[v.Length];
            for(int i=0;i<tris.Length;i+=3){
                Vector3 a=v[tris[i]],b=v[tris[i+1]],c=v[tris[i+2]];
                if(Vector3.Dot(Vector3.Cross(b-a,c-a).normalized,towardCamera)<-.00001f)continue;
                for(int j=i;j<i+3;j++){
                    int k=tris[j];
                    if(remap[k]==0){
                        points.Add(v[k]);normals.Add(n[k]);coords.Add(uv[k]);remap[k]=points.Count;
                    }
                    indices.Add(remap[k]-1);
                }
            }
            var surface=new Mesh{name="Fixed camera bead surface"};
            surface.SetVertices(points);surface.SetNormals(normals);surface.SetUVs(0,coords);
            surface.SetTriangles(indices,0);return surface;
        }

        // With the fixed camera only the enamel cap and the +Z wall show.
        // The glaze texture supplies the lip and shine even on a 5 px tile.
        internal static Mesh MobileSurface(float side, float height)
        {
            float x=side*.5f, y=height*.5f;
            float bevel=Mathf.Min(side*.095f,height*.25f);
            float r=x-bevel;
            var mesh=new Mesh {name="Mobile enamel cap"};
            // Inner square, sloping rim and bottom edge of the front wall.
            mesh.vertices=new Vector3[]{
                new(-r,y,r),new(r,y,r),new(r,y,-r),new(-r,y,-r),
                new(-x,y-bevel,x),new(x,y-bevel,x),new(x,y-bevel,-x),new(-x,y-bevel,-x),
                new(-x,-y,x),new(x,-y,x)};
            mesh.normals=new Vector3[]{
                Vector3.up,Vector3.up,Vector3.up,Vector3.up,
                new(-.5f,.707f,.5f),new(.5f,.707f,.5f),new(.5f,.707f,-.5f),new(-.5f,.707f,-.5f),
                Vector3.forward,Vector3.forward};
            float a=bevel/side,b=1-a;
            mesh.uv=new Vector2[]{new(a,a),new(b,a),new(b,b),new(a,b),
                new(0,0),new(1,0),new(1,1),new(0,1),new(0,0),new(1,0)};
            mesh.triangles=new[]{0,1,2, 0,2,3, 4,5,1, 4,1,0, 5,6,2, 5,2,1,
                6,7,3, 6,3,2, 7,4,0, 7,0,3, 8,9,5, 8,5,4};
            return mesh;
        }

        private readonly Mesh mesh;
        private readonly int stride;
        private readonly int[] original, indices, order, positions;
        // Mark a span, not a list of writes, so restoring thousands of pickups
        // still costs at most one index update per pigment.
        private int count, firstChanged, endChanged;
        private bool dirty;
        private readonly bool partialUpdates;
        private SubMeshDescriptor visible;
        internal BeadBatch(Transform parent, Mesh bead, Material paint, List<Vector3> centers)
        {
            var baseV = bead.vertices; var baseN = bead.normals; var baseUV=bead.uv; var baseI = bead.triangles;
            count = centers.Count; stride = baseI.Length;
            var vertices = new Vector3[count*baseV.Length]; var normals = new Vector3[vertices.Length]; var uv=new Vector2[vertices.Length];
            original = new int[count*stride]; indices = new int[original.Length];
            order = new int[count]; positions = new int[count];
            for (int j=0;j<count;j++)
            {
                int start=j*baseV.Length;
                for (int i=0;i<baseV.Length;i++) { vertices[start+i]=baseV[i]+centers[j]; normals[start+i]=baseN[i]; uv[start+i]=baseUV[i]; }
                for (int i=0;i<stride;i++) original[j*stride+i]=start+baseI[i];
            }
            partialUpdates = Application.platform == RuntimePlatform.WebGLPlayer && SystemInfo.supports32bitsIndexBuffer;
            mesh = new Mesh {name = paint.name + " inlaid beads"};
            mesh.MarkDynamic();
            if (partialUpdates)
            {
                // SetIndexBufferData copies raw int[] bytes without conversion.
                mesh.SetIndexBufferParams(indices.Length, IndexFormat.UInt32);
                mesh.subMeshCount = 1;
            }
            else if (vertices.Length>65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices=vertices; mesh.normals=normals; mesh.uv=uv; mesh.RecalculateBounds();
            visible = new SubMeshDescriptor(0, indices.Length) {bounds=mesh.bounds, vertexCount=vertices.Length};
            var node=GladeArt.Shape(mesh.name,parent,mesh,paint,Vector3.zero,Vector3.one,false);
            node.GetComponent<MeshRenderer>().receiveShadows = false;
            Reset();
        }
        internal void Reset()
        {
            count=order.Length;
            for (int i=0;i<count;i++) {order[i]=i;positions[i]=i;}
            System.Array.Copy(original,indices,indices.Length);
            firstChanged=0; endChanged=count;
            dirty=true; Flush();
        }
        internal void Take(int id)
        {
            int dest=positions[id]; int last=--count;
            if (dest!=last)
            {
                System.Array.Copy(indices,last*stride,indices,dest*stride,stride);
                order[dest]=order[last]; positions[order[dest]]=dest;
                firstChanged=Mathf.Min(firstChanged,dest);
                endChanged=Mathf.Max(endChanged,dest+1);
            }
            dirty=true;
        }
        internal void Flush()
        {
            if (!dirty) return;
            if (partialUpdates)
            {
                // Tail removal only changes the draw count. A normal swap also
                // patches the destination, leaving all other indices in place.
                int blocks = Mathf.Min(count,endChanged)-firstChanged;
                if (blocks>0)
                    mesh.SetIndexBufferData(indices,firstChanged*stride,firstChanged*stride,blocks*stride);
                visible.indexCount=count*stride;
                mesh.SetSubMesh(0,visible,MeshUpdateFlags.DontRecalculateBounds);
            }
            else mesh.SetTriangles(indices,0,count*stride,0,false);
            firstChanged=count; endChanged=0; dirty=false;
        }
    }
}
