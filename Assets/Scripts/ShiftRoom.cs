using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        Transform receivingRoom,assembled,cup,ripple,microphone,shard;
        AudioSource underSeat,atCup,doorRail,officeBell;
        AudioClip fourNotes,cough;
        Material plates,blueTile;
        Mori mori;
        Transform Strip(Transform parent,int row,Vector3 pos,float w,float yaw=0)
        {
            var plate=Box(parent,"Stamped plate",pos,V(w,w/8,.012f),plates);
            plate.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=plate.GetComponent<MeshFilter>().sharedMesh;
            var pts=mesh.vertices;var uv=new Vector2[pts.Length];
            for(int j=0;j<pts.Length;j++) uv[j]=new Vector2(.5f-.988f*pts[j].x/w,1-(row+.5f-7.61f*pts[j].y/w)/8);
            mesh.uv=uv;return plate;
        }
        void BuildShift()
        {
            // This is a new sub-tree: don't recombine the already baked hall or kiosk.
            var bay=receivingRoom=Node(hall,"West intake  /  09",Vector3.zero);
            plates=m.Print(SurfaceLibrary.Image("Print/ShiftSigns"));plates.Emit(new Color(.104f,.091f,.062f));
            blueTile=Copy(m.Tile,new Color(.19f,.48f,.67f),.075f);
            var wet=Copy(m.Rubber,new Color(.13f,.24f,.27f),.035f);wet.SetFloat("_Smoothness",.94f);
            // Floor abuts hall at x=3.50. The dogleg reaches the blind side of the cloakroom window.
            Box(bay,"Subfloor",V(.5f,-.1f,14),V(6,.2f,13.4f),blueTile,true);
            Box(bay,"Soffit",V(.5f,3.64f,14),V(6,.2f,13.4f),m.Ceiling,true);
            Box(bay,"Plaster",V(-2.4f,1.77f,14),V(.2f,3.54f,13.4f),m.Wall,true);
            Box(bay,"Plaster",V(.5f,1.77f,7.4f),V(6,3.54f,.2f),m.Wall,true);
            Box(bay,"Plaster",V(.5f,1.77f,20.6f),V(6,3.54f,.2f),m.Wall,true);
            Box(bay,"Plaster",V(3.4f,1.77f,18.5f),V(.2f,3.54f,4.4f),m.Wall,true);
            Box(bay,"Storage return",V(-.52f,1.7f,16.58f),V(3.56f,3.4f,7.84f),m.Door,true);
            Box(bay,"Concrete infill",V(-2.184f,1.48f,10),V(.24f,2.96f,3.6f),m.Wall,true);
            Box(bay,"Switchboard",V(-.62f,1.37f,7.588f),V(1.32f,1.68f,.175f),m.Trim,true);
            for(int j=-1;j<=1;j+=2)
            {
                Box(bay,"Saw cut",V(-2.045f,1.39f,10+1.67f*j),V(.045f,2.78f,.059f),m.Rust);
                Box(bay,"Door lining",V(3.46f,1.213f,10+1.231f*j),V(.112f,2.426f,.071f),m.Trim);
            }
            for(int j=0;j<7;j++)
            {
                Box(bay,"Cut step",V(-2.037f,.13f+.182f*j,9.06f+.292f*j),V(.085f,.046f,.31f),blueTile);
                Box(bay,"Riser",V(-2.04f,.05f+.182f*j,9.205f+.292f*j),V(.058f,.163f,.026f),m.Trim);
            }
            Strip(bay,0,V(-2.033f,2.395f,10),1.744f,90);
            Strip(bay,1,V(-2.031f,2.161f,10),1.744f,90);
            Strip(bay,4,V(-2.031f,1.913f,10),1.291f,90);
            Tube(bay,"Seal wire",V(-2.01f,1.78f,10),.008f,.49f,V(75,0,0),m.Rust);
            Tube(bay,"Crimp",V(-1.993f,1.749f,10.15f),.044f,.064f,V(0,0,90),red);
            Tube(bay,"Cut rail",V(-1.814f,1.057f,11.463f),.043f,.52f,V(0,0,90),m.Rust);
            Tube(bay,"Cut end",V(-1.55f,1.057f,11.463f),.039f,.011f,V(0,0,90),m.Rubber);
            Tube(bay,"Flange",V(-2.025f,1.057f,11.463f),.124f,.091f,V(0,0,90),m.Trim);
            Hot(bay,Target.Stump,V(-1.755f,1.069f,11.463f),V(.62f,.35f,.32f));
            Hot(bay,Target.Concrete,V(-1.958f,2.042f,10),V(.162f,1.019f,1.905f));
            Plaque(bay,10,V(-.62f,1.973f,7.72f),1.037f);
            Box(bay,"Telephone",V(-.69f,1.395f,7.743f),V(.54f,.722f,.145f),m.Band);
            Tube(bay,"Dial",V(-.574f,1.405f,7.83f),.113f,.053f,V(90,0,0),m.Ochre);
            Tube(bay,"Bakelite",V(-.933f,1.406f,7.91f),.042f,.398f,Vector3.zero,m.Rubber);
            for(int j=-1;j<=1;j+=2) Tube(bay,"Cap",V(-.933f,1.406f+j*.197f,7.871f),.069f,.169f,V(90,0,0),m.Rubber);
            Tube(bay,"Torn line",V(-.581f,.92f,7.735f),.017f,.353f,V(0,0,11),m.Rubber);
            for(int j=-1;j<=1;j+=2) Tube(bay,"Bared lead",V(-.546f+j*.02f,.736f,7.735f),.006f,.079f,V(0,0,32*j),j>0?m.Ochre:red);
            for(int j=0;j<14;j++) Box(bay,"Flake",V(-.55f+.32f*Mathf.Sin(j*11),.012f,7.824f+j*.021f),V(.072f,.015f,.052f),m.Wall).localRotation=Quaternion.Euler(0,j*23,6);
            Hot(bay,Target.CutWire,V(-.652f,1.29f,7.902f),V(1.08f,1.432f,.254f));
            for(int path=0;path<2;path++) for(int j=0;j<9;j++)
            {
                bool bare=path==1 && j%2==1;
                float x=-1.769f+j*(path==0?.59f:.56f),z=9.474f+path*1.039f+.142f*(j%2==1?-1:1)+.052f*Mathf.Sin(j*1.76f);
                var sole=Node(bay,bare?"Right foot":"Tread",V(x,.006f,z),90+7*Mathf.Cos(j*4));
                Tube(sole,"Heel",V(0,0,-.094f),bare?.032f:.048f,.006f,Vector3.zero,wet).localScale=V(1,1,1.29f);
                if (bare)
                {
                    Tube(sole,"Arch",V(.019f,0,-.019f),.025f,.006f,Vector3.zero,wet).localScale=V(1,1,1.97f);
                    Tube(sole,"Pad",V(0,0,.05f),.047f,.006f,Vector3.zero,wet).localScale=V(1,1,.79f);
                    for(int k=0;k<5;k++) Tube(sole,"Toe",V(-.039f+.02f*k,0,.112f-.008f*k),.013f-.0014f*k,.007f,Vector3.zero,wet);
                }
                else for(int k=0;k<5;k++) Box(sole,"Lug",V(0,0,-.02f+k*.034f),V(.122f-Mathf.Abs(2-k)*.008f,.007f,.024f),wet);
            }
            Hot(bay,Target.Prints,V(.59f,.043f,10),V(3.67f,.079f,1.78f));
            // West face of the misted pane at the same z and height as the hand in chapter III.
            Plate(bay,"Reversed glass",V(3.274f,1.47f,18.57f),1.69f,1.51f,-90,1,glassFace);
            for(int i=0;i<5;i++) Box(bay,"Dry track",V(3.26f,1.405f,18.49f+i*.038f),V(.013f,.53f-.031f*i,.023f),untouched);
            Strip(bay,7,V(2.26f,1.741f,20.452f),1.87f,180);
            Strip(bay,5,V(3.452f,2.798f,10),2.11f,-90);
            for(int i=0;i<4;i++)
            {
                Box(bay,"Main rib",V(.5f,3.354f,8.64f+3.64f*i),V(5.82f,.29f,.245f),m.Wall);
                Tube(bay,"Hanger",V(1.333f+i*.139f,3.064f,14),.058f,12.97f,V(90,0,0),m.Rust);
            }
            Box(bay,"Lamp",V(.16f,3.08f,10),V(.213f,.056f,1.13f),m.Lens);
            Box(bay,"Exit light",V(2.22f,2.674f,20.38f),V(.54f,.088f,.128f),red);
            StationLight.Point(bay,V(.3f,2.77f,10),new Color(.51f,.82f,.92f),1.52f,5.5f);
            StationLight.Point(bay,V(2.17f,2.33f,18.74f),new Color(1,.22f,.09f),.76f,4.31f);
            var tools=Node(bay,"Shift",Vector3.zero);
            assembled=Strip(tools,2,V(10.239f,2.398f,5.591f),1.588f);
            cup=Node(tools,"Tea",V(14.825f,.69f,5.421f));
            Tube(cup,"Paper",V(0,0,0),.064f,.157f,Vector3.zero,m.Canvas);
            Tube(cup,"Lip",V(0,.076f,0),.069f,.012f,Vector3.zero,m.Paper);
            Tube(cup,"Tea",V(0,.084f,0),.062f,.004f,Vector3.zero,m.Wood);
            ripple=Node(cup,"Ring",V(0,.087f,0));
            for(int j=0;j<14;j++)
            {
                float a=360f*j/14,b=a*Mathf.Deg2Rad;
                Box(ripple,"Arc",V(.052f*Mathf.Sin(b),0,.052f*Mathf.Cos(b)),V(.024f,.0016f,.0033f),m.Lens).localRotation=Quaternion.Euler(0,a,0);
            }
            microphone=Node(tools,"Lower line",V(8.71f,.324f,9.17f));
            Box(microphone,"Handset",Vector3.zero,V(.197f,.286f,.107f),m.Trim);
            for(int i=-2;i<=2;i++) Box(microphone,"Vent",V(0,.063f+.022f*i,.059f),V(.143f,.012f,.011f),m.Rubber);
            Strip(microphone,3,V(0,-.066f,.064f),.192f);
            Tube(microphone,"Flex",V(0,-.156f,-.207f),.013f,.448f,V(80,0,0),m.Rubber);
            Hot(bay,Target.Mouthpiece,V(8.71f,.345f,9.188f),V(.63f,.61f,.258f));
            Hot(bay,Target.SecondVoice,V(9.635f,.943f,8.736f),V(.747f,1.12f,.636f));
            shard=Box(bay,"Blue shard",V(4.43f,.018f,10.45f),V(.218f,.026f,.127f),blueTile);
            shard.localRotation=Quaternion.Euler(0,32,0);
            LightBake.Finish(bay,true,assembled,ripple,cup,microphone,shard);
            mori=new Mori(bay,m,skin,blueTile);
            doorRail=foley.Source(Node(bay,"Seized roller",V(3.73f,.2f,10)),true);
            officeBell=foley.Source(Node(bay,"All present",V(10.24f,2.3f,5.62f)),true);
            atCup=foley.Source(Node(bay,"Vend",V(14.83f,.69f,5.42f)),true);
            underSeat=foley.Source(Node(bay,"Below",V(8.71f,.21f,8.86f)),true);
            underSeat.maxDistance=21;underSeat.spatialBlend=.81f;
            Show(bay,false);
        }
    }
}
