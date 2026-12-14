using System.Collections.Generic;
using UnityEngine;

namespace Holloway
{
    public static class LightBake
    {
        public static readonly Vector3 Bench = new Vector3(-1.94f,2.66f,-3.1f);
        public static readonly Vector3 Bay = new Vector3(0,2.66f,5.3f);
        public static readonly Vector3 End = new Vector3(7.85f,2.66f,10);

        static float Pool(Vector3 lamp, Vector3 point, Vector3 normal)
        {
            var ray = lamp-point;
            float d2 = ray.sqrMagnitude;
            float diffuse = Mathf.Clamp01(Vector3.Dot(ray.normalized,normal));
            float fade = Mathf.Clamp01(1-d2/39);
            return (.25f+.75f*diffuse)*fade*fade/(1+.14f*d2);
        }

        static float Contact(Vector3 p,float x,float z,float w,float d)
        {
            float edge = Mathf.Max(Mathf.Abs(p.x-x)-w,Mathf.Abs(p.z-z)-d);
            return Mathf.Lerp(.42f,1,Mathf.SmoothStep(0,1,(edge+.14f)/.52f));
        }

        static void Paint(MeshFilter part)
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
                float warm = Pool(Bench,point,n)*(point.z<.15f ? 1.03f : .095f);
                warm += Pool(End,point,n)*(point.z>8.48f ? 1.2f : .03f);
                warm += .32f*Pool(new Vector3(0,2.32f,-.74f),point,n);
                warm += .39f*Pool(new Vector3(11.36f,2.42f,10),point,n);
                float cold = Pool(Bay,point,n)*(point.x < -1.38f ? .36f : 1.1f);
                if (point.z < 0 || point.x > 1.39f) cold *= .08f;
                // Aperiodic, metre-scale variation baked into vertex colours, no extra sampler.
                float patina = .78f+.36f*Mathf.PerlinNoise(18+point.x*.32f+point.y*.18f,23+point.z*.27f+point.y*.31f);
                if (floor && n.y>.9f)
                {
                    // Contact shadows and a worn centre path, baked once, not a screen effect.
                    patina *= Contact(point,-1.5f,-2.85f,.54f,.4f)*Contact(point,-3.48f,5.97f,.55f,.42f)
                        *Contact(point,5.4f,5.52f,.95f,.44f)*Contact(point,-3.36f,-4.57f,.46f,1.02f)
                        *Contact(point,2.76f,-6.44f,.94f,.36f)*Contact(point,6,2.52f,2.42f,.36f);
                    float lane = point.z<0 ? 0 : point.z<8.7f ? 1-Mathf.Abs(point.x) : 1-Mathf.Abs(point.z-10);
                    patina *= 1+.23f*Mathf.Clamp01(lane);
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
                colors[i] = new Color((.106f+warm+local*.62f+red)*patina,(.125f+.75f*warm+local+red*.23f)*patina,
                    (.152f+.48f*warm+local*.88f+red*.08f)*patina,cold*patina);
            }
            mesh.colors32 = colors;
        }

        public static void Finish(Transform site)
        {
            // One batch per material for static geometry. Door colliders, levers and
            // torch remain independent; all transforms are final before sampling.
            var groups = new Dictionary<(Transform parent, Material mat),List<CombineInstance>>();
            foreach (MeshFilter part in site.GetComponentsInChildren<MeshFilter>())
            {
                Paint(part);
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
