using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Holloway
{
    // Four entries in Forward's per-renderer list: leave one free for the player's Spot.
    // This matters for the shared floor mesh: no distant point may displace the torch.
    static class StationLight
    {
        sealed class Pool
        {
            public Light lamp;
            public float strength, score, fade;
            public bool wanted;
        }
        const int Limit = 3;
        static readonly List<Pool> pools = new List<Pool>(32);
        static readonly Color Ice = new Color(.5f,.87f,.91f), Red = new Color(1,.19f,.09f),
            Pearl = new Color(1,.79f,.56f);
        static float nextPick;
        static Vector3 last;
        static Light alarm,face,rim;
        public static void Reset() { pools.Clear(); alarm=face=rim=null; nextPick=0; }
        public static void Release() { Reset(); Waterlines.Release(); }
        public static Light Point(Transform anchor,Vector3 local,Color tint,float power,float range)
        {
            var light=Parts.Node(anchor,"Local pool",local).gameObject.AddComponent<Light>();
            light.enabled=false;
            light.type=LightType.Point;
            light.shadows=LightShadows.None;
            light.color=tint;
            light.intensity=power;
            light.range=range;
            pools.Add(new Pool { lamp=light, strength=power });
            return light;
        }
        public static void Lower(Transform t)
        {
            Point(t,new Vector3(2.76f,1.73f,-6.34f),Red,.86f,3.65f);
            Point(t,new Vector3(.08f,2.25f,-.65f),Ice,.93f,4.1f);
            Point(t,new Vector3(-4.99f,1.98f,5.72f),Ice,1.21f,4.2f);
            Point(t,new Vector3(8.09f,1.96f,4.05f),Red,.68f,3.25f);
            Point(t,new Vector3(.21f,2.24f,10.53f),Ice,1.08f,4.65f);
            alarm=Point(t,new Vector3(11.39f,2.27f,10),Red,.72f,3.22f);
            Point(t,new Vector3(15.34f,1.98f,10.72f),Ice,.85f,3.65f);
        }
        public static void Unlock() { if (alarm) alarm.color=new Color(.28f,.98f,.68f); }
        public static void Cabin(Transform t)
        {
            Point(t,new Vector3(18,2.18f,10),new Color(.78f,.89f,.96f),1.02f,3.28f);
        }
        public static void Arrivals(Transform t)
        {
            Point(t,new Vector3(4.64f,2.11f,10),Ice,1.27f,4.28f);
            Point(t,new Vector3(8.54f,2.73f,12.61f),Pearl,2.05f,5);
            Point(t,new Vector3(11.42f,2.73f,7.39f),Pearl,2.12f,5);
            Point(t,new Vector3(14.3f,2.66f,7.39f),Ice,1.1f,4.7f);
            Point(t,new Vector3(10.44f,2.32f,15.27f),Pearl,.89f,3.4f);
            face=Point(t,new Vector3(12.057f,1.902f,5.138f),new Color(1,.925f,.712f),.36f,1.63f);
            rim=Point(t,new Vector3(11.4f,1.819f,4.36f),new Color(.49f,.779f,1),.19f,1.29f);
            Point(t,new Vector3(5.69f,2.18f,15.18f),Red,.59f,3.12f);
        }
        public static void Intake(Transform t)
        {
            Point(t,new Vector3(5.8f,2.48f,17.1f),Ice,1.34f,4.42f);
            Point(t,new Vector3(4.91f,2.26f,22.09f),Pearl,1.19f,3.98f);
            Point(t,new Vector3(5.8f,2.28f,24.9f),Ice,.38f,3.12f);
            for (int i=0;i<4;i++) Point(t,new Vector3(8.65f+5.17f*i,2.45f,17.92f),i==3?Pearl:Ice,1.47f,4.78f);
        }
        public static void Install(Camera camera)
        {
            var data=camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing=true;
            data.renderShadows=true;
            data.volumeLayerMask=1;
            data.requiresColorOption=CameraOverrideOption.Off;
            data.requiresDepthOption=CameraOverrideOption.Off;
            data.antialiasing=AntialiasingMode.None;
            var volume=Parts.Node(camera.transform.root,"Holloway / Global Volume",Vector3.zero).gameObject.AddComponent<Volume>();
            volume.isGlobal=true;
            volume.priority=10;
            var profile=volume.profile;
            profile.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var grade=profile.Add<ColorAdjustments>();
            grade.saturation.Override(-12f);
            grade.colorFilter.Override(new Color(.916f,.99f,1));
            var vignette=profile.Add<Vignette>();
            vignette.intensity.Override(.37f);
            vignette.smoothness.Override(.42f);
            var bloom=profile.Add<Bloom>();
            bloom.threshold.Override(1.1f);
            bloom.intensity.Override(.36f);
            bloom.scatter.Override(.57f);
            bloom.clamp.Override(5f);
            bloom.highQualityFiltering.Override(false);
            bloom.downscale.Override(BloomDownscaleMode.Quarter);
            bloom.maxIterations.Override(4);
            Select(camera.transform.position);
            Fade(1);
        }
        static void Select(Vector3 eye)
        {
            last=eye;
            nextPick=.1f;
            foreach (var pool in pools)
            {
                var light=pool.lamp;
                bool keep=pool.wanted;
                pool.wanted=false;
                pool.score=0;
                if (!light.gameObject.activeInHierarchy) continue;
                var at=light.transform.position;
                float d2=(eye-at).sqrMagnitude;
                if (d2>121) continue;
                // Rank clear lines above adjacent sealed rooms. A railing or a door moving
                // through the ray must not abruptly turn a nearby lamp off.
                float access=Physics.Linecast(eye,at,1,QueryTriggerInteraction.Ignore) ? .29f : 1;
                // When at the glass reserve two of the three point slots, never the fourth (torch).
                if ((light==face || light==rim) && eye.z>5.22f && (eye-face.transform.position).sqrMagnitude<10)
                    access=12;
                pool.score=access*(keep?1.21f:1)*Mathf.Sqrt(pool.strength)/(1+d2);
            }
            for (int i=0;i<Limit;i++)
            {
                Pool best=null;
                foreach (var pool in pools)
                    if (!pool.wanted && pool.score>0 && (best==null || pool.score>best.score)) best=pool;
                if (best==null) break;
                best.wanted=true;
            }
        }
        public static void Update(Vector3 eye,float dt)
        {
            nextPick-=dt;
            bool jump=(eye-last).sqrMagnitude>4;
            if (jump || nextPick<=0) Select(eye);
            Fade(jump ? 1 : Mathf.Clamp01(dt*7));
        }
        static void Fade(float step)
        {
            int count=0;
            foreach (var pool in pools)
            {
                if (!pool.lamp.gameObject.activeInHierarchy) pool.fade=0;
                else if (!pool.wanted) pool.fade=Mathf.Max(0,pool.fade-step);
                if (pool.fade>0) count++;
            }
            foreach (var pool in pools)
            {
                if (pool.wanted && pool.lamp.gameObject.activeInHierarchy && (pool.fade>0 || count<Limit))
                {
                    if (pool.fade<=0) count++;
                    pool.fade=Mathf.Min(1,pool.fade+step);
                }
                bool on=pool.fade>0;
                if (on!=pool.lamp.enabled) pool.lamp.enabled=on;
                if (on) pool.lamp.intensity=pool.strength*pool.fade;
            }
        }
        public static void Pulse(Light source,float factor)
        {
            foreach (var pool in pools) if (pool.lamp==source) { pool.strength=1.85f*factor; break; }
        }
    }
}
