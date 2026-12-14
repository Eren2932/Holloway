using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public static class PaperModel
    {
        public static void Place(Transform site, Chapter state, ChapterItem[] slots, SoundBank sound,
            SurfaceLibrary m, int index, Vector3 center, float yaw)
        {
            var desk = Node(site,"Station "+index,center-Vector3.up*.875f);
            float width = index==2 ? 1.97f : 1.15f;
            // One hull, no snagging on individual legs or drawer handles.
            var hull = desk.gameObject.AddComponent<BoxCollider>();
            hull.center = Vector3.up*.435f;
            hull.size = new Vector3(width,.87f,.91f);
            Box(desk,"Top",Vector3.up*.832f,new Vector3(width,.076f,.91f),m.Wood);
            Box(desk,"Lip",Vector3.up*.793f,new Vector3(width+.008f,.016f,.918f),m.Rust);
            Box(desk,"Carcass",Vector3.up*.702f,new Vector3(width-.048f,.158f,.802f),m.Trim);
            int drawers = index==2 ? 3 : 2;
            float step = (width-.08f)/drawers;
            for (int i=0;i<drawers;i++)
            {
                float x = step*(i-(drawers-1)*.5f);
                Box(desk,"Drawer",new Vector3(x,.705f,-.413f),new Vector3(step-.012f,.142f,.024f),m.Wood);
                Box(desk,"Pull",new Vector3(x,.72f,-.44f),new Vector3(.137f,.023f,.03f),m.Rust);
                Box(desk,"Index",new Vector3(x,.665f,-.427f),new Vector3(.091f,.031f,.004f),m.Wall);
            }
            foreach (int sign in new[]{-1,1})
            {
                float x = (width*.5f-.072f)*sign;
                Box(desk,"Runner",new Vector3(x,.158f,0),new Vector3(.04f,.04f,.75f),m.Rust);
                foreach(int side in new[]{-1,1})
                {
                    Box(desk,"Leg",new Vector3(x,.323f,.36f*side),new Vector3(.049f,.646f,.049f),m.Trim);
                    Box(desk,"Shoe",new Vector3(x,.036f,.36f*side),new Vector3(.06f,.072f,.06f),m.Rust);
                }
            }
            var pen = Node(desk,"Pencil",new Vector3(.257f,.878f,-.14f),-17+index*11);
            Tube(pen,"Lacquer",Vector3.zero,.007f,.167f,new Vector3(90,0,0),m.Ochre);
            Tube(pen,"Ferrule",Vector3.forward*.084f,.008f,.021f,new Vector3(90,0,0),m.Rust);
            Tube(pen,"Tip",Vector3.back*.09f,.004f,.015f,new Vector3(90,0,0),m.Trim);
            if (index==0)
            {
                var tray = Node(desk,"Tray",new Vector3(-.371f,.879f,.095f),-7);
                Box(tray,"Dish",Vector3.zero,new Vector3(.226f,.018f,.37f),m.Rust);
                for (int j=-1;j<=1;j++)
                {
                    var pos = new Vector3(j*.056f,.039f,.062f);
                    Tube(tray,"Vial",pos,.023f,.06f,Vector3.zero,m.Canvas);
                    Tube(tray,"Stopper",pos+Vector3.up*.035f,.019f,.012f,Vector3.zero,m.Door);
                }
                Tube(tray,"Gauze",new Vector3(0,.045f,-.079f),.036f,.139f,new Vector3(0,0,90),m.Canvas);
            }
            else if (index==1)
            {
                var forms = Node(desk,"Forms",new Vector3(.36f,.887f,.18f),9);
                Box(forms,"Folder",Vector3.zero,new Vector3(.25f,.034f,.367f),m.Band);
                Box(forms,"Insert",Vector3.up*.019f,new Vector3(.211f,.005f,.31f),m.Wall);
                Box(forms,"Clip",new Vector3(0,.027f,.148f),new Vector3(.094f,.013f,.037f),m.Rust);
            }
            else
            {
                var unit = Node(desk,"Intercom",new Vector3(-.568f,.92f,-.16f),12);
                Box(unit,"Case",Vector3.zero,new Vector3(.43f,.1f,.241f),m.Door);
                for (int j=0;j<7;j++) Box(unit,"Grille",new Vector3(-.144f+j*.024f,.052f,0),new Vector3(.011f,.005f,.151f),m.Trim);
                Tube(unit,"Knob",new Vector3(.081f,.069f,0),.046f,.044f,Vector3.zero,m.Rust);
                Box(unit,"Call",new Vector3(.166f,.056f,0),new Vector3(.046f,.014f,.093f),m.Ochre);
            }
            var paper = Node(site,"Sheet "+index,center,yaw);
            var ink = new Material(m.Wall) { mainTexture = Markings.Load("Sheet"+index,384) };
            ink.SetColor("_Glow",new Color(.082f,.074f,.048f));
            paper.gameObject.AddComponent<MeshFilter>().sharedMesh = Surface();
            paper.gameObject.AddComponent<MeshRenderer>().sharedMaterial = ink;
            slots[index] = ChapterItem.Bind(paper,state,(Item)index,new Vector3(.375f,.054f,.432f),sound);
        }

        // Local +Y faces the reader, +Z is the top of the page.
        static Mesh Surface()
        {
            const int w=13, h=17;
            var p = new Vector3[w*h];
            var uv = new Vector2[p.Length];
            var tris = new int[(w-1)*(h-1)*6];
            int n=0;
            for (int y=0;y<h;y++)
            for (int x=0;x<w;x++)
            {
                float u=x/(w-1f), v=y/(h-1f);
                int i=x+y*w;
                uv[i]=new Vector2(u,v);
                float curl = .009f*Mathf.Pow(u,8)*v+.003f*Mathf.Abs(2*v-1)+.0014f*Mathf.Sin(16*u);
                p[i]=new Vector3((u-.5f)*.285f,curl,(v-.5f)*.38f);
                if (x==w-1 || y==h-1) continue;
                tris[n++]=i; tris[n++]=i+w; tris[n++]=i+1;
                tris[n++]=i+1; tris[n++]=i+w; tris[n++]=i+w+1;
            }
            var mesh = new Mesh { vertices=p, uv=uv, triangles=tris };
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
