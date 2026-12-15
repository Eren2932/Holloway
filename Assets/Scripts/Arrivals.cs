using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        readonly Transform[] yellowLeaves=new Transform[2];
        Transform moriTag,nameTag,returned,orange,roll,shiftHandle,needle,routeLamp,transmit,receive;
        SatoPerformance keeper;
        readonly Transform[] rescueGrips=new Transform[2];
        int testedGrip;
        float tugStart=-1;
        void TestSeal()
        {
            if (tugStart>=0) return;
            var eye=torch.Eye;
            float z=eye.position.z+eye.forward.z*(3.994f-eye.position.x)/Mathf.Min(-.01f,eye.forward.x);
            testedGrip=z<10 ? 0 : 1;
            tugStart=Time.time;
        }
        PushKey radioKey;
        readonly PushKey[] teaKeys=new PushKey[3];
        bool radioInitialised;
        public void SyncKeeper(VoiceTrack voice,bool blocked,float dt)
        {
            if (keeper && hall.gameObject.activeInHierarchy) keeper.Sync(p,torch.Eye,voice,blocked,dt);
        }
        void SelectTea()
        {
            // One existing sight target. Use the actual reticle at the selector plane.
            var eye=torch.Eye;float forward=eye.forward.z;
            float x=forward<-.01f ? eye.position.x+eye.forward.x*(5.348f-eye.position.z)/forward : 14.825f;
            teaKeys[Mathf.Clamp(1+Mathf.RoundToInt((x-14.825f)/.258f),0,2)].Tap();
        }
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
            Box(hall,"Subfloor",V(9.925f,-.1f,10),V(12.85f,.2f,12.6f),m.Hall,true);
            Box(hall,"Soffit",V(9.925f,3.64f,10),V(12.85f,.2f,12.6f),m.Ceiling,true);
            Box(hall,"Plaster",V(3.57f,1.77f,6.25f),V(.14f,3.54f,5.1f),m.Wall,true);
            Box(hall,"Plaster",V(3.57f,1.77f,13.75f),V(.14f,3.54f,5.1f),m.Wall,true);
            Box(hall,"Header",V(3.57f,2.98f,10),V(.14f,1.12f,2.4f),m.Wall,true);
            Box(hall,"Header",V(16.25f,3,10),V(.2f,1.1f,12.6f),m.Band,true);
            var yellow=new Material(m.Ochre);yellow.SetFloat("_Smoothness",.44f);
            for(int j=-1;j<=1;j+=2)
            {
                Box(hall,"Plaster",V(16.25f,1.24f,10+3.525f*j),V(.2f,2.48f,5.55f),m.Wall,true);
                Box(hall,"Casing",V(16.13f,1.22f,10+.821f*j),V(.084f,2.44f,.142f),m.Trim);
                if (j<0)
                {
                    // Service opening x=7..9. The grille is solid even before the VI wing is active.
                    Box(hall,"Plaster",V(5.25f,1.77f,3.79f),V(3.5f,3.54f,.18f),m.Wall,true);
                    Box(hall,"Plaster",V(12.675f,1.77f,3.79f),V(7.35f,3.54f,.18f),m.Wall,true);
                    Box(hall,"Gate head",V(8,3,3.79f),V(2,1.08f,.18f),m.Trim,true);
                    Box(hall,"Scuffed dado",V(12.675f,.574f,3.9f),V(7.35f,1.15f,.075f),m.Tile);
                    Box(hall,"Chair rail",V(12.675f,1.16f,3.93f),V(7.35f,.045f,.062f),m.Wood);
                }
                else NorthPartition();
                Tube(hall,"Supply",V(9.96f,3.17f,10+j*5.76f),.099f,12.62f,V(0,0,90),m.Rust);
                Box(hall,"Aisle",V(9.8f,.001f,10+.692f*j),V(11.82f,.002f,.032f),m.Ochre);
                for(int k=0;k<3;k++) Bench(k==0 ? 6.95f : k==1 ? 8.65f : 10.55f,10+1.98f*j,k==0);
                Box(hall,"Track",V(3.796f,1.255f,10+j*1.28f),V(.252f,2.51f,.146f),m.Trim);
                var half=yellowLeaves[j<0?0:1]=Node(hall,"Sliding frame",Vector3.zero);
                Box(half,"Rescue leaf",V(3.764f,1.22f,10+j*.61f),V(.2f,2.44f,1.222f),yellow,true);
                for(int k=0;k<4;k++) Box(half,"Fold",V(3.89f,.26f+k*.598f,10+j*.61f),V(.067f,.072f,1.05f),m.Rust);
                var grip=rescueGrips[j<0?0:1]=Node(half,"Rescue handle",V(3.994f,1.19f,10+.27f*j));
                Tube(grip,"Grip",Vector3.zero,.038f,.46f,Vector3.zero,m.Trim);
                for(int k=-1;k<=1;k+=2)
                {
                    Tube(half,"Backing rose",V(3.874f,1.19f+.19f*k,10+.27f*j),.067f,.02f,V(0,0,90),m.Rust);
                    Tube(grip,"Return",V(-.074f,.19f*k,0),.026f,.15f,V(0,0,90),m.Trim);
                }
                LightBake.NoCast(grip);
            }
            Ink(hall,8,V(3.77f,2.774f,10),2.48f,.488f,90);
            Hot(hall,Target.Door,V(3.99f,1.17f,10),V(.21f,1.92f,2.43f));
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
            for(int sign=-1;sign<=1;sign+=2)
            {
                Box(hall,"Album rail",V(10.36f,1.566f+sign*.705f,15.901f),V(4.5f,.054f,.064f),m.Trim);
                Box(hall,"Album edge",V(10.36f+sign*2.217f,1.566f,15.901f),V(.057f,1.36f,.064f),m.Wood);
            }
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
            StationLight.Arrivals(hall);
            Waterlines.Arrivals(hall,m);
            LightBake.Finish(hall,true,cloakGate,nameTag,returned,shiftHandle,orange,roll,needle,routeLamp,transmit,receive,rescueGrips[0],rescueGrips[1],yellowLeaves[0],yellowLeaves[1],moriTag);
            WaterSurface.Seep(hall,m);
        }
        void Kiosk()
        {
            // Solid plinth below the counter and real opening, not an opaque block behind the pane.
            Box(hall,"Kiosk base",V(11.4f,.452f,5.119f),V(4.38f,.904f,.179f),m.Band,true);
            Box(hall,"Desk liner",V(11.754f,.891f,4.967f),V(1.53f,.032f,.228f),m.Wood);
            Box(hall,"Rear lining",V(11.4f,1.70f,3.973f),V(4.38f,1.88f,.096f),m.Trim);
            Box(hall,"Hood",V(11.4f,2.469f,4.554f),V(4.38f,.646f,1.309f),m.Band,true);
            Box(hall,"Roster back",V(10.085f,1.532f,4.554f),V(1.75f,1.282f,1.309f),m.Trim,true);
            Box(hall,"Radio back",V(13.067f,1.532f,4.554f),V(1.046f,1.282f,1.309f),m.Trim,true);
            Box(hall,"Counter",V(11.398f,.883f,5.324f),V(4.39f,.104f,.622f),m.Wood,true);
            Box(hall,"Counter nose",V(11.398f,.892f,5.632f),V(4.39f,.076f,.036f),m.Rust);
            Ink(hall,9,V(11.752f,2.621f,5.228f),1.563f,.334f);
            for(int j=-1;j<=1;j+=2)
            {
                Box(hall,"Steel jamb",V(11.754f+j*.769f,1.536f,5.237f),V(.061f,1.227f,.166f),m.Rust);
                Box(hall,"Glazing bar",V(11.754f,1.563f+j*.539f,5.242f),V(1.54f,.085f,.188f),m.Rust);
                Box(hall,"Rubber seal",V(11.754f+j*.737f,1.56f,5.273f),V(.016f,1.032f,.03f),m.Rubber);
            }
            var pane=Box(hall,"Kiosk glass",V(11.754f,1.563f,5.26f),V(1.504f,1.044f,.009f),Resources.Load<Material>("Finishes/Kiosk"));
            // Limit the torch against the glass rather than the rear wall.
            pane.gameObject.AddComponent<BoxCollider>().size=V(1.504f,1.044f,.009f);
            var window=pane.GetComponent<MeshFilter>().sharedMesh;
            var verts=window.vertices;var tex=new Vector2[verts.Length];
            for(int i=0;i<tex.Length;i++) tex[i]=new Vector2(.5f-verts[i].x/1.504f,.5f+verts[i].y/1.044f);
            window.uv=tex;LightBake.NoCast(pane);
            var model=Object.Instantiate(Resources.Load<GameObject>("Keeper/Sato"),hall,false);
            model.transform.localPosition=V(11.758f,0,4.61f);
            keeper=model.GetComponent<SatoPerformance>();
            // The fist curls around the lever at (-.355,1.356,.333) in the rig's bind frame.
            var stick=Node(hall,"Pressure handle",V(11.403f,1.356f,4.943f));
            Tube(stick,"Rod",V(0,-.204f,0),.016f,.463f,Vector3.zero,m.Rust);
            Tube(stick,"Grip",V(0,.122f,0),.021f,.217f,Vector3.zero,m.Rubber);
            Tube(stick,"Ferrule",V(0,.232f,0),.024f,.014f,Vector3.zero,m.Ochre);
            Tube(stick,"Socket",V(0,-.426f,0),.062f,.071f,Vector3.zero,m.Trim);
            LightBake.NoCast(stick);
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
                if (i==2) moriTag=tag;
            }
            Box(hall,"Changeover",V(10.238f,1.125f,5.457f),V(.39f,.114f,.065f),m.Rust);
            shiftHandle=Node(hall,"Shift latch",V(10.238f,1.125f,5.492f));
            Tube(shiftHandle,"Toggle",V(0,0,.054f),.016f,.108f,V(90,0,0),m.Rust);
            Tube(shiftHandle,"Knob",V(0,0,.102f),.032f,.065f,Vector3.zero,m.Ochre);
            Hot(hall,Target.Names,V(10.238f,1.602f,5.548f),V(1.685f,1.182f,.248f));
            Box(hall,"Radio",V(12.975f,1.473f,5.408f),V(.919f,1.01f,.27f),m.Rust);
            Ink(hall,15,V(12.975f,1.818f,5.56f),.673f,.171f);
            Box(hall,"Meter",V(12.975f,1.558f,5.56f),V(.634f,.238f,.03f),m.Canvas);
            needle=Node(hall,"Needle",V(12.975f,1.455f,5.59f));
            Box(needle,"Pointer",V(0,.088f,0),V(.018f,.177f,.012f),m.Trim);
            radioKey=Hardware.RectKey(hall,V(12.975f,1.218f,5.591f),.692f,.208f,m,red);
            for(int j=-2;j<=2;j++) Box(radioKey.transform,"PTT rib",V(j*.083f,0,.028f),V(.012f,.148f,.007f),m.Rubber);
            transmit=Ink(hall,16,V(12.975f,2.128f,5.319f),.798f,.194f);
            receive=Ink(hall,17,V(12.975f,2.128f,5.318f),.798f,.194f);
            var tape=Ink(hall,23,V(12.994f,1.705f,5.626f),.879f,.128f);
            tape.localRotation=Quaternion.Euler(0,0,-4);
            Hot(hall,Target.Radio,V(12.975f,1.447f,5.648f),V(.99f,1.16f,.258f));
            Box(hall,"Tea dispenser",V(14.825f,1.097f,4.617f),V(1.128f,2.194f,1.317f),m.Door,true);
            Ink(hall,18,V(14.825f,1.867f,5.292f),.924f,.247f);
            Box(hall,"Tea lamp",V(14.825f,1.65f,5.295f),V(.855f,.051f,.036f),m.Bulb);
            Box(hall,"Cup hatch",V(14.825f,.843f,5.304f),V(.533f,.486f,.055f),m.Trim);
            for (int i=-1;i<=1;i++) teaKeys[i+1]=Hardware.RoundKey(hall,V(14.825f+i*.258f,1.332f,5.316f),.059f,m,m.Ochre);
            Box(hall,"Change",V(14.824f,.572f,5.373f),V(.436f,.028f,.202f),m.Rust);
            for(int i=0;i<2;i++) Tube(hall,"Coin",V(14.787f+i*.067f,.592f,5.414f),.024f,.008f,Vector3.zero,m.Ochre);
            Hot(hall,Target.Tea,V(14.825f,1.202f,5.383f),V(1,1.583f,.17f));
        }
        void AnimateHall()
        {
            float t=Time.time;
            if (tugStart>=0)
            {
                float u=Mathf.Clamp01((t-tugStart)/.32f);
                var grip=rescueGrips[testedGrip];
                var local=grip.localPosition;
                local.x=3.994f+.012f*Mathf.Sin(Mathf.PI*Mathf.SmoothStep(0,1,u));
                grip.localPosition=local;
                if (u==1) tugStart=-1;
            }
            bool moved=(int)p.Step>=(int)Beat.Reply;
            var pos=nameTag.localPosition;
            pos.x=10.598f-.731f*(p.Step==Beat.Reply ? Mathf.SmoothStep(0,1,p.Age/.72f) : moved ? 1 : 0);
            nameTag.localPosition=pos;
            float throwT=p.Step==Beat.Reply ? Mathf.SmoothStep(0,1,p.Age/.32f) : moved ? 1 : 0;
            shiftHandle.localRotation=Quaternion.Euler(0,28-56*throwT,0);
            orange.localRotation=Quaternion.Euler(0,0,11*Mathf.Sin(t*3.7f));
            Show(orange,!moved || p.Step==Beat.Reply && p.Age<3.6f);
            Show(roll,p.Step==Beat.Reply ? p.Age>=8.7f : moved);
            Show(targets[Target.Spool].transform,(int)p.Step>=(int)Beat.Spool);
            Show(routeLamp,(int)p.Step>=(int)Beat.Route);
            Show(returned,p.Mounted);
            bool talking=p.Step==Beat.Sending || p.Step==Beat.Listen;
            Show(transmit,talking); Show(receive,!talking);
            radioKey.Hold(talking,!radioInitialised);radioInitialised=true;
            if (p.InShift || p.InLow) AnimateShift();
            if (p.Step==Beat.OneMore && p.Age>=26) LowCast(0);
            if (p.Step==Beat.Descent || p.InLow) AnimateLow();
            needle.localRotation=Quaternion.Euler(0,0,talking ? -36 : p.Step==Beat.Coast ? -15+18*Mathf.Sin(18*t) : 39);
        }
    }
}
