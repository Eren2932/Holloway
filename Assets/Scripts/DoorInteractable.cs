using UnityEngine;

namespace Holloway
{
    public sealed class DoorInteractable : Interactable
    {
        const float Width = 1.2f, OpenAngle = -92f;
        SoundBank sound;
        AudioSource hinge, handle;
        PlayerController player;
        bool terminal, wantsOpen, moving, first;
        float opening;
        public bool Introducing { get; private set; }
        public float Push => Introducing ? Mathf.Sin(Mathf.PI*opening/2.25f) : 0;

        Chapter chapter;
        float angle, angularSpeed, shake;
        public bool Locked => !chapter.CanOpen(terminal);
        public override string Prompt => wantsOpen ? "Закрыть" : terminal ? "Открыть шлюз" : "Открыть дверь";
        public float Angle => angle;
        public float Depth(Vector3 point) => transform.parent.InverseTransformPoint(point).z;
        Transform lever;

        public static DoorInteractable Create(Transform frame, SurfaceLibrary m, PlayerController p, SoundBank bank, Chapter chapter, bool terminal)
        {
            var pivot = Parts.Node(frame,"Hinge",new Vector3(-Width*.5f,0,0));
            var d = pivot.gameObject.AddComponent<DoorInteractable>();
            d.player = p;
            d.sound = bank;
            d.terminal = terminal;
            d.chapter = chapter;
            if (!terminal)
            {
                d.first = true;
                d.angle = -14f;
                pivot.localRotation = Quaternion.Euler(0,d.angle,0);
            }
            d.hinge = bank.Source(Parts.Node(pivot,"Pin",new Vector3(0,1,0)),true);
            d.handle = bank.Source(Parts.Node(pivot,"Latch",new Vector3(1.02f,1,0)),true);
            Parts.Box(pivot,"Leaf",new Vector3(.6f,1.13f,0),new Vector3(Width,2.22f,.076f),m.Door,true);
            d.lever = Parts.Node(pivot,"Handle pivot",new Vector3(1.055f,1.05f,0));
            foreach (int side in new[]{-1,1})
            {
                for (int i=0; i<3; i++)
                {
                    float y = .33f+.66f*i;
                    Parts.Box(pivot,"Pressed steel",new Vector3(.56f,y,side*.042f),new Vector3(.81f,.53f,.014f),m.Band);
                    Parts.Box(pivot,"Fold",new Vector3(.56f,y+.26f,side*.052f),new Vector3(.82f,.014f,.014f),m.Trim);
                }
                Parts.Box(pivot,"Kick plate",new Vector3(.6f,.13f,side*.055f),new Vector3(1.15f,.19f,.018f),m.Rust);
                Parts.Box(pivot,"Backplate",new Vector3(1.055f,1,side*.046f),new Vector3(.103f,.25f,.022f),m.Rust);
                Parts.Tube(pivot,"Spindle",new Vector3(1.055f,1.05f,side*.085f),.024f,.09f,new Vector3(90,0,0),m.Trim);
                Parts.Tube(d.lever,"Lever",new Vector3(-.065f,0,side*.13f),.021f,.17f,new Vector3(0,0,90),m.Rust);
                if (terminal)
                    for (int i=-2; i<=2; i++)
                        Parts.Box(pivot,"Caution",new Vector3(.58f+i*.14f,1.68f,side*.06f),
                            new Vector3(.07f,.28f,.012f),m.Ochre).localRotation = Quaternion.Euler(0,0,-25);
            }
            for (int i=0; i<3; i++)
                Parts.Tube(pivot,"Barrel",new Vector3(0,.25f+i*.86f,0),.046f,.17f,Vector3.zero,m.Rust);
            return d;
        }

