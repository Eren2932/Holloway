using System.Collections.Generic;
using UnityEngine;

namespace Holloway
{
    public static class LightBake
    {
        public static void NoCast(Transform root)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // Keep the existing public entry point; URP now lights these batches at render time.
        // Split static props spatially to cull them in the camera and spot shadow frusta.
        public static void Finish(Transform site, bool station=false, params Transform[] moving)
        {
            // Rigid groups are keyed by material and spatial cell. Door colliders, levers and
            // torch remain independent; all transforms are final before sampling.
            var groups = new Dictionary<(Transform parent, Material mat, Vector2Int cell, bool cast),List<CombineInstance>>();
            foreach (MeshFilter part in site.GetComponentsInChildren<MeshFilter>())
            {
                // Plate, Ink and Markings rewrite UVs after Parts.Box. Generate the final tangent frame here.
                var mesh=part.sharedMesh;
                if (mesh.name=="Seepage") { mesh.UploadMeshData(true); continue; }
                mesh.RecalculateTangents();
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
                // A moving cap can be nested in another moving assembly (e.g. the held pendant).
                var keycap=part.GetComponentInParent<PushKey>(true);
                if (keycap) anchor=keycap.transform;
                Vector2Int cell=Vector2Int.zero;
                if (anchor==site)
                {
                    var local=site.InverseTransformPoint(part.transform.position);
                    float width=station ? 6.4f : 6;
                    cell=new Vector2Int(Mathf.FloorToInt((local.x+2)/width),Mathf.FloorToInt((local.z+1)/width));
                }
                bool cast=renderer.shadowCastingMode!=UnityEngine.Rendering.ShadowCastingMode.Off;
                var key = (anchor,mat,cell,cast);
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
                renderer.shadowCastingMode = group.Key.cast ? UnityEngine.Rendering.ShadowCastingMode.On :
                    UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = true;
                renderer.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
                renderer.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
                foreach (var item in group.Value) Object.Destroy(item.mesh);
            }
        }
    }
}
