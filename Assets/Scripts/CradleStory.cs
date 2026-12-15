using System;

namespace Holloway
{
    public sealed partial class Passage
    {
        // Bays numbered from the player's left. Zero = parked, not a fourth searchable pane.
        public int LampBay { get; private set; }
        public int CartBay { get; private set; }
        public int LampTo { get; private set; }
        public int CartTo { get; private set; }
        public float LampRail { get; private set; }
        public float CartRail { get; private set; }
        public float WaterPhase { get; private set; }
        public bool SawCuff { get; private set; }
        public bool AtWindows => (int)Step>=(int)Beat.Cradle && (int)Step<=(int)Beat.HerVoice;
        public bool LowWater => WaterPhase>=.12f && WaterPhase<=1.88f;
        public const float WavePeriod=5.6f;
        const string BehindGlass="Изнутри  /  по стеклу";
        static readonly Cue[] WrongSleeve={new Cue(0,Under,"Ты в другую сторону светишь.",Sound.Carrier)};
        static readonly Cue[] FirstLight={
            new Cue(0,Under,"Вот, оставь так.",Sound.Carrier),
            new Cue(2.35f,Me,"Тогда не стучи. Подыши мне на стекло."),
            new Cue(5.36f,BehindGlass,"[На стекле проступает пар.]",Sound.Air),
            new Cue(7.24f,BehindGlass,"[Снова. И опять чисто.]",Sound.Air)
        };
        static readonly Cue[] FoundAfterCuff={
            new Cue(0,Me,"Тогда не стучи. Подыши мне на стекло."),
            new Cue(3.01f,BehindGlass,"[На стекле проступает пар.]",Sound.Air),
            new Cue(4.89f,BehindGlass,"[Снова. И опять чисто.]",Sound.Air)
        };
        static readonly Cue[] HerRequest={
            new Cue(0,"Люлька","[Борт проходит под рамой.]",Sound.Brake),
            new Cue(1.46f,Under,"Рэн, а можно она будет со мной говорить?",Sound.Carrier),
            new Cue(5.54f,Me,"Кто?"),new Cue(7.61f,Under,"Я.")
        };
        public float MistTime() { return Age-(SawCuff?0:2.35f); }
        bool WindowAction(Target k)
        {
            if (!AtWindows || !FarSide) return false;
            if (k==Target.LampLeft || k==Target.LampMiddle || k==Target.LampRight)
            {
                if (Step!=Beat.Cradle || LampTo!=LampBay) return false;
                int light=(int)k-(int)Target.LampLeft+1;
                if (light==LampBay) return false;
                LampTo=light;Emit?.Invoke(Sound.LampWheel);return true;
            }
            if (k==Target.StopLeft || k==Target.StopMiddle || k==Target.StopRight)
            {
                if (Step==Beat.AtMark && k==Target.StopRight)
                {
                    Enter(Beat.WaitEbb);Emit?.Invoke(Sound.Click);return true;
                }
                if ((int)Step>=(int)Beat.AtMark || CartTo!=CartBay) return false;
                int berth=(int)k-(int)Target.StopLeft+1;
                if (berth==CartBay) return false;
                CartTo=berth;Emit?.Invoke(Sound.CartWheel);return true;
            }
            return false;
        }
        static float RailToward(float x,int dest,float step)
        {
            return x<dest?Math.Min(dest,x+step):Math.Max(dest,x-step);
        }
        void TickWindows(float dt)
        {
            WaterPhase=(WaterPhase+dt)%WavePeriod;
            if (!AtWindows) return;
            if (CartTo!=CartBay)
            {
                CartRail=RailToward(CartRail,CartTo,dt*.74f);
                if (CartRail==CartTo) { CartBay=CartTo;Emit?.Invoke(Sound.CartStop); }
            }
            if (Step==Beat.Cradle)
            {
                if (track==WrongSleeve && Age>=3.2f) Text=null;
                if (LampTo!=LampBay)
                {
                    LampRail=RailToward(LampRail,LampTo,dt*1.51f);
                    // Finish a real warning even if the carriage is already at the far end.
                    if (LampRail!=LampTo || (track==WrongSleeve && Text!=null)) return;
                    LampBay=LampTo;
                    if (LampBay==1 && !SawCuff) { SawCuff=true;Enter(Beat.Cradle,WrongSleeve); }
                    if (LampBay==3) Enter(Beat.Mist,SawCuff?FoundAfterCuff:FirstLight);
                }
            }
            if (Step==Beat.Mist && MistTime()>=8.23f) Enter(Beat.Crossbar);
            // An early, correct stop counts. Never require the cart to leave and come back.
            if (Step==Beat.Crossbar && CartBay==3 && CartTo==3) Enter(Beat.AtMark);
            if (Step==Beat.WaitEbb && LowWater) Enter(Beat.BoardDown,HerRequest);
            if (Step==Beat.BoardDown && Age>=10.15f) Enter(Beat.HerVoice);
        }
        string WindowGoal()
        {
            if (!FarSide) return "Вернись к смотровым окнам за красной щелью";
            switch(Step)
            {
                case Beat.Cradle:return "Направь лампу на одно из трёх стёкол напротив пульта";
                case Beat.Mist:return "Смотри на стекло, а не на воду";
                case Beat.Crossbar:return CartTo!=CartBay?"Проследи, где встанет люлька":"Выбери остановку на рельсе под чертой";
                case Beat.AtMark:return "Опусти борт рукоятью под окном";
                case Beat.WaitEbb:return "Защёлка взведена. Борт ляжет на спаде";
                case Beat.BoardDown:return "Аои всё ещё держится за раму";
                default:return "Конец сцены 17  /  Аои просит соединить их";
            }
        }
        // Only detents are durable. A load during a transit restores the last occupied bay.
        int WindowBits()
        {
            if (!AtWindows) return 0;
            int cut=Step==Beat.Mist || Step==Beat.BoardDown ? index : Step==Beat.Cradle && track==WrongSleeve && Text!=null ? 1:0;
            return (LampBay<<25)|(CartBay<<27)|(SawCuff?1<<29:0)|(cut<<13);
        }
        static bool ValidWindow(int a,int bits)
        {
            int light=(bits>>25)&3,berth=(bits>>27)&3,cut=(bits>>13)&3;
            bool cuff=(bits&(1<<29))!=0;
            if (a==57) return light<3 && (light!=1 || cuff) && (light!=0 || !cuff) && (cut==0 || cut==1 && light==1);
            if (a<58 || a>63 || light!=3) return false;
            if (a==58) return cut<(cuff?FoundAfterCuff.Length:FirstLight.Length);
            if (a==59) return cut==0; // can be leaving detent 3 when the trace appears
            return berth==3 && (a==62 || cut==0);
        }
        void ResetWindows()
        {
            LampBay=CartBay=LampTo=CartTo=0;LampRail=2;CartRail=.56f;WaterPhase=3.75f;SawCuff=false;
        }
        void RestoreWindows(int bits)
        {
            LampTo=LampBay=(bits>>25)&3;CartTo=CartBay=(bits>>27)&3;SawCuff=(bits&(1<<29))!=0;
            if (LampBay!=0) LampRail=LampBay;
            if (CartBay!=0) CartRail=CartBay;
            int cut=(bits>>13)&3;
            if (Step==Beat.Mist) track=SawCuff?FoundAfterCuff:FirstLight;
            else if (Step==Beat.BoardDown) { track=HerRequest;WaterPhase=.12f; }
            else if (Step==Beat.Cradle && cut==1) { track=WrongSleeve;cut=0; }
            else return;
            index=cut;Age=track[cut].At;Source=track[cut].Source;Text=track[cut].Text;Fade=1;
            if (Step==Beat.BoardDown) WaterPhase=(WaterPhase+Age)%WavePeriod;
        }
    }
}
