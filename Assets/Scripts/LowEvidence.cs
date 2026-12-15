using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        readonly Transform[] flexLine=new Transform[4],vane=new Transform[3];
        AudioSource fieldLine,wardSpring;
        float reroute=-1,pipeAge=-1,ringAge=-1;
        int playingBranch;
        bool secondKnock;
        void EvidenceRig()
        {
            for(int i=0;i<3;i++)
            {
                var at=i==2?V(-.14f,2.055f,8.85f):V(-1.57f+1.43f*i,1.318f,10.724f);
                var arm=vane[i]=Node(pit,"Witness",at);
                Box(arm,"Tongue",V(0,-.073f,0),V(.024f,.147f,.021f),m.Paper);
                Tube(arm,"Washer",V(0,-.159f,0),.044f,.03f,V(90,0,0),m.Ochre);
                Tube(pit,"Axle",at,.022f,.099f,V(90,0,0),m.Rust);
            }
            Hot(pit,Target.PipeHood,V(-.14f,2.045f,8.85f),V(.83f,.43f,.83f));
            for(int i=0;i<4;i++) flexLine[i]=Tube(pit,"Field lead",Vector3.zero,.019f,1,Vector3.zero,m.Rubber);
        }
        // The two ends share one stock length. The trial runs up the jamb on the near face,
        // not through the blade. Any shortfall comes out of the end at the console.
        void FlexSegment(int i,Vector3 a,Vector3 b)
        {
            var v=b-a;var link=flexLine[i];link.localPosition=(a+b)*.5f;
            link.localRotation=Quaternion.FromToRotation(Vector3.up,v);
            link.localScale=V(1,v.magnitude,1);
        }
        void DrawLead(float lift)
        {
            var jack=V(1.13f,.537f,7.995f);var bend=V(1.13f,.022f,8.336f);
            var entry=V(2.21f,.022f,8.336f);var exit=V(2.59f,.022f,8.336f);
            var end=V(5.5f,.022f,8.421f);
            float length=(jack-bend).magnitude+(bend-entry).magnitude+(entry-exit).magnitude+(exit-end).magnitude;
            entry.y+=2.303f*lift;exit.y=entry.y;
            bend=Vector3.Lerp(bend,(jack+entry)*.5f,lift);
            float left=length-(jack-bend).magnitude-(bend-entry).magnitude-(exit-entry).magnitude;
            FlexSegment(0,jack,bend);FlexSegment(1,bend,entry);FlexSegment(2,entry,exit);
            FlexSegment(3,exit,Vector3.MoveTowards(exit,end,left));
        }
        void ListenPipe(Target k)
        {
            if (pipeAge>=0 && pipeAge<1.02f) return; // don't stack two sound demonstrations
            if (k!=Target.PipeHood && !p.Act(k,torch.Owned,walker.Body.position.x)) return;
            playingBranch=k==Target.Inlet?0:k==Target.ReturnPipe?1:2;
            secondKnock=false;pipeAge=0;ringAge=0;
            if (playingBranch==0)
            {
                feedTap.PlayOneShot(foley.Knock,.57f);
                chapter.Tell("[Три кольца] Два удара подряд. Так звучало у лазарета.",4.4f);
            }
            else if (playingBranch==1)
            {
                returnTap.pitch=.83f;returnTap.PlayOneShot(foley.Knock,.89f);
                chapter.Tell("[Одно кольцо] Один, ниже. Такой я услышал за спиной.",4.4f);
            }
            else
            {
                capSound.PlayOneShot(foley.Latch,.64f);
                chapter.Tell(p.Branches==3?"Качнул одну шайбу — дрогнули обе. А мне тогда казалось, меня кто-то обошёл.":
                    "Шайба под колпаком задела край. Язычки на обеих трубах качнулись.",5.3f);
            }
        }
        void TickEvidence(float dt)
        {
            if (reroute>=0)
            {
                reroute+=dt;
                if (reroute>=3.2f || p.FarSide || p.ServiceCloser.Latched) reroute=-1;
                DrawLead(Ease(0,.74f,reroute)*(1-Ease(2.26f,3.2f,reroute)));
            }
            if (pipeAge>=0)
            {
                pipeAge+=dt;ringAge+=dt;
                // Identical stock and interval to CorridorCues. Never schedule a third beat:
                // the player, not a timer, determines the pause between the two branches.
                if (playingBranch==0 && !secondKnock && pipeAge>=.69f)
                { secondKnock=true;ringAge=pipeAge-.69f;feedTap.PlayOneShot(foley.Knock,.70f); }
                float deflection=ringAge>=1.24f?0:44*Mathf.Sin(ringAge*23)*Mathf.Exp(-3.2f*ringAge);
                for(int i=0;i<3;i++) vane[i].localRotation=Quaternion.Euler(0,0,deflection*(i==playingBranch?1:.64f));
                if (ringAge>=1.24f) pipeAge=-1;
            }
            if (!From(Beat.Flex)) return;
            if (!fieldLine.isPlaying && !AudioListener.pause) fieldLine.Play();
            // Gate the gain, never seek. Water continues on the far end even when the
            // player hears silence. No recorded speech is synthesized by this effect.
            fieldLine.volume=p.CutOff?0:.21f;
        }
        static AudioClip FieldNoise()
        {
            const int hz=22050;
            float[] samples=new float[83790]; // 3.8 s, one full turn of the meter
            var rng=new System.Random(2027);float fast=0,slow=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)hz,n=(float)rng.NextDouble()*2-1;
                fast+=.37f*(n-fast);slow+=.07f*(fast-slow);
                float edge=Mathf.Clamp01(Mathf.Min(t,3.8f-t)*118);
                samples[i]=(fast-slow)*(.135f+.48f*PassageView.FieldPulse(t))*edge;
            }
            var clip=AudioClip.Create("Mori / line water",samples.Length,1,hz,false);
            clip.SetData(samples,0);return clip;
        }
        void InitEvidence()
        {
            DrawLead(0);
            wardSpring=foley.Source(targets[Target.WardEcho].transform,true);
            fieldLine=foley.Source(walker.Body,false);fieldLine.loop=true;
            fieldLine.clip=FieldNoise();fieldLine.volume=0;
        }
        public float FieldTime => p.InLow && From(Beat.Flex)?fieldLine.time:0;
    }
}
