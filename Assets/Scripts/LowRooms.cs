using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        // All dimensions in hall space. First landing at world 0, inspection pit at -2.7.
        const float Pit=-8.1f;
        Transform serviceGrille,backRun,pit,serviceLeaf,pawl,ribbon,lineLamp,wardScreen;
        AudioSource gateRoll,slideRail,feedTap,returnTap,capSound;
        void BuildLow()
        {
            // Separate root: the hall was already combined. Keep the closed gate in chapters II–V.
            var front=Node(hall,"Service entrance",Vector3.zero);
            serviceGrille=Node(front,"Rolling screen",V(8,0,3.97f));
            Box(serviceGrille,"Screen backing",V(0,1.23f,-.14f),V(2.04f,2.46f,.1f),m.Trim,true);
            for(int i=-7;i<=7;i++) Box(serviceGrille,"Bar",V(.136f*i,1.23f,.084f),V(.028f,2.45f,.068f),m.Rust);
            for(int i=0;i<5;i++) Box(serviceGrille,"Tie",V(0,.09f+.564f*i,.113f),V(2.06f,.061f,.027f),m.Band);
            rollingGrip=Tube(serviceGrille,"Grip",V(.30f,1.31f,.187f),.033f,.66f,Vector3.zero,m.Ochre);
            for(int j=-1;j<=1;j+=2) Tube(serviceGrille,"Bolt",V(.30f,1.31f+j*.29f,.125f),.024f,.147f,V(90,0,0),m.Rust);
            Box(front,"Runner",V(6.94f,2.49f,3.98f),V(4.29f,.11f,.23f),m.Rust);
            Hot(front,Target.ServiceGate,V(8,1.27f,4.108f),V(1.96f,2.13f,.23f));
            Show(targets[Target.ServiceGate].transform,false);
            LightBake.Finish(front,true,serviceGrille);
            gateRoll=foley.Source(serviceGrille,true);

            var run=backRun=Node(hall,"Unmarked side",Vector3.zero);
            Box(run,"Subfloor",V(7.45f,-.1f,2.35f),V(6.9f,.2f,2.7f),m.Tread,true);
            Box(run,"Soffit",V(7.45f,3.06f,2.35f),V(6.9f,.2f,2.7f),m.Ceiling,true);
            Box(run,"Plaster",V(10.9f,1.5f,2.35f),V(.18f,3,2.7f),m.Wall,true);
            Box(run,"Plaster",V(10.2f,1.5f,1),V(1.4f,3,.17f),m.Wall,true);
            Box(run,"Plaster",V(4,1.5f,2.35f),V(.18f,3,2.7f),m.Wall,true);
            Box(run,"Plaster",V(5.25f,1.5f,1),V(2.5f,3,.18f),m.Wall,true);
            Box(run,"Post",V(4.19f,.95f,2.36f),V(.29f,1.9f,1.23f),m.Band,true);
            BuildPost(run);
            Box(run,"Drum bed",V(10,.48f,2.37f),V(1.21f,.96f,1.72f),m.Trim,true);
            Tube(run,"Winch",V(10,1.157f,2.37f),.308f,1.17f,V(90,0,0),m.Rust);
            for(int i=-7;i<=7;i++) Tube(run,"Braid",V(10,1.157f,2.37f+.068f*i),.332f,.052f,V(90,0,0),m.Rubber);
            for(int j=-1;j<=1;j+=2) Tube(run,"Cheek",V(10,1.157f,2.37f+.558f*j),.381f,.068f,V(90,0,0),m.Ochre);
            Tube(run,"Hand brake",V(9.46f,1.08f,2.56f),.024f,.61f,V(0,0,27),m.Rust);
            brakeGrip=Tube(run,"Hand grip",V(9.32f,1.354f,2.56f),.047f,.38f,V(90,0,0),m.Rubber);
            Box(run,"Plaster",V(6.5f,-1.19f,-3.5f),V(.18f,8.62f,9),m.Wall,true);
            Box(run,"Plaster",V(9.5f,-1.19f,-3.5f),V(.18f,8.62f,9),m.Wall,true);
            Flight(run,8,1,0,-8,-5.4f,30);
            Box(run,"Subfloor",V(.25f,-5.5f,-9.5f),V(18.5f,.2f,3),m.Tread,true);
            Box(run,"Soffit",V(.25f,-2.34f,-9.5f),V(18.5f,.2f,3),m.Ceiling,true);
            Box(run,"Plaster",V(.25f,-3.9f,-11),V(18.5f,3,.18f),m.Wall,true);
            Box(run,"Plaster",V(9.5f,-3.9f,-9.5f),V(.18f,3,3),m.Wall,true);
            Box(run,"Plaster",V(.25f,-3.9f,-8),V(12.5f,3,.18f),m.Wall,true);
            Box(run,"Subfloor",V(-7.5f,-5.5f,-2.5f),V(3,.2f,11),m.Tread,true);
            Box(run,"Soffit",V(-7.5f,-2.34f,-2.5f),V(3,.2f,11),m.Ceiling,true);
            Box(run,"Plaster",V(-9,-5.25f,-1.75f),V(.18f,5.9f,18.5f),m.Wall,true);
            Box(run,"Plaster",V(-6,-5.25f,-.25f),V(.18f,5.9f,15.5f),m.Wall,true);
            Flight(run,-7.5f,3,-5.4f,7.5f,Pit,15);
            Box(run,"Inspection header",V(-7.5f,-5.26f,7.5f),V(3,.58f,.21f),m.Trim,true);
            // Back of the ward. No route through this wall into the old playable wing.
            Box(run,"Blue dado",V(-6.108f,-4.88f,-2.51f),V(.045f,1.04f,10.9f),blueTile);
            Box(run,"Maintenance cover",V(-6.16f,-4.06f,-4.43f),V(.094f,1.14f,2.32f),m.Door);
            for(int i=0;i<9;i++) Box(run,"Return air",V(-6.25f,-4.4f+i*.088f,-4.43f),V(.114f,.035f,1.85f),m.Trim);
            wardScreen=Box(run,"Ward shutter",V(-6.351f,-4.06f,-4.43f),V(.061f,1.19f,2.38f),m.Rust);
            Hot(run,Target.WardEcho,V(-6.35f,-4.06f,-4.43f),V(.28f,1.08f,1.82f));
            for(int i=0;i<2;i++)
            {
                float y=-2.91f-.20f*i;
                Tube(run,"Feed",V(.28f,y,-10.43f+i*.26f),.09f,17.72f,V(0,0,90),m.Rust);
                Tube(run,"Ward branch",V(-8.58f+i*.26f,y,-3.72f),.09f,13.43f,V(90,0,0),m.Rust);
                for(int j=0;j<6;j++) Tube(run,"Flange",V(-8.58f+i*.26f,y,-9.89f+2.28f*j),.128f,.083f,V(90,0,0),m.Trim);
            }
            PoolLight(run,8,2.61f,2.4f);PoolLight(run,8,-.11f,-3.5f);
            for(int i=0;i<4;i++) PoolLight(run,7.91f-5.11f*i,-2.87f,-9.41f);
            PoolLight(run,-7.46f,-2.89f,-4.43f);PoolLight(run,-7.46f,-2.89f,1.86f);
            LightBake.Finish(run,true,wardScreen,postLever,relayLamps[0],relayLamps[1],relayLamps[2]);
            pit=Node(run,"Inspection deck",V(0,Pit,0));
            LowerDeck();
            Show(run,false);
        }
        void PoolLight(Transform at,float x,float y,float z)
        {
            Box(at,"Float glass",V(x,y,z),V(.916f,.07f,.208f),m.Lens);
            Box(at,"Lamp bed",V(x,y+.077f,z),V(1.12f,.1f,.285f),m.Trim);
            StationLight.Point(at,V(x,y-.265f,z),new Color(.52f,.84f,.93f),1.34f,4.72f);
        }
        void Flight(Transform at,float x,float z0,float y0,float z1,float y1,int count)
        {
            // The capsule's stepOffset is only 45 mm. Run it on one 31° plane through the
            // nosings, not on 180 mm risers. The two flat landings meet its top face exactly.
            float dz=z1-z0,dy=y1-y0,len=Mathf.Sqrt(dz*dz+dy*dy);
            var middle=V(x,.5f*(y0+y1),.5f*(z0+z1));
            var q=Quaternion.Euler(-Mathf.Atan(dy/dz)*Mathf.Rad2Deg,0,0);
            var slope=Node(at,"Stringers",middle);slope.localRotation=q;
            var walk=slope.gameObject.AddComponent<BoxCollider>();walk.size=V(3,.16f,len);walk.center=V(0,-.08f,0);
            Box(at,"Soffit",middle+Vector3.up*3.06f,V(3,.2f,len),m.Ceiling,true).localRotation=q;
            for(int i=0;i<count;i++)
            {
                var step=V(x,y0+(i+1)*dy/count,(i+.5f)*dz/count+z0);
                Box(at,"Steel tread",step-Vector3.up*.106f,V(2.93f,.212f,.302f),m.Tread);
                Box(at,"Nosing",step+V(0,.002f,.123f*Mathf.Sign(dz)),V(2.74f,.006f,.042f),i%5==0?m.Ochre:m.Rust);
            }
            for(int j=-1;j<=1;j+=2)
            {
                Tube(at,"Handrail",middle+V(j*1.25f,.884f,0),.034f,len,Vector3.zero,m.Rust).localRotation=q*Quaternion.Euler(90,0,0);
                for(int i=0;i<=count;i+=5) Tube(at,"Post",V(x+j*1.25f,y0+.36f+i*dy/count,z0+i*dz/count),.031f,1.059f,Vector3.zero,m.Trim);
            }
        }
        void LowerDeck()
        {
            Box(pit,"Subfloor",V(0,-.1f,10),V(18,.2f,5),m.Tread,true);
            Box(pit,"Soffit",V(0,2.65f,10),V(18,.2f,5),m.Ceiling,true);
            Box(pit,"Plaster",V(-9,1.29f,10),V(.18f,2.58f,5),m.Wall,true);
            Box(pit,"Plaster",V(9,1.29f,10),V(.18f,2.58f,5),m.Wall,true);
            Box(pit,"Plaster",V(1.5f,1.29f,7.5f),V(15,2.58f,.18f),m.Wall,true);
            Box(pit,"Plaster",V(0,1.29f,12.5f),V(18,2.58f,.18f),m.Wall,true);
            // The same x,z as CorridorCues.behind. The first branch follows the old feed.
            Tube(pit,"Hood",V(-.14f,2.311f,8.85f),.334f,.35f,Vector3.zero,m.Rust);
            Tube(pit,"Rim",V(-.14f,2.116f,8.85f),.398f,.077f,Vector3.zero,m.Trim);
            Tube(pit,"Bell",V(-.14f,2.073f,8.85f),.327f,.021f,Vector3.zero,m.Rubber);
            Tube(pit,"Feed elbow",V(.335f,2.327f,8.85f),.086f,.95f,V(0,0,90),m.Rust);
            Tube(pit,"Feed",V(.81f,2.327f,8.16f),.086f,1.42f,V(90,0,0),m.Rust);
            for(int j=0;j<2;j++)
            {
                float x=-1.57f+1.43f*j;
                Tube(pit,"Acoustic branch",V(x,2.296f,9.947f),.087f,2.194f,V(90,0,0),m.Rust);
                Tube(pit,"Downpipe",V(x,1.449f,11.044f),.087f,1.82f,Vector3.zero,m.Rust);
                for(int i=0;i<3;i++) Tube(pit,"Band",V(x,1.63f+.076f*i,11.044f),.103f,.031f,Vector3.zero,i==0 || j==0?m.Ochre:m.Trim);
                Box(pit,"Slipper",V(x,.48f,11.044f),V(.44f,.96f,.42f),m.Trim,true);
                Tube(pit,"Listening cup",V(x,1.303f,10.873f),.139f,.227f,V(90,0,0),m.Ochre);
            }
            Tube(pit,"Cross over",V(-.855f,2.296f,8.85f),.087f,1.43f,V(0,0,90),m.Rust);
            Hot(pit,Target.Inlet,V(-1.57f,1.31f,10.831f),V(.577f,.86f,.39f));
            Hot(pit,Target.ReturnPipe,V(-.14f,1.31f,10.831f),V(.577f,.86f,.39f));
            PoolLight(pit,-7.52f,2.36f,9.06f);PoolLight(pit,-3.75f,2.32f,9.72f);PoolLight(pit,5.48f,2.37f,9.438f);
            StationLight.Point(pit,V(1.65f,1.78f,8.96f),new Color(1,.63f,.34f),.94f,3.58f);
            BuildScreens();
            ServicePortal();
            EvidenceRig();
            LightBake.Finish(pit,true,inspectionCovers[1],inspectionCovers[2],serviceLeaf,pawl,ribbon,lineLamp,vane[0],vane[1],vane[2],flexLine[0],flexLine[1],flexLine[2],flexLine[3]);
            BuildCradle();
            InitEvidence();
            feedTap=foley.Source(targets[Target.Inlet].transform,true);
            returnTap=foley.Source(targets[Target.ReturnPipe].transform,true);
            capSound=foley.Source(Node(pit,"Sounding hood",V(-.14f,2.1f,8.85f)),true);
            slideRail=foley.Source(serviceLeaf,true);
        }
        void ServicePortal()
        {
            Box(pit,"Short cheek",V(2.4f,1.275f,7.9075f),V(.24f,2.55f,.815f),m.Door,true);
            Box(pit,"Pocket",V(2.4f,1.275f,11.2175f),V(.24f,2.55f,2.565f),m.Door,true);
            Box(pit,"Lintel",V(2.4f,2.425f,9.125f),V(.24f,.25f,1.62f),m.Trim,true);
            serviceLeaf=Node(pit,"Service closer",V(Passage.SillX,0,Passage.SillZ),-90);
            Box(serviceLeaf,"Leaf",V(0,1.145f,0),V(1.62f,2.29f,.11f),m.Bulkhead,true);
            for(int j=-1;j<=1;j+=2)
            {
                Tube(serviceLeaf,"Grip",V(-.573f,1.17f,.114f*j),.034f,.43f,Vector3.zero,m.Ochre);
                for(int k=-1;k<=1;k+=2) Tube(serviceLeaf,"Boss",V(-.573f,1.17f+.175f*k,.082f*j),.021f,.077f,V(90,0,0),m.Trim);
            }
            Hot(serviceLeaf,Target.ServiceDoor,V(-.477f,1.17f,0),V(.641f,1.33f,.392f));
            pawl=Node(pit,"Folding keeper",V(2.4f,.133f,8.24f),-90);
            Box(pawl,"Tooth",V(.115f,0,0),V(.316f,.065f,.513f),m.Ochre);
            for(int i=0;i<3;i++) Box(pawl,"Flute",V(.085f+i*.067f,.045f,0),V(.028f,.044f,.51f),m.Rust);
            Tube(pit,"Keeper pin",V(2.4f,.133f,8.24f),.05f,.61f,V(0,0,90),m.Rust);
            Hot(pit,Target.ServiceTooth,V(2.4f,.242f,8.33f),V(.751f,.466f,.512f));
            Box(pit,"Flex box",V(1.13f,.601f,7.744f),V(.554f,.87f,.266f),m.Band);
            Tube(pit,"Socket",V(1.13f,.537f,7.903f),.093f,.176f,V(90,0,0),m.Ochre);
            Hot(pit,Target.LoopLead,V(1.13f,.6f,7.92f),V(.695f,1.01f,.412f));
            ribbon=Box(pit,"Red slit",V(2.12f,.004f,8.414f),V(2.322f,.005f,.101f),red);
            Box(pit,"Foot lamp",V(3.49f,.122f,7.61f),V(.47f,.091f,.06f),red);
            Box(pit,"Control desk",V(5.5f,.523f,8.002f),V(2.58f,1.046f,.78f),m.Door,true);
            Box(pit,"Desk fascia",V(5.5f,1.269f,7.932f),V(2.58f,.468f,.421f),m.Trim);
            for(int i=-1;i<=1;i++)
            {
                Tube(pit,"Bezel",V(5.5f+i*.625f,1.26f,8.184f),.148f,.126f,V(90,0,0),m.Rust);
                Tube(pit,"Dial",V(5.5f+i*.625f,1.26f,8.253f),.118f,.014f,V(90,0,0),m.Canvas);
                Box(pit,"Needle",V(5.5f+i*.625f,1.26f,8.266f),V(.013f,.18f,.011f),m.Rubber).localRotation=Quaternion.Euler(0,0,24*i);
            }
            lineLamp=Box(pit,"Continuity",V(5.5f,1.066f,8.31f),V(.285f,.034f,.068f),m.Bulb);
            Hot(pit,Target.CradleDesk,V(5.5f,1.195f,8.344f),V(2.54f,.742f,.238f));
        }
    }
}
