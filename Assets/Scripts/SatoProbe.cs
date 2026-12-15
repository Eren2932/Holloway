#if UNITY_EDITOR
using System.Collections;
using UnityEngine;

namespace Holloway
{
    // Observe the actual first cue and Mecanim output, never drive the plot or the animator.
    static class SatoProbe
    {
        const string Tag="[Holloway/Sato] ";
        static void Need(bool ok,string reason)
        {
            if (!ok) throw new System.InvalidOperationException(Tag+reason);
        }
        public static IEnumerator Check(PassageWorld world,Passage story,Camera view)
        {
            Debug.Log(Tag+"Keep Game View focused. Wait for PASS before operating the board.");
            var body=world.Hall.GetComponentInChildren<SatoPerformance>();
            Need(body && story.Step==Beat.Hall && world.NearDesk,"Not at the kiosk");
            var actor=body.GetComponent<Animator>();
            var mesh=body.GetComponent<SkinnedMeshRenderer>();
            var handle=world.Hall.Find("Pressure handle");
            var glass=world.Hall.Find("Kiosk glass");
            Need(actor && actor.isHuman && mesh && handle && glass,"Missing actor, grip or pane");
            var pools=world.Hall.GetComponentsInChildren<Light>();
            var end=new WaitForEndOfFrame();
            float age=0,stroke=0,blink=0,mouth=0,drift=0,peakHand=0;
            float closed=0,gap=0;
            bool spoke=false,framed=false,lit=false,resumed=false;
            while(age<14)
            {
                yield return end;
                if (Time.timeScale<=0 || Time.deltaTime<=0) continue;
                age+=Mathf.Min(.05f,Time.deltaTime);
                if (story.Step!=Beat.Names && story.Step!=Beat.Hall)
                {
                    Debug.LogWarning(Tag+"Test interrupted by gameplay. Repeat without input.");
                    yield break;
                }
                Need(actor.isInitialized,"Animator did not initialise");
                var head=actor.GetBoneTransform(HumanBodyBones.Head);
                var wrist=actor.GetBoneTransform(HumanBodyBones.LeftHand);
                var free=actor.GetBoneTransform(HumanBodyBones.RightHand);
                Need(head && wrist && free,"Missing head or wrist binding");
                float handY=body.transform.InverseTransformPoint(free.position).y;
                var point=head.TransformPoint(0,.10f,.08f);
                var frame=view.WorldToViewportPoint(point);
                framed|=frame.z>0 && frame.x>.25f && frame.x<.75f && frame.y>.2f && frame.y<.85f &&
                    Physics.Linecast(view.transform.position,point,out var hit,1,QueryTriggerInteraction.Ignore) && hit.transform==glass;
                int fill=0;
                foreach (var l in pools)
                    if (l.enabled && l.type==LightType.Point && l.shadows==LightShadows.None && l.intensity>0 &&
                        (l.transform.position-point).sqrMagnitude<1) fill++;
                lit|=fill>=2;
                drift=Mathf.Max(drift,Vector3.Distance(wrist.position,handle.TransformPoint(.055f,0,0)));
                blink=Mathf.Max(blink,mesh.GetBlendShapeWeight(0));
                var state=actor.GetCurrentAnimatorStateInfo(0);
                if (story.SatoSpeaking && actor.GetBool("IsTalking"))
                {
                    int pick=actor.GetInteger("TalkVariant");
                    Need(pick==0 || pick==1,"Invalid talk variant");
                    if (!actor.IsInTransition(0) && state.shortNameHash==Animator.StringToHash(pick==0?"Talking_1":"Talking_2"))
                    {
                        spoke=true;
                        float weight=mesh.GetBlendShapeWeight(1);
                        mouth=Mathf.Max(mouth,weight);
                        // Between the two sentences, not the lead-in or the end of the cue.
                        if (mouth>30 && weight<1) closed+=Mathf.Min(.05f,Time.deltaTime);
                        else closed=0;
                        gap=Mathf.Max(gap,closed);
                        if (gap>=.12f && weight>30) resumed=true;
                        stroke=Mathf.Max(stroke,Mathf.Abs(body.gesture));
                        peakHand=Mathf.Max(peakHand,handY);
                    }
                }
                if (story.Step!=Beat.Names || story.SatoSpeaking || actor.IsInTransition(0) ||
                    state.shortNameHash!=Animator.StringToHash("Idle") || mesh.GetBlendShapeWeight(1)>.1f) continue;
                Need(framed && lit,"Window framing or two shadowless booth lights");
                Need(spoke && !actor.GetBool("IsTalking"),"Expected Talking -> Idle");
                Need(mouth>15 && blink>10 && stroke>.15f,"Missing speech, blink or gesture curve");
                Need(resumed,"No closed-mouth pause and restart within the first line");
                // A valid curve alone is not proof that the arm solver moved the mesh.
                Need(peakHand-handY>.05f && Mathf.Abs(handY-1.10f)<.025f,"Right hand did not lift and settle");
                Need(drift<.01f,"Hand moved off handle: "+drift+" m");
                Debug.Log(Tag+"PASS: first line, gesture, face, grip, framing, lights and return to Idle. "+
                    $"Lift {(peakHand-handY)*100:F1} cm, max grip drift {drift*1000:F1} mm. Speech resumed after pause.");
                yield break;
            }
            Need(false,"No first line or no return to Idle");
        }
    }
}
#endif
