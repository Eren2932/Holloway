using UnityEngine;

namespace Holloway
{
    public abstract class Interactable : MonoBehaviour
    {
        const float Reach = 2.2f;
        static readonly Collider[] nearby = new Collider[32];
        public abstract string Prompt { get; }
        public abstract void Use();

        public static Interactable Trace(Camera view) => Trace(new Ray(view.transform.position,view.transform.forward));

        // A direct sightline always wins. Never use a sphere-cast hit alone as proof
        // of visibility: its centre can pass a corner with the object behind the wall.
        public static Interactable Trace(Ray ray)
        {
            float limit = Reach;
            if (Physics.Raycast(ray,out var hit,Reach,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide))
            {
                var exact = hit.collider.GetComponentInParent<Interactable>();
                if (exact) return exact;
                limit = hit.distance;
            }
            int count = Physics.OverlapCapsuleNonAlloc(ray.origin,ray.GetPoint(limit),.155f,nearby,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
            Interactable best = null;
            float score = float.MaxValue;
            for (int i=0;i<count;i++)
            {
                var c = nearby[i];
                if (!(c is BoxCollider)) continue;
                var item = c.GetComponentInParent<Interactable>();
                if (!item) continue;
                Vector3 delta = c.bounds.center-ray.origin;
                float depth = Vector3.Dot(delta,ray.direction);
                if (depth<=0) continue;
                if (c.isTrigger && (c.ClosestPoint(ray.origin)-ray.origin).sqrMagnitude < .000001f) return item;
                var point = c.ClosestPoint(ray.GetPoint(Mathf.Min(depth,limit)));
                Vector3 to = Vector3.Lerp(point,c.bounds.center,.035f)-ray.origin;
                float along = Vector3.Dot(to,ray.direction);
                float miss = (to-along*ray.direction).magnitude;
                float cost = miss+.016f*along;
                if (along<=0 || cost>=score || miss>Mathf.Min(.155f,.082f+.048f*along) || to.sqrMagnitude>Reach*Reach) continue;
                if (!Physics.Raycast(ray.origin,to,out var check,Reach,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide)
                    || check.collider.GetComponentInParent<Interactable>()!=item) continue;
                score = cost;
                best = item;
            }
            return best;
        }
    }
}
