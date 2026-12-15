namespace Holloway
{
    public sealed partial class Passage
    {
        const string Aoi="Аои  /  в зале", Under="Аои  /  под настилом", Kento="Сато", Roster="Доска смены";
        const float LastCallEnd=32;
        static readonly Cue[] ReleaseDoor={
            new Cue(0,Kento,"Верх сухой. Отпускаю. Низ теперь у тебя на аппарате.",Sound.Handle),
            new Cue(4.8f,"Жёлтая дверь","[Рама идёт по нижней направляющей. Из щели выпадает синяя плитка.]",Sound.Runner),
            new Cue(8.8f,Aoi,"Я что, так и просидела тут с вами за стенкой?"),
            new Cue(13.4f,"У меня на плече","[Её руки вдруг разжимаются.]",Sound.Cloth),
            new Cue(16.4f,Aoi,"Значит, я правильно слышала по телефону."),
            new Cue(21.1f,Other,"Аои, где второй ботинок?"),
            new Cue(25,Aoi,"Там. На первой ступеньке. Подожди… а где ступеньки?")
        };
        static readonly Cue[] Cement={
            new Cue(0,Me,"Смотри на пятки. От стены к двери. И у неё, и у него."),
            new Cue(5.1f,Kento,"Когда заливали лестницу, я в школу ходил. Мы в сыром бетоне монету оставили."),
            new Cue(12.3f,Aoi,"Я на девятой голову пригнула. Рэн, ты тоже?"),
            new Cue(17,Other,"Да."),new Cue(19.7f,"В зале","[Сато вытирает ладонь. Красная полоса не сходит.]",Sound.Cloth),
            new Cue(23.6f,Aoi,"Я сама дойду. Надо на доске отметиться.")
        };
        static readonly Cue[] Roll={
            new Cue(0,Roster,"[Аои сдвигает «Мори» вправо. Щёлкает замок.]",Sound.Handle),
            new Cue(2,Roster,"[Четыре ноты. СМЕНА В СБОРЕ.]",Sound.Roster),
            new Cue(5.3f,"Киоск","[В лоток падает стаканчик. За него уже заплатили.]",Sound.Teacup),
            new Cue(9,Shore,"Вижу ваш сигнал. Катер у причала. Можете подниматься.",Sound.Carrier),
            new Cue(15.3f,Kento,"Аои, обопрись на меня."),
            new Cue(19.1f,Aoi,"Подожди. Вы меня чем достали?"),
            new Cue(23.7f,Kento,"Дверь отжали. Ты на неё всем телом легла."),
            new Cue(29.3f,Aoi,"Из воды, Кэнто. Кто меня из воды достал?"),
            new Cue(35.2f,"Киоск","[Чай дрожит. Ещё раз. А пол под ногами неподвижен.]")
        };
        static readonly Cue[] FirstToHear={
            new Cue(0,"У первой скамьи","[Аои приседает рядом со мной. Смотрит на решётку динамика.]",Sound.Cloth),
            new Cue(4.8f,Aoi,"Рэн. Я ещё там.")
        };
        static readonly Cue[] FirstToLeave={
            new Cue(0,"Кабина  /  -1","[Босая нога встаёт в паз между створками. Лифт не трогается.]",Sound.Rubber),
            new Cue(5,"Аои  /  у лифта","Рэн. Я ещё там.")
        };
        static readonly Cue[] ListenBelow={
            new Cue(0,"Под первой скамьёй","[Из динамика вырывается кашель.]",Sound.LowerBreath),
            new Cue(3.3f,Under,"…слышала, как вы меня усаживали. Скажите хоть, куда."),
            new Cue(9.1f,Aoi,"[Подносит микрофон ко рту. Потом протягивает мне.]",Sound.Cloth)
        };
        static readonly Cue[] AirPocket={
            new Cue(0,Me,"Под жёлтой дверью. Ты где?",Sound.Click),
            new Cue(4,Under,"Под настилом. Тут воздух. Ботинок сорвало, я ногой за раму держусь."),
            new Cue(10.5f,Under,"Вы там не открывайте слив сюда."),
            new Cue(15.3f,Me,"Мы уже отвели воду в бак."),
            new Cue(19.7f,Under,"Хорошо. А то я ему наверху обещала. Сказала, две минуты."),
            new Cue(26,Other,"Дай мне. Она же не знает, что я здесь.")
        };
        static readonly Cue[] Another={
            new Cue(0,Other,"Я уже внизу. Ты успела.",Sound.Click),
            new Cue(5.2f,"Под скамьёй","[Аои прижимает его ладонь к щеке. Он перестаёт отнимать руку.]",Sound.Cloth),
            new Cue(12,Kento,"Мика, погаси у себя зелёную лампу."),
            new Cue(17,Shore,"Кэн, у меня по списку все.",Sound.Carrier),
            new Cue(22.4f,Kento,"Я знаю, что у тебя по списку."),
            new Cue(27.1f,Kento,"Спускаемся ещё за одной.")
        };
        public bool InShift => (int)Step>=(int)Beat.Unseal && (int)Step<=(int)Beat.Descent;
        public int Evidence { get; private set; }
        public bool Receiving { get; private set; }
        public bool HasPortable => InLow || InShift && (Step!=Beat.Unseal || Age>=4.8f);
        public bool CanListen => HasPortable && !Receiving && !Inspecting && (int)Step<=(int)Beat.WaitRx;
        // The press is committed immediately, even during a line. Never overwrite a speaking cue.
        // AtLift owns its scene once entered; a later press can only arm the common continuation.
        public bool ReceiveLower()
        {
            if (!CanListen) return false;
            Receiving=true; Emit?.Invoke(Sound.Click);
            if (Step==Beat.WaitRx) Enter(Beat.Cough,ListenBelow);
            else if (Step==Beat.AllClear) Enter(Beat.ByBench,FirstToHear);
            return true;
        }
        public bool ApproachCabin()
        {
            if (Step!=Beat.AllClear || Receiving) return false;
            Enter(Beat.AtLift,FirstToLeave);return true;
        }
        public const int Soles=1, Wire=2, Seal=4, Rail=8;
        public bool CanDeduce => (Evidence&Seal)!=0 && (Evidence&~Seal)!=0;
        bool ShiftAct(Target k)
        {
            if (Step==Beat.Survey)
            {
                int bit=k==Target.Prints ? Soles : k==Target.CutWire ? Wire : k==Target.Concrete ? Seal : k==Target.Stump ? Rail : 0;
                if (bit==0) return false;
                if (bit==Seal && CanDeduce) Enter(Beat.Deduce,Card);
                else { Evidence|=bit;Emit?.Invoke(bit==Wire ? Sound.Plastic : Sound.Cloth); }
                return true;
            }
            if (Step==Beat.ToBoard && k==Target.Names) Enter(Beat.RollCall,Roll);
            else if (Step==Beat.Talk && k==Target.Mouthpiece) Enter(Beat.PocketAir,AirPocket);
            else if (Step==Beat.PassVoice && k==Target.SecondVoice) Enter(Beat.OneMore,Another);
            else return false;
            return true;
        }
        public bool Explain(int pair)
        {
            if (Step!=Beat.Deduce || pair!=(Soles|Seal) || (Evidence&pair)!=pair) return false;
            Enter(Beat.NoWay,Cement);return true;
        }
        void TickShift()
        {
            switch (Step)
            {
                case Beat.Unseal: if (Age>=31) Enter(Beat.Survey);break;
                case Beat.NoWay: if (Age>=29) Enter(Beat.ToBoard);break;
                case Beat.RollCall:
                    if (Age>=40) { if (Receiving) Enter(Beat.ByBench,FirstToHear); else Enter(Beat.AllClear); }
                    break;
                case Beat.ByBench: if (Age>=9) Enter(Beat.Cough,ListenBelow);break;
                case Beat.AtLift:
                    if (Age>=9) { if (Receiving) Enter(Beat.Cough,ListenBelow); else Enter(Beat.WaitRx); }
                    break;
                case Beat.Cough: if (Age>=14) Enter(Beat.Talk);break;
                case Beat.PocketAir: if (Age>=31) Enter(Beat.PassVoice);break;
                case Beat.OneMore: if (Age>=LastCallEnd) Enter(Beat.Descent);break;
            }
        }
        string ShiftGoal()
        {
            switch (Step)
            {
                case Beat.Unseal:return "Помоги Аои выйти из приёмной";
                case Beat.Survey:
                    if ((Evidence&Soles)==0) return "В приёмной посмотри под ноги";
                    if ((Evidence&Seal)==0) return "Подними луч выше срезанных ступеней";
                    return "У пломбы сопоставь то, что нашёл";
                case Beat.Deduce:return "Откуда они вышли?";
                case Beat.NoWay:return "Послушай, что помнит Аои";
                case Beat.ToBoard:return "Проводи Аои к доске смены у поста";
                case Beat.RollCall:return "Сколько нас у лифта?";
                case Beat.AllClear:return "Катер у причала. Можно к лифту";
                case Beat.AtLift:return "Аои остановила кабину";
                case Beat.WaitRx:return "Отпусти «Под настил» на аппарате";
                case Beat.ByBench: case Beat.Cough: case Beat.Talk:return "Динамик под первой деревянной скамьёй";
                case Beat.PocketAir:return "Слушай, откуда отвечает Аои";
                case Beat.PassVoice:return "Дай микрофон второму Рэну у скамьи";
                case Beat.OneMore:return "Дождись ответа берега";
                case Beat.Descent:return "К решётке рядом с доской смены";
                default:return Chapter.Ending;
            }
        }
        int ShiftAnchor()
        {
            if (Step==Beat.Deduce) return 33;
            return 32+(int)Step-(int)Beat.Unseal-(Step==Beat.Unseal || Step==Beat.Survey ? 0 : 1);
        }
        static Cue[] ShiftTrack(Beat s)
        {
            switch (s)
            {
                case Beat.Unseal:return ReleaseDoor;
                case Beat.NoWay:return Cement;
                case Beat.RollCall:return Roll;
                case Beat.ByBench:return FirstToHear;
                case Beat.AtLift:return FirstToLeave;
                case Beat.Cough:return ListenBelow;
                case Beat.PocketAir:return AirPocket;
                case Beat.OneMore:return Another;
                default:return Silence;
            }
        }
        int ShiftBits() => (Evidence<<16) | (Receiving ? 1<<20 : 0) | (index>0 ? index<<21 : 0);
        static bool ValidLocal(int a,int bits)
        {
            if (a<32) return a==27 && ((bits>>13)&3)==0 ? (bits>>16)<8 : (bits>>16)==0;
            if (a>=Saved.Length) return false;
            if (a>=47) return ValidLow(a,bits);
            int found=(bits>>16)&15, line=bits>>21;
            bool rx=(bits&(1<<20))!=0;
            if (a==32 && (found!=0 || line==0 && rx)) return false;
            if (a>=34 && (found&(Soles|Seal))!=(Soles|Seal)) return false;
            if ((a==37 || a==40) && rx || (a==38 || a>=41) && !rx) return false;
            return line==0 || line<ShiftTrack(Saved[a]).Length;
        }
        void RestoreShift(Beat s,int bits)
        {
            Evidence=(bits>>16)&15; Receiving=(bits&(1<<20))!=0;
            // Reconstruct exactly the caption that was on screen. A sound already fired
            // (especially the chime or cough) must not be fired a second time by loading.
            Enter(s);track=ShiftTrack(s);
            if (track.Length==0) return;
            index=bits>>21;var cue=track[index];Age=cue.At;Source=cue.Source;Text=cue.Text;Fade=1;
        }
    }
}
