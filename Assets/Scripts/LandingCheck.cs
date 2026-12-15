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
            if (anchor==0 || anchor==checkedAnchor || p.Inspecting || anchor<32 && ((p.Snapshot(true,false)>>13)&3)!=0) return;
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
            if (p.InLow) CheckLowLanding(anchor);
            else if (p.InShift) CheckShiftLanding(anchor);
            else if (p.OnZero)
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
        void CheckLowLanding(int a)
        {
            LowSpawn(a,out var start,out _);
            LowSegment(start-Vector3.up*.025f,start-Vector3.up*.025f);
            if (a==47) return; // screen still hauling
            LowSegment(V(8,Deck,5.37f),V(8,Deck,1));
            LowSegment(V(8,Deck,1),V(8,0,-8));
            LowSegment(V(8,0,-8),V(8,0,-9.5f));
            LowSegment(V(8,0,-9.5f),V(-7.5f,0,-9.5f));
            LowSegment(V(-7.5f,0,-9.5f),V(-7.5f,0,3));
            float y=Deck+Pit;
            LowSegment(V(-7.5f,0,3),V(-7.5f,y,7.5f));
            LowSegment(V(-7.5f,y,7.5f),V(-7.5f,y,9.07f));
            LowSegment(V(-7.5f,y,9.07f),V(1.15f,y,9.07f));
            if (a>=49) LowRay(Target.WardEcho,-7.52f,0,-4.43f);
            if (a<51) return;
            LowRay(Target.PipeHood,-.14f,y,9.98f);
            LowRay(Target.Inlet,-1.57f,y,9.54f);LowRay(Target.ReturnPipe,-.14f,y,9.54f);
            LowRay(Target.LoopLead,1.11f,y,9.15f);LowRay(Target.CradleDesk,5.5f,y,9.62f);
            for(int j=-1;j<=1;j+=2)
            {
                float x=Passage.SillX+1.25f*j;
                LowRay(Target.ServiceDoor,x,y,9.07f);LowRay(Target.ServiceTooth,x,y,9.07f);
            }
            if (p.ServiceCloser.Opening>1.12f) LowSegment(V(1.15f,y,8.92f),V(3.65f,y,8.92f));
            LowSegment(V(3.65f,y,8.92f),V(5.5f,y,9.62f));
            if (!p.AtWindows || !p.FarSide) return;
            LowSegment(V(3.65f,y,8.92f),V(BayX(1),y,9.85f));
            LowSegment(V(BayX(1),y,9.85f),V(BayX(3),y,9.85f));
            for(int i=0;i<3;i++)
            {
                LowRay(PaneKey(i),BayX(i+1),y,9.85f);
                if (a<60 || a==60 && i==2) LowRay(StopKey(i),BayX(i+1),y,9.85f);
            }
        }
        void LowSegment(Vector3 a,Vector3 b)
        {
            int n=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude/.1f));
            for(int i=0;i<=n;i++)
            {
                var v=Vector3.Lerp(a,b,i/(float)n);
                // .40 clears the inclined plane even at the lower end of a flight.
                if (Physics.CheckCapsule(v+Vector3.up*.40f,v+Vector3.up*1.51f,.292f,1,QueryTriggerInteraction.Ignore) ||
                    !Physics.Raycast(v+Vector3.up*.16f,Vector3.down,out var hit,.20f,1,QueryTriggerInteraction.Ignore) ||
                    Mathf.Abs(hit.point.y-v.y)>.025f || Vector3.Angle(hit.normal,Vector3.up)>walker.Capsule.slopeLimit)
                { Debug.LogError("[Holloway] VI surface at "+v+" / "+p.Step);return; }
            }
        }
        void LowRay(Target k,float x,float floorY,float z)
        {
            var target=targets[k];
            for(int h=0;h<2;h++)
            {
                var eye=V(x,floorY+(h==0?1.005f:1.645f),z);
                if (!target.gameObject.activeInHierarchy || Interactable.Trace(new Ray(eye,target.transform.position-eye))!=target)
                    Debug.LogError("[Holloway] VI target "+k+" from "+eye,target);
            }
        }
        void CheckShiftLanding(int a)
        {
            ShiftSpawn(a,out var start,out _);
            if (a==36 || a==37) Path(start.x,start.z,12,start.z);
            else Path(start.x,start.z,start.x,10);
            Path(15.1f,10,5,10);
            if (!receivingRoom.gameObject.activeInHierarchy || targets[Target.Door].gameObject.activeInHierarchy)
                Debug.LogError("[Holloway] Stale yellow door or inactive intake at "+p.Step);
            bool closed=p.Step==Beat.Unseal && p.Age<=4.8f;
            for(int i=0;i<2;i++)
            {
                var leaf=yellowLeaves[i].GetComponentInChildren<BoxCollider>();
                float expected=10+(2*i-1)*(.61f+(closed?0:1.04f));
                if (!leaf || !leaf.enabled || Mathf.Abs(leaf.bounds.center.z-expected)>.003f)
                    Debug.LogError("[Holloway] Rescue leaf "+i+" at "+p.Step);
            }
            if (closed) return;
            Path(5,10,-.57f,10);Path(-.57f,10,18.45f,10);
            Path(2.2f,10,2.2f,19.1f);Path(-.65f,9.2f,-.65f,11.46f);
            Path(-.65f,10,-.57f,10);Path(-.65f,11.46f,-.49f,11.46f);
            Path(12,10,12,6.52f);Path(10.24f,6.52f,14.83f,6.52f);
            if (p.Step==Beat.Descent)
            {
                Path(7.84f,10,7.84f,5.37f);CheckHot(Target.ServiceGate,8,5.37f);
            }
            if (p.Step==Beat.Survey)
            {
                CheckHot(Target.Prints,2.02f,10);CheckHot(Target.CutWire,-.65f,9.2f);
                CheckHot(Target.Concrete,-.57f,10);CheckHot(Target.Stump,-.49f,11.46f);
            }
            CheckHot(Target.Names,10.24f,6.52f);CheckHot(Target.Radio,12.975f,6.55f);
            CheckHot(Target.Tea,14.83f,6.51f);
            if (p.Step==Beat.Talk) CheckHot(Target.Mouthpiece,8.71f,10.36f);
            if (p.Step==Beat.PassVoice) CheckHot(Target.SecondVoice,9.59f,10.36f);
        }
        void Path(float ax,float az,float bx,float bz)
        {
            var start=V(ax,car.position.y,az);var end=V(bx,car.position.y,bz);
            int n=Mathf.Max(1,Mathf.CeilToInt((end-start).magnitude/.12f));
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
