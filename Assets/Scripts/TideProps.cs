using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        readonly Transform[] coat=new Transform[7],arm=new Transform[7],cuff=new Transform[7];
        readonly float[] cloth=new float[14], impulse=new float[14];
        Transform sea,froth,pail,eyeBelow,meterBelow,spout,lace,routeStrip,drips;
        Material eyeArt;
        PushKey gateKey;
        // Open elliptical shells: corrugated outer skin, darker lining, no caps across the cuffs.
        Transform Oilskin(Transform root,string name,float length,float width,float depth,Material material,bool torso)
        {
            var t=Node(root,name,Vector3.zero);const int N=20,M=9;
            var v=new Vector3[(N+1)*(M+1)*2];var uv=new Vector2[v.Length];var tri=new int[N*M*12];
            int k=0;
            for (int side=0;side<2;side++)
            for (int row=0;row<=M;row++)
            for (int j=0;j<=N;j++)
            {
                int i=(side*(M+1)+row)*(N+1)+j;
                float u=j/(float)N,h=row/(float)M,a=u*2*Mathf.PI;
                float crease=1+.061f*Mathf.Cos(7*a+h)+.036f*Mathf.Sin(4*a+13*h);
                float profile=torso ? (row==0 ? .38f : 1-.19f*h+.22f*h*h) : 1-.31f*h;
                float r=crease*profile*(side==0?1:.93f);
                v[i]=V(width*r*Mathf.Cos(a),-h*length+.012f*h*Mathf.Cos(3*a),depth*r*Mathf.Sin(a));
                uv[i]=new Vector2(u,h);
                if (j==N || row==M) continue;
                int b=i+1,c=i+N+1;
                tri[k++]=i;tri[k++]=side==0?b:c;tri[k++]=side==0?c:b;
                tri[k++]=b;tri[k++]=side==0?c+1:c;tri[k++]=side==0?c:c+1;
            }
            var mesh=new Mesh{name=name,vertices=v,uv=uv,triangles=tri};mesh.RecalculateNormals();
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
            return t;
        }
        void HangCoats()
        {
            var rubber=Copy(m.Rubber,new Color(.44f,.59f,.51f),.039f);
            var yellow=Copy(m.Canvas,new Color(.7f,.42f,.089f),.05f);yellow.SetFloat("_Smoothness",.92f);
            float[] z={17.24f,19.36f,20.53f,16.91f,19.27f,20.18f,21.04f};
            for(int i=0;i<7;i++)
            {
                int sign=i<3 ? -1 : 1;
                var at=V(5.73f+sign*1.063f,1.87f,z[i]);
                Tube(wing,"Hook",at+V(0,.118f,0),.012f,.244f,Vector3.zero,m.Rust);
                var b=coat[i]=Moving(Node(wing,"Storm coat "+(i+1),at));
                var mat=i==1 || i==4 || i==6 ? yellow : rubber;
                Oilskin(b,"Skirt",1.21f+.06f*Mathf.Sin(i*6.68f),.177f,.297f,mat,true);
                Tube(b,"Folded collar",Vector3.zero,.122f,.106f,Vector3.zero,mat);
                Box(b,"Seam",V(-sign*.171f,-.605f,0),V(.014f,1.04f,.027f),m.Trim);
                Box(b,"Tape",V(-sign*.165f,-.344f,0),V(.031f,.043f,.44f),m.Canvas);
                var upper=arm[i]=Moving(Node(wing,"Shoulder",at+V(-sign*.091f,-.1f,-.213f)));
                Oilskin(upper,"Sleeve",.434f,.132f,.117f,mat,false);
                var lowerArm=cuff[i]=Moving(Node(wing,"Cuff",at+V(-sign*.091f,-.504f,-.213f)));
                Oilskin(lowerArm,"Wrist",.401f,.097f,.102f,mat,false);
                Oilskin(lowerArm,"Tape",.042f,.077f,.081f,m.Canvas,false).localPosition=V(0,-.32f,0);
                var other=Oilskin(b,"Sleeve",.798f,.095f,.101f,mat,false);
                other.localPosition=V(-sign*.026f,-.131f,.266f);other.localRotation=Quaternion.Euler(-7,0,-sign*9);
            }
        }
        void Blow(float dt)
        {
            bool wind=p.Step==Beat.Draft;
            float t=p.Age;
            int sub=Mathf.Max(1,Mathf.CeilToInt(dt*90)); float h=dt/sub;
            for(int i=0;i<7;i++)
            {
                int sign=i<3 ? 1 : -1;
                bool hanging=i==1 && (p.Step==Beat.Sleeve || wind && t>2.2f);
                float gust=wind && t<3.62f ? .34f+.73f*Mathf.SmoothStep(0,1,(t-.55f)/.5f)+.044f*Mathf.Sin(t*11+i) : 0;
                for(int n=0;n<sub;n++) for(int j=i;j<i+8;j+=7)
                {
                    float target=j==i ? (hanging ? .96f:gust) : cloth[i];
                    impulse[j]+=((target-cloth[j])*(j==i?136:98)-impulse[j]*14)*h;
                    cloth[j]+=impulse[j]*h;
                }
                float lift=cloth[i];
                coat[i].localRotation=Quaternion.Euler(5*lift,8*sign*lift,sign*lift*13);
                var shoulder=arm[i];
                shoulder.localPosition=coat[i].localPosition+V(sign*(.091f+.128f*lift),-.1f+.121f*lift,-.213f);
                float yaw=i==1 ? 27 : Mathf.Sin(i)*12;
                shoulder.localRotation=Quaternion.Euler(0,yaw,sign*(7+81*lift));
                cuff[i].localPosition=shoulder.localPosition+shoulder.localRotation*V(0,-.404f,0);
                cuff[i].localRotation=Quaternion.Euler(0,yaw,sign*(6+83*cloth[i+7]));
            }
        }
        void BuildGallery()
        {
            galleryGate=Moving(Node(wing,"Grille",V(7.44f,0,17.98f)));
            var meshGate=galleryGate.gameObject.AddComponent<BoxCollider>();meshGate.center=V(0,1.125f,0);meshGate.size=V(.119f,2.25f,1.52f);
            for(int i=-5;i<=5;i++) Box(galleryGate,"Bar",V(0,1.125f,i*.146f),V(.047f,2.25f,.027f),m.Rust);
            Box(galleryGate,"Latch",V(0,1.12f,0),V(.16f,.22f,1.52f),m.Trim);
            Plate(galleryGate,"Bypass",V(-.089f,1.12f,0),1.23f,.181f,-90,3);
            var release=Node(galleryGate,"Grille release",V(-.087f,1.395f,0),-90);
            Box(release,"Key housing",Vector3.zero,V(.27f,.27f,.082f),m.Trim);
            gateKey=Hardware.RoundKey(release,V(0,0,.066f),.067f,m,m.Ochre);
            LightBake.NoCast(release);
            Hot(wing,Target.Bypass,V(7.305f,1.15f,17.98f),V(.198f,1.83f,1.46f));
            Box(wing,"Soffit",V(16.25f,2.94f,18.05f),V(17.5f,.2f,3.5f),m.Ceiling,true);
            Box(wing,"Plaster",V(20.675f,1.12f,16.21f),V(8.65f,3.44f,.18f),m.Wall,true);
            Box(wing,"Plaster",V(24.95f,1.12f,18.05f),V(.1f,3.44f,3.5f),m.Door,true);
            Box(wing,"Plaster",V(16.25f,1.12f,19.75f),V(17.5f,3.44f,.1f),m.Wall,true);
            Box(wing,"Salt line",V(16.25f,.32f,19.148f),V(17.5f,.071f,.032f),m.Canvas);
            Box(wing,"Channel",V(16.25f,-.794f,18.05f),V(17.5f,.1f,3.5f),m.Trim);
            // One uninterrupted collider. Bars and pads carry only the visual waterline.
            var tread=Node(wing,"Grate support",V(16.25f,-.052f,17.97f));
            tread.gameObject.AddComponent<BoxCollider>().size=V(17.5f,.104f,3.34f);
            foreach (var span in new[]{new Vector2(7.5f,9.6f),new Vector2(12.55f,14.15f),new Vector2(18.7f,20.4f),new Vector2(23.5f,25)})
            {
                float x=(span.x+span.y)/2;
                Box(wing,"Subfloor",V(x,-.063f,17.97f),V(span.y-span.x,.15f,3.34f),m.Tread);
                for(int j=-1;j<=1;j+=2) Box(wing,"Safe edge",V(x+j*((span.y-span.x)*.5f-.05f),.016f,17.97f),V(.076f,.008f,3.31f),m.Ochre);
            }
            for(int i=0;i<131;i++)
            {
                float x=9.615f+i*.106f;
                if (Span(x)>=0) Box(wing,"Grating",V(x,-.046f,17.97f),V(.032f,.09f,3.3f),m.Rust);
            }
            for(int i=0;i<9;i++) Box(wing,"Track",V(16.25f,-.064f,16.481f+i*.37f),V(17.5f,.083f,.021f),m.Trim);
            Box(wing,"Trough plinth",V(16.25f,.47f,19.25f),V(17.5f,.94f,.169f),m.Trim,true);
            for(int j=0;j<2;j++) Tube(wing,"Handrail",V(16.25f,.93f,16.49f+2.63f*j),.033f,17.5f,V(0,0,90),m.Rust);
            for(int i=0;i<=12;i++) for(int j=0;j<2;j++) Tube(wing,"Post",V(7.71f+1.4f*i,.468f,16.49f+2.63f*j),.027f,.932f,Vector3.zero,m.Rust);
            for(int i=0;i<4;i++)
            {
                float x=8.65f+5.17f*i;
                Box(wing,"Light",V(x,2.742f,17.92f),V(.156f,.078f,1.034f),m.Lens);
                Box(wing,"Rib",V(x,2.64f,19.18f),V(.176f,.4f,1.02f),m.Trim);
                Plate(wing,"Wave",V(x,1.862f,19.667f),1.43f,.22f,180,4);
            }
            sea=Node(wing,"Breaking water",V(16.25f,-.58f,17.97f));
            froth=Node(wing,"Foam",V(16.25f,-.48f,19.053f));
            pail=Moving(Node(wing,"Pail",V(10.68f,.19f,18.19f)));
            Tube(pail,"Pail",Vector3.zero,.178f,.362f,Vector3.zero,m.Rust);
            Tube(pail,"Lip",V(0,.17f,0),.19f,.034f,Vector3.zero,m.Ochre);
            Tube(pail,"Inside",V(0,.187f,0),.164f,.01f,Vector3.zero,m.Trim);
            eyeArt=Copy(tidePrint,Color.white,.106f);
            var bezel=Node(wing,"Inspection dial",V(16.14f,-.262f,17.895f));
            Tube(bezel,"Rim",Vector3.zero,.46f,.081f,Vector3.zero,m.Rust);
            eyeBelow=Moving(Plate(bezel,"Eye",V(0,.052f,0),.693f,.693f,0,2,eyeArt));
            meterBelow=Moving(Plate(bezel,"Cracked meter",V(0,.052f,0),.693f,.693f,0,3,eyeArt));
            eyeBelow.localRotation=meterBelow.localRotation=Quaternion.Euler(-90,270,0);
            lace=Moving(Node(wing,"Left boot",Vector3.zero));
            Tube(lace,"Toe",V(0,.051f,.091f),.074f,.184f,V(90,0,0),m.Trim);
            Tube(lace,"Loose lace",V(-.046f,.085f,.18f),.007f,.261f,V(113,-23,0),m.Canvas);
            Tube(lace,"Loose end",V(-.083f,.022f,.353f),.006f,.137f,V(90,17,0),m.Canvas);
            Box(wing,"Spine",V(14.28f,1.13f,19.43f),V(13.56f,.073f,.385f),m.Rust);
            for(int j=-1;j<=1;j+=2) Box(wing,"Lip",V(14.28f,1.211f,19.43f+j*.19f),V(13.56f,.165f,.027f),m.Door);
            spout=Moving(Node(wing,"Diverter",V(21,1.131f,19.43f)));
            Box(spout,"Bottom",V(1.52f,0,0),V(3.04f,.082f,.401f),m.Rust);
            for(int j=-1;j<=1;j+=2) Box(spout,"Edge",V(1.52f,.09f,j*.2f),V(3.04f,.179f,.035f),m.Ochre);
            Box(spout,"Pointer",V(2.94f,.21f,0),V(.06f,.076f,.458f),m.Canvas);
            Tube(wing,"Receiver",V(24.02f,.66f,19.43f),.264f,.883f,Vector3.zero,m.Trim);
            Tube(wing,"Enamel rim",V(24.02f,1.072f,19.43f),.294f,.047f,Vector3.zero,m.Canvas);
            Box(wing,"White contour",V(24.02f,1.48f,19.66f),V(.093f,.753f,.024f),m.Canvas);
            Plate(wing,"Receiver",V(24.02f,2.054f,19.648f),1.56f,.197f,180,5);
            Tube(wing,"Drive axle",V(24.02f,1.02f,19.119f),.064f,.211f,V(90,0,0),m.Trim);
            wheelHandle=Moving(Node(wing,"Crank",V(24.02f,1.02f,19.039f)));
            Hardware.Turn(wheelHandle,"Wheel rim",Vector3.zero,m.Ochre,32,-.017f,.191f,-.023f,.208f,-.013f,.224f,.013f,.224f,.022f,.209f,.017f,.19f,0,.18f,-.017f,.191f);
            for(int i=0;i<3;i++)
            {
                var spoke=Node(wheelHandle,"Hub",Vector3.zero);
                spoke.localRotation=Quaternion.Euler(0,0,i*120);
                Box(spoke,"Spoke",V(0,.102f,0),V(.032f,.206f,.032f),m.Rust);
            }
            Tube(wheelHandle,"Hub nut",V(0,0,-.021f),.048f,.046f,V(90,0,0),m.Ochre);
            Tube(wheelHandle,"Crank grip",V(0,.195f,-.083f),.034f,.182f,V(90,0,0),m.Rubber);
            Tube(wheelHandle,"Cap",V(0,.195f,-.176f),.032f,.014f,V(90,0,0),m.Ochre);
            lockFinger=Moving(Node(wing,"Wheel lock",V(24.29f,1.02f,19.015f)));
            Box(lockFinger,"Pawl",V(-.061f,0,0),V(.153f,.045f,.042f),m.Rust);
            Tube(lockFinger,"Rivet",V(0,0,-.015f),.037f,.032f,V(90,0,0),m.Ochre);
            LightBake.NoCast(wheelHandle);LightBake.NoCast(lockFinger);
            Hot(wing,Target.Crank,V(24.02f,1.178f,18.947f),V(1.12f,1.063f,.31f));
            routeStrip=Moving(Box(wing,"Feed confirmed",V(11.69f,2.404f,5.336f),V(1.26f,.028f,.027f),m.Lens));
            drips=Moving(Node(wing,"Droplets",V(24.23f,1.19f,19.27f)));
            for(int i=0;i<4;i++) Tube(drips,"Drop",V(0,i*.068f,0),.011f,.029f,Vector3.zero,m.Brine);
        }
    }
}
