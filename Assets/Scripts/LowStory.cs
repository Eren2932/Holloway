namespace Holloway
{
    public sealed partial class Passage
    {
        // Only the stable side of the sill is saved. A moving blade never owns a spawn.
        public readonly IntakeDoor ServiceCloser=new IntakeDoor();
        public bool InLow => (int)Step>=(int)Beat.Grating && (int)Step<=(int)Beat.HerVoice;
        public bool FarSide { get; private set; }
        public bool LostContact { get; private set; }
        public int Branches { get; private set; }
        public bool CutOff => Step==Beat.Pinched;
        public const float SillX=2.4f, SillZ=9.125f;
        const float PullEnd=1.65f;
        static readonly Cue[] DownLead={new Cue(0,Under,"Рэн, я всё ещё за раму держусь. Слышишь?",Sound.Carrier)};
        static readonly Cue[] SilenceBelow={new Cue(0,Me,"Аои, слышишь?",Sound.Click),new Cue(2.3f,"","")};
        static readonly Cue[] Contact={new Cue(0,Under,"…жусь. За раму. Рэн?",Sound.Carrier)};
        static readonly Cue[] LeftOpen={new Cue(0,Under,"А я тебе так же оставила. Вдруг сил на ручку не хватит.",Sound.Carrier)};
        public bool BeginDescent()
        {
            if (Step!=Beat.Descent) return false;
            Enter(Beat.Grating);Emit?.Invoke(Sound.Runner);return true;
        }
        bool LowAct(Target k)
        {
            if ((int)Step<(int)Beat.Flex) return false;
            if ((int)k>=(int)Target.LampLeft) return WindowAction(k);
            if (k==Target.Inlet || k==Target.ReturnPipe)
            {
                Branches|=k==Target.Inlet?1:2;return true;
            }
            if (k==Target.ServiceDoor)
            {
                if (!ServiceCloser.Open()) return false;
                Emit?.Invoke(Sound.Handle);return true;
            }
            if (k==Target.ServiceTooth)
            {
                if (!ServiceCloser.Catch()) return false;
                // Don't eat the recovered syllable if the player catches the tooth immediately.
                if (Step==Beat.Rejoined && Age<3.4f)
                { Step=Beat.Notched; }
                else Enter(Beat.Notched);
                Emit?.Invoke(Sound.Click);return true;
            }
            return false;
        }
        void TickLow()
        {
            if (Step==Beat.Grating && Age>=PullEnd) Enter(Beat.BackRun);
            else if (Step==Beat.Kindness && Age>=5.6f) Enter(Beat.Cradle);
            else if ((Step==Beat.Rejoined || Step==Beat.Notched) && Age>=3.4f || Step==Beat.CrossingLead && Age>=5) Text=null;
        }
        // Called after input, once per unpaused frame, before moving the controller. Relate
        // the same closer from the cloakroom to the new door's local travel and normal axes.
        public void WalkLow(float dt,float x,float y,float z)
        {
            if (!InLow || dt<=0) return;
            if (Step==Beat.BackRun && z<-8.1f && y< -5) Enter(Beat.WardBack);
            if (Step==Beat.WardBack && x<-5 && z>1.45f) Enter(Beat.Sounding);
            if (Step==Beat.Sounding && y< -7 && x> -2.32f && z>7.85f) Enter(Beat.Flex);
            if ((int)Step<(int)Beat.Flex) return;
            // A return to the hall via the long way is not a crossing of this door.
            if (y< -7 && z>7.7f && z<13 && x> -2.6f && x<9.6f)
            {
                if (x>SillX+.34f) FarSide=true;
                else if (x<SillX-.34f) FarSide=false;
            }
            TickWindows(dt);
            if (Step==Beat.Flex && FarSide) Enter(Beat.CrossingLead,DownLead);
            if ((Step==Beat.CrossingLead || Step==Beat.Rejoined) && !FarSide) Enter(Beat.Flex);
            bool closed=ServiceCloser.Tick(dt,5.73f+z-SillZ,22.8f+x-SillX);
            if (closed) Emit?.Invoke(Sound.Plastic);
            // The fragment belongs to the moving leaf, not a fixed timer. It still plays
            // if the player stood in the doorway long enough for the first line to fade.
            if (Step==Beat.CrossingLead && Age>.25f && ServiceCloser.Opening>.025f && ServiceCloser.Opening<.58f)
            { Text="Я ещё дер…";Fade=1; }
            if (FarSide && !ServiceCloser.Latched && ServiceCloser.Opening<=.025f && !CutOff)
            {
                LostContact=true;Enter(Beat.Pinched,SilenceBelow);
            }
            if (CutOff && ServiceCloser.Opening>=.085f) Enter(Beat.Rejoined,Contact);
            if (Step==Beat.Notched && FarSide && ServiceCloser.Opening<=.161f) Enter(Beat.Kindness,LeftOpen);
        }
        string LowGoal()
        {
            switch(Step)
            {
                case Beat.Grating:return "Пройди за будку Сато";
                case Beat.BackRun:return "Спуск мимо лебёдки  /  −2";
                case Beat.WardBack:return "Обойди лазарет вдоль труб";
                case Beat.Sounding:return "Где сходятся обе трубы?";
                case Beat.Flex:return "Донеси аппарат до пульта за дверью";
                case Beat.CrossingLead:return "Проверь, слышно ли Аои у пульта";
                case Beat.Pinched:return "Аои замолчала? Проверь, что изменилось";
                case Beat.Rejoined:return "Как оставить линию открытой?";
                case Beat.Notched:return FarSide ? "Отойди от порога к пульту" : "Пройди к пульту за дверью";
                case Beat.Kindness:return "Посмотри на красную полосу у пола";
                default:return WindowGoal();
            }
        }
        int LowBits()
        {
            // V evidence and receiver remain available to later scenes. The high nibble
            // belongs to VI only: two acoustic tests, a real outage and side of the door.
            return (Evidence<<16)|(1<<20)|(Branches<<21)|(LostContact?1<<23:0)|(FarSide?1<<24:0)|WindowBits();
        }
        static bool ValidLow(int a,int bits)
        {
            if (a<47 || a>63 || (bits&(21<<16))!=(21<<16)) return false;
            if (a>=57) return ValidWindow(a,bits);
            if (a<51) return (bits>>21)==0;
            if (a==51) return (bits&(1<<24))==0;
            if (a>=52 && a<=54 && (bits&(1<<24))==0) return false;
            if ((a==53 || a==54) && (bits&(1<<23))==0) return false;
            return true;
        }
        void RestoreLow(Beat s,int bits)
        {
            Evidence=(bits>>16)&15;Receiving=true;Branches=(bits>>21)&3;
            LostContact=(bits&(1<<23))!=0;FarSide=(bits&(1<<24))!=0;
            Enter(s);
            if (s==Beat.BackRun) Age=7;
            if (s==Beat.CrossingLead || s==Beat.Rejoined) ServiceCloser.RestoreOpen();
            if ((int)s>=(int)Beat.Notched) ServiceCloser.Restore();
            if (AtWindows) { RestoreWindows(bits);return; }
            // Rebuild a caption without replaying the latch, radio burst or shutter impacts.
            track=s==Beat.CrossingLead?DownLead:s==Beat.Pinched?SilenceBelow:s==Beat.Rejoined?Contact:s==Beat.Kindness?LeftOpen:Silence;
            if (track.Length==0) return;
            index=0;Source=track[0].Source;Text=track[0].Text;Fade=1;
        }
    }
}
