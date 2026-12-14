using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        Transform nameTag,returned,sato,orange,roll,ptt,needle,routeLamp,transmit,receive;
        Material shimmer;
        void Bench(float x,float z,bool rails)
        {
            var b=Node(hall,rails ? "Stretcher bed" : "Family bench",V(x,0,z));
            var bounds=b.gameObject.AddComponent<BoxCollider>();
            float h=rails ? .27f : .97f;
            bounds.center=V(0,h/2,0); bounds.size=V(.72f,h,2.16f);
            for(int j=-1;j<=1;j+=2)
            {
                Box(b,"Foot",V(0,.034f,j*.86f),V(.78f,.068f,.118f),m.Trim);
                Box(b,"Leg",V(0,rails ? .12f : .23f,j*.86f),V(.114f,rails ? .21f : .44f,.09f),m.Rust);
                Box(b,"Brace",V(0,rails ? .18f : .407f,j*.86f),V(.64f,.071f,.068f),m.Trim);
                if (!rails) Box(b,"Upright",V(.302f,.68f,j*.86f),V(.058f,.59f,.06f),m.Rust);
                else
                {
                    Box(b,"Guide",V(.248f*j,.226f,0),V(.12f,.063f,2.17f),m.Rust);
                    Box(b,"Lip",V(.30f*j,.254f,0),V(.015f,.061f,2.17f),m.Ochre);
                }
            }
            if (rails) return;
            for (int i=0;i<5;i++) Box(b,"Oak slat",V(-.268f+i*.124f,.471f,0),V(.113f,.058f,2.16f),m.Wood);
            for (int i=0;i<3;i++) Box(b,"Backrest",V(.25f,.64f+i*.127f,0),V(.061f,.111f,2.16f),m.Wood);
        }
        void BuildHall()
        {
            Box(hall,"Subfloor",V(9.925f,-.1f,10),V(12.85f,.2f,12.6f),m.Floor,true);
            Box(hall,"Soffit",V(9.925f,3.64f,10),V(12.85f,.2f,12.6f),m.Ceiling,true);
            Box(hall,"Plaster",V(3.57f,1.77f,10),V(.14f,3.54f,12.6f),m.Wall,true);
            Box(hall,"Header",V(16.25f,3,10),V(.2f,1.1f,12.6f),m.Band,true);
            for(int j=-1;j<=1;j+=2)
            {
                Box(hall,"Plaster",V(16.25f,1.24f,10+3.525f*j),V(.2f,2.48f,5.55f),m.Wall,true);
                Box(hall,"Casing",V(16.13f,1.22f,10+.821f*j),V(.084f,2.44f,.142f),m.Trim);
                if (j<0)
                {
                Box(hall,"Plaster",V(9.925f,1.77f,10+6.21f*j),V(12.85f,3.54f,.18f),m.Wall,true);
                Box(hall,"Scuffed dado",V(9.93f,.574f,10+6.1f*j),V(12.84f,1.15f,.075f),m.Band);
                Box(hall,"Chair rail",V(9.93f,1.16f,10+6.07f*j),V(12.84f,.045f,.062f),m.Wood);
                }
                else NorthPartition();
                Tube(hall,"Supply",V(9.96f,3.17f,10+j*5.76f),.099f,12.62f,V(0,0,90),m.Rust);
                Box(hall,"Aisle",V(9.8f,.001f,10+.692f*j),V(11.82f,.002f,.032f),m.Ochre);
                for(int k=0;k<3;k++) Bench(k==0 ? 6.95f : k==1 ? 8.65f : 10.55f,10+1.98f*j,k==0);
                Box(hall,"Track",V(3.796f,1.255f,10+j*1.28f),V(.252f,2.51f,.146f),m.Trim);
                Box(hall,"Rescue leaf",V(3.764f,1.22f,10+j*.61f),V(.2f,2.44f,1.202f),m.Ochre,true);
                for(int k=0;k<4;k++) Box(hall,"Fold",V(3.89f,.26f+k*.598f,10+j*.61f),V(.067f,.072f,1.05f),m.Rust);
                Tube(hall,"Grip",V(3.994f,1.19f,10+.27f*j),.038f,.46f,Vector3.zero,m.Trim);
            }
            Ink(hall,8,V(3.77f,2.774f,10),2.48f,.488f,90);
            Hot(hall,Target.Door,V(3.99f,1.17f,10),V(.21f,1.92f,2.43f));
            shimmer=new Material(m.Trim){color=new Color(.16f,.32f,.37f)};
            for(int i=0;i<8;i++)
                Box(hall,"Water tongue",V(3.96f+i*.121f,.004f,10+.16f*Mathf.Sin(i)),V(.254f,.006f,1.92f-i*.21f),shimmer).localRotation=Quaternion.Euler(0,i*13,0);
            Ink(hall,7,V(6.95f,.128f,10.885f),.616f,.167f,180);
            Hot(hall,Target.Rails,V(6.95f,.262f,10.87f),V(.85f,.44f,.27f));
            Box(hall,"Speaker box",V(8.71f,.219f,8.45f),V(.44f,.281f,.61f),m.Trim);
            for (int i=0;i<7;i++) Box(hall,"Slit",V(8.71f,.123f+i*.031f,8.761f),V(.34f,.01f,.02f),m.Rust);
            for (int i=0;i<4;i++)
            {
                float x=5.66f+2.88f*i;
                Box(hall,"Concrete rib",V(x,3.373f,10),V(.283f,.334f,12.4f),m.Wall);
                for(int j=-1;j<=1;j+=2)
                {
                    float z=10+2.61f*j;
                    Box(hall,"Pendant",V(x,3.097f,z),V(.48f,.19f,1.81f),m.Trim);
                    if ((i==0 && j<0) || (i==3 && j>0)) continue;
                    Box(hall,"Diffuser",V(x,2.978f,z),V(.376f,.064f,1.718f),m.Bulb);
                    for(int k=-3;k<=3;k++) Box(hall,"Guard",V(x,2.94f,z+k*.24f),V(.445f,.038f,.018f),m.Rust);
                }
            }
            // The missing left print continues the exact same eleven steps on the right.
            Box(hall,"Cork",V(10.36f,1.566f,15.989f),V(4.5f,1.46f,.132f),m.Wood,true);
            Ink(hall,20,V(10.36f,2.065f,15.9f),1.91f,.292f,180);
            for(int i=0;i<2;i++)
            {
                float x=10.001f+i*.722f;
                Box(hall,"Mount",V(x,1.452f,15.911f),V(.717f,.717f,.031f),m.Trim);
                var image=Ink(hall,-3-i,V(x,1.452f,15.88f),.708f,.708f,180);
                if (i==0) returned=image;
                for(int j=-1;j<=1;j+=2) for(int k=-1;k<=1;k+=2)
                    Box(hall,"Photo corner",V(x+.33f*j,1.452f+k*.33f,15.861f),V(.061f,.065f,.014f),m.Canvas);
            }
            for(int j=-1;j<=1;j+=2)
            {
                Box(hall,"Programme",V(10.36f+1.43f*j,1.49f,15.89f),V(.596f,.85f,.01f),m.Canvas).localRotation=Quaternion.Euler(0,0,j*7);
                for (int i=0;i<7;i++) Box(hall,"List",V(10.36f+1.43f*j,1.675f-.073f*i,15.872f),V(.418f-.052f*(i%3),.017f,.012f),m.Rust);
            }
            Hot(hall,Target.Album,V(10.36f,1.48f,15.817f),V(1.62f,1.04f,.15f));
            cloakGate=Box(hall,"Cloakroom",V(5.73f,1.201f,15.968f),V(1.685f,2.415f,.255f),m.WardDoor,true);
            Ink(hall,19,V(5.73f,2.637f,15.985f),1.466f,.312f,180);
            Hot(hall,Target.Coats,V(5.73f,1.15f,15.815f),V(1.611f,2.1f,.147f));
            Kiosk();
            LightBake.Finish(hall,true,cloakGate,nameTag,returned,sato,orange,roll,ptt,needle,routeLamp,transmit,receive);
        }
        void Kiosk()
        {
            // Glass is suggested by two dark rebates and the reflection of the tea lamp.
            Box(hall,"Kiosk",V(11.4f,1.396f,4.554f),V(4.38f,2.792f,1.309f),m.Band,true);
            Box(hall,"Wired glass",V(11.36f,1.671f,5.237f),V(4.16f,1.55f,.071f),m.Trim);
            Box(hall,"Counter",V(11.398f,.883f,5.324f),V(4.39f,.104f,.622f),m.Wood,true);
            Ink(hall,9,V(11.752f,2.621f,5.228f),1.563f,.334f);
            sato=Node(hall,"Keeper",V(11.758f,1.49f,5.29f));
            Ink(sato,-5,Vector3.zero,1.29f,1.079f);
            Box(hall,"Sash",V(11.754f,1.017f,5.339f),V(1.54f,.101f,.051f),m.Rust);
            for(int i=0;i<3;i++) Box(hall,"Tea reflection",V(12.465f+i*.029f,1.64f,5.339f),V(.011f,.951f,.012f),i==1?m.Ochre:m.Rust);
            orange=Node(hall,"Peel",V(11.448f,1.091f,5.419f));
            Tube(orange,"Tangerine",Vector3.zero,.081f,.116f,Vector3.zero,m.Ochre);
            Tube(orange,"Peel",V(-.033f,-.083f,.04f),.014f,.15f,V(0,0,-27),m.Ochre);
            Box(hall,"Slot",V(11.73f,.943f,5.541f),V(.791f,.028f,.202f),m.Trim);
            roll=Node(hall,"Route spool",V(11.76f,1.023f,5.523f));
            Tube(roll,"Register roll",Vector3.zero,.071f,.271f,V(0,0,90),m.Canvas);
            Box(roll,"Receipt",V(0,-.064f,.119f),V(.224f,.009f,.286f),m.Canvas);
            Ink(hall,22,V(11.734f,.777f,5.237f),.706f,.151f);
            routeLamp=Node(hall,"Route confirmed",V(11.74f,2.235f,5.305f));
            Ink(routeLamp,21,Vector3.zero,1.064f,.244f);
            Box(routeLamp,"Dot",V(.602f,0,0),V(.056f,.055f,.035f),m.Lens);
            Hot(hall,Target.Spool,V(11.74f,1.07f,5.58f),V(1.05f,.473f,.29f));
            Box(hall,"Board",V(10.236f,1.685f,5.365f),V(1.611f,1.181f,.137f),m.Wood);
            for(int i=0;i<2;i++) Ink(hall,10+i,V(10.598f-.731f*i,2.075f,5.458f),.673f,.165f);
            for(int i=0;i<3;i++)
            {
                float y=1.81f-i*.261f;
                Box(hall,"Slider",V(10.238f,y,5.46f),V(1.46f,.062f,.041f),m.Trim);
                var tag=Ink(hall,12+i,V(i==0 ? 9.867f : 10.598f,y,5.502f),.682f,.203f);
                if (i==1) nameTag=tag;
            }
            Hot(hall,Target.Names,V(10.238f,1.602f,5.548f),V(1.685f,1.16f,.217f));
            Box(hall,"Radio",V(12.975f,1.473f,5.408f),V(.919f,1.01f,.27f),m.Rust);
            Ink(hall,15,V(12.975f,1.818f,5.56f),.673f,.171f);
            Box(hall,"Meter",V(12.975f,1.558f,5.56f),V(.634f,.238f,.03f),m.Canvas);
            needle=Node(hall,"Needle",V(12.975f,1.455f,5.59f));
            Box(needle,"Pointer",V(0,.088f,0),V(.018f,.177f,.012f),m.Trim);
            ptt=Node(hall,"Push to talk",V(12.975f,1.218f,5.61f));
            Box(ptt,"Bar",Vector3.zero,V(.692f,.208f,.127f),red);
            transmit=Ink(hall,16,V(12.975f,2.128f,5.319f),.798f,.194f);
            receive=Ink(hall,17,V(12.975f,2.128f,5.318f),.798f,.194f);
            var tape=Ink(hall,23,V(12.994f,1.705f,5.626f),.879f,.128f);
            tape.localRotation=Quaternion.Euler(0,0,-4);
            Hot(hall,Target.Radio,V(12.975f,1.447f,5.648f),V(.99f,1.16f,.258f));
            Box(hall,"Tea dispenser",V(14.825f,1.097f,4.617f),V(1.128f,2.194f,1.317f),m.Door,true);
            Ink(hall,18,V(14.825f,1.867f,5.292f),.924f,.247f);
            Box(hall,"Tea lamp",V(14.825f,1.65f,5.295f),V(.855f,.051f,.036f),m.Bulb);
            Box(hall,"Cup hatch",V(14.825f,.843f,5.304f),V(.533f,.486f,.055f),m.Trim);
            for (int i=-1;i<=1;i++) Tube(hall,"Selector",V(14.825f+i*.258f,1.332f,5.321f),.061f,.087f,V(90,0,0),m.Ochre);
            Box(hall,"Change",V(14.824f,.572f,5.373f),V(.436f,.028f,.202f),m.Rust);
            for(int i=0;i<2;i++) Tube(hall,"Coin",V(14.787f+i*.067f,.592f,5.414f),.024f,.008f,Vector3.zero,m.Ochre);
            Hot(hall,Target.Tea,V(14.825f,1.202f,5.383f),V(1,1.583f,.17f));
        }
        void AnimateHall()
        {
            float t=Time.time;
            bool moved=(int)p.Step>=(int)Beat.Reply;
            var pos=nameTag.localPosition;
            pos.x=10.598f-.731f*(p.Step==Beat.Reply ? Mathf.SmoothStep(0,1,p.Age/.72f) : moved ? 1 : 0);
            nameTag.localPosition=pos;
            sato.localRotation=Quaternion.Euler(0,0,.55f*Mathf.Sin(t*1.87f)+(p.Step==Beat.Reply ? -2 : 0));
            orange.localRotation=Quaternion.Euler(0,0,11*Mathf.Sin(t*3.7f));
            Show(orange,!moved || p.Step==Beat.Reply && p.Age<3.6f);
            Show(roll,p.Step==Beat.Reply ? p.Age>=8.7f : moved);
            Show(targets[Target.Spool].transform,(int)p.Step>=(int)Beat.Spool);
            Show(routeLamp,(int)p.Step>=(int)Beat.Route);
            Show(returned,p.Mounted);
            bool talking=p.Step==Beat.Sending || p.Step==Beat.Listen;
            Show(transmit,talking); Show(receive,!talking);
            ptt.localPosition=V(12.975f,talking?1.104f:1.218f,5.61f);
            needle.localRotation=Quaternion.Euler(0,0,talking ? -36 : p.Step==Beat.Coast ? -15+18*Mathf.Sin(18*t) : 39);
            shimmer.SetColor("_Glow",new Color(.049f,.097f,.123f)*(.88f+.12f*Mathf.Sin(2.7f*t)));
        }
    }
}
