using UnityEngine;

namespace Holloway
{
    public sealed class FlashlightController : Interactable
    {
        CameraRig rig;
        Transform hand;
        Light beam;
        AudioSource button;
        AudioClip click;
        BoxCollider pickup;
        Renderer lens;
        Vector3 origin;
        Quaternion initial, lag;
        float equip, flicker, drop;
        LampShadow shadow;
        bool triggered, lit;
        public bool Owned { get; private set; }
        public bool Stowed { get; private set; }
        public bool SwitchOn => lit;
        public bool Lit => lit && !Stowed;
        public Transform Eye => rig.Eye;
        public void DisposeBeam() { shadow?.Release(); }
        public void Stow(bool hidden,bool immediate=false)
        {
            if (!Owned || Stowed==hidden) return;
            Stowed=hidden;
            if (immediate) drop=hidden ? 1 : 0;
            else button.PlayOneShot(click,.24f);
            if (!hidden) hand.gameObject.SetActive(true);
            beam.enabled=lens.enabled=Lit;
            if (hidden) shadow.Disable();
            PublishBeam();
            if (drop>=1 && hidden) hand.gameObject.SetActive(false);
        }
        public override string Prompt => "Взять фонарик";

        public static FlashlightController Create(Transform bench, CameraRig rig, SurfaceLibrary m, SoundBank sound)
        {
            var body = Parts.Node(bench,"Inspection torch",new Vector3(-.12f,.931f,-.103f),109);
            var f = body.gameObject.AddComponent<FlashlightController>();
            f.rig = rig;
            f.hand = Parts.Node(rig.Eye,"Wrist",Vector3.zero);
            var axis = new Vector3(90,0,0);
            var rubber=new Material(m.Trim){ color=new Color(.17f,.2f,.21f) };
            rubber.SetColor("_Glow",new Color(.024f,.029f,.031f));
            rubber.SetFloat("_Glint",.045f);
            var alloy=new Material(m.Rust){color=new Color(.45f,.49f,.5f)};
            alloy.SetColor("_Glow",new Color(.05f,.059f,.062f));
            var stripe=new Material(m.Ochre){color=new Color(.68f,.46f,.18f)};
            stripe.SetColor("_Glow",new Color(.13f,.081f,.025f));
            Parts.Tube(body,"Sleeve",new Vector3(0,0,-.033f),.036f,.225f,axis,rubber);
            for (int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6;
                var rib=Parts.Box(body,"Grip flute",new Vector3(.035f*Mathf.Cos(a),.035f*Mathf.Sin(a),-.041f),new Vector3(.004f,.009f,.161f),rubber);
                rib.localRotation=Quaternion.Euler(0,0,i*30);
            }
            Parts.Tube(body,"Tail seal",new Vector3(0,0,-.135f),.039f,.027f,axis,rubber);
            Parts.Tube(body,"Collar",new Vector3(0,0,.065f),.042f,.024f,axis,alloy);
            Parts.Tube(body,"Head",new Vector3(0,0,.113f),.048f,.078f,axis,rubber);
            for (int i=0;i<4;i++) Parts.Tube(body,"Fin",new Vector3(0,0,.084f+.008f*i),.05f,.003f,axis,alloy);
            Parts.Tube(body,"Bezel",new Vector3(0,0,.144f),.051f,.014f,axis,alloy);
            Parts.Tube(body,"Station band",new Vector3(0,0,.128f),.049f,.005f,axis,stripe);
            Parts.Tube(body,"Switch",new Vector3(0,.037f,.032f),.011f,.009f,Vector3.zero,stripe);
            f.lens = Parts.Tube(body,"Lens",new Vector3(0,0,.154f),.043f,.006f,axis,m.Lens).GetComponent<Renderer>();
            f.pickup = body.gameObject.AddComponent<BoxCollider>();
            f.pickup.size = new Vector3(.22f,.16f,.41f);
            f.pickup.isTrigger = true;
            var source = Parts.Node(body,"Beam",new Vector3(0,0,.16f));
            f.beam = source.gameObject.AddComponent<Light>();
            f.beam.type = LightType.Spot;
            f.beam.intensity = 1.1f;
            f.beam.range = 6;
            f.beam.spotAngle = 56;
            f.beam.innerSpotAngle = 10;
            f.beam.shadows = LightShadows.None;
            f.beam.cullingMask = 0; // Parameters feed our single pass, no extra Unity light passes.
            f.lens.enabled = f.beam.enabled = false;
            f.shadow = new LampShadow(source);
            f.PublishBeam();
            f.button = sound.Source(rig.Eye,false);
            f.click = sound.Click;
            return f;
        }

