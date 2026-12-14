using System.Collections.Generic;
using UnityEngine;

namespace Holloway
{
    public static class LightBake
    {
        public static readonly Vector3 Bench = new Vector3(-1.94f,2.66f,-3.1f);
        public static readonly Vector3 Bay = new Vector3(0,2.66f,5.3f);
        public static readonly Vector3 End = new Vector3(7.85f,2.66f,10);

        // Per-build visibility on the local deck only. Do not sample colliders on another
        // floor while building at y=0. Moving leaves and controls use lamp shadows instead.
        static readonly List<Bounds> blocks=new List<Bounds>();
        static float Clear(Vector3 a,Vector3 b)
        {
            Vector3 delta=b-a;
            float len=delta.magnitude;
            var ray=new Ray(a,delta);
            for (int i=0;i<blocks.Count;i++)
            {
                var box=blocks[i];
                if (!box.Contains(a) && !box.Contains(b) && box.IntersectRay(ray,out float d) && d<len-.025f) return .18f;
            }
            return 1;
        }
        static float Pool(Vector3 lamp, Vector3 point, Vector3 normal)
        {
            var ray = lamp-point;
            float d2 = ray.sqrMagnitude;
            if (d2>=39) return 0;
            float diffuse = Mathf.Clamp01(Vector3.Dot(ray.normalized,normal));
            float fade = Mathf.Clamp01(1-d2/39);
            float amount=(.14f+.86f*diffuse)*fade*fade/(1+.13f*d2);
            if (amount<.028f || blocks.Count==0) return amount;
            var start=point+normal*.028f;
            Vector3 edge=new Vector3(.24f,0,.136f);
            return amount*(.5f*Clear(start,lamp)+.25f*(Clear(start,lamp+edge)+Clear(start,lamp-edge)));
        }

        static float Contact(Vector3 p,float x,float z,float w,float d)
        {
            float edge = Mathf.Max(Mathf.Abs(p.x-x)-w,Mathf.Abs(p.z-z)-d);
            return Mathf.Lerp(.42f,1,Mathf.SmoothStep(0,1,(edge+.14f)/.52f));
        }

        static void Paint(MeshFilter part, bool station)
        {
            var mesh = part.sharedMesh;
            bool floor = mesh.name=="Subfloor";
            var vertices = mesh.vertices;
            var normals = mesh.normals;
            var colors = new Color32[vertices.Length];
            for (int i=0;i<colors.Length;i++)
            {
                Vector3 point = part.transform.TransformPoint(vertices[i]);
                Vector3 n = part.transform.TransformDirection(normals[i]);
                if (station)
                {
                    // Both deck meshes are painted at local datum before moving up.
                    if (point.z>16.3f)
                    {
                        float coldSteel, tungsten;
                        if (point.x<7.5f)
                        {
                            coldSteel=Pool(new Vector3(5.8f,2.63f,17.1f),point,n)*1.12f;
                            tungsten=Pool(new Vector3(4.91f,2.41f,22.18f),point,n)*1.26f+Pool(new Vector3(5.7f,2.4f,25.12f),point,n)*.44f;
                        }
                        else
                        {
                            float x=Mathf.Clamp(8.65f+5.17f*Mathf.Round((point.x-8.65f)/5.17f),8.65f,24.16f);
                            coldSteel=Pool(new Vector3(x,2.62f,17.92f),point,n)*1.24f;
                            tungsten=Pool(new Vector3(24.3f,2.26f,19),point,n)*.91f;
                        }
                        colors[i]=new Color(.126f+coldSteel*.46f+tungsten,.16f+coldSteel*.78f+tungsten*.63f,.18f+coldSteel+tungsten*.36f,0);
                        continue;
                    }
                    float light = Pool(new Vector3(17.98f,2.43f,10),point,n)*.94f;
                    float amber = Pool(new Vector3(11.6f,2.95f,6.65f),point,n)*1.55f
                        + Pool(new Vector3(8.5f,3.1f,10),point,n)*1.8f
                        + Pool(new Vector3(10,2.67f,14.9f),point,n)*1.23f
                        + Pool(new Vector3(14.55f,1.53f,5.7f),point,n)*.93f;
                    float blue = Pool(new Vector3(4.85f,2.2f,10),point,n)*1.4f;
                    float ao=.77f+.37f*Mathf.PerlinNoise(point.z*.55f,point.x*.61f+point.y*.45f);
                    if (floor && point.z>6.95f && point.z<13.05f && Mathf.Abs(point.z-10)>.78f)
                        foreach (float x in SeatRows) ao*=Contact(point,x,point.z,.36f,.2f);
                    colors[i]=new Color((.145f+light*.91f+amber*.89f+blue*.42f)*ao,(.164f+light*.96f+amber*.72f+blue*.74f)*ao,
                        (.177f+light*.91f+amber*.55f+blue)*ao,0);
                    continue;
                }
                float warm = Pool(Bench,point,n)*(point.z<.15f ? 1.03f : .095f);
                warm += Pool(End,point,n)*(point.z>8.48f ? 1.2f : .03f);
                float cold = Pool(Bay,point,n)*(point.x < -1.38f ? .36f : 1.1f);
                if (point.z < 0 || point.x > 1.39f) cold *= .08f;
                // Aperiodic, metre-scale variation baked into vertex colours, no extra sampler.
                float patina = .78f+.36f*Mathf.PerlinNoise(18+point.x*.32f+point.y*.18f,23+point.z*.27f+point.y*.31f);
                if (floor && n.y>.9f)
                {
                    // Retain only the contact shadows under the new furniture.
                    patina *= Contact(point,-1.5f,-2.85f,.54f,.4f)*Contact(point,-3.48f,5.97f,.55f,.42f)
                        *Contact(point,5.4f,5.52f,.95f,.44f)*Contact(point,-3.36f,-4.57f,.46f,1.02f)
                        *Contact(point,2.76f,-6.44f,.94f,.36f)*Contact(point,6,2.52f,2.42f,.36f);
                }
                float local = .11f/(1+(.58f*(point-new Vector3(-5.45f,1.45f,5.82f)).sqrMagnitude));
                if (point.x > 12) local += .24f/(1+.43f*(point-new Vector3(16,1.8f,10)).sqrMagnitude);
                float red = .76f*Pool(new Vector3(2.76f,1.85f,-6.75f),point,n);
                if (point.x<1.35f) red *= .03f;
                if (point.x>2.96f && point.x<9.05f && point.z>1.9f && point.z<8.66f)
                {
                    local += .58f*Pool(new Vector3(5.5f,2.65f,5.55f),point,n);
                    red += .78f*Pool(new Vector3(8.6f,2,4.1f),point,n);
                    warm *= .08f;
                }
                if (point.z<0 && point.x>1.35f) warm *= .11f;
                if (point.x< -1.35f && point.z>2) local += .27f*Pool(new Vector3(-3.5f,2,6),point,n);
                // Contact falloff on the lower walls and the shadow bands cast by the ward screen.
                if (Mathf.Abs(n.y)<.3f) patina*=.68f+.32f*Mathf.SmoothStep(0,1,point.y/.63f);
                if (point.z< -3.16f && point.x>1.1f && point.x<1.6f) patina*=.74f;
                colors[i] = new Color((.062f+warm+local*.62f+red)*patina,(.079f+.75f*warm+local+red*.23f)*patina,
                    (.101f+.48f*warm+local*.88f+red*.08f)*patina,cold*patina);
            }
            mesh.colors32 = colors;
        }

