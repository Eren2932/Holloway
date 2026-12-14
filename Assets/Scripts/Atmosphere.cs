using UnityEngine;
using UnityEngine.Rendering;

namespace Holloway
{
    public sealed class Atmosphere
    {
        readonly SoundBank audio;
        static readonly Color Cold = new Color(.65f,.91f,1);
        Material tube;
        AudioSource buzz, arc;
        readonly AudioSource returnDuct;
        float wait = 1.8f, burst;
        int pulse;
        static readonly float[] Pattern = { .12f,.82f,.02f,.05f,.74f,.31f,1 };

        public static void Configure()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.057f,.065f,.077f);
            RenderSettings.reflectionIntensity = .06f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .078f;
            RenderSettings.fogColor = new Color(.033f,.049f,.06f);
            var mist = RenderSettings.fogColor;
            mist.a = RenderSettings.fogDensity*RenderSettings.fogDensity*1.442695f;
            Shader.SetGlobalColor("_MistTint",mist);
            Shader.SetGlobalFloat("_Ballast",1);
            QualitySettings.pixelLightCount = 1;
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.antiAliasing = 0;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }

        public Atmosphere(Transform level, SurfaceLibrary m, SoundBank sound)
        {
            audio = sound;
            returnDuct=audio.Source(level,false,audio.Drone,.125f);
            Fixture(level,m,LightBake.Bench,new Color(1,.71f,.46f),false);
            Fixture(level,m,LightBake.Bay,Cold,true);
            Fixture(level,m,new Vector3(5.5f,2.65f,5.55f),new Color(.52f,.82f,.79f),false);
            Fixture(level,m,LightBake.End,new Color(1,.68f,.42f),false);
        }

        void Fixture(Transform root, SurfaceLibrary m, Vector3 point, Color tint, bool faulty)
        {
            var baseT = Parts.Node(root,"Work light",point+Vector3.up*.22f);
            Parts.Box(baseT,"Tray",Vector3.zero,new Vector3(1.08f,.09f,.34f),m.Trim);
            var glass = new Material(m.Bulb);
            glass.SetColor("_Glow",tint*1.8f);
            for (int sign=-1; sign<=1; sign+=2)
                Parts.Tube(baseT,"Tube",new Vector3(0,-.079f,sign*.072f),.033f,.94f,new Vector3(0,0,90),glass);
            for (int i=-3;i<=3;++i)
                Parts.Box(baseT,"Guard",new Vector3(i*.156f,-.12f,0),new Vector3(.011f,.014f,.29f),m.Rust);
            if (!faulty) return;
            tube = glass;
            buzz = audio.Source(baseT,true,audio.Buzz,.16f);
            arc = audio.Source(baseT,true);
        }

        public void MixVoice(bool active,float dt)
        {
            returnDuct.volume=Mathf.MoveTowards(returnDuct.volume,active ? .059f : .125f,dt*(active ? .74f : .17f));
        }

        public void Surge() { wait = 0; }

        public void Tick(float dt)
        {
            wait -= dt;
            if (wait<=0)
            {
                wait = Random.Range(3.5f,8.4f);
                pulse = Pattern.Length;
                burst = 0;
            }
            if (pulse == 0) return;
            burst -= dt;
            if (burst>0) return;
            float factor = Pattern[Pattern.Length-pulse--];
            burst = Random.Range(.028f,.082f);
            if (factor < .13f) arc.PlayOneShot(audio.Crackle,.43f);
            Shader.SetGlobalFloat("_Ballast",factor);
            tube.SetColor("_Glow",Cold*(1.8f*factor));
            buzz.volume = .025f+.135f*factor;
        }
    }
}
