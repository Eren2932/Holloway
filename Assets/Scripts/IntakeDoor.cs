using System;
namespace Holloway
{
    // The same release is accessible from either side; the notch retains the lead, not a person.
    public sealed class IntakeDoor
    {
        public float Opening { get; private set; }
        public bool Latched { get; private set; }
        float hold,velocity;
        public void Reset() { Latched=false;Opening=hold=velocity=0; }
        public void RestoreOpen() { Reset();Opening=1.21f;hold=3.25f; }
        public void Restore() { Latched=true;Opening=.16f;hold=velocity=0; }
        public bool Open()
        {
            if (hold>2.4f) return false;
            hold=3.25f; velocity=0; return true;
        }
        public bool Catch()
        {
            if (Opening<.31f || Latched) return false;
            Latched=true;return true;
        }
        public bool Tick(float dt,float x,float z)
        {
            if (dt<=0) return false;
            hold=Math.Max(0,hold-dt);
            float stop=Latched ? .16f:0;
            if (hold>0)
            {
                velocity=Math.Min(1.71f,velocity+dt*5);
                Opening=Math.Min(1.21f,Opening+velocity*dt); return false;
            }
            if (Opening<=stop) return false;
            // A conservative swept region includes radius, skin and one maximum-speed frame.
            if (Math.Abs(z-22.8f)<.62f && x>4.5f && x<6.97f) { velocity=0;return false; }
            velocity=Math.Max(-.72f,Math.Min(0,velocity)-dt*1.8f);
            Opening=Math.Max(stop,Opening+velocity*dt);
            return Opening<=stop;
        }
    }
}
