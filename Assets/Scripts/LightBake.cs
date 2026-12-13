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

        static void Paint(MeshFilter part)
        {
            var mesh = part.sharedMesh;
            var vertices = mesh.vertices;
            var normals = mesh.normals;
            var colors = new Color32[vertices.Length];
            for (int i=0;i<colors.Length;i++)
            {
                Vector3 point = part.transform.TransformPoint(vertices[i]);
                Vector3 n = part.transform.TransformDirection(normals[i]);
                float warm = Pool(Bench,point,n)*(point.z<.15f ? 1.03f : .095f);
                warm += Pool(End,point,n)*(point.z>8.48f ? 1.2f : .03f);
                float cold = Pool(Bay,point,n)*(point.x < -1.38f ? .36f : 1.1f);
                if (point.z < 0 || point.x > 1.39f) cold *= .08f;
                // Aperiodic, metre-scale variation baked into vertex colours, no extra sampler.
                float patina = .78f+.36f*Mathf.PerlinNoise(18+point.x*.32f+point.y*.18f,23+point.z*.27f+point.y*.31f);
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

        public static void Finish(Transform site)
        {
            // One batch per material for static geometry. Door colliders, levers and
            // torch remain independent; all transforms are final before sampling.
            var groups = new Dictionary<Material,List<CombineInstance>>();
            foreach (MeshFilter part in site.GetComponentsInChildren<MeshFilter>())
            {
                Paint(part);
                var owner = part.GetComponentInParent<Interactable>();
                // Moving sheets, doors and controls keep their original transforms.
                if (owner)
                {
                    part.sharedMesh.UploadMeshData(true);
                    continue;
                }
                var renderer = part.GetComponent<MeshRenderer>();
                Material mat = renderer.sharedMaterial;
                if (!groups.TryGetValue(mat,out var list))
                {
                    list = new List<CombineInstance>();
                    groups.Add(mat,list);
                }
                list.Add(new CombineInstance { mesh = part.sharedMesh,
                    transform = site.worldToLocalMatrix * part.transform.localToWorldMatrix });
                renderer.enabled = false;
                Object.Destroy(renderer);
                Object.Destroy(part);
            }
            foreach (var group in groups)
            {
                var combined = new Mesh { name = "Static / "+group.Key.name };
                combined.CombineMeshes(group.Value.ToArray(),true,true);
                combined.UploadMeshData(true);
                var batch = Parts.Node(site,combined.name,Vector3.zero).gameObject;
                batch.AddComponent<MeshFilter>().sharedMesh = combined;
                var renderer = batch.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = group.Key;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                foreach (var item in group.Value) Object.Destroy(item.mesh);
            }
        }
    }
}
