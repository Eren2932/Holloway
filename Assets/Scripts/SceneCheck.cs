using UnityEngine;

namespace Holloway
{
    public static class SceneCheck
    {
        // Validate against actual final transforms, not a second copy of the layout.
        public static void Validate(Transform site, FloorPlan floor, PlayerController player, FlashlightController torch)
        {
            if (site.GetComponentsInChildren<Interactable>().Length != 9 || floor.Doors.Count != 2)
                Debug.LogError("[Holloway] Unexpected number of interactive targets");
            var start = player.Body.position + Vector3.up*player.EyeHeight;
            if (Physics.CheckCapsule(player.Body.position+Vector3.up*.39f,player.Body.position+Vector3.up*1.51f,
                player.Capsule.radius,1,QueryTriggerInteraction.Ignore)) Debug.LogError("[Holloway] Spawn obstructed");
            if (torch.Owned || torch.Lit || floor.Entrance.Locked || floor.Entrance.Angle>=0 || !floor.Airlock.Locked)
                Debug.LogError("[Holloway] Unexpected starting state");
            if ((torch.transform.position-start).sqrMagnitude <= 2.2f*2.2f)
                Debug.LogError("[Holloway] Torch reachable at spawn");
            Probe(torch,new Vector3(2.76f,1.62f,-5));
            for (int i=0;i<floor.Items.Length;i++)
            {
                var item = floor.Items[i];
                if (!item || (int)item.Kind!=i) { Debug.LogError("[Holloway] Missing slot "+i); continue; }
                var eye = start;
                if (item.Kind == Item.Evacuation) eye = new Vector3(-3.48f,1.62f,4.59f);
                if (item.Kind == Item.Warning) eye = new Vector3(5.4f,1.62f,4.15f);
                if (item.Kind == Item.Line) eye = new Vector3(7.1f,1.62f,4.1f);
                if (item.Kind == Item.Breaker) eye = new Vector3(-4.62f,1.62f,5.72f);
                if (item.Kind == Item.Dispatch) eye = new Vector3(14.7f,1.62f,10);
                Probe(item,eye);
            }
            foreach (var door in floor.Doors)
            {
                var frame = door.transform.parent;
                Probe(door,frame.TransformPoint(new Vector3(0,1.62f,-1.55f)));
            }
        }

        static void Probe(Interactable item, Vector3 eye)
        {
            if (!item) { Debug.LogError("[Holloway] Missing interactable"); return; }
            var collider = item.GetComponentInChildren<Collider>();
            if (!collider || !collider.enabled || Interactable.Trace(new Ray(eye,collider.bounds.center-eye)) != item)
                Debug.LogError("[Holloway] Missing or obstructed collider: "+item.name,item);
        }
    }
}
