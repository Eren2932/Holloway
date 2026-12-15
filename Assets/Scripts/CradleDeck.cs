using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        // Local +Z faces the sump; the player walks east along the dry (−Z) side.
        const float CentreBay=5.7f, BayPitch=1.74f;
        static float BayX(float bay) => CentreBay+(bay-2)*BayPitch;
        static Target PaneKey(int i) => (Target)((int)Target.LampLeft+i);
        static Target StopKey(int i) => (Target)((int)Target.StopLeft+i);
        readonly Material[] films=new Material[3];
        readonly Transform[] tripArms=new Transform[3],tellTales=new Transform[3];
        Transform workTruck,workLens,basket,apron,oldCuff,frameHands;
        AudioSource workRoll,cartRoll,glassAir,mainKnock;
        static readonly int FilmData=Shader.PropertyToID("_FilmData");
        void BuildCradle()
        {
            // Independent batch, after the parent deck was combined. All moving parts are
            // behind the same solid plinth. There are no moving colliders on the player side.
            var rig=Node(pit,"Pump house / three sights",Vector3.zero);
            Box(rig,"Inspection plinth",V(5.73f,.365f,11.81f),V(6.36f,.73f,1.18f),m.Door,true);
            Box(rig,"Silt",V(5.73f,1.46f,12.366f),V(6.32f,1.61f,.056f),m.Rubber);
            Box(rig,"Seat",V(5.73f,.81f,11.38f),V(6.32f,.19f,.29f),m.Trim);
            Box(rig,"Overhead track",V(5.73f,2.265f,11.46f),V(6.32f,.122f,.24f),m.Trim);
            Tube(rig,"Shared return",V(5.73f,2.418f,11.79f),.088f,6.33f,V(0,0,90),m.Rust);
            for(int j=0;j<2;j++)
            {
                Tube(rig,"Way",V(5.73f,.917f,11.56f+.231f*j),.038f,6.32f,V(0,0,90),m.Rust);
                Box(rig,"Cheek",V(2.84f+j*5.72f,1.475f,11.385f),V(.534f,1.515f,.208f),m.Door);
                Box(rig,"End",V(2.611f+j*6.193f,1.479f,11.90f),V(.091f,1.5f,.89f),m.Trim);
            }
            var glass=Resources.Load<Shader>("SoundingGlass");
            for(int i=0;i<3;i++)
            {
                float x=BayX(i+1);
                var frame=Node(rig,"Inspection port",V(x,0,0));
                for(int j=-1;j<=1;j+=2)
                {
                    Box(frame,"Jamb",V(.826f*j,1.487f,11.395f),V(.084f,1.24f,.177f),m.Rust);
                    Box(frame,"Packing",V(.777f*j,1.487f,11.381f),V(.019f,1.14f,.068f),m.Rubber);
                    Box(frame,"Band",V(0,1.463f+j*.56f,11.39f),V(1.59f,.063f,.123f),m.Rust);
                    for(int k=0;k<5;k++) Tube(frame,"Stud",V(.824f*j,1.013f+.225f*k,11.292f),.024f,.039f,V(90,0,0),m.Trim);
                }
                for(int j=-5;j<=5;j++) Box(frame,"Grille",V(.146f*j,2.117f,11.509f),V(.033f,.218f,.067f),m.Rust);
                for(int j=0;j<3;j++) Box(frame,"Scale",V(.038f*(j-1),.896f,11.218f),V(.012f,j==1?.071f:.034f,.017f),m.Paper);
                var lever=tripArms[i]=Node(frame,"Bell crank",V(0,.721f,11.171f));
                Tube(frame,"Brake drum",V(0,.687f,11.213f),.141f,.114f,V(90,0,0),m.Rust);
                Box(lever,"Lever",V(0,-.071f,-.038f),V(.052f,.201f,.083f),m.Trim);
                Tube(lever,"Pull",V(0,-.167f,-.064f),.039f,.409f,V(0,0,90),m.Ochre);
                var flag=tellTales[i]=Node(frame,"Trembler",V(-.63f,1.954f,11.51f));
                Box(flag,"Tongue",V(0,-.067f,0),V(.036f,.144f,.018f),m.Paper);
                Tube(flag,"Washer",V(0,-.149f,0),.052f,.028f,V(90,0,0),m.Ochre);
                films[i]=new Material(glass){name="Condensation / "+i};
                var pane=Box(frame,"Condensation",V(0,1.46f,11.386f),V(1.571f,1.141f,.006f),films[i]);
                var mesh=pane.GetComponent<MeshFilter>().sharedMesh;
                var vertices=mesh.vertices;var uv=mesh.uv;
                for(int k=0;k<vertices.Length;k++) uv[k]=new Vector2(vertices[k].x/1.571f+.5f,vertices[k].y/1.141f+.5f);
                mesh.uv=uv;LightBake.NoCast(pane);
                Hot(frame,PaneKey(i),V(0,1.504f,11.328f),V(1.532f,1.043f,.169f));
                Hot(frame,StopKey(i),V(0,.661f,11.111f),V(.864f,.531f,.232f));
            }
            workTruck=Node(rig,"Inspection lamp",V(CentreBay,2.13f,11.258f));
            for(int j=-1;j<=1;j+=2)
            {
                Tube(workTruck,"Roller",V(j*.172f,.125f,0),.089f,.112f,V(90,0,0),m.Rust);
                Box(workTruck,"Fork",V(j*.172f,.047f,.011f),V(.058f,.21f,.063f),m.Ochre);
            }
            Tube(workTruck,"Hood",Vector3.zero,.126f,.291f,V(61,0,0),m.Trim);
            workLens=Node(workTruck,"Live lens",V(0,-.075f,.131f));
            Tube(workLens,"Lens",Vector3.zero,.11f,.013f,V(61,0,0),m.Lens);
            Box(workLens,"Tell-tale",V(0,.123f,-.268f),V(.21f,.056f,.031f),m.Bulb);
            StationLight.Point(workLens,V(0,-.129f,.353f),new Color(1,.805f,.555f),1.55f,1.73f);
            basket=Node(rig,"Inspection cradle",V(BayX(.56f),1.08f,11.68f));
            Box(basket,"Bed",V(0,-.061f,0),V(1.04f,.1f,.319f),m.Trim);
            Box(basket,"Rub strip",V(0,-.046f,-.166f),V(.98f,.052f,.029f),m.Ochre);
            Box(basket,"Index",V(0,-.094f,-.192f),V(.028f,.121f,.023f),m.Paper);
            for(int j=-1;j<=1;j+=2)
            {
                Tube(basket,"Bogey",V(j*.4f,-.093f,0),.069f,.294f,V(90,0,0),m.Rust);
                Box(basket,"Hoop",V(j*.495f,.231f,0),V(.049f,.528f,.056f),m.Rust);
                Tube(basket,"Sling",V(j*.495f,.93f,0),.011f,.932f,Vector3.zero,m.Rubber);
                Tube(basket,"Eye",V(j*.495f,.475f,0),.047f,.069f,V(90,0,0),m.Ochre);
            }
            apron=Node(basket,"Hinged board",V(0,0,.158f));
            Box(apron,"Apron",V(0,.176f,0),V(.924f,.352f,.036f),m.Tread);
            Tube(apron,"Hem",V(0,.343f,0),.027f,.932f,V(0,0,90),m.Ochre);
            for(int j=-2;j<=2;j++) Box(apron,"Slot",V(.159f*j,.171f,-.024f),V(.071f,.231f,.011f),m.Rubber);
            BuildPocket(rig);
            LightBake.Finish(rig,true,workLens,workTruck,apron,basket,oldCuff,frameHands,
                tripArms[0],tripArms[1],tripArms[2],tellTales[0],tellTales[1],tellTales[2]);
            workRoll=foley.Source(workTruck,true);cartRoll=foley.Source(basket,true);
            glassAir=foley.Source(frameHands,true);
            mainKnock=foley.Source(Node(rig,"Common stock",V(CentreBay,2.34f,11.52f)),false);
        }
        void BuildPocket(Transform rig)
        {
            var canvas=new Material(m.Canvas){color=new Color(.53f,.293f,.099f)};
            oldCuff=Node(rig,"White band",V(BayX(1)-.49f,1.13f,12.205f));
            Tube(oldCuff,"Elbow",V(.186f,0,0),.105f,.411f,V(0,0,90),canvas);
            Tube(oldCuff,"Sleeve",V(.561f,0,0),.089f,.389f,V(0,0,90),canvas);
            for(int j=0;j<3;j++) Tube(oldCuff,"Fold",V(.29f+.064f*j,0,0),.112f,.029f,V(0,0,79+j*9),canvas);
            Tube(oldCuff,"Old stripe",V(.588f,0,0),.093f,.074f,V(0,0,90),m.Paper);
            Box(rig,"Loose facing",V(BayX(1)+.487f,1.26f,12.019f),V(.647f,.674f,.056f),m.Rust).localRotation=Quaternion.Euler(0,0,9);
            // Leave the inside of this sheet and the wrist hidden until the lift (VI.19).
            Tube(rig,"Chased edge",V(BayX(3),1.397f,12.171f),.044f,1.26f,V(0,0,90),m.Rust);
            frameHands=Node(rig,"Frame / both hands",V(BayX(3),1.398f,12.168f));
            for(int j=-1;j<=1;j+=2)
            {
                Box(frameHands,"Palm",V(.213f*j,-.032f,.067f),V(.116f,.115f,.045f),skin);
                for(int i=0;i<5;i++)
                {
                    float x=(.213f+.023f*(i-2))*j;
                    float len=.073f-.006f*Mathf.Abs(i-2);
                    Tube(frameHands,"Bent finger",V(x,.051f,0),.0114f,.112f,V(90,0,0),skin);
                    Tube(frameHands,"Pressure",V(x,.051f-.5f*len,-.054f),.0118f,len,V(14,0,0),skin);
                }
            }
        }
    }
}
