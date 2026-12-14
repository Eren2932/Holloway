using UnityEngine;

namespace Holloway
{
    public static class SceneCheck
    {
        // Validate against actual final transforms, not a second copy of the layout.
        public static void Validate(Transform site, FloorPlan floor, PlayerController player, FlashlightController torch)
        {
            if (site.GetComponentsInChildren<Interactable>().Length != floor.Items.Length+floor.Doors.Count+1 || floor.Doors.Count != 2)
                Debug.LogError("[Holloway] Unexpected number of interactive targets");
            var start = player.Body.position + Vector3.up*player.EyeHeight;
            if (Physics.CheckCapsule(player.Body.position+Vector3.up*.39f,player.Body.position+Vector3.up*1.51f,
                player.Capsule.radius,1,QueryTriggerInteraction.Ignore)) Debug.LogError("[Holloway] Spawn obstructed");
            if (torch.Owned || torch.Lit || floor.Entrance.Locked || floor.Entrance.Angle!=DoorInteractable.Ajar ||
                floor.Entrance.Introducing || !floor.Airlock.Locked || floor.Airlock.Angle!=0)
                Debug.LogError("[Holloway] Unexpected starting state");
            if ((torch.transform.position-start).sqrMagnitude <= 2.2f*2.2f)
                Debug.LogError("[Holloway] Torch reachable at spawn");
            var call = site.parent.GetComponentInChildren<LiftCall>();
            if (!call || Interactable.Trace(new Ray(new Vector3(14.7f,1.62f,9.57f),Vector3.right))!=call)
                Debug.LogError("[Holloway] Lift gate not reachable");
            Probe(torch,new Vector3(2.76f,1.62f,-5));
            for (int i=0;i<floor.Items.Length;i++)
            {
                var item = floor.Items[i];
                if (!item || (int)item.Kind!=i) { Debug.LogError("[Holloway] Missing slot "+i); continue; }
                var eye = start;
                if (item.Kind == Item.Key) eye = new Vector3(-3.827f,1.62f,4.52f);
                if (item.Kind == Item.Evacuation) eye = new Vector3(-3.48f,1.62f,4.59f);
                if (item.Kind == Item.Warning) eye = new Vector3(5.4f,1.62f,4.15f);
                if (item.Kind == Item.Line) eye = new Vector3(7.1f,1.62f,4.1f);
                if (item.Kind == Item.Breaker) eye = new Vector3(-4.62f,1.62f,5.72f);
                if (item.Kind == Item.Dispatch) eye = new Vector3(14.7f,1.62f,10.94f);
                Probe(item,eye);
            }
            foreach (var door in floor.Doors)
            {
                var frame = door.transform.parent;
                Probe(door,frame.TransformPoint(new Vector3(0,1.62f,-1.55f)));
                Probe(door,frame.TransformPoint(new Vector3(0,1.62f,1.55f)));
                CheckSwing(door,frame);
            }
        }

        static void CheckSwing(DoorInteractable door, Transform frame)
        {
            var hits = new Collider[16];
            // Include handle space near the latch. Ignore the door's own closed collider.
            for (int i=-DoorInteractable.OpenAngle;i<=DoorInteractable.OpenAngle;i+=2)
            {
                Quaternion rotation = frame.rotation * Quaternion.Euler(0,i,0);
                Vector3 centre = door.transform.position+rotation*new Vector3(.6f,1.13f,0);
                int count = Physics.OverlapBoxNonAlloc(centre,new Vector3(.6f,1.11f,.076f),hits,rotation,1,QueryTriggerInteraction.Ignore);
                for (int j=0;j<count;j++)
                    if (!hits[j].transform.IsChildOf(door.transform))
                    {
                        Debug.LogError("[Holloway] Swing obstruction: "+hits[j].name,door);
                        return;
                    }
                Vector3 latch = door.transform.position+rotation*new Vector3(.98f,1.05f,0);
                count = Physics.OverlapBoxNonAlloc(latch,new Vector3(.116f,.05f,.15f),hits,rotation,1,QueryTriggerInteraction.Ignore);
                for (int j=0;j<count;j++)
                    if (!hits[j].transform.IsChildOf(door.transform))
                    {
                        Debug.LogError("[Holloway] Handle obstruction: "+hits[j].name,door);
                        return;
                    }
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
