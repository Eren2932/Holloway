using UnityEngine;

namespace Holloway
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract void Use();

        public static Interactable Trace(Camera view)
        {
            var ray = new Ray(view.transform.position,view.transform.forward);
            if (!Physics.Raycast(ray,out var hit,2.2f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                return null;
            return hit.collider.GetComponentInParent<Interactable>();
        }
    }
}
