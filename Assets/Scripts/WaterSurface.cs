using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Holloway
{
    // Final, opaque Lit meshes. Build once after the static batches, never on Tide().
    // A strip runs along X. Within each cross-section vertices run towards +Z.
    sealed class WaterSurface
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> triangles=new List<int>();

        void Strip(int columns,int rows)
        {
            int first=vertices.Count-columns*rows;
            for (int i=0;i<columns-1;i++)
            for (int j=0;j<rows-1;j++)
            {
                int a=first+i*rows+j, b=a+rows;
                triangles.Add(a); triangles.Add(a+1); triangles.Add(b);
                triangles.Add(b); triangles.Add(a+1); triangles.Add(b+1);
            }
        }
        void Finish(Transform root,Material mat)
        {
            var mesh=new Mesh { name=root.name };
            mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.UploadMeshData(true);
            root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=root.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial=mat; r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=true; r.lightProbeUsage=LightProbeUsage.Off;
            r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }
        public static void Seep(Transform hall,SurfaceLibrary m)
        {
            // The same grout lines continue under the film. The aisle stripes are outside it.
            var film=new Material(m.Hall) { name="Wet grout" };
            film.SetColor("_BaseColor",new Color(.68f,.735f,.74f));
            film.SetTexture("_BumpMap",m.Brine.GetTexture("_BumpMap"));
            film.SetTexture("_MetallicGlossMap",m.Brine.GetTexture("_MetallicGlossMap"));
            film.SetFloat("_BumpScale",.82f);
            var patch=new WaterSurface();
            const int columns=49;
            for (int i=0;i<columns;i++)
            {
                float u=i/(float)(columns-1), x=3.84f+1.59f*u;
                float middle=10+.10f*Mathf.Sin(9*u)+.046f*Mathf.Sin(20*u);
                float width=.014f+(.51f-.19f*u+.05f*Mathf.Sin(16*u))*Mathf.Sqrt(1-u);
                for (int side=-1;side<=1;side+=2)
                {
                    float z=middle+side*width*(1+.15f*Mathf.Sin(29*u+side)+.07f*Mathf.Sin(73*u-side));
                    z=Mathf.Clamp(z,9.35f,10.65f);
                    var pt=new Vector3(x,.0035f,z);
                    patch.vertices.Add(pt);
                    var world=hall.TransformPoint(pt);
                    patch.uv.Add(new Vector2(world.x,world.z)/Parts.HallRepeat);
                }
            }
            patch.Strip(columns,2);
            patch.Finish(Parts.Node(hall,"Water under rescue door",Vector3.zero),film);
        }

        // Steep lower skirts connect the warning at the salt mark to the low water.
        // Only the broken lip is pale; the lower flanks sample clear, dark brine.
        static readonly float[] crossZ={-.265f,-.184f,-.125f,-.068f,-.019f,.034f,.086f,.147f,.209f};
        static readonly float[] crossY={-.91f,-.29f,-.08f,.008f,.051f,.038f,-.012f,-.23f,-.91f};
        static readonly float[] crossV={.01f,.19f,.32f,.425f,.50f,.56f,.683f,.805f,.99f};
        void Reach(float left,float right,bool breaking)
        {
            int steps=Mathf.CeilToInt((right-left)/.145f);
            int rows=breaking ? crossZ.Length : 10;
            for (int i=0;i<=steps;i++)
            {
                float x=Mathf.Lerp(left,right,i/(float)steps);
                float end=i==0 || i==steps ? 1 : 0;
                float slope=.024f*Mathf.Sin(5.37f*x)+.013f*Mathf.Sin(13.1f*x);
                float bend=.063f*Mathf.Sin(4.19f*x)+.027f*Mathf.Cos(10.5f*x);
                for (int j=0;j<rows;j++)
                {
                    float z=breaking ? crossZ[j]+bend : Mathf.Lerp(-1.67f,1.67f,j/(float)(rows-1));
                    float y=breaking ? crossY[j]+slope-.9f*end :
                        .065f+.022f*Mathf.Sin(5.3f*z+2.8f*x)+.014f*Mathf.Sin(7*x-3.9f*z)-.36f*end;
                    vertices.Add(new Vector3(x-16.25f,y,z));
                    uv.Add(breaking ? new Vector2(x/1.43f,crossV[j]) : new Vector2(x,z)/1.39f);
                }
            }
            Strip(steps+1,rows);
        }
        public static void Gallery(Transform sea,Transform froth,SurfaceLibrary m)
        {
            var sheet=new WaterSurface(); var ridge=new WaterSurface();
            foreach (var reach in new[]{new Vector2(9.6f,12.55f),new Vector2(14.15f,18.7f),new Vector2(20.4f,23.5f)})
            {
                sheet.Reach(reach.x,reach.y,false);
                ridge.Reach(reach.x,reach.y,true);
            }
            sheet.Finish(sea,m.Brine); ridge.Finish(froth,m.Wash);
        }
    }
}
