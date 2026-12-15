namespace Holloway
{
    // One scalar jaw shape, not phoneme recognition. Score a caption once, then
    // sample in absolute cue time so a pause, a missed frame or a seek cannot drift.
    public sealed class SatoSpeech
    {
        float[] times=new float[160],weights=new float[160];
        int count;
        float duration;

        void Add(float length,float open)
        {
            duration+=length;
            times[count]=duration;
            weights[count++]=open;
        }
        public void Prepare(string text)
        {
            count=0;duration=0;
            if (string.IsNullOrEmpty(text)) return;
            // At most two knots per character. All current lines fit the initial buffer.
            int capacity=2*text.Length+4;
            if (capacity>times.Length) { times=new float[capacity];weights=new float[capacity]; }
            Add(0,0);Add(.62f,0);
            bool vowel=false;
            for (int i=0;i<text.Length;i++)
            {
                char c=char.ToLowerInvariant(text[i]);
                float opening="ая".IndexOf(c)>=0 ? 86 : "оё".IndexOf(c)>=0 ? 73 :
                    "еэ".IndexOf(c)>=0 ? 62 : "ую".IndexOf(c)>=0 ? 50 : "иы".IndexOf(c)>=0 ? 44 : 0;
                if (opening>0)
                {
                    if (vowel) Add(.56f,23); // e.g. Аои: do not sustain a single open vowel
                    Add(1.13f,opening);
                }
                else if ("мбп".IndexOf(c)>=0) { Add(.59f,0);Add(.42f,0); }
                else if (".!?…,:;—".IndexOf(c)>=0)
                {
                    Add(.58f,0);
                    Add(".!?…".IndexOf(c)>=0 ? 2.65f : 1.48f,0);
                }
                else if (char.IsWhiteSpace(c)) Add(.65f,0);
                else if (c!='ь' && c!='ъ') Add(.72f,"фвсзшж".IndexOf(c)>=0 ? 11 : 21);
                vowel=opening>0;
            }
            Add(.68f,0);Add(.5f,0);
        }
        public float Sample(float phase)
        {
            if (count==0 || phase<=0 || phase>=1) return 0;
            float at=phase*duration;
            int lo=0,hi=count-1;
            while (hi-lo>1)
            {
                int mid=(lo+hi)/2;
                if (times[mid]<=at) lo=mid; else hi=mid;
            }
            float t=(at-times[lo])/(times[hi]-times[lo]);
            return weights[lo]+(weights[hi]-weights[lo])*t*t*(3-2*t);
        }
    }
}