        public override void Use()
        {
            if (Introducing) return;
            if (Locked)
            {
                chapter.Tell(chapter.Blocked);
                if (shake > 0) return;
                handle.PlayOneShot(sound.Lock,.88f);
                shake = .34f;
                return;
            }
            shake = 0;
            lever.localRotation = Quaternion.identity;
            wantsOpen = !wantsOpen;
            moving = true;
            hinge.Stop();
            if (first)
            {
                first = false;
                Introducing = true;
                handle.PlayOneShot(sound.Latch,.37f);
                hinge.pitch = .54f;
                return;
            }
            hinge.pitch = Random.Range(.91f,1.08f);
            hinge.PlayOneShot(sound.Hinge,.67f);
        }

        // Work in the frame, not the already rotated leaf. Each substep moves the tip
        // less than 11 mm. Reserve that margin, the controller skin and the lever.
        float Clearance(float candidate)
        {
            Vector3 local = transform.parent.InverseTransformPoint(player.Body.position)-transform.localPosition;
            local = Quaternion.Euler(0,-candidate,0)*local;
            float dx = Mathf.Max(0,Mathf.Max(-local.x,local.x-Width));
            float dz = Mathf.Max(0,Mathf.Abs(local.z)-.04f);
            float leaf = dx*dx+dz*dz;
            dx = Mathf.Max(0,Mathf.Max(.89f-local.x,local.x-1.09f));
            dz = Mathf.Max(0,Mathf.Abs(local.z)-.15f);
            return Mathf.Min(leaf,dx*dx+dz*dz);
        }

        public void Tick(float dt)
        {
            if (!moving && shake <= 0) return;
            float goal = wantsOpen ? OpenAngle : 0;
            float next;
            bool rattling = shake > 0;
            if (Introducing)
            {
                float before = opening;
                opening = Mathf.Min(2.25f,opening+dt);
                if (before < .26f && opening >= .26f) hinge.PlayOneShot(sound.Hinge,.61f);
                float press = Mathf.SmoothStep(0,1,opening/.27f)*(1-Mathf.SmoothStep(0,1,(opening-.55f)/.39f));
                lever.localRotation = Quaternion.Euler(0,0,24*press);
                float phase = Mathf.InverseLerp(.26f,2.25f,opening);
                next = Mathf.SmoothStep(-14f,OpenAngle,phase);
            }
            else if (rattling)
            {
                shake = Mathf.Max(0,shake-dt);
                float t = .34f-shake;
                lever.localRotation = Quaternion.Euler(0,0,26*Mathf.Sin(t*23)*Mathf.Clamp01(shake/.24f));
                next = -2.8f*Mathf.Sin(t*32)*Mathf.Exp(-t*4)*Mathf.Clamp01(shake/.09f);
            }
            else next = Mathf.SmoothDamp(angle,goal,ref angularSpeed,.245f,145,dt);
            if (!Introducing && !rattling && Mathf.Abs(goal-next)<.09f) next = goal;
            int slices = Mathf.Max(1,Mathf.CeilToInt(Mathf.Abs(next-angle)*2));
            float start = angle;
            float r = player.Capsule.radius + player.Capsule.skinWidth + .013f;
            float previous = Clearance(angle);
            for (int i=1; i<=slices; i++)
            {
                float sample = Mathf.Lerp(start,next,i/(float)slices);
                float clearance = Clearance(sample);
                if (clearance < r*r && clearance < previous)
                {
                    angularSpeed = 0;
                    // Never pin the user in a camera animation if physically blocked.
                    if (Introducing)
                    {
                        Introducing=false;
                        lever.localRotation=Quaternion.identity;
                    }
                    if (rattling && shake <= 0) shake = .001f;
                    break;
                }
                previous = clearance;
                angle = sample;
            }
            transform.localRotation = Quaternion.Euler(0,angle,0);
            if (!rattling && angle == goal)
            {
                angularSpeed = 0;
                moving = false;
                Introducing = false;
                handle.PlayOneShot(sound.Latch,wantsOpen ? .24f : .67f);
            }
        }
    }
}
