using UnityEngine;

namespace Holloway
{
    public sealed class CameraRig
    {
        const float Tau = Mathf.PI*2;
        readonly PlayerController player;
        readonly AudioSource feet;
        readonly AudioClip sample, soft;
        public readonly Camera View;
        public Transform Eye => View.transform;
        public float Phase { get; private set; }
        public float Weight { get; private set; }
        float eyeLevel;
        float yaw, pitch = 25, targetYaw, targetPitch = 25, roll;

        public CameraRig(PlayerController p, SoundBank sound)
        {
            player = p;
            eyeLevel = p.EyeHeight;
            View = Parts.Node(p.Body,"Eyes",Vector3.up*p.EyeHeight).gameObject.AddComponent<Camera>();
            View.tag = "MainCamera";
            View.nearClipPlane = .035f;
            View.farClipPlane = 45;
            View.allowHDR = false;
            View.allowMSAA = false;
            View.fieldOfView = 67;
            View.clearFlags = CameraClearFlags.SolidColor;
            View.backgroundColor = RenderSettings.fogColor;
            View.renderingPath = RenderingPath.Forward;
            Eye.localRotation = Quaternion.Euler(pitch,0,0);
            Eye.gameObject.AddComponent<AudioListener>();
            feet = sound.Source(p.Body,false);
            sample = sound.Step;
            soft = sound.Soft;
            Wake(0);
        }

        public void Wake(float rise)
        {
            float t = Mathf.SmoothStep(0,1,rise);
            Eye.localPosition = new Vector3(-.14f*(1-t),Mathf.Lerp(.185f,player.EyeHeight,t),0);
            Eye.localRotation = Quaternion.Euler(Mathf.Lerp(-12,pitch,t),Mathf.Lerp(17,0,t),Mathf.Lerp(-63,0,t));
        }

        public void StopLook()
        {
            targetYaw = yaw;
            targetPitch = pitch;
        }

        public void Look(Vector2 swipe, float dt)
        {
            // Swipe is integrated displacement in screen heights, independent of frame rate.
            targetYaw += swipe.x*119f;
            targetPitch = Mathf.Clamp(targetPitch-swipe.y*101f,-82,82);
            float gain = 1-Mathf.Exp(-20*dt);
            yaw = Mathf.Lerp(yaw,targetYaw,gain);
            pitch = Mathf.Lerp(pitch,targetPitch,gain);
            player.Body.localRotation = Quaternion.Euler(0,yaw,0);
        }

        public void Pose(float dt)
        {
            float speed = player.Capsule.isGrounded ? player.Speed : 0;
            float pace = Mathf.InverseLerp(.62f,2.12f,speed);
            float stride = Mathf.Lerp(Mathf.Lerp(.81f,.73f,pace),1.07f,player.Sprint);
            float amplitude = Mathf.Clamp01(speed/2.12f)*(1+.28f*player.Sprint);
            Weight = Mathf.MoveTowards(Weight,amplitude,dt*7);
            // Two vertical minima per figure eight, separated by one actual stride.
            float previous = Phase;
            float next = previous + Mathf.PI*(speed < .095f ? 0 : speed)*dt/stride;
            if (Mathf.FloorToInt(next/Mathf.PI) > Mathf.FloorToInt(previous/Mathf.PI))
            {
                bool quiet = player.Crouched || speed < 1.38f;
                float strength = Mathf.InverseLerp(.095f,1.38f,speed);
                float volume = quiet ? .145f*strength : Mathf.Lerp(.15f,.415f,Mathf.InverseLerp(1.38f,2.12f,speed))
                    + .16f*Mathf.InverseLerp(2.12f,4.15f,speed);
                feet.pitch = Random.Range(.94f,1.055f);
                feet.PlayOneShot(quiet ? soft : sample,volume);
            }
            Phase = Mathf.Repeat(next,Tau);
            float lateral = Vector3.Dot(player.Velocity,player.Body.right);
            roll = Mathf.Lerp(roll,Mathf.Clamp(-lateral*.61f,-1.4f,1.4f),1-Mathf.Exp(-10*dt));
            float side = Mathf.Sin(Phase+Mathf.PI*.25f)*.021f;
            float down = -Mathf.Cos(Phase*2)*.024f;
            eyeLevel = Mathf.Lerp(eyeLevel,player.EyeHeight,1-Mathf.Exp(-21*dt));
            Eye.localPosition = Vector3.up*eyeLevel + new Vector3(side,down,0)*Weight;
            Eye.localRotation = Quaternion.Euler(pitch,0,roll);
            View.fieldOfView = Mathf.Lerp(View.fieldOfView,67+6*player.Sprint-(player.Crouched?2:0),1-Mathf.Exp(-7*dt));
        }
    }
}
