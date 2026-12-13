using UnityEngine;

namespace Holloway
{
    public sealed class PlayerController
    {
        const float Tall = 1.81f, Low = 1.17f, Radius = .285f;
        public readonly Transform Body;
        public readonly CharacterController Capsule;
        public Vector3 Velocity { get; private set; }
        public float Speed => Velocity.magnitude;
        public float EyeHeight => Capsule.height - .165f;
        public float Sprint { get; private set; }
        public bool Crouched { get; private set; }
        Vector3 motion;
        float fall, stamina = 3.4f;
        bool exhausted;

        public PlayerController(Transform parent)
        {
            Body = Parts.Node(parent,"Walker",new Vector3(-1.43f,.025f,-4.43f));
            Body.gameObject.layer = 2; // Ignore Raycast: never hit our own controller.
            Capsule = Body.gameObject.AddComponent<CharacterController>();
            Capsule.radius = Radius;
            Capsule.height = Tall;
            Capsule.center = Vector3.up*(Tall*.5f);
            Capsule.skinWidth = .032f;
            Capsule.minMoveDistance = 0;
            Capsule.stepOffset = .045f;
            Capsule.slopeLimit = 42;
        }

        public void Stop()
        {
            motion = Velocity = Vector3.zero;
            Sprint = 0;
        }

        public void Move(Vector3 input, bool low, bool rush, float dt)
        {
            float next = Mathf.MoveTowards(Capsule.height, low ? Low : Tall, dt*2.75f);
            if (next > Capsule.height && Physics.CheckCapsule(Body.position+Vector3.up*(Capsule.height-Radius),
                Body.position+Vector3.up*(next-Radius),Radius-Capsule.skinWidth-.002f,1,QueryTriggerInteraction.Ignore))
                next = Capsule.height;
            if (!Mathf.Approximately(next,Capsule.height))
            {
                Capsule.height = next;
                Capsule.center = Vector3.up*(next*.5f);
            }
            Crouched = low || Capsule.height < Tall-.02f;
            if (stamina >= 1.45f) exhausted = false;
            bool running = rush && !Crouched && input.z > .4f && !exhausted;
            float target = Crouched ? 1.17f : running ? 4.65f : 2.12f;
            Vector3 desired = Body.TransformDirection(Vector3.ClampMagnitude(input,1))*target;
            motion = Vector3.MoveTowards(motion,desired,dt*(input.sqrMagnitude > 0 ? (running ? 12f : 10f) : 16f));
            fall = Capsule.isGrounded ? -2 : Mathf.Max(-28,fall-19.62f*dt);
            var before = Body.position;
            CollisionFlags flags = Capsule.Move((motion+Vector3.up*fall)*dt);
            Vector3 delta = Body.position-before;
            delta.y = 0;
            Velocity = delta/dt;
            // Reject sub-millimetre side contacts and recovery spikes near corners.
            Velocity = Vector3.ClampMagnitude(Velocity,motion.magnitude);
            if (Speed < .065f) Velocity = Vector3.zero;
            // Remove stored motion into the wall, but keep actual sliding momentum.
            if ((flags & CollisionFlags.Sides) != 0) motion = Vector3.ClampMagnitude(Velocity,target);
            bool effort = running && Speed > 2.15f;
            stamina = Mathf.Clamp(stamina + dt*(effort ? -1f : .6f),0,3.4f);
            if (stamina <= 0) exhausted = true;
            Sprint = Mathf.MoveTowards(Sprint,Mathf.InverseLerp(2.15f,4.65f,Speed),dt*4);
        }
    }
}
