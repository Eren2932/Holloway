using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    // Reusable compound models for the runtime-built scene. Front is local +Z.
    static class Hardware
    {
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        static readonly Vector3 Axis=V(90,0,0);
        static readonly Vector3 Across=V(0,0,90);
        public static Transform Turn(Transform root,string name,Vector3 pos,Material mat,int sides,params float[] profile)
        {
            // Sweep (z,radius) pairs; profile can turn inward for a true open bezel.
            int rings=profile.Length/2, stride=sides+1;
            var vertices=new Vector3[stride*rings];var uv=new Vector2[vertices.Length];
            var index=new int[(rings-1)*sides*6];int at=0;
            for (int j=0;j<rings;j++) for(int i=0;i<=sides;i++)
            {
                int k=j*stride+i;
                float a=(i==sides?0:i)*2*Mathf.PI/sides,r=profile[2*j+1];
                vertices[k]=V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,profile[2*j]);
                uv[k]=new Vector2((float)i/sides,(float)j/(rings-1));
                if (j==rings-1 || i==sides) continue;
                index[at++]=k;index[at++]=k+1;index[at++]=k+stride;
                index[at++]=k+1;index[at++]=k+stride+1;index[at++]=k+stride;
            }
            var mesh=new Mesh { name=name,vertices=vertices,uv=uv,triangles=index };mesh.RecalculateNormals();
            var normals=mesh.normals;
            for(int j=0;j<rings;j++) { int n=j*stride;normals[n]=normals[n+sides]=(normals[n]+normals[n+sides]).normalized; }
            mesh.normals=normals;
            var t=Node(root,name,pos);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;LightBake.NoCast(t);return t;
        }
        public static void Frame(Transform label,float width,float height,SurfaceLibrary m,float depth=.026f)
        {
            float rim=Mathf.Min(.019f,height*.083f);
            Box(label,"Pressed back",V(0,0,-.005f-depth*.5f),V(width+rim*2,height+rim*2,depth),m.Trim);
            for(int sign=-1;sign<=1;sign+=2)
            {
                Box(label,"Folded edge",V(0,sign*(height+rim)*.5f,0),V(width+rim*2,rim,.018f),m.Rust);
                Box(label,"End cap",V(sign*(width+rim)*.5f,0,0),V(rim,height,.018f),m.Rust);
                Tube(label,"Screw",V(sign*(width+rim)*.5f,0,.011f),rim*.39f,.006f,Axis,m.Trim);
            }
            LightBake.NoCast(label);
        }
        public static void Trunnion(Transform root,Transform lever,SurfaceLibrary m,float length,float width)
        {
            Tube(root,"Pivot",Vector3.zero,.053f,width+.042f,Across,m.Rust);
            for(int i=-1;i<=1;i+=2)
            {
                float x=i*(width*.5f+.009f);
                Tube(root,"Bearing",V(x,0,0),.065f,.022f,Across,m.Trim);
                Tube(root,"Axle bolt",V(x+.014f*i,0,0),.029f,.013f,Across,m.Ochre);
                Tube(lever,"End stop",V(x,0,length),.049f,.025f,Across,m.Rust);
            }
            for(int i=-3;i<=3;i++) Tube(lever,"Grip rib",V(i*.027f,0,length),.046f,.009f,Across,m.Rubber);
            LightBake.NoCast(root);
        }
        static Material Signal(SurfaceLibrary m)
        {
            var led=new Material(m.Lens);led.Emit(new Color(.093f,.05f,.024f));return led;
        }
        public static PushKey RectKey(Transform root,Vector3 p,float w,float h,SurfaceLibrary m,Material key)
        {
            var frame=Node(root,"Keyway",p);
            Box(frame,"Brushed surround",V(0,0,-.035f),V(w+.066f,h+.061f,.049f),m.Rust);
            Box(frame,"Recess",V(0,0,-.012f),V(w+.02f,h+.021f,.024f),m.Trim);
            var led=Signal(m);
            Box(frame,"Witness",V(0,h*.5f+.019f,-.008f),V(w*.64f,.009f,.012f),led);
            var cap=Box(frame,"Keycap",V(0,0,.013f),V(w,h,.053f),key);
            LightBake.NoCast(frame);
            return PushKey.Mount(cap,Vector3.back*.016f,led);
        }
        public static PushKey RoundKey(Transform root,Vector3 p,float radius,SurfaceLibrary m,Material key)
        {
            var bezel=Node(root,"Push bezel",p);float r=radius;
            Turn(bezel,"Nickel seat",Vector3.zero,m.Rust,20,-.045f,r*1.36f,-.006f,r*1.36f,.001f,r*1.24f,.001f,r*1.04f,-.011f,r);
            var led=Signal(m);
            Turn(bezel,"Ring",Vector3.zero,led,20,.0015f,r*1.21f,.0015f,r*1.065f);
            var cap=Tube(bezel,"Cap",V(0,0,.005f),r,.046f,Axis,key);
            Turn(cap,"Rolled rim",Vector3.zero,key,16,.022f,r,.028f,r,.033f,r*.88f,.033f,.001f).localRotation=Quaternion.Euler(-90,0,0);
            LightBake.NoCast(bezel);
            return PushKey.Mount(cap,Vector3.back*.014f,led);
        }
        public static PushKey Pendant(Transform t,SurfaceLibrary m,Material key)
        {
            var seat=Node(t,"Pendant collar",V(0,.083f,0));seat.localRotation=Quaternion.Euler(-90,0,0);
            return RoundKey(seat,Vector3.zero,.021f,m,key);
        }
        public static PushKey Torch(Transform body,SurfaceLibrary m,Material alloy,Material stripe,out Renderer lit,bool portable)
        {
            Turn(body,"Anodized tail",Vector3.zero,alloy,24,-.149f,.002f,-.149f,.032f,-.144f,.039f,-.125f,.039f,-.119f,.035f);
            Turn(body,"Finned head",Vector3.zero,alloy,24,.054f,.036f,.065f,.043f,.079f,.043f,.09f,.048f,.131f,.048f,.142f,.052f,.151f,.052f,.155f,.049f,.155f,.044f,.148f,.043f,.134f,.043f,.115f,.016f,.111f,.004f);
            for(int i=0;i<5;i++)
                Turn(body,"Cooling land",V(0,0,.083f+i*.007f),alloy,20,0,.043f,.001f,.051f,.003f,.051f,.004f,.044f);
            // A capped tube across the reflector would hide the cone with the beam off.
            Turn(body,"Station band",Vector3.zero,stripe,24,.124f,.047f,.124f,.049f,.13f,.049f,.13f,.047f);
            Tube(body,"Reflector back",V(0,0,.109f),.042f,.004f,Axis,alloy);
            Tube(body,"Emitter",V(0,0,.122f),.013f,.021f,Axis,stripe);
            Turn(body,"Optical seal",Vector3.zero,m.Rubber,24,.147f,.045f,.151f,.044f,.151f,.041f,.146f,.041f);
            var glass=Resources.Load<Material>("Finishes/Kiosk");
            Tube(body,"Optical glass",V(0,0,.15f),.0415f,.0015f,Axis,glass);
            lit=portable ? Tube(body,"Lens",V(0,0,.148f),.041f,.002f,Axis,m.Lens).GetComponent<Renderer>() : null;
            // The witness ring must clear the 36 mm sleeve and grip flutes.
            var button=Node(body,"Side key",V(0,.041f,.027f));button.localRotation=Quaternion.Euler(-90,0,0);
            var key=RoundKey(button,Vector3.zero,.013f,m,stripe);
            button.localScale=V(1,1,.73f);
            LightBake.NoCast(body);return key;
        }
    }
}
