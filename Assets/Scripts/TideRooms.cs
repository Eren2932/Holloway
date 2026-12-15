using UnityEngine;
using static Holloway.Parts;
using System.Collections.Generic;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        Transform wing,cloakGate,closer,notch,pendant,held,mitten,streak,galleryGate,handRoot;
        Transform wheelHandle,lockFinger;
        PushKey remoteKey;
        float notchTravel,lockTravel,remoteReturn;
        readonly List<Transform> loose=new List<Transform>();
        Material tidePrint,signs,tankFace,glassFace,skin,untouched;
        readonly Transform[] cord=new Transform[12];
        readonly Vector3 jack=new Vector3(4.31f,1.31f,21.8f);
        Transform Moving(Transform t) { loose.Add(t); return t; }
        Material Copy(Material source,Color tint,float lum=0)
        {
            var mat=new Material(source){color=tint};mat.Emit(tint*lum);return mat;
        }
        // The printed side looks along local +Z.
        Transform Plate(Transform parent,string name,Vector3 at,float w,float h,float yaw,int tile,Material picture=null)
        {
            bool label=picture==null;
            var t=Box(parent,name,at,V(w,h,.009f),label?signs:picture);
            t.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=t.GetComponent<MeshFilter>().sharedMesh;var v=mesh.vertices;var uv=new Vector2[v.Length];
            float tw=label ? 1 : .5f,th=label ? .125f : .5f;
            for(int j=0;j<v.Length;j++) uv[j]=new Vector2(((label?0:tile%2)+.5f-v[j].x/w*.99f)*tw,
                1-((label?tile:tile/2)+.5f-v[j].y/h*.98f)*th);
            mesh.uv=uv;
            if (label) Hardware.Frame(t,w,h,m);
            return t;
        }
        void NorthPartition()
        {
            // One real opening at the cloakroom. Keep a second, glazed opening to the gallery.
            foreach(var span in new[]{new Vector2(3.5f,4.91f),new Vector2(6.55f,12.94f),new Vector2(15.74f,16.35f)})
            {
                float x=(span.x+span.y)/2,w=span.y-span.x;
                Box(hall,"Plaster",V(x,1.77f,16.21f),V(w,3.54f,.18f),m.Wall,true);
                Box(hall,"Scuffed dado",V(x,.574f,16.1f),V(w,1.15f,.075f),m.Tile);
                Box(hall,"Chair rail",V(x,1.16f,16.07f),V(w,.045f,.062f),m.Wood);
            }
            Box(hall,"Lintel",V(5.73f,2.97f,16.21f),V(1.64f,1.14f,.18f),m.Band,true);
            Box(hall,"Sill",V(14.34f,.45f,16.21f),V(2.8f,.9f,.18f),m.Band,true);
            Box(hall,"Lintel",V(14.34f,2.94f,16.21f),V(2.8f,1.2f,.18f),m.Band,true);
            var glass=Node(hall,"Gallery glass",V(14.34f,1.62f,16.21f));
            glass.gameObject.AddComponent<BoxCollider>().size=V(2.8f,1.44f,.12f);
            for(int j=-2;j<=2;j++) Box(glass,"Mullion",V(j*.685f,0,0),V(.047f,1.46f,.15f),m.Trim);
            Box(glass,"Frame",V(0,-.7f,0),V(2.85f,.087f,.26f),m.Rust);
        }
        void BuildWing(SoundBank bank)
        {
            wing=Node(hall,"Intake / 07 + 08",Vector3.zero);
            tidePrint=m.Print(SurfaceLibrary.Image("Print/TidePrint"));
            signs=m.Print(SurfaceLibrary.Image("Print/TideSigns"));signs.Emit(new Color(.064f,.052f,.036f));
            tankFace=Copy(tidePrint,Color.black);glassFace=Copy(tidePrint,new Color(.36f,.5f,.48f));
            Glaze(glassFace); Glaze(tankFace);
            Box(wing,"Subfloor",V(5.73f,-.1f,21),V(3.54f,.2f,9.4f),m.Floor,true);
            Box(wing,"Soffit",V(5.73f,2.94f,21),V(3.54f,.2f,9.4f),m.Ceiling,true);
            Box(wing,"Plaster",V(4.02f,1.42f,21),V(.12f,2.84f,9.4f),m.Wall,true);
            Box(wing,"Plaster",V(7.44f,1.42f,16.76f),V(.12f,2.84f,.92f),m.Wall,true);
            Box(wing,"Plaster",V(7.44f,1.42f,22.22f),V(.12f,2.84f,6.96f),m.Wall,true);
            Box(wing,"Lintel",V(7.44f,2.55f,17.98f),V(.12f,.58f,1.52f),m.Trim,true);
            Box(wing,"Bulkhead",V(5.73f,1.42f,25.6f),V(3.54f,2.84f,.2f),m.Door,true);
            for(int j=-1;j<=1;j+=2)
            {
                Box(wing,"Jamb",V(5.73f+j*1.29f,1.42f,22.8f),V(.96f,2.84f,.16f),m.Door,true);
                Box(wing,"Runner",V(5.73f+j*.84f,1.15f,22.698f),V(.068f,2.3f,.066f),m.Rust);
                Tube(wing,"Return pipe",V(5.73f+j*1.43f,2.57f,21),.056f,9.32f,V(90,0,0),m.Rust);
                Tube(wing,"Hanging bar",V(5.73f+j*1.06f,2.09f,19.15f),.031f,4.99f,V(90,0,0),m.Rust);
                for(int k=0;k<3;k++) Tube(wing,"Drop rod",V(5.73f+j*1.06f,2.46f,17.04f+2.2f*k),.018f,.76f,Vector3.zero,m.Trim);
            }
            Box(wing,"Transom",V(5.73f,2.57f,22.8f),V(1.62f,.54f,.16f),m.Trim,true);
            Box(wing,"Lamp",V(5.8f,2.76f,17.1f),V(.69f,.082f,.12f),m.Lens);
            Box(wing,"Lamp",V(4.91f,2.46f,22.62f),V(.31f,.1f,.089f),m.Bulb);
            Plate(wing,"Intake",V(5.73f,2.52f,22.686f),1.22f,.18f,180,0);
            closer=Moving(Node(wing,"Counterweight",V(5.73f,0,22.8f)));
            Box(closer,"Leaf",V(0,1.145f,0),V(1.62f,2.29f,.11f),m.Bulkhead,true);
            for(int j=-1;j<=1;j+=2)
            {
                Tube(closer,"Grip",V(-.573f,1.17f,.114f*j),.034f,.43f,Vector3.zero,m.Ochre);
                for(int k=-1;k<=1;k+=2) Tube(closer,"Boss",V(-.573f,1.17f+.175f*k,.082f*j),.021f,.077f,V(90,0,0),m.Trim);
                Plate(closer,"Release",V(0,1.66f,.062f*j),1.13f,.154f,j==1?0:180,7);
            }
            Hot(closer,Target.Closer,V(-.14f,1.18f,0),V(1.33f,1.89f,.364f));
            notch=Moving(Node(wing,"Keeper",V(4.825f,.133f,22.575f)));
            Box(notch,"Tooth",V(.115f,0,0),V(.316f,.065f,.112f),m.Ochre);
            Tube(wing,"Keeper pin",V(4.825f,.133f,22.558f),.05f,.166f,V(90,0,0),m.Rust);
            for(int i=0;i<3;i++) Box(notch,"Flute",V(.085f+i*.067f,.045f,0),V(.028f,.044f,.106f),m.Rust);
            Plate(wing,"First tooth",V(4.52f,.43f,22.69f),.746f,.13f,180,2);
            Hot(wing,Target.Tooth,V(4.89f,.256f,22.535f),V(.69f,.51f,.286f));
            Box(wing,"Jack",V(4.182f,1.304f,21.8f),V(.18f,.69f,.39f),m.Trim);
            Plate(wing,"Switch",V(4.216f,1.801f,21.8f),.897f,.141f,90,1);
            pendant=Moving(Node(wing,"Docked switch",jack)); Pendant(pendant);
            Hot(wing,Target.Pendant,jack,V(.376f,.736f,.512f));
            held=Node(torch.Eye,"Hand switch",V(.181f,-.158f,.361f)); remoteKey=Pendant(held);
            held.localRotation=Quaternion.Euler(-17,-27,-12);
            LightBake.Finish(held,true);
            LightBake.NoCast(held);
            foreach (var t in held.GetComponentsInChildren<Transform>()) t.gameObject.layer=2;
            Show(held,false);
            handRoot=Node(wing,"Coiled lead",Vector3.zero);
            for(int i=0;i<cord.Length;i++) cord[i]=Moving(Tube(handRoot,"Lead",Vector3.zero,.01f,1,Vector3.zero,m.Trim));
            Box(wing,"Pressure rim",V(5.73f,1.43f,25.398f),V(1.78f,1.66f,.18f),m.Trim,true);
            Plate(wing,"Tank floor",V(5.73f,1.43f,25.296f),1.49f,1.41f,180,0,tankFace);
            Hot(wing,Target.Sight,V(5.73f,1.43f,25.25f),V(1.61f,1.58f,.155f));
            for(int j=-1;j<=1;j+=2) for(int i=-3;i<=3;i++)
                Tube(wing,"Rivet",V(5.73f+j*.817f,1.43f+i*.244f,25.299f),.031f,.056f,V(90,0,0),m.Rust);
            BuildGlass(); HangCoats(); BuildGallery();
            StationLight.Intake(wing);
            Waterlines.Intake(wing,m);
            LightBake.Finish(wing,true,loose.ToArray());
            WaterSurface.Gallery(sea,froth,m);
            Show(froth,false);
            InitTideSound(bank);
            // The gallery is already visible through the waiting hall glazing before the call.
            Show(handRoot,false);Show(mitten,false);Show(streak,false);Show(eyeBelow,false);
            Show(routeStrip,false);Show(drips,false);Show(lace,false);
            Show(targets[Target.Mitt].transform,false);Show(targets[Target.Crank].transform,false);
            spout.localRotation=Quaternion.Euler(0,18,0);
        }
        PushKey Pendant(Transform going)
        {
            Box(going,"Grip",Vector3.zero,V(.068f,.157f,.058f),m.Ochre);
            Tube(going,"Cable boot",V(0,-.083f,0),.021f,.029f,Vector3.zero,m.Rubber);
            for (int i=0;i<4;i++) Box(going,"Rubber",V(0,-.066f+.018f*i,0),V(.071f,.009f,.062f),m.Trim);
            return Hardware.Pendant(going,m,red);
        }
        void Glaze(Material pane)
        {
            pane.SetTexture("_BumpMap",m.Rubber.GetTexture("_BumpMap"));
            pane.SetTexture("_MetallicGlossMap",m.Brine.GetTexture("_MetallicGlossMap"));
            pane.SetFloat("_Metallic",0);
            pane.SetFloat("_Smoothness",.76f);
        }
        void BuildGlass()
        {
            var g=Node(wing,"Receiving bay",V(4.175f,1.47f,18.57f),90);
            Box(g,"Glass frame",Vector3.zero,V(1.84f,1.69f,.103f),m.Trim,true);
            Plate(g,"Mist",V(0,0,.062f),1.69f,1.51f,0,1,glassFace);
            Plate(g,"Reception",V(0,.96f,.071f),1.21f,.176f,0,6);
            skin=Copy(m.Canvas,new Color(.83f,.59f,.44f),.24f);
            untouched=Copy(m.Trim,new Color(.18f,.34f,.32f),.19f);
            streak=Moving(Node(g,"Wipe",V(0,.4f,.074f)));
            Box(streak,"Trace",V(0,-.5f,0),V(.141f,1,.002f),untouched);
            for(int i=0;i<5;i++) Box(streak,"Trail",V(-.072f+i*.035f,-.428f,-.002f),V(.022f,.93f,.002f),untouched);
            mitten=Moving(Node(g,"Palm behind glass",V(0,.29f,.102f)));
            Tube(mitten,"Palm",Vector3.zero,.093f,.024f,V(90,0,0),skin).localScale=V(.86f,1,1.17f);
            Tube(mitten,"Wrist",V(.01f,-.137f,0),.042f,.138f,V(0,0,8),skin).localScale=V(1,.99f,.52f);
            for(int i=0;i<5;i++)
            {
                float a=i==4 ? -51 : (1.5f-i)*12;
                Tube(mitten,"Finger",V(i==4 ? .107f:(i-1.5f)*.041f,i==4 ? .024f:.122f,0),.015f,i==4 ? .121f:.171f-.029f*Mathf.Abs(i-1),V(0,0,a),skin);
            }
            for(int i=-8;i<=8;i++)
            {
                Box(g,"Wire",V(i*.101f,0,.149f),V(.005f,1.51f,.006f),m.Rust);
                if (Mathf.Abs(i)<8) Box(g,"Wire",V(0,i*.101f,.149f),V(1.69f,.005f,.006f),m.Rust);
            }
            Hot(wing,Target.Mitt,V(4.82f,1.51f,18.57f),V(.91f,1.18f,1.33f));
        }
    }
}
