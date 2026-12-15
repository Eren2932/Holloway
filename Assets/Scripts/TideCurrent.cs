using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        float tideClock, rescue, safeX=8.52f;
        Vector3 caught, safe;
        SoundBank foley;
        AudioSource nearSound,drain,duct;
        readonly AudioClip[] effects=new AudioClip[6];
        static readonly int[] frames={88200,26460,52920,22050,46305,26460};
        void InitTideSound(SoundBank bank)
        {
            foley=bank;
            nearSound=bank.Source(walker.Body,false);
            drain=bank.Source(Parts.Node(wing,"Intake water",V(5.73f,1.4f,25.13f)),true);
            duct=bank.Source(Parts.Node(wing,"Extractor",V(5.83f,2.38f,20.1f)),true);
            var data=Resources.Load<TextAsset>("TideFoley").bytes;int offset=0;
            for(int k=0;k<frames.Length;k++)
            {
                var samples=new float[frames[k]];
                for(int i=0;i<samples.Length;i++,offset+=2) samples[i]=unchecked((short)(data[offset]|data[offset+1]<<8))/32768f;
                effects[k]=AudioClip.Create("Intake "+k,samples.Length,1,22050,false);effects[k].SetData(samples,0);
            }
        }
        void PlayNear(AudioClip sound,float level) { nearSound.PlayOneShot(sound,level); }
        bool WingAudio(Sound fx)
        {
            if (fx==Sound.Gate && p.Step==Beat.Cabinet) { PlayNear(foley.Hinge,.55f); return true; }
            if (fx==Sound.Water && From(Beat.Wardrobe)) { PlayNear(effects[2],.24f);return true; }
            if (fx==Sound.Click && From(Beat.Wardrobe)) { PlayNear(foley.Click,.52f);return true; }
            if (fx==Sound.Cloth && p.Step==Beat.Draft) { PlayNear(foley.Soft,.6f);return true; }
            if (fx==Sound.Carrier && From(Beat.Wardrobe)) { PlayNear(foley.Crackle,.27f);return true; }
            int k=(int)fx-(int)Sound.Extract;
            if (k<0 || k>=effects.Length) return false;
            if (k==0) duct.PlayOneShot(effects[k],.97f);
            else if (k==4 && (walker.Body.position-drain.transform.position).sqrMagnitude<49) drain.PlayOneShot(effects[k],.58f);
            else PlayNear(effects[k],k==2 ? .89f:.65f);
            return true;
        }
        static int Span(float x) => x>9.6f && x<12.55f ? 0 : x>14.15f && x<18.7f ? 1 : x>20.4f && x<23.5f ? 2 : -1;
        void CatchRail(Vector3 at)
        {
            rescue=1;caught=at;safe=V(safeX,at.y,17.87f);
            walker.Stop();PlayNear(foley.Lock,.81f);chapter.Tell("Держусь. Надо идти сразу за волной.",3.1f);
        }
        void Tide(float dt,Vector3 at)
        {
            var s=p.Step;bool test=s==Beat.Bucket;
            bool here=at.x>7.49f && at.z>16.31f && at.z<19.68f;
            bool crossing=s==Beat.Cross || s==Beat.Middle || s==Beat.Below;
            bool voice=s==Beat.Whisper;
            bool surge=false;
            const float cycle=10.8f;
            float wave=-5;
            if (test) wave=p.Age-2.3f;
            else if (voice) { wave=p.Age-3.6f;tideClock=0; }
            else if (crossing && here)
            {
                float before=tideClock;
                tideClock=Mathf.Repeat(tideClock+dt,cycle);
                wave=tideClock-8.87f;
                if (before<6.34f && tideClock>=6.34f) PlayNear(foley.Knock,.34f);
                if (before<8.87f && tideClock>=8.87f) PlayNear(effects[2],.79f);
            }
            else tideClock=0;
            float warn=Ease(-2.54f,-.09f,wave)*(1-Ease(.56f,1.43f,wave));
            float crest=Ease(-.18f,.17f,wave)*(1-Ease(.6f,1.35f,wave));
            surge=wave>=0 && wave<.86f;
            float bucket=From(Beat.Cross)?1:test?Ease(-.16f,1.16f,wave):0;
            pail.localPosition=V(10.68f+1.4f*bucket,.19f+.31f*Mathf.Sin(bucket*Mathf.PI),18.19f-1.35f*bucket);
            pail.localRotation=Quaternion.Euler(0,33*bucket,450*bucket);
            float ripple=.023f*Mathf.Sin(windClock*3.4f);
            sea.localPosition=V(16.25f,-.59f+.19f*warn+.58f*crest+ripple,17.97f);
            froth.localPosition=V(16.25f,-.467f+.777f*warn+.037f*Mathf.Sin(windClock*11),19.053f-2.39f*Ease(0,.78f,wave));
            Show(froth,warn>.01f);
            Show(eyeBelow,voice && p.Age<3.83f);Show(meterBelow,!eyeBelow.gameObject.activeSelf);
            Show(lace,here && From(Beat.Whisper));
            if (lace.gameObject.activeSelf)
            {
                lace.localPosition=hall.InverseTransformPoint(at)+walker.Body.rotation*V(-.128f,.016f,.136f);
                lace.localRotation=walker.Body.localRotation*Quaternion.Euler(0,11*Mathf.Sin(windClock*6),0);
            }
            if (HoldingRail)
            {
                rescue=Mathf.Max(0,rescue-dt*1.19f);
                // The player stays inside the broad, unobstructed trough. Move through PhysX,
                // not by disabling collisions or restoring a whole scene checkpoint.
                Vector3 goal=Vector3.Lerp(caught,safe,Ease(0,1,1-rescue));
                Vector3 pull=goal-at;pull.y=-2*dt;walker.Capsule.Move(pull);
            }
            else if (here && (crossing || voice))
            {
                int span=Span(at.x);
                if (span<0)
                {
                    safeX=at.x<=9.6f?8.52f:at.x<=14.15f?13.33f:at.x<=20.4f?19.54f:24;
                    if (at.x>=12.55f && s==Beat.Cross) p.Advance(Beat.Cross);
                }
                if (span>=0 && surge) CatchRail(at);
                else if (s==Beat.Middle && at.x>=15.59f) p.Advance(Beat.Middle);
            }
            if (crossing)
            {
                string action=!here?"Пройди через решётку напротив окна" : at.x>=23.5f && s==Beat.Below ?
                    (detent>=3?"Зафиксируй совпавшие метки":"Совмести стрелку с белой полосой") :
                    warn>.04f?"Пена у соли. Останься на сухой плите" : "Иди по пролётам к жёлобу";
                p.Hint(action);
            }
            wheel=Mathf.MoveTowards(wheel,detent,dt*2.05f);
            int step=Mathf.FloorToInt(wheel);
            float turns=step+Mathf.SmoothStep(0,1,wheel-step);
            wheelHandle.localRotation=Quaternion.Euler(0,0,-60*turns);
            float secured=From(Beat.Permission)?1:0;
            lockTravel=dt==0?secured:Mathf.MoveTowards(lockTravel,secured,dt*4);
            lockFinger.localRotation=Quaternion.Euler(0,0,55*(1-Mathf.SmoothStep(0,1,lockTravel)));
            spout.localRotation=Quaternion.Euler(0,(3-wheel)*6,0);
            Show(routeStrip,From(Beat.Permission));
            Show(drips,s==Beat.Permission && p.Age<2.45f);
            drips.localPosition=V(24.23f,1.19f-.43f*Mathf.Repeat(5*p.Age,1),19.27f);
        }
    }
}
