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

        private readonly Mesh mesh;
        private readonly int stride;
        private readonly int[] original, indices, order, positions;
        private int count;
        private bool dirty;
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
            mesh = new Mesh { name = paint.name + " inlaid beads", indexFormat = vertices.Length>65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.MarkDynamic(); mesh.vertices=vertices; mesh.normals=normals; mesh.uv=uv; mesh.RecalculateBounds();
            var node=GladeArt.Shape(mesh.name,parent,mesh,paint,Vector3.zero,Vector3.one,false);
            node.GetComponent<MeshRenderer>().receiveShadows = false;
            Reset();
        }
        internal void Reset()
        {
            count=order.Length;
            for (int i=0;i<count;i++) {order[i]=i;positions[i]=i;}
            System.Array.Copy(original,indices,indices.Length); dirty=true; Flush();
        }
        internal void Take(int id)
        {
            int dest=positions[id]; int last=--count;
            if (dest!=last)
            {
                System.Array.Copy(indices,last*stride,indices,dest*stride,stride);
                order[dest]=order[last]; positions[order[dest]]=dest;
            }
            dirty=true;
        }
        internal void Flush()
        {
            if (!dirty) return;
            mesh.SetTriangles(indices,0,count*stride,0,false); dirty=false;
        }
    }
}
