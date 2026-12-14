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
        float equip, flicker;
        bool triggered, lit;
        public bool Owned { get; private set; }
        public bool Lit => lit;
        public override string Prompt => "Взять фонарик";

        public static FlashlightController Create(Transform bench, CameraRig rig, SurfaceLibrary m, SoundBank sound)
        {
            var body = Parts.Node(bench,"Inspection torch",new Vector3(-.12f,.931f,-.103f),109);
            var f = body.gameObject.AddComponent<FlashlightController>();
            f.rig = rig;
            f.hand = Parts.Node(rig.Eye,"Wrist",Vector3.zero);
            var axis = new Vector3(90,0,0);
            Parts.Tube(body,"Grip",new Vector3(0,0,-.035f),.038f,.23f,axis,m.Trim);
            Parts.Tube(body,"Reflector",new Vector3(0,0,.106f),.061f,.09f,axis,m.Rust);
            Parts.Tube(body,"End cap",new Vector3(0,0,-.13f),.058f,.04f,axis,m.Rust);
            for (int i=0; i<7; ++i)
                Parts.Tube(body,"Rib",new Vector3(0,0,-.097f+.02f*i),.041f,.007f,axis,m.Rust);
            var tape = new Material(m.Ochre);
            tape.SetColor("_Glow",new Color(.18f,.119f,.042f));
            Parts.Tube(body,"Safety tape",new Vector3(0,0,.075f),.062f,.02f,axis,tape);
            Parts.Tube(body,"Switch",new Vector3(0,.041f,.038f),.015f,.014f,Vector3.zero,m.Ochre);
            f.lens = Parts.Tube(body,"Lens",new Vector3(0,0,.154f),.052f,.006f,axis,m.Lens).GetComponent<Renderer>();
            f.pickup = body.gameObject.AddComponent<BoxCollider>();
            f.pickup.size = new Vector3(.22f,.16f,.41f);
            f.pickup.isTrigger = true;
            var source = Parts.Node(body,"Beam",new Vector3(0,0,.16f));
            f.beam = source.gameObject.AddComponent<Light>();
            f.beam.type = LightType.Spot;
            f.beam.intensity = 1.1f;
            f.beam.range = 6;
            f.beam.spotAngle = 48;
            f.beam.innerSpotAngle = 22;
            f.beam.shadows = LightShadows.None;
            f.beam.cullingMask = 0; // Parameters feed our single pass, no extra Unity light passes.
            f.lens.enabled = f.beam.enabled = false;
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
            Shader.SetGlobalVector("_TorchOrigin",new Vector4(p.x,p.y,p.z,lit?beam.intensity:0));
            Shader.SetGlobalVector("_TorchAxis",new Vector4(a.x,a.y,a.z,1/(beam.range*beam.range)));
            Shader.SetGlobalVector("_TorchCone",new Vector4(outside,1/Mathf.Max(.01f,inside-outside),0,0));
        }

        public void Tick(float dt, Vector3 feet, bool toggle)
        {
            if (!Owned) return;
            if (toggle)
            {
                lit = !lit;
                button.PlayOneShot(click,.58f);
                lens.enabled = beam.enabled = lit;
            }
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
            Vector3 grip = new Vector3(.172f+.012f*walk*Mathf.Sin(rig.Phase),
                -.155f+breath-.012f*walk*Mathf.Cos(2*rig.Phase+.7f),.331f);
            hand.localPosition = grip;
            hand.rotation = lag*Quaternion.Euler(-4,-5,-5);
            // Retract along the viewing ray at close range instead of shining through a wall.
            Vector3 reach = hand.position + hand.forward*.18f - eye.position;
            float scale = 1;
            if (Physics.SphereCast(eye.position,.075f,reach.normalized,out var hit,reach.magnitude,1,QueryTriggerInteraction.Ignore))
                scale = Mathf.Clamp(hit.distance/reach.magnitude,.22f,1);
            hand.localPosition *= scale;
            transform.localScale = Vector3.one*Mathf.Lerp(1,scale,mix);
            transform.position = Vector3.Lerp(origin,hand.position,mix)+Vector3.up*(.12f*Mathf.Sin(mix*Mathf.PI));
            transform.rotation = Quaternion.Slerp(initial,hand.rotation,mix);
            float flutter = flicker>0 ? 1-.39f*Mathf.Pow(Mathf.Abs(Mathf.Sin(flicker*31)),6) : 1;
            beam.range = Mathf.Lerp(6,16,mix);
            beam.intensity = Mathf.Lerp(1.1f,2.72f,mix)*flutter;
            PublishBeam();
        }
    }
}
