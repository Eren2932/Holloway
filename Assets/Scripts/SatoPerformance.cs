using UnityEngine;

namespace Holloway
{
    // One animation authority. No animation events, dialogue timers or state writes.
    public sealed class SatoPerformance : MonoBehaviour
    {
        [HideInInspector] public float gesture;
        Animator actor;
        SkinnedMeshRenderer skin;
        Transform hips,head;
        Arm left,right,bootL,bootR;
        bool onDuty;
        float holdGrip,stepPhase,stepWeight,sideStep;
        Vector3 serviceWrist;
        // Inputs from the same evaluated frame as the screen/lever, never from a second timer.
        public void Service(Vector3 grip,float weight,float distance,float stride,float sideways)
        {
            onDuty=true;holdGrip=weight;
            serviceWrist=transform.InverseTransformPoint(grip)+Vector3.right*.055f;
            stepPhase=distance*(Mathf.PI/.49f);stepWeight=stride;sideStep=sideways;
        }
        void Boot(Arm leg,float sign)
        {
            float phase=stepPhase+(sign>0?Mathf.PI:0);
            float lift=Mathf.Max(0,Mathf.Sin(phase))*stepWeight;
            float reach=-Mathf.Cos(phase)*stepWeight;
            leg.Pose(transform,new Vector3(.099f*sign+.073f*reach*sideStep,.092f+.086f*lift,
                -.01f+.192f*reach*(1-sideStep)),Quaternion.Euler(9*lift,0,0));
        }
        readonly SatoSpeech lips=new SatoSpeech();
        float clock,gaze,around,quiet;
        Vector3 direction=Vector3.forward;
        int variant=-1;
        string previous;
        bool speaking;
        static readonly int Talking=Animator.StringToHash("IsTalking"), Variant=Animator.StringToHash("TalkVariant"),
            Around=Animator.StringToHash("LookAround");
        bool released;
        // During I–IV the lever owns this wrist. In V the keeper is free to assist.
        sealed class Arm
        {
            readonly Transform shoulder,elbow,wrist;
            readonly float a,b;
            readonly Vector3 bend;
            public Arm(Transform[] bones,bool left,bool leg=false)
            {
                string side=left ? "Left" : "Right";
                shoulder=System.Array.Find(bones,t=>t.name==side+(leg?"UpperLeg":"UpperArm"));
                elbow=System.Array.Find(bones,t=>t.name==side+(leg?"LowerLeg":"LowerArm"));
                wrist=System.Array.Find(bones,t=>t.name==side+(leg?"Foot":"Hand"));
                a=elbow.localPosition.magnitude;b=wrist.localPosition.magnitude;
                bend=leg?Vector3.forward:new Vector3(left?-.45f:.45f,-1,-.55f);
            }
            public Vector3 Centre => wrist.position;
            public void Pose(Transform root,Vector3 local,Quaternion palm)
            {
                Vector3 aim=root.TransformPoint(local)-shoulder.position;
                float d=Mathf.Clamp(aim.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);
                var axis=aim.normalized;
                var normal=Vector3.ProjectOnPlane(root.TransformDirection(bend),axis).normalized;
                float h=(a*a-b*b+d*d)/(2*d);
                Vector3 hinge=axis*h+normal*Mathf.Sqrt(Mathf.Max(0,a*a-h*h));
                shoulder.rotation=Quaternion.FromToRotation(root.TransformDirection(elbow.localPosition),hinge)*root.rotation;
                elbow.rotation=Quaternion.FromToRotation(root.TransformDirection(wrist.localPosition),axis*d-hinge)*root.rotation;
                wrist.rotation=root.rotation*palm;
            }
        }
        void Awake()
        {
            actor=GetComponent<Animator>();skin=GetComponent<SkinnedMeshRenderer>();
            // Resolve once from the bind skeleton, before the first animator evaluation.
            var bones=skin.bones;
            hips=skin.rootBone;head=System.Array.Find(bones,t=>t.name=="Head");
            left=new Arm(bones,true);right=new Arm(bones,false);
            bootL=new Arm(bones,true,true);bootR=new Arm(bones,false,true);
        }
        void OnEnable() { previous=null; speaking=false; }
        public void Sync(Passage story,Transform eye,VoiceTrack voice,bool blocked,float dt)
        {
            if (!isActiveAndEnabled) return;
            actor.speed=blocked?0:1;
            if (blocked || dt<=0) return;
            released=story.InShift || story.InLow;
            if (!story.InLow && story.Step!=Beat.Descent && story.Step!=Beat.OneMore) onDuty=false;
            clock+=dt;
            string line=story.SatoSpeaking ? story.Text : null;
            if (previous!=line)
            {
                previous=line;
                if (line!=null)
                {
                    lips.Prepare(line);
                    int pick=Random.Range(0,2);variant=pick==variant ? 1-pick : pick;
                    actor.SetInteger(Variant,variant);
                }
            }
            bool talk=line!=null && voice.DialogueActive;
            if (speaking!=talk) { speaking=talk;actor.SetBool(Talking,talk); }
            var local=transform.InverseTransformDirection(eye.position-head.position);
            bool close=local.z>.25f && local.sqrMagnitude<12.25f && Mathf.Abs(local.x)<2.8f;
            float yaw=Mathf.Clamp(Mathf.Atan2(local.x,Mathf.Max(.1f,local.z))*Mathf.Rad2Deg,-30,30);
            float pitch=Mathf.Clamp(-Mathf.Atan2(local.y-.08f,new Vector2(local.x,local.z).magnitude)*Mathf.Rad2Deg,-12,14);
            if (close) direction=Vector3.Slerp(direction,Quaternion.Euler(pitch,yaw,0)*Vector3.forward,1-Mathf.Exp(-6*dt));
            gaze=Mathf.MoveTowards(gaze,close?.82f:0,dt*2.3f);
            quiet=talk || close ? 0 : quiet+dt;
            around=talk || close ? 0 : Mathf.Max(0,around-dt);
            if (quiet>7.8f) { around=5.4f;quiet=0; }
            actor.SetBool(Around,around>0);
            // Punctuation closes the lips without restarting the gesture. Ease out on an early cut.
            float mouth=talk ? lips.Sample(voice.SatoPhase(story)) : Mathf.MoveTowards(skin.GetBlendShapeWeight(1),0,dt*1100);
            skin.SetBlendShapeWeight(1,mouth);
            float blink=Mathf.Abs(Mathf.Repeat(clock,4.17f)-2.84f);
            skin.SetBlendShapeWeight(0,100*(1-Mathf.SmoothStep(0,1,blink/.105f)));
        }
        void OnAnimatorIK(int layer)
        {
            if (!head) return;
            actor.SetLookAtWeight(gaze,.12f,.68f,0,.64f);
            actor.SetLookAtPosition(head.position+transform.TransformDirection(direction)*2);
        }
        void LateUpdate()
        {
            // Absolute constraints keep the contact stable even while a page is blocking time.
            hips.localPosition=new Vector3(.009f*Mathf.Sin(clock*1.31f),.942f+.003f*Mathf.Sin(clock*2.62f),0);
            if (onDuty)
            {
                hips.localPosition-=Vector3.up*((.036f+.008f*Mathf.Cos(2*stepPhase))*stepWeight);
                Boot(bootL,-1);Boot(bootR,1);
                float swing=.137f*stepWeight*Mathf.Cos(stepPhase)*(1-sideStep);
                left.Pose(transform,Vector3.Lerp(new Vector3(-.264f,1.016f,.14f-swing),serviceWrist,holdGrip),
                    Quaternion.Euler(0,72*(1-holdGrip),0));
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (holdGrip>=1 && Vector3.Distance(left.Centre,transform.TransformPoint(serviceWrist))>.012f)
                    Debug.LogError("[Holloway] Service grip drift exceeds 12 mm");
#endif
                right.Pose(transform,new Vector3(.264f,1.035f+.14f*holdGrip,.136f+swing+.091f*holdGrip),Quaternion.Euler(0,-72,0));
                return;
            }
            if (released) left.Pose(transform,new Vector3(-.264f,1.016f,.14f),Quaternion.Euler(0,72,0));
            else left.Pose(transform,new Vector3(-.30f,1.356f,.333f),Quaternion.identity);
            float lift=Mathf.Abs(gesture);
            right.Pose(transform,new Vector3(.187f-.086f*gesture,1.10f+.227f*lift,.317f+.06f*gesture),
                Quaternion.Euler(0,-100+24*gesture,11*gesture));
        }
    }
}
