using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    // Different from the keeper. Front UVs come from the actual permit in the player's pocket.
    // Local +Z is the wearer's forward direction, hip at origin. Rigid pieces batched per joint.
    sealed class WetCoat
    {
        readonly Transform root,neck,blink,torso,legs,right,left,leftBoot,rightBoot,forearm,threadLoop;
        public Vector3 Fingers => forearm.TransformPoint(V(0,-.315f,.052f));
        public void HasThread(bool on) { if (threadLoop.gameObject.activeSelf!=on) threadLoop.gameObject.SetActive(on); }
        readonly Material coat,hair;
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        internal static Transform Shape(Transform parent,string name,Vector3 at,Vector3 radii,Material mat,bool face=false)
        {
            const int rings=12,n=20;
            var t=Node(parent,name,at);
            var points=new Vector3[(rings+1)*(n+1)]; var uv=new Vector2[points.Length];var norm=new Vector3[points.Length];
            var indices=new int[rings*n*6];int k=0;
            for(int j=0;j<=rings;j++)
            for(int i=0;i<=n;i++)
            {
                int id=j*(n+1)+i;
                float a=(i/(float)n-.5f)*2*Mathf.PI,b=(j/(float)rings-.5f)*3.128f;
                float y=Mathf.Sin(b),x=Mathf.Sin(a)*Mathf.Cos(b),z=Mathf.Cos(a)*Mathf.Cos(b);
                float chin=face && y<0 ? 1+.28f*y : 1;
                float nose=face ? .031f*Mathf.Exp(-a*a*26-(y+.13f)*(y+.13f)*19) : 0;
                points[id]=V(x*radii.x*chin,y*radii.y,z*radii.z+nose);
                norm[id]=V(x/radii.x,y/radii.y,z/radii.z).normalized;
                uv[id]=face ? new Vector2((89-38*x)/1024f,1-(142-55*y)/1024f) : new Vector2(i/(float)n,j/(float)rings);
                if (i==n || j==rings) continue;
                indices[k++]=id;indices[k++]=id+1;indices[k++]=id+n+1;
                indices[k++]=id+1;indices[k++]=id+n+2;indices[k++]=id+n+1;
            }
            var mesh=new Mesh {name=name,vertices=points,normals=norm,uv=uv,triangles=indices};
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
            return t;
        }
        public WetCoat(Transform parent,SurfaceLibrary m,Material paper,Material skin,Material thread)
        {
            root=Node(parent,"Ren   /   17",Vector3.zero);
            torso=Node(root,"Wet jacket",Vector3.zero);
            legs=Node(root,"Boots",Vector3.zero);
            neck=Node(torso,"Head",V(0,.712f,.039f));
            coat=new Material(m.Canvas){color=new Color(.21f,.34f,.37f)};
            hair=new Material(m.Rubber){color=new Color(.13f,.146f,.152f)};
            var portrait=new Material(paper){color=new Color(1,.97f,.92f)};
            portrait.Emit(new Color(.21f,.18f,.15f));
            Shape(torso,"Oilskin",V(0,.269f,0),V(.246f,.379f,.145f),coat);
            Shape(torso,"Yoke",V(0,.478f,0),V(.299f,.116f,.14f),coat);
            Shape(torso,"Collar",V(0,.562f,.005f),V(.164f,.085f,.139f),hair);
            Shape(torso,"Uncut shirt",V(0,.425f,.09f),V(.101f,.17f,.057f),m.Canvas);
            Tube(torso,"Collar",V(0,.584f,.021f),.079f,.132f,Vector3.zero,skin);
            Box(torso,"Zip",V(0,.164f,.146f),V(.016f,.313f,.014f),m.Rust);
            for(int j=0;j<3;j++) Tube(torso,"Stud",V(.012f,.338f+.072f*j,.15f),.009f,.014f,V(90,0,0),m.Trim);
            leftBoot=Node(legs,"Left stride",V(-.119f,0,0));
            rightBoot=Node(legs,"Right stride",V(.119f,0,0));
            for(int j=-1;j<=1;j+=2)
            {
                var boot=j<0 ? leftBoot : rightBoot;
                Shape(torso,"Facing",V(.107f*j,.405f,.124f),V(.048f,.176f,.035f),coat).localRotation=Quaternion.Euler(0,0,-j*21);
                Box(torso,"Reflex",V(.163f*j,.321f,.116f),V(.079f,.032f,.015f),m.Ochre);
                Box(torso,"Webbing",V(.118f*j,.329f,-.126f),V(.042f,.44f,.028f),m.Ochre);
                Shape(boot,"Oilskin leg",V(0,-.32f,0),V(.109f,.41f,.121f),coat);
                Shape(boot,"Boot shaft",V(0,-.668f,.013f),V(.096f,.196f,.109f),hair);
                Shape(boot,"Toe",V(0,-.799f,.059f),V(.105f,.077f,.17f),m.Rubber);
                Shape(neck,"Ear",V(.113f*j,-.018f,-.003f),V(.021f,.042f,.024f),skin);
                Shape(neck,"Side hair",V(.094f*j,.054f,-.05f),V(.038f,.092f,.083f),hair);
            }
            Box(torso,"Pull tab",V(0,.531f,-.149f),V(.27f,.05f,.034f),m.Ochre);
            Shape(neck,"17",V(0,0,.012f),V(.118f,.161f,.121f),portrait,true);
            Shape(neck,"Wet hair",V(0,.103f,-.038f),V(.142f,.108f,.161f),hair);
            Shape(neck,"Nape",V(0,.024f,-.077f),V(.127f,.141f,.08f),hair);
            for(int i=-3;i<=3;i++) Shape(neck,"Locks",V(i*.029f,.112f+.012f*Mathf.Sin(8*i),.083f),V(.029f,.059f,.03f),hair).localRotation=Quaternion.Euler(24,0,36);
            blink=Node(neck,"Blink",Vector3.zero);
            for(int j=-1;j<=1;j+=2) Shape(blink,"Lid",V(.047f*j,-.013f,.125f),V(.029f,.014f,.006f),skin);
            left=Sleeve(-1,skin,m,out var lowerLeft);forearm=lowerLeft;
            right=Sleeve(1,skin,m,out var lowerRight);
            threadLoop=Tube(forearm,"Red thread",V(0,-.28f,.04f),.053f,.012f,Vector3.zero,thread);
            LightBake.NoCast(root);
            LightBake.Finish(root,true,blink,neck,threadLoop,forearm,lowerRight,left,right,leftBoot,rightBoot,legs,torso);
            root.gameObject.SetActive(false);
        }
        Transform Sleeve(int j,Material skin,SurfaceLibrary m,out Transform lower)
        {
            var arm=Node(torso,"Sleeve",V(.245f*j,.47f,0));
            Shape(arm,"Shoulder",V(0,-.149f,0),V(.099f,.234f,.114f),coat);
            lower=Node(arm,"Elbow",V(0,-.29f,0));
            Shape(lower,"Cuff",V(0,-.116f,.036f),V(.081f,.169f,.087f),coat);
            Tube(lower,"Tape",V(0,-.158f,.036f),.084f,.044f,Vector3.zero,m.Ochre);
            Shape(lower,"Palm",V(0,-.28f,.045f),V(.054f,.076f,.032f),skin);
            for(int i=0;i<4;i++) Shape(lower,"Fingers",V((i-1.5f)*.022f,-.363f,.051f),V(.012f,.052f-.003f*i,.014f),skin);
            Shape(lower,"Thumb",V(-j*.052f,-.303f,.066f),V(.014f,.052f,.016f),skin).localRotation=Quaternion.Euler(0,0,-21*j);
            return arm;
        }
        public void Place(Transform parent,Vector3 hip,float yaw,float lie,float sit,float reach,float wipe,Vector3 eye,float time,float stride=0)
        {
            if (root.parent!=parent) root.SetParent(parent,false);
            if (!root.gameObject.activeSelf) root.gameObject.SetActive(true);
            root.localPosition=hip;
            root.localRotation=Quaternion.Euler(0,yaw,0);
            torso.localRotation=Quaternion.Euler((6+1.5f*Mathf.Sin(2.4f*time))*sit,0,-86*lie);
            legs.localRotation=Quaternion.Euler(-59*sit,0,-86*lie);
            leftBoot.localRotation=Quaternion.Euler(21*stride,0,0);
            rightBoot.localRotation=Quaternion.Euler(-21*stride,0,0);
            var to=root.InverseTransformPoint(eye);
            float angle=Mathf.Clamp(Mathf.Atan2(to.x,Mathf.Max(.01f,to.z))*Mathf.Rad2Deg,-39,39);
            neck.localRotation=Quaternion.Euler(-8*reach+2*Mathf.Sin(time*2.4f),angle*(1-lie),-4);
            bool shut=lie>.5f || Mathf.Repeat(time,4.75f)<.129f;
            if (blink.gameObject.activeSelf!=shut) blink.gameObject.SetActive(shut);
            left.localRotation=Quaternion.Euler(-33*sit-66*reach-10*wipe-12*stride,0,-9+17*wipe);
            forearm.localRotation=Quaternion.Euler(-131*wipe,0,21*wipe);
            right.localRotation=Quaternion.Euler(-38*sit-67*reach+12*stride,0,11);
        }
        public void Hide() { if (root.gameObject.activeSelf) root.gameObject.SetActive(false); }
    }
}
