using UnityEngine;

namespace Holloway
{
    public sealed class CameraRig
    {
        const float Tau = Mathf.PI*2;
        readonly PlayerController player;
        readonly AudioSource feet, lungs, body;
        readonly SoundBank bank;
        float previousWake;
        float effort;
        readonly AudioClip sample, soft;
        public readonly Camera View;
        public Transform Eye => View.transform;
        public float Phase { get; private set; }
        public float Weight { get; private set; }
        float eyeLevel, walkFov = 67, push;
        float yaw, pitch = 25, targetYaw, targetPitch = 25, roll;

        public CameraRig(PlayerController p, SoundBank sound)
        {
            player = p;
            bank = sound;
            body = sound.Source(p.Body,false);
            eyeLevel = p.EyeHeight;
            View = Parts.Node(p.Body,"Eyes",Vector3.up*p.EyeHeight).gameObject.AddComponent<Camera>();
            View.tag = "MainCamera";
            View.nearClipPlane = .035f;
            View.farClipPlane = 45;
            View.allowHDR = true;
            View.allowMSAA = false;
            View.fieldOfView = 67;
            View.clearFlags = CameraClearFlags.SolidColor;
            View.backgroundColor = RenderSettings.fogColor;
            View.depthTextureMode = DepthTextureMode.None;
            Eye.localRotation = Quaternion.Euler(pitch,0,0);
            Eye.gameObject.AddComponent<AudioListener>();
            feet = sound.Source(p.Body,false);
            lungs = sound.Source(p.Body,false,sound.Breath,0);
            sample = sound.Step;
            soft = sound.Soft;
            Wake(0);
        }

        public void Wake(float elapsed)
        {
            if (elapsed-previousWake<.15f)
            {
                if (previousWake<.61f && elapsed>=.61f) body.PlayOneShot(bank.Breath,.82f);
                if (previousWake<4.7f && elapsed>=4.7f) body.PlayOneShot(bank.Soft,.65f);
                if (previousWake<8.49f && elapsed>=8.49f) body.PlayOneShot(bank.Breath,.74f);
                if (previousWake<10.81f && elapsed>=10.81f) body.PlayOneShot(bank.Soft,.56f);
            }
            previousWake=elapsed;
            // On an elbow, pause to find balance, tuck a knee, then rise and settle.
            float focus = Ease(1.2f,4.9f,elapsed);
            float elbow = Ease(4.7f,7.1f,elapsed);
            float tuck = Ease(7.35f,8.6f,elapsed);
            float stand = Ease(8.53f,10.84f,elapsed);
            float settle = Ease(10.84f,11.7f,elapsed);
            float breath = Mathf.Sin(elapsed*2.1f)*(1-stand);
            float y = .174f+.027f*focus+.582f*elbow-.095f*tuck+.006f*breath;
            y = Mathf.Lerp(y,player.EyeHeight+.042f,stand)-.042f*settle;
            Eye.localPosition = new Vector3(-.158f+.215f*elbow-.057f*stand,y,.117f*tuck-.117f*stand);
            Eye.localRotation = Quaternion.Euler(-8+13*focus+12*elbow+24*tuck-21*stand+5*settle+breath,
                -21+32*focus-18*elbow+7*stand,-67+12*focus+49*elbow-3*tuck+10*stand-settle);
            View.fieldOfView = 60+4*elbow+3*stand;
        }

