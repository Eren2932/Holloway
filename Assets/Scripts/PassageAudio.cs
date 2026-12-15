using UnityEngine;

namespace Holloway
{
    public sealed class PassageAudio
    {
        readonly AudioSource receiver,ceiling,paper,winch,desk,motor,air;
        readonly SoundBank bank;
        readonly AudioClip[] clips=new AudioClip[8];
        static readonly int[] Samples={52920,65048,46746,58432,12789,40131,34839,20286};
        public PassageAudio(SoundBank sound,Transform car,Transform log,Transform hall,Transform snap)
        {
            bank=sound;
            receiver=bank.Source(log,true);
            ceiling=bank.Source(Parts.Node(log,"PA",new Vector3(0,1.31f,0)),true);
            paper=bank.Source(Parts.Node(car,"Scrape",snap.localPosition),true);
            var roof=Parts.Node(car,"Winch",new Vector3(17.15f,2.32f,10));
            winch=bank.Source(roof,true); motor=bank.Source(roof,true,bank.Drone,0);
            desk=bank.Source(Parts.Node(hall,"Intercom",new Vector3(12.1f,1.41f,5.69f)),true);
            air=bank.Source(Parts.Node(hall,"Vending coil",new Vector3(14.8f,1,5.24f)),true,bank.Buzz,.13f);
            var raw=Resources.Load<TextAsset>("StationFoley").bytes; int offset=0;
            for(int k=0;k<clips.Length;k++)
            {
                float[] values=new float[Samples[k]];
                for(int i=0;i<values.Length;i++,offset+=2) values[i]=unchecked((short)(raw[offset]|raw[offset+1]<<8))/32768f;
                clips[k]=AudioClip.Create("Station "+k,values.Length,1,22050,false);
                clips[k].SetData(values,0);
            }
        }
        public void Mix(Beat s,float t)
        {
            float f=s==Beat.Rise || s==Beat.Hoist || s==Beat.Lowering ? Mathf.Clamp01(Mathf.Min(t,19-t)*.5f) : 0;
            motor.pitch=1.48f+.62f*f; motor.volume=.44f*f;
            if (air.gameObject.activeInHierarchy && !air.isPlaying) air.Play();
        }
        public void Play(Sound fx,Beat step)
        {
            var line=desk.gameObject.activeInHierarchy ? desk : receiver;
            switch (fx)
            {
                case Sound.Water:receiver.PlayOneShot(clips[0],.92f); break;
                case Sound.Cable:winch.PlayOneShot(clips[1],.72f);break;
                case Sound.Gate:winch.PlayOneShot(clips[2],.71f);break;
                case Sound.Scrape:paper.PlayOneShot(clips[3],.91f);break;
                case Sound.Carrier:line.PlayOneShot(clips[4],.47f);break;
                case Sound.Chime:winch.PlayOneShot(clips[5],.6f);break;
                case Sound.Cloth:line.PlayOneShot(clips[6],.66f);break;
                case Sound.Brake:(step==Beat.Reply ? desk : winch).PlayOneShot(clips[7],.77f);break;
                case Sound.Voice:ceiling.PlayOneShot(clips[4],.3f);break;
                case Sound.Click:line.PlayOneShot(bank.Click,.71f);break;
                case Sound.Air:receiver.PlayOneShot(bank.Breath,.86f);break;
                case Sound.Handle:line.PlayOneShot(bank.Lock,.77f);break;
                case Sound.Paper:
                    var source=step==Beat.Number ? receiver : step==Beat.Rise || step==Beat.Pair || step==Beat.Compare ? paper : line;
                    source.PlayOneShot(bank.Paper,.66f);break;
                case Sound.Dial:desk.PlayOneShot(bank.Latch,.57f);break;
            }
        }
    }
}
