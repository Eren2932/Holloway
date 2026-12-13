using UnityEngine;

namespace Holloway
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public abstract void Use();

        public static Interactable Trace(Camera view)
        {
            return Trace(new Ray(view.transform.position,view.transform.forward));
        }

        public static Interactable Trace(Ray ray)
        {
            if (!Physics.Raycast(ray,out var hit,2.2f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide))
                return null;
            return hit.collider.GetComponentInParent<Interactable>();
        }
    }
}