        static readonly float[] SeatRows = { 6.95f,8.65f,10.55f };
        public static void Finish(Transform site, bool station=false, params Transform[] moving)
        {
            blocks.Clear();
            foreach (var box in site.GetComponentsInChildren<BoxCollider>())
            {
                if (box.isTrigger || box.size.y<.24f || box.name=="Gate" || box.GetComponentInParent<Interactable>()) continue;
                bool skip=false;
                foreach (var pivot in moving) if (box.transform.IsChildOf(pivot)) { skip=true; break; }
                if (skip) continue;
                var tr=box.transform;
                var bounds=new Bounds(tr.TransformPoint(box.center),Vector3.zero);
                for(int i=0;i<8;i++) bounds.Encapsulate(tr.TransformPoint(box.center+Vector3.Scale(box.size,
                    new Vector3((i&1)-.5f,((i>>1)&1)-.5f,((i>>2)&1)-.5f))));
                blocks.Add(bounds);
            }
            // One batch per material for static geometry. Door colliders, levers and
            // torch remain independent; all transforms are final before sampling.
            var groups = new Dictionary<(Transform parent, Material mat),List<CombineInstance>>();
            foreach (MeshFilter part in site.GetComponentsInChildren<MeshFilter>())
            {
                Paint(part,station);
                var owner = part.GetComponentInParent<Interactable>();
                // Preserve the sheet renderer for reading and the independently toggled lens.
                // Rigid siblings can be batched in their own parent space, even on moving doors.
                if (owner && (owner.transform==part.transform || part.name=="Lens"))
                {
                    part.sharedMesh.UploadMeshData(true);
                    continue;
                }
                var renderer = part.GetComponent<MeshRenderer>();
                Material mat = renderer.sharedMaterial;
                var anchor = owner ? part.transform.parent : site;
                foreach (var pivot in moving)
                    if (part.transform.IsChildOf(pivot)) { anchor=pivot; break; }
                var key = (anchor,mat);
                if (!groups.TryGetValue(key,out var list))
                {
                    list = new List<CombineInstance>();
                    groups.Add(key,list);
                }
                list.Add(new CombineInstance { mesh = part.sharedMesh,
                    transform = anchor.worldToLocalMatrix * part.transform.localToWorldMatrix });
                renderer.enabled = false;
                Object.Destroy(renderer);
                Object.Destroy(part);
            }
            foreach (var group in groups)
            {
                var combined = new Mesh { name = "Batch / "+group.Key.mat.name };
                int vertices=0;
                foreach (var data in group.Value) vertices+=data.mesh.vertexCount;
                if (vertices>65534) combined.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                combined.CombineMeshes(group.Value.ToArray(),true,true);
                combined.UploadMeshData(true);
                var batch = Parts.Node(group.Key.parent,combined.name,Vector3.zero).gameObject;
                batch.AddComponent<MeshFilter>().sharedMesh = combined;
                var renderer = batch.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = group.Key.mat;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                foreach (var item in group.Value) Object.Destroy(item.mesh);
            }
        }
    }
}