        static float Ease(float start, float end, float t) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,t));

        public void StopLook()
        {
            effort = lungs.volume = 0;
            feet.Stop();
            targetYaw = yaw;
            targetPitch = pitch;
        }

        // Pose writes a fresh local transform every frame. No forced look, no accumulated drift.
        public void Hoist(float time)
        {
            float run=Mathf.Clamp01(Mathf.Min(time,19-time)*1.4f);
            float impulse=.012f*Mathf.Exp(-3.7f*time)*Mathf.Sin(time*19);
            if (time>18) impulse-=.014f*Mathf.Exp(-3.7f*(time-18))*Mathf.Sin((time-18)*19);
            Eye.localPosition+=Vector3.up*(impulse+run*.0014f*Mathf.Sin(time*26));
        }

        public void Face(float heading)
        {
            pitch=targetPitch=6;
            yaw=targetYaw=heading;
            player.Body.localRotation=Quaternion.Euler(0,heading,0);
            Pose(.02f,0);
        }

        public void Look(Vector2 swipe, float dt)
        {
            // Swipe is integrated displacement in screen heights, independent of frame rate.
            targetYaw += swipe.x*119f;
            targetPitch = Mathf.Clamp(targetPitch-swipe.y*101f,-82,82);
            // Bound residual swipe travel after a flick or a missed frame.
            targetYaw = yaw + Mathf.Clamp(targetYaw-yaw,-38,38);
            targetPitch = pitch + Mathf.Clamp(targetPitch-pitch,-30,30);
            float gain = 1-Mathf.Exp(-(swipe.sqrMagnitude>0 ? 27 : 23)*dt);
            yaw = Mathf.Lerp(yaw,targetYaw,gain);
            if (Mathf.Abs(yaw)>360) { float wrap=360*Mathf.Sign(yaw); yaw-=wrap; targetYaw-=wrap; }
            pitch = Mathf.Lerp(pitch,targetPitch,gain);
            player.Body.localRotation = Quaternion.Euler(0,yaw,0);
        }

        public void Pose(float dt, float doorPush)
        {
            float speed = player.Capsule.enabled && player.Capsule.isGrounded ? player.Speed : 0;
            effort = Mathf.MoveTowards(effort,player.Sprint,dt*(player.Sprint>effort ? .88f : .42f));
            lungs.volume = .46f*effort;
            lungs.pitch = 1+.27f*player.Sprint;
            float pace = Mathf.InverseLerp(.62f,2.12f,speed);
            float stride = Mathf.Lerp(Mathf.Lerp(.54f,.78f,pace),1.22f,player.Sprint);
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
                    + .16f*Mathf.InverseLerp(2.12f,4.65f,speed);
                feet.pitch = Mathf.Lerp(.89f,1.07f,Mathf.Clamp01(speed/4.65f))+Random.Range(-.035f,.035f);
                feet.PlayOneShot(quiet ? soft : sample,volume);
            }
            Phase = Mathf.Repeat(next,Tau);
            float lateral = Vector3.Dot(player.Velocity,player.Body.right);
            roll = Mathf.Lerp(roll,Mathf.Clamp(-lateral*.39f,-1.4f,1.4f),1-Mathf.Exp(-10*dt));
            float side = Mathf.Sin(Phase+Mathf.PI*.25f)*.013f;
            float down = -Mathf.Cos(Phase*2)*.016f;
            eyeLevel = Mathf.Lerp(eyeLevel,player.EyeHeight,1-Mathf.Exp(-21*dt));
            Eye.localPosition = Vector3.up*eyeLevel + new Vector3(side,down,0)*Weight;
            float run = player.Sprint*Weight;
            Eye.localRotation = Quaternion.Euler(pitch+run*( .72f+.27f*Mathf.Sin(2*Phase)),0,roll+.35f*run*Mathf.Sin(Phase));
            // Layer the first push on a fresh pose; never feed its zoom back into walking.
            walkFov = Mathf.Lerp(walkFov,67+5*player.Sprint-(player.Crouched?2:0),1-Mathf.Exp(-7*dt));
            push = Mathf.MoveTowards(push,doorPush,dt*5);
            View.fieldOfView = walkFov-2.2f*push;
            if (push>0)
            {
                Eye.localPosition += new Vector3(.037f,-.065f,.081f)*push;
                Eye.localRotation *= Quaternion.Euler(3*push,3.1f*push,-2.25f*push);
            }
        }
    }
}
