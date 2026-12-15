using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed class DoorInteractable : Interactable
    {
        const float Width = 1.2f, FirstDuration = 2.25f;
        internal const float Ajar = -14f;
        internal const int OpenAngle = 92;
        SoundBank sound;
        AudioSource hinge, handle;
        PlayerController player;
        Chapter chapter;
        Transform lever;
        bool terminal, wantsOpen, moving, blocked, first;
        float angle, speed, swing = -OpenAngle, press, rattle, opening;
        public bool Introducing { get; private set; }
        public float Push => Introducing ? Mathf.Sin(Mathf.PI*opening/FirstDuration) : 0;
        public bool Locked => !chapter.CanOpen(terminal);
        public float Angle => angle;
        public float Depth(Vector3 point) => transform.parent.InverseTransformPoint(point).z;
        public override string Prompt => Locked ? "Шлюз заперт · проверить замок" :
            blocked ? "Освободи проход" : wantsOpen ? "Закрыть" : terminal ? "Открыть шлюз" : "Открыть дверь";

        public static DoorInteractable Create(Transform frame, SurfaceLibrary m, PlayerController p, SoundBank bank, Chapter state, bool terminal)
        {
            var pivot = Node(frame,"Hinge",new Vector3(-Width*.5f,0,0));
            var d = pivot.gameObject.AddComponent<DoorInteractable>();
            d.player = p;
            d.sound = bank;
            d.terminal = terminal;
            d.chapter = state;
            d.first = !terminal;
            d.angle = terminal ? 0 : Ajar;
            pivot.localRotation = Quaternion.Euler(0,d.angle,0);
            d.hinge = bank.Source(Node(pivot,"Pin",new Vector3(0,1,0)),true);
            d.handle = bank.Source(Node(pivot,"Latch",new Vector3(1.02f,1,0)),true);
            Box(pivot,"Leaf",new Vector3(.6f,1.13f,0),new Vector3(Width,2.22f,.076f),terminal ? m.Bulkhead : m.WardDoor,true);
            d.lever = Node(pivot,"Handle pivot",new Vector3(1.055f,1.05f,0));
            foreach (int side in new[]{-1,1})
            {
                Box(pivot,"Kick plate",new Vector3(.6f,.157f,side*.044f),new Vector3(1.128f,.212f,.012f),m.Rust);
                Box(pivot,"Backplate",new Vector3(1.055f,.996f,side*.046f),new Vector3(.103f,.25f,.022f),m.Trim);
                Tube(pivot,"Spindle",new Vector3(1.055f,1.05f,side*.085f),.024f,.09f,new Vector3(90,0,0),m.Rust);
                Tube(d.lever,"Lever",new Vector3(-.076f,0,side*.13f),.019f,.192f,new Vector3(0,0,90),m.Ochre);
                Tube(d.lever,"Grip ferrule",new Vector3(-.151f,0,side*.13f),.022f,.018f,new Vector3(0,0,90),m.Rust);
                Tube(pivot,"Rose",new Vector3(1.055f,1.05f,side*.063f),.047f,.013f,new Vector3(90,0,0),m.Rust);
                Tube(pivot,"Lock",new Vector3(1.055f,.94f,side*.061f),.026f,.012f,new Vector3(90,0,0),m.Ochre);
                Box(pivot,"Slot",new Vector3(1.055f,.94f,side*.07f),new Vector3(.006f,.026f,.007f),m.Trim);
                if (terminal)
                {
                    foreach (float y in new[]{.47f,1.36f,2.05f})
                        Box(pivot,"Rib",new Vector3(.6f,y,side*.055f),new Vector3(.93f,.047f,.039f),m.Trim);
                }
                else
                {
                    Box(pivot,"Louvre frame",new Vector3(.58f,.55f,side*.044f),new Vector3(.59f,.29f,.012f),m.Trim);
                    for (int j=-2;j<=2;j++)
                        Box(pivot,"Louvre",new Vector3(.58f,.55f+.046f*j,side*.055f),new Vector3(.54f,.028f,.019f),m.Door)
                            .localRotation = Quaternion.Euler(27*side,0,0);
                }
            }
            for (int i=0;i<3;i++) Tube(pivot,"Barrel",new Vector3(0,.25f+i*.86f,0),.044f,.17f,Vector3.zero,m.Rust);
            return d;
        }

        public override void Use()
        {
            if (Introducing) return;
            if (Locked)
            {
                if (rattle>0) return;
                chapter.ReportLock();
                handle.PlayOneShot(sound.Lock,.88f);
                rattle = .38f;
                return;
            }
            if (press>.19f) return;
            if (!wantsOpen && Mathf.Abs(angle)<.01f) swing = Depth(player.Body.position)>0 ? OpenAngle : -OpenAngle;
            wantsOpen = !wantsOpen;
            blocked = false;
            moving = true;
            speed = rattle = 0;
            handle.PlayOneShot(sound.Latch,.37f);
            hinge.Stop();
            if (first)
            {
                first = false;
                Introducing = true;
                hinge.pitch = .54f;
                return;
            }
            press = .36f;
            hinge.pitch = Random.Range(.91f,1.08f);
            hinge.PlayOneShot(sound.Hinge,.67f);
        }

        // Squared distance from capsule axis to the rotated leaf and handle envelopes.
        static float Clearance(Vector3 point, float candidate)
        {
            Vector3 local = Quaternion.Euler(0,-candidate,0)*point;
            float dx = Mathf.Max(0,Mathf.Abs(local.x-.6f)-.6f);
            float dz = Mathf.Max(0,Mathf.Abs(local.z)-.076f);
            float leaf = dx*dx+dz*dz;
            dx = Mathf.Max(0,Mathf.Abs(local.x-.98f)-.116f);
            dz = Mathf.Max(0,Mathf.Abs(local.z)-.15f);
            return Mathf.Min(leaf,dx*dx+dz*dz);
        }

        public void Tick(float dt)
        {
            if (rattle>0)
            {
                rattle = Mathf.Max(0,rattle-dt);
                lever.localRotation = Quaternion.Euler(0,0,23*Mathf.Abs(Mathf.Sin(21*(.38f-rattle)))*Mathf.Clamp01(rattle/.14f));
                return;
            }
            if (press>0)
            {
                press = Mathf.Max(0,press-dt);
                lever.localRotation = Quaternion.Euler(0,0,22*Mathf.Sin(Mathf.PI*press/.36f));
            }
            if (!moving || press>.26f) return;
            float goal = wantsOpen ? swing : 0;
            float next;
            if (Introducing)
            {
                float before = opening;
                opening = Mathf.Min(FirstDuration,opening+dt);
                if (before < .26f && opening >= .26f) hinge.PlayOneShot(sound.Hinge,.61f);
                float grip = Mathf.SmoothStep(0,1,opening/.27f)*(1-Mathf.SmoothStep(0,1,(opening-.55f)/.39f));
                lever.localRotation = Quaternion.Euler(0,0,24*grip);
                next = Mathf.SmoothStep(Ajar,goal,Mathf.InverseLerp(.26f,FirstDuration,opening));
            }
            else
            {
                next = Mathf.SmoothDamp(angle,goal,ref speed,.245f,145,dt);
                if (Mathf.Abs(goal-next)<.09f) next = goal;
            }
            int slices = Mathf.Max(1,Mathf.CeilToInt(Mathf.Abs(next-angle)*2));
            float start = angle, radius = player.Capsule.radius+.014f;
            var point = transform.parent.InverseTransformPoint(player.Body.position)-transform.localPosition;
            float previous = Clearance(point,angle);
            blocked = false;
            for (int i=1;i<=slices;i++)
            {
                float sample = Mathf.Lerp(start,next,i/(float)slices);
                float clearance = Clearance(point,sample);
                if (clearance < radius*radius && clearance < previous)
                {
                    speed = 0;
                    // Resume from the actual angle, never catch up a blocked timed swing.
                    if (Introducing)
                    {
                        Introducing = false;
                        lever.localRotation = Quaternion.identity;
                    }
                    // Closing into the player reopens; never push or freeze the controller.
                    if (!wantsOpen) wantsOpen = true;
                    else blocked = true;
                    break;
                }
                previous = clearance;
                angle = sample;
            }
            transform.localRotation = Quaternion.Euler(0,angle,0);
            if (!blocked && angle == (wantsOpen ? swing : 0))
            {
                speed = 0;
                moving = false;
                Introducing = false;
                handle.PlayOneShot(sound.Latch,wantsOpen ? .24f : .67f);
            }
        }
    }
}
