using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Holloway.Parts;

namespace Holloway
{
    // One thin multiplicative mesh per deck, independent of the light count. Local +Z
    // points into the room; these never own a collider or participate in a shadow pass.
    sealed class Waterlines
    {
        static Material runoff;
        readonly List<Vector3> positions=new List<Vector3>();
        readonly List<Vector2> tex=new List<Vector2>();
        readonly List<Color32> tint=new List<Color32>();
        readonly List<int> indices=new List<int>();
        public static void Release() { if (runoff) Object.Destroy(runoff); runoff=null; }
        void Leak(float x,float top,float z,float yaw,float width,float drop,bool oxide=false)
        {
            var corner=new Vector3(x,top,z);
            var right=Quaternion.Euler(0,yaw,0)*Vector3.right*width;
            int first=positions.Count;
            float flip=first%8==0 ? 1 : -1;
            for (int j=0;j<4;j++)
            {
                float u=j%2, v=j/2;
                positions.Add(corner+right*(u-.5f)-Vector3.up*((1-v)*drop));
                tex.Add(new Vector2(.5f+flip*(u-.5f),v));
                tint.Add(oxide ? new Color32(155,83,48,128) : new Color32(57,89,80,0));
            }
            indices.AddRange(new[]{first,first+1,first+2,first+1,first+3,first+2});
        }
        // Ground fixed props without SSAO. Same draw and sampler as the wall marks.
        // The local +Y face sits below the guide paint, not on top of it.
        void Contact(float x,float z,float width,float depth,float yaw=0)
        {
            var center=new Vector3(x,.001f,z);
            var turn=Quaternion.Euler(0,yaw,0);
            int first=positions.Count;
            for (int j=0;j<4;j++)
            {
                float u=j%2,v=j/2;
                positions.Add(center+turn*new Vector3((u-.5f)*width,0,(.5f-v)*depth));
                tex.Add(new Vector2(u,v));
                tint.Add(new Color32(98,105,109,255));
            }
            indices.AddRange(new[]{first,first+1,first+2,first+1,first+3,first+2});
        }
        void Finish(Transform site)
        {
            if (!runoff)
            {
                var shader=Resources.Load<Shader>("HollowayDiffuse");
                runoff=new Material(shader) { name="Runoff" };
                runoff.SetTexture("_BaseMap",SurfaceLibrary.Image("Surfaces/Runoff"));
            }
            var go=Node(site,"Wall deposits",Vector3.zero).gameObject;
            var mesh=new Mesh { name="Seepage" };
            mesh.SetVertices(positions); mesh.SetUVs(0,tex); mesh.SetColors(tint); mesh.SetTriangles(indices,0);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>(); r.sharedMaterial=runoff;
            r.shadowCastingMode=ShadowCastingMode.Off; r.receiveShadows=false;
            r.lightProbeUsage=LightProbeUsage.Off; r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }
        public static void Lower(Transform root,SurfaceLibrary m)
        {
            var a=new Waterlines();
            a.Leak(-2.67f,2.97f,-.099f,180,1.67f,1.88f);
            a.Leak(1.37f,2.97f,-.099f,180,.79f,1.64f,true);
            a.Leak(3.90f,2.99f,-4.68f,-90,1.09f,2.45f);
            a.Leak(-1.25f,2.98f,2.58f,90,1.44f,2.61f);
            a.Leak(1.25f,2.98f,7.12f,-90,1.66f,2.4f,true);
            a.Leak(-4.43f,2.98f,7.401f,180,1.92f,2.38f);
            a.Leak(2.32f,2.97f,11.25f,180,.95f,2.73f,true);
            a.Leak(9.02f,2.97f,11.25f,180,1.93f,2.06f);
            a.Leak(14.42f,2.98f,8.749f,0,1.57f,2.66f);
            a.Leak(8.899f,2.98f,6.74f,-90,1.48f,2.12f,true);
            a.Contact(-3.36f,-4.57f,1.51f,2.91f,-6);
            a.Contact(-1.5f,-2.85f,1.67f,1.39f);
            a.Contact(2.76f,-6.44f,2.56f,1.16f);
            a.Contact(3.52f,-1.37f,1.08f,2.71f);
            a.Contact(-3.48f,5.97f,1.67f,1.39f);
            a.Contact(5.4f,5.52f,2.55f,1.39f);
            for (int i=0;i<3;i++) a.Contact(-4.32f+.78f*i,3.1f,1.03f,1.03f);
            for (int i=0;i<4;i++) a.Contact(4.2f+1.23f*i,2.52f,1.67f,1.23f);
            a.Finish(root);
            Tube(root,"Condensate return",new Vector3(-1.164f,2.76f,2.19f),.039f,4.12f,new Vector3(90,0,0),m.Rust);
            for (int i=0;i<3;i++) Tube(root,"Ferrule",new Vector3(-1.164f,2.76f,.58f+1.53f*i),.051f,.08f,new Vector3(90,0,0),m.Trim);
            Box(root,"Conduit",new Vector3(6.39f,2.83f,11.21f),new Vector3(10.88f,.073f,.083f),m.Trim);
        }
        public static void Arrivals(Transform root,SurfaceLibrary m)
        {
            var a=new Waterlines();
            a.Leak(3.648f,3.51f,6.75f,90,1.76f,3.03f,true);
            a.Leak(3.648f,3.51f,13.67f,90,1.89f,3.29f);
            a.Leak(7.7f,3.5f,16.058f,180,1.13f,2.88f);
            a.Leak(6.48f,3.5f,3.946f,0,2.04f,2.17f,true);
            foreach (float x in new[]{6.95f,8.65f,10.55f})
                for (int side=-1;side<=1;side+=2) a.Contact(x,10+1.98f*side,1.22f,2.7f);
            a.Contact(11.4f,4.554f,5.48f,2.14f);
            a.Contact(14.825f,4.617f,1.79f,1.95f);
            a.Finish(root);
            for (int side=-1;side<=1;side+=2)
                Box(root,"Wall shoe",new Vector3(3.687f,.098f,10+3.87f*side),new Vector3(.098f,.19f,4.77f),m.Trim);
            Box(root,"Wall shoe",new Vector3(9.93f,.078f,3.963f),new Vector3(12.81f,.15f,.068f),m.Trim);
        }
        public static void Intake(Transform root,SurfaceLibrary m)
        {
            var a=new Waterlines();
            a.Leak(4.087f,2.8f,20.53f,90,1.45f,2.61f);
            a.Leak(7.373f,2.8f,21.86f,-90,1.32f,2.06f,true);
            for (int i=0;i<3;i++) a.Leak(11.15f+5.17f*i,2.81f,19.692f,180,2.17f+i*.13f,2.64f,i!=1);
            a.Leak(24.89f,2.81f,17.12f,-90,1.02f,2.58f);
            a.Finish(root);
            Tube(root,"Wet return",new Vector3(16.25f,2.558f,19.568f),.069f,17.25f,new Vector3(0,0,90),m.Rust);
            for (int i=0;i<7;i++) Tube(root,"Ferrule",new Vector3(8.61f+i*2.55f,2.558f,19.568f),.083f,.082f,new Vector3(0,0,90),m.Trim);
            Box(root,"Sill guard",new Vector3(4.11f,.062f,20.88f),new Vector3(.067f,.124f,9.14f),m.Trim);
        }
    }
}
