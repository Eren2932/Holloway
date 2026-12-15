using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Holloway
{
    public static class Parts
    {
        internal const float HallRepeat=2.1f;
        public static Transform Node(Transform parent, string name, Vector3 pos, float yaw = 0)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0,yaw,0);
            return t;
        }

        public static Transform Box(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool solid = false)
        {
            var t = Node(parent,name,pos);
            var mesh = new Mesh { name = name };
            var vertices = new List<Vector3>(24);
            var uv = new List<Vector2>(24);
            var indices = new List<int>(36);
            // Stable per-piece UVs; never move grain when the door swings.
            Vector3 w = t.position;
            float seed = Mathf.Repeat(w.x*.7548777f+w.z*.5698403f+w.y*.387f,1);
            bool slab = name=="Subfloor" || name=="Soffit";
            bool wall = name=="Plaster" || name=="Scuffed dado";
            // Metres per repeat. Sheet UVs are replaced by the designers after Box returns.
            float metres = mat.name=="Tile" ? 2.15f : mat.name=="Hall" ? HallRepeat :
                mat.name=="Tread" ? 1.6f : mat.name=="Floor" ? 3.35f :
                mat.name=="Lime" ? 2.95f : mat.name=="Slab" ? 3.65f :
                mat.name=="Oak" ? 1.65f : mat.name=="Cotton" ? .63f :
                mat.name=="Steel" || mat.name=="Trim" ? .84f : 1.38f;
            float density=1/metres;
            var offset = new Vector2(Mathf.Repeat(w.x*.31f+w.z*.19f,1),Mathf.Repeat(w.y*.67f+w.z*.43f+seed,1));
            // No vertex-light grid: Lit evaluates point lights and the cone per pixel.
            const int nx=1, ny=1;
            for (int d=0;d<3;d++)
            for (int side=-1;side<=1;side+=2)
            {
                int a=(d+1)%3, b=(d+2)%3;
                int first = vertices.Count;
                for (int y=0;y<=ny;y++)
                for (int x=0;x<=nx;x++)
                {
                    var v = Vector3.zero;
                    v[d] = side*size[d]*.5f;
                    v[a] = side*(x/(float)nx-.5f)*size[a];
                    v[b] = (y/(float)ny-.5f)*size[b];
                    vertices.Add(v);
                    Vector2 plane = d==0 ? new Vector2(v.z,v.y) : d==1 ? new Vector2(v.x,v.z) : new Vector2(v.x,v.y);
                    Vector2 tex = offset+plane*density;
                    if (slab && d==1)
                        tex = new Vector2(v.x+w.x,v.z+w.z)*density;
                    else if (wall && d!=1)
                    {
                        var pt=t.TransformPoint(v);
                        var normal=t.TransformDirection(d==0 ? Vector3.right : Vector3.forward);
                        tex=new Vector2(Mathf.Abs(normal.x)>.5f ? pt.z : pt.x,pt.y)*density;
                    }
                    else if ((name=="Leaf" || name=="Cloakroom") && d==2)
                        tex = new Vector2(.5f+v.x/size.x,.5f+v.y/size.y);
                    uv.Add(tex);
                    if (x==nx || y==ny) continue;
                    int i = first+y*(nx+1)+x;
                    indices.Add(i); indices.Add(i+1); indices.Add(i+nx+1);
                    indices.Add(i+1); indices.Add(i+nx+2); indices.Add(i+nx+1);
                }
            }
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            Attach(t,mesh,mat);
            if (solid) t.gameObject.AddComponent<BoxCollider>().size = size;
            return t;
        }

        public static Transform Tube(Transform parent, string name, Vector3 pos, float radius, float length,
            Vector3 angles, Material mat, bool solid = false)
        {
            var t = Node(parent,name,pos);
            t.localRotation = Quaternion.Euler(angles);
            int sides = radius>=.15f ? 20 : radius>=.035f ? 12 : 8;
            var mesh = new Mesh { name = name };
            var verts = new Vector3[4*sides+2];
            var normals = new Vector3[verts.Length];
            var uv = new Vector2[verts.Length];
            var triangles = new List<int>(96);
            for (int i=0;i<=sides;i++)
            {
                float a = i==sides ? 0 : 2*Mathf.PI*i/sides;
                var radial = new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var edge = radial*radius;
                for (int j=0;j<2;j++)
                {
                    int n = i*2+j;
                    verts[n] = edge+Vector3.up*((j-.5f)*length);
                    normals[n] = radial; // identical on both sides of the UV seam
                    uv[n] = new Vector2(i/(float)sides*Mathf.Max(1,Mathf.Round(2*Mathf.PI*radius/.84f)), j*length/.84f+t.position.y*.33f);
                    if (i<sides)
                    {
                        int cap = n+2*(sides+1);
                        verts[cap] = verts[n];
                        normals[cap] = j==0 ? Vector3.down : Vector3.up;
                        uv[cap] = new Vector2(edge.x,edge.z);
                    }
                }
                if (i==sides) break;
                int k = 2*i;
                triangles.AddRange(new[]{k,k+1,k+2,k+2,k+1,k+3});
                if (i>0 && i<sides-1)
                {
                    int c = 2*(sides+1);
                    triangles.AddRange(new[]{c,c+k,c+k+2,c+1,c+k+3,c+k+1});
                }
            }
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = triangles.ToArray();
            Attach(t,mesh,mat);
            if (solid)
            {
                var col = t.gameObject.AddComponent<CapsuleCollider>();
                col.radius = radius;
                col.height = length;
            }
            return t;
        }

        static void Attach(Transform t, Mesh mesh, Material mat)
        {
            if (!mesh.HasVertexAttribute(VertexAttribute.Normal)) mesh.RecalculateNormals();
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = t.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = mesh.bounds.size.sqrMagnitude<.1156f ? ShadowCastingMode.Off : ShadowCastingMode.On;
            r.receiveShadows = true;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }
    }
}
