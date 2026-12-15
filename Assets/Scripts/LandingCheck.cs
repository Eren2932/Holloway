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
            if (anchor==0 || anchor==checkedAnchor || p.Inspecting || (p.Snapshot(true,false)>>13)!=0) return;
            // A cinematic bookmark shares its number with the NEXT interactive state.
            // Only consume the probe there, when the target is actually enabled.
            checkedAnchor=anchor;
            Physics.SyncTransforms();
            if (barrier.enabled || Mathf.Abs(car.position.y-(p.OnZero ? 2*Deck : p.AtHall ? Deck : 0))>.005f)
                Debug.LogError("[Holloway] Incorrect car height or interlock at "+p.Step);
            Path(15.1f,10,18.45f,10);
            Probe(Target.Second,18.45f,9.8f);
            if (p.Step==Beat.Cleared || p.Step==Beat.GoBack) CheckHot(Target.Floor,17.58f,9.92f);
            else Probe(Target.Floor,17.58f,9.92f);
            Probe(Target.Lamp,17.65f,10);
            Probe(Target.Photo,18,9.64f);
            if (p.OnZero)
            {
                Path(15.1f,10,9,10); Path(11,10,11,11.43f); Path(8.8f,11.43f,13.87f,11.43f);
                if (p.Step==Beat.Window || p.CanTry || p.Step==Beat.Fallen) CheckHot(Target.Pane,11.63f,11.43f);
                if (p.Step==Beat.Pressure) CheckHot(Target.Loop,8.8f,11.65f);
                if (p.Step==Beat.Link || p.Step==Beat.RouteDrain) CheckHot(Target.Outlet,9.925f,11.43f);
                if (p.Step==Beat.Stooped) CheckHot(Target.Shoulder,11.25f,11.58f);
                if (p.Step==Beat.Passes || p.Step==Beat.Handset || p.Step==Beat.Seam) CheckHot(Target.Twin,11.4f,11.43f);
                if (p.Step==Beat.Phone) CheckHot(Target.Receiver,13.87f,11.43f);
                if (p.Step==Beat.Flag) CheckHot(Target.Striker,13.87f,11.43f);
                if (From(Beat.Outside))
                {
                    Path(11,10,11,-.83f); Path(11,-.83f,8.65f,-.83f);
                    Path(11,-.83f,11,-4.12f); Path(11,-4.12f,12.1f,-4.12f);
                    if (p.Step==Beat.Outside || p.Step==Beat.Aligned) CheckHot(Target.Recorder,8.65f,-.83f);
                    CheckHot(Target.Beacon,12.1f,-4.12f);
                }
            }
            else if (p.AtHall)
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
                if (p.Step==Beat.Home) CheckHot(Target.Door,5f,10f); else Probe(Target.Door,5,10);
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
        void CheckHot(Target k,float x,float z)
        {
            if (!targets[k].gameObject.activeInHierarchy) Debug.LogError("[Holloway] Inactive target: "+k+" at "+p.Step);
            else Probe(k,x,z);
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
