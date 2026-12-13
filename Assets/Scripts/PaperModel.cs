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
            Box(desk,"Top",Vector3.up*.83f,new Vector3(width,.08f,.91f),m.Door,true);
            Box(desk,"Drawer",Vector3.up*.71f,new Vector3(width-.08f,.16f,.81f),m.Band);
            foreach (int s in new[]{-1,1})
            {
                Box(desk,"End",new Vector3((width*.5f-.07f)*s,.39f,0),new Vector3(.065f,.78f,.81f),m.Trim,true);
                if (index==2) continue;
                Tube(desk,"Tin",new Vector3(.368f,.967f,.14f*s),.06f,.194f,Vector3.zero,m.Rust);
                Tube(desk,"Seal",new Vector3(.368f,1.071f,.14f*s),.064f,.017f,Vector3.zero,m.Trim);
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