        public override void Use()
        {
            if (Owned) return;
            Owned = true;
            lit = lens.enabled = beam.enabled = true;
            pickup.enabled = false;
            origin = transform.position;
            initial = transform.rotation;
            lag = rig.Eye.rotation;
            transform.SetParent(hand,true);
            // Set after LightBake has created combined child meshes. Do not cast a self-shadow.
            foreach (var obj in hand.GetComponentsInChildren<Transform>(true)) obj.gameObject.layer=2;
            button.PlayOneShot(click,.57f);
        }

        public void TakeAt(Transform dock, bool instant=false, bool on=true)
        {
            if (Owned) return;
            transform.SetPositionAndRotation(dock.position,dock.rotation);
            Use();
            if (instant)
            {
                equip=1; triggered=true;
                lit=lens.enabled=beam.enabled=on;
                button.Stop();
                Tick(.02f,rig.Eye.position,false);
            }
        }

        // One real spotlight drives the single-pass diffuse shader. No extra light pass.
        void PublishBeam()
        {
            var t = beam.transform;
            Vector3 p = t.position, a = t.forward;
            float outside = Mathf.Cos(beam.spotAngle*Mathf.Deg2Rad*.5f);
            float inside = Mathf.Cos(beam.innerSpotAngle*Mathf.Deg2Rad*.5f);
            Shader.SetGlobalVector("_TorchOrigin",new Vector4(p.x,p.y,p.z,Lit?beam.intensity:0));
            Shader.SetGlobalVector("_TorchAxis",new Vector4(a.x,a.y,a.z,1/(beam.range*beam.range)));
            Shader.SetGlobalVector("_TorchCone",new Vector4(outside,1/Mathf.Max(.01f,inside-outside),0,0));
        }

        public void Tick(float dt, Vector3 feet, bool toggle)
        {
            if (!Owned) return;
            if (toggle)
            {
                if (Stowed) { Stow(false); lit=true; } else lit = !lit;
                button.PlayOneShot(click,.58f);
                lens.enabled = beam.enabled = lit;
            }
            drop=Mathf.MoveTowards(drop,Stowed ? 1 : 0,dt*3.8f);
            if (drop>=1 && Stowed) { if (hand.gameObject.activeSelf) hand.gameObject.SetActive(false); return; }
            // This volume is sampled after Move, so it needs no Rigidbody or trigger event ordering.
            if (!triggered && new Bounds(new Vector3(0,1,7.55f),new Vector3(2.85f,3,1.15f)).Contains(feet))
            {
                triggered = true;
                flicker = .48f;
            }
            flicker = Mathf.Max(0,flicker-dt);
            equip = Mathf.Min(1,equip+dt/.44f);
            float mix = Mathf.SmoothStep(0,1,equip);
            float breath = Mathf.Sin(Time.time*1.94f)*.003f;
            float walk = rig.Weight;
            var eye = rig.Eye;
            lag = Quaternion.Slerp(lag,eye.rotation,1-Mathf.Exp(-14*dt));
            lag = Quaternion.RotateTowards(eye.rotation,lag,12);
            Vector3 grip = new Vector3(.211f+.009f*walk*Mathf.Sin(rig.Phase),
                -.182f-.29f*Mathf.SmoothStep(0,1,drop)+breath-.009f*walk*Mathf.Cos(2*rig.Phase+.7f),.353f);
            hand.localPosition = grip;
            hand.rotation = lag*Quaternion.Euler(-4+27*drop,-5,-7-19*drop);
            // Retract along the viewing ray at close range instead of shining through a wall.
            Vector3 reach = hand.position + hand.forward*.18f - eye.position;
            float scale = 1;
            if (Physics.SphereCast(eye.position,.075f,reach.normalized,out var hit,reach.magnitude,1,QueryTriggerInteraction.Ignore))
                scale = Mathf.Clamp(hit.distance/reach.magnitude,.22f,1);
            hand.localPosition *= scale;
            transform.localScale = Vector3.one*Mathf.Lerp(1,.76f*scale,mix);
            transform.position = Vector3.Lerp(origin,hand.position,mix)+Vector3.up*(.12f*Mathf.Sin(mix*Mathf.PI));
            transform.rotation = Quaternion.Slerp(initial,hand.rotation,mix);
            float flutter = flicker>0 ? 1-.39f*Mathf.Pow(Mathf.Abs(Mathf.Sin(flicker*31)),6) : 1;
            beam.range = Mathf.Lerp(6,16,mix);
            beam.intensity = Mathf.Lerp(1.1f,2.24f,mix)*flutter;
            PublishBeam();
            if (Lit) shadow.Draw(beam.transform); else shadow.Disable();
        }
    }
}
