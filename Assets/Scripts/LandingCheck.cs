#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;

namespace Holloway
{
    // Called on stable landings only. Uses the actual baked hierarchy and gameplay Trace.
    public sealed partial class PassageWorld
    {
        Beat probed;
        void ProbeWing()
        {
            if (probed==p.Step || !wing.gameObject.activeInHierarchy || gateTravel<1) return;
            if (From(Beat.Cross) && grilleTravel<1) return;
            probed=p.Step;
            Physics.SyncTransforms();
            Path(5.73f,14.7f,5.73f,21.64f);
            if (p.Step==Beat.Cabinet)
            {
                Probe(Target.Pendant,5.48f,21.68f);Probe(Target.Tooth,5.43f,21.59f);
                Probe(Target.Sight,5.7f,24.02f);
                if (intake.Opening<.17f) { Probe(Target.Closer,5.54f,21.59f); Probe(Target.Closer,5.54f,23.98f); }
            }
            if (p.Step==Beat.Sleeve) Probe(Target.Mitt,5.88f,18.57f);
            if (p.Step==Beat.Gallery) Probe(Target.Bypass,5.98f,17.98f);
            if (From(Beat.Cross)) Path(5.73f,17.98f,24,17.98f);
            if (From(Beat.Below)) Probe(Target.Crank,24,17.85f);
        }
        int checkedAnchor;
        void CheckLanding()
        {
            int anchor=p.Anchor;
            if (anchor==0 || anchor==checkedAnchor || p.Inspecting) return;
            checkedAnchor=anchor;
            Physics.SyncTransforms();
            if (barrier.enabled || Mathf.Abs(car.position.y-(p.AtHall ? Deck : 0))>.005f)
                Debug.LogError("[Holloway] Incorrect car height or interlock at "+p.Step);
            Path(15.1f,10,18.45f,10);
            Probe(Target.Second,18.45f,9.8f);
            Probe(Target.Floor,17.58f,9.92f);
            Probe(Target.Lamp,17.65f,10);
            Probe(Target.Photo,18,9.64f);
            if (p.AtHall)
            {
                Path(15.1f,10,5,10);
                Path(12,6.4f,12,14.7f);
                Path(10.24f,6.4f,14.83f,6.4f);
                Path(12,14.7f,5.73f,14.7f);
                Probe(Target.Names,10.24f,6.32f);
                Probe(Target.Spool,11.74f,6.54f);
                Probe(Target.Radio,12.975f,6.55f);
                Probe(Target.Album,10.36f,14.64f);
                Probe(Target.Coats,5.73f,14.59f);
                Probe(Target.Rails,6.95f,10);
                Probe(Target.Door,5,10);
                Probe(Target.Tea,14.83f,6.51f);
            }
            Debug.Log("[Holloway] Landing probes completed: "+p.Step);
        }
        void Path(float ax,float az,float bx,float bz)
        {
            var start=V(ax,car.position.y,az);var end=V(bx,car.position.y,bz);
            int n=Mathf.CeilToInt((end-start).magnitude/.12f);
            for(int i=0;i<=n;i++)
            {
                var v=Vector3.Lerp(start,end,i/(float)n);
                if (Physics.CheckCapsule(v+Vector3.up*.324f,v+Vector3.up*1.51f,.292f,1,QueryTriggerInteraction.Ignore) ||
                    !Physics.Raycast(v+Vector3.up*.1f,Vector3.down,.122f,1,QueryTriggerInteraction.Ignore))
                {
                    Debug.LogError("[Holloway] Obstruction or floor gap: "+p.Step+" at "+v);return;
                }
            }
        }
        void Probe(Target k,float x,float z)
        {
            var t=targets[k];
            if (!t.gameObject.activeInHierarchy) return;
            for(int h=0;h<2;h++)
            {
                var eye=V(x,car.position.y+(h==0 ? 1.005f : 1.645f),z);
                if (Interactable.Trace(new Ray(eye,t.transform.position-eye))!=t)
                    Debug.LogError("[Holloway] Cannot reach "+k+" from "+eye,t);
            }
        }
    }
}
#endif
