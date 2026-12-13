using UnityEngine;

namespace Holloway
{
    public sealed class SoundBank
    {
        const int Rate = 24000;
        const float Tau = Mathf.PI*2;
        public readonly AudioClip Paper, Breath, Soft, Knock, Step, Click, Hinge, Latch, Lock, Drone, Buzz, Crackle;
        delegate float Wave(float t, float noise, float low);
        readonly System.Random random = new System.Random(401);

        static float Tone(float cycles) => Mathf.Sin(Tau*cycles);
        static float Decay(float t, float speed) => Mathf.Exp(-t*speed);

        AudioClip Render(string name, float seconds, Wave wave, bool loop = false)
        {
            float[] data = new float[Mathf.RoundToInt(Rate*seconds)];
            float low = 0;
            for (int i=0; i<data.Length; i++)
            {
                float t = i/(float)Rate;
                float noise = (float)random.NextDouble()*2-1;
                low += .082f*(noise-low);
                float env = loop ? 1 : Mathf.Clamp01(Mathf.Min(t*700,(seconds-t)*45));
                data[i] = Mathf.Clamp(wave(t,noise,low)*env,-.96f,.96f);
            }
            var clip = AudioClip.Create(name,data.Length,1,Rate,false);
            clip.SetData(data,0);
            return clip;
        }

        public SoundBank()
        {
            Paper = Render("Fibre",.72f,(t,n,b) => (.39f*n+.6f*b)*
                (.55f*Decay(Mathf.Abs(t-.12f),20)+Decay(Mathf.Abs(t-.32f),31)+.5f*Decay(Mathf.Abs(t-.5f),18)));
            Breath = Render("Breath",1.15f,(t,n,b) => (.47f*b+.024f*n)*Mathf.Sin(2.73f*t)*(.78f+.2f*Tone(1.1f*t)));
            Step = Render("Heel and sole",.37f,(t,n,b) =>
                (.46f*Tone(108*t-92*t*t)+b*1.8f)*Decay(t,29) +
                (b*.9f+.09f*n)*Decay(Mathf.Abs(t-.083f),38));
            Soft = Render("Cloth sole",.31f,(t,n,b) =>
                (.61f*b+.034f*n)*Decay(Mathf.Abs(t-.055f),27) + .042f*Tone(152*t)*Decay(t,21));
            Knock = Render("Pressure main",1.4f,(t,n,b) =>
                (.35f*Tone(162*t)+.19f*Tone(247*t)+.57f*b)*Decay(t,14)+
                .13f*Tone(326*t)*Decay(t,4)+.09f*Tone(162*t)*Decay(Mathf.Abs(t-.19f),8));
            Click = Render("Switch",.105f,(t,n,b) =>
                (.53f*n+.4f*Tone(2070*t))*Decay(t,165)+.4f*Tone(830*t)*Decay(Mathf.Abs(t-.034f),160));
            Hinge = Render("Hinge",1.04f,(t,n,b) =>
            {
                float cycles = t*236+65*t*t+.31f*Tone(5*t)+.027f*Tone(35*t);
                return (.28f*Tone(cycles)+.18f*Tone(cycles*2.03f)+.23f*b)*
                    Mathf.Sin(Mathf.PI*t/1.04f)*(.71f+.25f*Tone(11*t));
            });
            Latch = Render("Closer",.28f,(t,n,b) => (b*1.8f+.51f*Tone(116*t))*Decay(t,26));
            Lock = Render("Deadbolt",.42f,(t,n,b) =>
                (b*1.4f+.45f*Tone(134*t))*Decay(t,27)+
                (.6f*Tone(83*t)+b)*Decay(Mathf.Abs(t-.116f),32));
            Drone = Render("Return duct",8,(t,n,b) =>
                .32f*Tone(47*t)+.21f*Tone(47.375f*t)+.17f*Tone(71*t+.12f*Tone(.25f*t))+.05f*Tone(118*t),true);
            Buzz = Render("Ballast",2,(t,n,b) =>
                .36f*Tone(100*t)+.14f*Tone(200*t+.09f*Tone(3*t))+.06f*Tone(400*t),true);
            Crackle = Render("Arc",.13f,(t,n,b) => (n*.52f+.19f*Tone(930*t))*
                (Decay(t,90)+Decay(Mathf.Abs(t-.048f),190)));
        }

        public AudioSource Source(Transform parent, bool spatial, AudioClip loop = null, float volume = 1)
        {
            var audio = parent.gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = spatial ? 1 : 0;
            audio.dopplerLevel = 0;
            audio.rolloffMode = AudioRolloffMode.Linear;
            audio.minDistance = 1.2f;
            audio.maxDistance = 9;
            audio.volume = volume;
            if (loop != null)
            {
                audio.clip = loop;
                audio.loop = true;
                audio.Play();
            }
            return audio;
        }
    }
}
