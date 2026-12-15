using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        Transform pier,shutter,paneHandle,flood,arrow,outlet,looseLoop,onPin,wetTrail,telephone,cover,flag,coil;
        Transform boatLamp,seaLevel,spray,storm,drumA,drumB,shoreGate,threadPass;
        Material zeroPrint,signal,whiteCap;
        WetCoat twin;
        AudioSource breakers,companionSteps;
        Transform wrist,myThread,myPass,hisPass;
        bool zeroLabel;
        Transform Plaque(Transform root,int id,Vector3 at,float width,float yaw=0)
        {
            var plate=Box(root,"Enamel / 0-"+id,at,V(width,width*.25f,.012f),zeroPrint);
            plate.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=plate.GetComponent<MeshFilter>().sharedMesh;
            var v=mesh.vertices;var uv=new Vector2[v.Length];
            for(int i=0;i<v.Length;i++) uv[i]=new Vector2((id%2+.5f-.986f*v[i].x/width)*.5f,
                1-(id/2+.5f-3.84f*v[i].y/width)*.125f);
            mesh.uv=uv;return plate;
        }
        void BuildZero()
        {
            pier=Node(car.parent,"0   /   Storm landing",V(0,2*Deck,0));
            signal=Copy(m.Lens,new Color(.82f,.89f,.92f),2.2f);
            whiteCap=Copy(m.Wash,new Color(.56f,.74f,.76f),.24f);
            Box(pier,"Subfloor",V(11.925f,-.1f,10),V(8.85f,.2f,8),m.Tile,true);
            Box(pier,"Soffit",V(11.925f,3.02f,10),V(8.85f,.2f,8),m.Ceiling,true);
            Box(pier,"Plaster",V(7.59f,1.46f,10),V(.18f,2.92f,8),m.Wall,true);
            Box(pier,"Scuffed dado",V(7.702f,.61f,10),V(.05f,1.22f,8),m.Band);
            Box(pier,"South pocket",V(16.25f,1.46f,7.625f),V(.2f,2.92f,3.25f),m.Wall,true);
            Box(pier,"North pocket",V(16.25f,1.46f,12.375f),V(.2f,2.92f,3.25f),m.Wall,true);
            Box(pier,"Lintel",V(16.25f,2.69f,10),V(.2f,.46f,1.5f),m.Band,true);
            Plaque(pier,11,V(16.135f,2.67f,10),1.33f,-90);
            Plaque(pier,0,V(7.742f,1.92f,10),2.36f,90);
            for(int j=0;j<4;j++)
            {
                float x=8.55f+2.17f*j;
                Box(pier,"Crossbeam",V(x,2.838f,10),V(.16f,.17f,7.88f),m.Trim);
                Box(pier,"Surface drain",V(x,.003f,9.89f),V(.114f,.005f,7.5f),m.Tread);
                for(int k=0;k<9;k++) Box(pier,"Cut-outs",V(x,.006f,6.5f+.81f*k),V(.052f,.005f,.68f),m.Rubber);
            }
            for(int i=0;i<3;i++) Tube(pier,"Return main",V(11.86f,2.65f,12.22f+.18f*i),.058f,8.41f,V(0,0,90),i==1?m.Ochre:m.Rust);
            for(int k=0;k<2;k++)
            {
                var lamp=V(10.14f+3.64f*k,2.68f,10.65f);
                Box(pier,"Ceramic base",lamp,V(1.19f,.09f,.36f),m.Trim);
                Box(pier,"Deck light",lamp+Vector3.down*.08f,V(1.1f,.071f,.31f),k==0?m.Lens:red);
                StationLight.Point(pier,lamp-Vector3.up*.32f,k==0?new Color(.58f,.86f,1):new Color(1,.21f,.08f),1.24f,5.1f);
            }
            BuildVestibule(); BuildJetty();
            // Draw calls for static detail are grouped once. Interactive colliders never move with the artwork.
            LightBake.Finish(pier,true,paneHandle,shutter,flood,arrow,outlet,looseLoop,onPin,wetTrail,telephone,cover,flag,coil,
                boatLamp,seaLevel,spray,storm,drumA,drumB,shoreGate,threadPass);
            twin=new WetCoat(pier,m,print,skin,red);
            breakers=foley.Source(Node(pier,"Surf",V(10.5f,1.4f,2)),true,Surf(),.34f);
            breakers.maxDistance=18;
            companionSteps=foley.Source(Node(hall,"Second footsteps",V(18.88f,.1f,10)),true);
            BuildMirrorHand();
        }
        void BuildMirrorHand()
        {
            wrist=Node(torch.Eye,"Left hand / 17",Vector3.zero);
            Tube(wrist,"Oilskin",V(0,-.109f,.004f),.047f,.154f,Vector3.zero,m.Canvas);
            Tube(wrist,"Cuff",V(0,-.061f,0),.045f,.026f,Vector3.zero,m.Rubber);
            Tube(wrist,"Palm",V(0,-.015f,0),.042f,.069f,Vector3.zero,skin).localScale=V(1,1,.55f);
            for(int i=0;i<4;i++)
            {
                float x=-.028f+i*.018f;
                Tube(wrist,"Knuckle",V(x,.031f,-.002f),.0098f,.056f-.004f*Mathf.Abs(i-2),V(16,0,0),skin);
                Tube(wrist,"Fingertip",V(x,.053f,.013f),.0091f,.024f,V(74,0,0),skin);
            }
            Tube(wrist,"Thumb",V(.033f,.003f,-.011f),.012f,.061f,V(11,0,33),skin);
            myThread=Tube(wrist,"Thread",V(.026f,.036f,-.002f),.011f,.006f,V(16,0,0),red);
            Box(myThread,"End",V(.008f,-.037f,-.006f),V(.002f,.074f,.002f),red).localRotation=Quaternion.Euler(-16,0,5);
            myPass=Ink(wrist,-1,V(.028f,.042f,.023f),.123f,.077f,180);
            hisPass=Ink(wrist,-2,V(.081f,.053f,.035f),.123f,.077f,180);
            hisPass.localRotation=Quaternion.Euler(0,180,-18);
            LightBake.NoCast(wrist);LightBake.Finish(wrist,false,myThread,myPass,hisPass);Show(wrist,false);
        }
        void BuildVestibule()
        {
            Box(pier,"Left jamb",V(9.04f,1.46f,13.85f),V(3.08f,2.92f,.3f),m.Door,true);
            Box(pier,"Right jamb",V(14.285f,1.46f,13.85f),V(4.13f,2.92f,.3f),m.Door,true);
            Box(pier,"Track",V(11.4f,2.64f,13.85f),V(1.64f,.56f,.3f),m.Trim,true);
            Plaque(pier,1,V(11.4f,2.62f,13.685f),1.52f,180);
            // A raised coaming remains solid after the glass runs into its pocket. No route into the flooded shaft.
            Box(pier,"Sill",V(11.4f,.105f,13.5f),V(1.87f,.21f,1.1f),m.Trim,true);
            Box(pier,"Seal",V(11.4f,.22f,13.025f),V(1.89f,.034f,.098f),m.Rubber);
            Box(pier,"Inner basin",V(11.4f,.1f,14.6f),V(1.8f,.2f,1.2f),m.Tread);
            Box(pier,"Storm blind",V(11.4f,1.35f,15.22f),V(1.92f,2.7f,.1f),m.Bulkhead);
            for(int i=0;i<12;i++) Box(pier,"Louvre",V(11.4f,.22f+.19f*i,15.12f),V(1.9f,.074f,.11f),m.Rust);
            for(int j=-1;j<=1;j+=2) Box(pier,"Well",V(11.4f+j*.89f,1.33f,14.61f),V(.15f,2.66f,1.4f),m.Door);
            shutter=Node(pier,"Pressure door",V(11.4f,0,13.58f));
            var pane=Box(shutter,"Cold glass",V(0,1.36f,0),V(1.55f,1.87f,.016f),Resources.Load<Material>("Finishes/Kiosk"));
            LightBake.NoCast(pane);
            for(int j=-1;j<=1;j+=2)
            {
                Box(shutter,"Steel edge",V(.796f*j,1.26f,0),V(.095f,2.24f,.11f),m.Trim);
                Box(shutter,"Rubber rebate",V(.735f*j,1.32f,0),V(.031f,1.83f,.062f),m.Rubber);
                Box(shutter,"Tie",V(0,1.34f+j*.972f,0),V(1.56f,.179f,.115f),m.Rust);
            }
            paneHandle=Node(shutter,"Trapped handle",V(.596f,1.24f,-.13f));
            Tube(paneHandle,"Hub",Vector3.zero,.073f,.22f,V(90,0,0),m.Trim);
            Box(paneHandle,"Grip",V(-.16f,0,-.113f),V(.4f,.059f,.061f),m.Ochre);
            Hot(pier,Target.Pane,V(11.63f,1.33f,13.255f),V(1.27f,1.39f,.23f));
            flood=Node(pier,"Head of water",V(11.4f,2,13.754f));
            Box(flood,"Brine",V(0,-1.09f,0),V(1.61f,2.18f,.17f),m.Brine);
            Box(flood,"Foam",Vector3.zero,V(1.61f,.026f,.171f),whiteCap);
            for(int j=0;j<9;j++) Box(flood,"Bubbles",V(-.66f+.16f*j,.028f*Mathf.Sin(5*j),-.089f),V(.108f,.026f,.019f),m.Wash);
            arrow=Node(pier,"Finger trail",V(11.22f,1.92f,13.559f));
            Box(arrow,"Stroke",Vector3.zero,V(.55f,.019f,.006f),m.Wash);
            for(int i=-1;i<=1;i+=2) Box(arrow,"Stroke",V(-.19f,.051f*i,0),V(.198f,.016f,.006f),m.Wash).localRotation=Quaternion.Euler(0,0,31*i);
            wetTrail=Node(pier,"Seep",V(11.8f,.009f,12.945f));
            Box(wetTrail,"Stream",V(0,0,-.68f),V(.055f,.004f,1.36f),m.Brine);
            Box(pier,"Folded seat",V(8.76f,.72f,13.49f),V(1.22f,1.44f,.41f),m.Trim,true);
            for(int i=0;i<6;i++) Box(pier,"Oak slat",V(8.29f+.19f*i,1.006f,13.248f),V(.176f,.721f,.093f),m.Wood);
            Plaque(pier,3,V(8.76f,1.64f,13.684f),1.09f,180);
            looseLoop=Node(pier,"Lost rod",V(8.8f,.39f,13.19f));
            onPin=Node(pier,"Rod on pin",V(9.925f,1.21f,13.36f));
            foreach(var rod in new[]{looseLoop,onPin})
            {
                for(int k=0;k<12;k++)
                {
                    float a=k*Mathf.PI/6;
                    Box(rod,"Loop",V(.12f*Mathf.Cos(a),.12f*Mathf.Sin(a),0),V(.026f,.07f,.03f),m.Ochre).localRotation=Quaternion.Euler(0,0,k*30);
                }
                Tube(rod,"Link",V(0,-.2f,0),.022f,.187f,Vector3.zero,m.Rust);
            }
            Hot(pier,Target.Loop,V(8.8f,.428f,13.12f),V(.89f,.58f,.22f));
            Box(pier,"Diverter",V(9.925f,1.24f,13.593f),V(.87f,.97f,.21f),m.Band,true);
            Plaque(pier,2,V(9.925f,1.91f,13.686f),1.04f,180);
            Box(pier,"White notch",V(10.244f,1.38f,13.475f),V(.053f,.143f,.03f),m.Wash);
            outlet=Node(pier,"Diverter arm",V(9.925f,1.21f,13.409f));
            Tube(outlet,"Shaft",Vector3.zero,.069f,.2f,V(90,0,0),m.Trim);
            Box(outlet,"Index",V(0,.182f,0),V(.056f,.368f,.047f),m.Ochre);
            Hot(pier,Target.Outlet,V(9.925f,1.26f,13.25f),V(.94f,1,.31f));
            Hot(pier,Target.Shoulder,V(11.25f,.488f,13.135f),V(1.24f,.467f,.285f));
            Hot(pier,Target.Twin,V(11.4f,1.069f,13.14f),V(.91f,1.04f,.314f));
            StationLight.Point(pier,V(11.45f,2.18f,12.8f),new Color(.94f,.84f,.63f),1.21f,3.52f);
            Box(pier,"Phone box",V(13.87f,1.22f,13.497f),V(1.05f,1.58f,.405f),m.Band,true);
            Plaque(pier,6,V(13.87f,1.884f,13.275f),1.012f,180);
            telephone=Node(pier,"Receiver",V(13.78f,1.469f,13.2f));
            Tube(telephone,"Grip",Vector3.zero,.041f,.377f,V(0,0,90),m.Trim);
            for(int i=-1;i<=1;i+=2) Tube(telephone,"Bakelite",V(.202f*i,0,-.043f),.085f,.13f,V(90,0,0),m.Rubber);
            coil=Node(pier,"Slack",V(14.11f,1.42f,13.19f));
            for(int i=0;i<14;i++) Tube(coil,"Coil",V(0,-i*.031f,0),.039f,.02f,Vector3.zero,m.Trim);
            Hot(pier,Target.Receiver,V(13.87f,1.486f,13.105f),V(.94f,.54f,.249f));
            cover=Box(pier,"Cover",V(13.87f,.815f,13.15f),V(.87f,.622f,.071f),m.Rust);
            flag=Plaque(pier,7,V(13.87f,1.01f,13.27f),.864f,180);
            Tube(pier,"Bell",V(13.87f,.757f,13.241f),.119f,.091f,V(90,0,0),m.Ochre);
            Box(pier,"Striker",V(13.79f,.74f,13.181f),V(.34f,.047f,.061f),m.Rust);
            Hot(pier,Target.Striker,V(13.87f,.802f,13.087f),V(.94f,.682f,.226f));
            threadPass=Node(pier,"The frayed one",V(11.49f,.896f,13.076f));
            Ink(threadPass,-2,Vector3.zero,.28f,.175f,180);
            Box(threadPass,"Thread",V(.091f,-.11f,0),V(.012f,.109f,.02f),red);
        }
        void BuildJetty()
        {
            // The protected landing is a different exit, never a shortcut through the wet vestibule.
            Box(pier,"Dry wall",V(8.75f,1.46f,6.09f),V(2.5f,2.92f,.18f),m.Door,true);
            Box(pier,"Dry wall",V(14.175f,1.46f,6.09f),V(4.35f,2.92f,.18f),m.Door,true);
            Box(pier,"Header",V(11,2.673f,6.09f),V(2,.494f,.18f),m.Trim,true);
            Plaque(pier,4,V(11,2.661f,6.19f),1.71f);
            shoreGate=Box(pier,"Weather gate",V(11,1.205f,6.078f),V(2,2.41f,.126f),Resources.Load<Material>("Finishes/Kiosk"),true);
            LightBake.NoCast(shoreGate);
            Box(shoreGate,"Bar",Vector3.zero,V(1.99f,.105f,.18f),m.Ochre);
            Box(shoreGate,"Bumper",V(0,-1,0),V(1.99f,.41f,.18f),m.Band);
            Box(pier,"Subfloor",V(10.5f,-.13f,0),V(9,.26f,12),m.Tread,true);
            Box(pier,"West curb",V(6.09f,.21f,0),V(.18f,.42f,12),m.Trim,true);
            Box(pier,"East curb",V(14.91f,.21f,0),V(.18f,.42f,12),m.Trim,true);
            Box(pier,"End curb",V(10.5f,.21f,-5.91f),V(9,.42f,.18f),m.Trim,true);
            Box(pier,"Blind return",V(6.75f,1.46f,6.09f),V(1.5f,2.92f,.18f),m.Band,true);
            for(int side=-1;side<=1;side+=2)
            {
                float x=10.5f+side*4.41f;
                for(int j=0;j<9;j++) Tube(pier,"Stanchion",V(x,.72f,-5.91f+1.47f*j),.043f,.93f,Vector3.zero,m.Rust);
                for(int j=0;j<2;j++) Tube(pier,"Rail",V(x,.78f+.37f*j,0),.04f,12,V(90,0,0),m.Trim);
                Box(pier,"Lane",V(11+.8f*side,.007f,2.67f),V(.041f,.009f,6.4f),m.Ochre);
            }
            for(int j=0;j<7;j++) Tube(pier,"Stanchion",V(6.09f+1.47f*j,.72f,-5.91f),.044f,.93f,Vector3.zero,m.Rust);
            for(int j=0;j<2;j++) Tube(pier,"Rail",V(10.5f,.78f+.37f*j,-5.91f),.04f,9,V(0,0,90),m.Trim);
            for(int j=0;j<7;j++) Box(pier,"Joint",V(10.5f,.003f,-5.31f+1.671f*j),V(8.7f,.004f,.023f),m.Rust);
            Plaque(pier,5,V(12.1f,1,-5.82f),1.371f);
            Hot(pier,Target.Beacon,V(12.1f,1.03f,-5.706f),V(1.52f,.64f,.18f));
            Box(pier,"Hood",V(8.63f,2.49f,-2.05f),V(4.16f,.145f,2.81f),m.Door,true);
            Box(pier,"Windbreak",V(8.63f,1.23f,-3.351f),V(4.13f,2.46f,.12f),m.Band,true);
            Box(pier,"Post",V(8.65f,.76f,-2.93f),V(2.12f,1.52f,.68f),m.Wood,true);
            Box(pier,"Recorder",V(8.65f,1.388f,-2.551f),V(1.89f,.75f,.149f),m.Door,true);
            Plaque(pier,8,V(8.65f,2.04f,-3.268f),1.86f);
            for(int j=0;j<2;j++)
            {
                float x=8.21f+j*.88f;
                var roll=Node(pier,"Paper roll",V(x,1.456f,-2.41f));
                if (j==0) drumA=roll;else drumB=roll;
                Tube(roll,"Spool",Vector3.zero,.178f,.109f,V(90,0,0),m.Rust);
                for(int i=0;i<3;i++) Box(roll,"Spoke",V(0,0,.06f),V(.327f,.024f,.01f),m.Wash).localRotation=Quaternion.Euler(0,0,i*60);
                Plaque(pier,j==0?10:9,V(x,1.144f,-2.462f),.729f);
            }
            Hot(pier,Target.Recorder,V(8.65f,1.369f,-2.297f),V(1.91f,1.01f,.257f));
            StationLight.Point(pier,V(8.65f,2.19f,-1.93f),new Color(1,.78f,.46f),1.23f,4.88f);
            StationLight.Point(pier,V(11,2.21f,5.48f),new Color(.57f,.78f,1),1.33f,5.89f);
            Box(pier,"Light well",V(8.65f,2.365f,-2.45f),V(1.32f,.061f,.202f),m.Lens);
            seaLevel=Node(pier,"Swell beyond the pier",V(10,-1.02f,0));
            var dark=Copy(m.Brine,new Color(.24f,.39f,.48f),.044f);
            Box(seaLevel,"Black water",V(0,0,-6),V(76,.12f,62),dark);
            spray=Node(pier,"Wave lines",V(10,-.93f,0));
            for(int i=0;i<63;i++) Box(spray,"Spindrift",V(16*Mathf.Sin(i*5.8f),.021f*Mathf.Cos(i*1.91f),-6.3f-i*.231f),V(.45f+.38f*Mathf.Cos(i),.022f,.074f),whiteCap);
            for(int i=0;i<18;i++) Box(pier,"Breakwater",V(5-1.17f*i,-.38f,-8.49f-.92f*i),V(2,2.38f,2.7f),m.Wall).localRotation=Quaternion.Euler(11,i*23,12);
            for(int i=0;i<6;i++)
            {
                Box(pier,"Landing lights",V(4-i*2.9f,1,-9.76f-i*2.4f),V(.099f,.183f,.098f),red);
                Box(pier,"Mooring pile",V(4-i*2.9f,.24f,-9.76f-i*2.4f),V(.22f,1.52f,.22f),m.Trim);
            }
            boatLamp=Node(pier,"Rescue launch",V(14,.68f,-19));
            Box(boatLamp,"Bridge",V(0,-.65f,0),V(2.77f,1.04f,1.66f),m.Trim);
            Box(boatLamp,"Bow",V(0,-1.23f,0),V(5.28f,.81f,2.23f),m.Band);
            Tube(boatLamp,"Mast",Vector3.zero,.044f,2.65f,Vector3.zero,m.Trim);
            Box(boatLamp,"Mast lamp",V(0,1.33f,0),V(.22f,.25f,.22f),signal);
            for(int j=0;j<3;j++) Box(boatLamp,"Window",V(-.76f+j*.76f,-.49f,.84f),V(.58f,.36f,.029f),m.Bulb);
            storm=Node(pier,"Slant rain",Vector3.zero);
            var rain=Copy(m.Wash,new Color(.33f,.45f,.49f),.09f);
            for(int i=0;i<188;i++) Box(storm,"Rain",V(5+Mathf.Repeat(i*5.528f,11),Mathf.Repeat(i*.717f,4.2f),-7+Mathf.Repeat(i*3.723f,12.51f)),V(.006f,.29f,.007f),rain).localRotation=Quaternion.Euler(-16,0,19);
            LightBake.NoCast(storm);LightBake.NoCast(spray);LightBake.NoCast(seaLevel);
        }
    }
}
