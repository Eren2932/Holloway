namespace Holloway
{
    public sealed partial class Passage
    {
        const string Other="Второй Рэн", Cab="Кабина  /  02", UpperPost="Верхний пост", Line17="02:17  /  трубка";
        static readonly Cue[] ToZero={
            new Cue(0,Cab,"[Трос натягивается]",Sound.Cable),new Cue(2.8f,"",""),
            new Cue(5,Shore,"Рэн, когда увидишь катер, не иди к огню. Мы ещё за волноломом.",Sound.Carrier),
            new Cue(11,UpperPost,"[Возле открытого микрофона тихо скрипит резина]",Sound.Rubber),
            new Cue(15,"",""),new Cue(18,"","",Sound.Brake)
        };
        static readonly Cue[] Face={
            new Cue(0,"Тамбур","[Человек поворачивается. На воротнике номер 17.]",Sound.Water),
            new Cue(3.1f,Me,"Только не показывай на ручку. Пожалуйста."),
            new Cue(6.8f,"Стекло","[В конденсате остаётся стрелка влево]",Sound.Rubber)
        };
        static readonly Cue[] Falling={
            new Cue(0,"Цистерна  /  -1","[Чайник бьётся о стенку]",Sound.Enamel),
            new Cue(1.9f,"Тамбур","[За мутной водой больше никого не видно]",Sound.Swell),
            new Cue(5.4f,Me,"Смотри на меня. Не надо вниз."),
            new Cue(8.7f,"У порога","[Струйка обрывается. Ручка опускается.]",Sound.Handle)
        };
        static readonly Cue[] SavedMan={
            new Cue(0,"Тамбур","[Петля на спине натягивается. Створка отходит.]",Sound.Rubber),
            new Cue(3,Other,"[Откашливается. Мы оба вытираем рот левой рукой.]",Sound.Inhale),
            new Cue(7.3f,Other,"Я бы тебе открыл."),new Cue(10.6f,Me,"Я боялся."),new Cue(13.8f,Other,"Я видел."),
            new Cue(17,"За окном","[На миг белеет весь волнолом]",Sound.Swell),
            new Cue(20,Other,"Я вышел антенну поднять. И тут в первый раз так дало."),
            new Cue(25.6f,Other,"Услышал вызов снизу, думал, Аои уже едет. Она бы увидела меня и сразу за ручку."),
            new Cue(33,Me,"Она пошла вниз. Ради тебя."),new Cue(37.6f,Other,"Можно мой пропуск?")
        };
        static readonly Cue[] TwoThreads={
            new Cue(0,Me,"Вот. Выбирай.",Sound.Paper),new Cue(3,Other,"Можно я возьму вот этот? Я, когда боюсь, нитку кручу."),
            new Cue(9.2f,"В пальцах","[Вторая нитка уже намотана на мой палец]",Sound.Cloth),
            new Cue(13,Other,"Дай трубку. Надо Кэнто сказать, как я вышел.")
        };
        static readonly Cue[] Ninth={
            new Cue(0,"Сато  /  линия","Погоди. Я включу самое начало.",Sound.Carrier),
            new Cue(4,Line17,"Кэнто, где Аои? Она там у тебя?"),new Cue(8,"02:17  /  Сато","Откуда ты звонишь?"),
            new Cue(11.3f,Line17,"Из насосной. Она услышала. Я вот так стучал…"),
            new Cue(16,Line17,"[Три сухих удара по пластмассе]",Sound.Plastic),new Cue(16.55f,Line17,"[Два]",Sound.Plastic),
            new Cue(17.1f,Line17,"[Три]",Sound.Plastic),new Cue(20,Other,"[Повторяет ногтем по трубке]",Sound.Plastic),
            new Cue(20.55f,Other,"[Два]",Sound.Plastic),new Cue(21.1f,Other,"[Три]",Sound.Plastic),
            new Cue(23,Other,"Я ей по трубе три раза. Она мне бойком один. После этого я увидел ступеньки. Синие."),
            new Cue(31,Other,"Только на девятой пришлось голову пригнуть. Там поперёк труба."),new Cue(37,"Сато  /  линия","А потом?"),
            new Cue(40,Other,"Там наверху жёлтая дверь. Телефон на стене. До чего же ты меня напугал, когда заплакал."),
            new Cue(48,"Сато  /  линия","Я в это время ему рубашку разрезал. На койке."),
            new Cue(54,Me,"Не в это. Потом. Ты просто перепутал время."),
            new Cue(59,Shore,"На настиле две ленты. Часы разные. Ищи реле. После него у нас всегда трещало в ушах.",Sound.Carrier)
        };
        static readonly Cue[] Simultaneous={
            new Cue(0,Me,"Я говорю с ним. А он в это время…"),new Cue(4,Shore,"Тишина у койки ещё не значит, что ты не дышал."),
            new Cue(9,Shore,"Но ты спрашиваешь, где Аои. А Сато в ту же секунду кричит ей, что ты не дышишь."),
            new Cue(17,Me,"Он разрезал мне рубашку. Это можно проверить.")
        };
        static readonly Cue[] Fourth={
            new Cue(0,"Под кожухом","[Латунный боёк. Флажок: «ОТВЕТ ДАН».]",Sound.Handle),
            new Cue(4,Me,"Ты ей ответил?"),new Cue(7,Other,"Ну да. Два раза быстро, потом ждал, ждал… Думал, уже всё. И наконец третий."),
            new Cue(15,"Память линии","[Два близких удара]",Sound.Rap),new Cue(15.64f,"Память линии","[Второй]",Sound.Rap),
            new Cue(18,"Память линии","[Долгая пауза]"),new Cue(22.8f,"Память линии","[Третий. Почти у виска.]",Sound.Rap),
            new Cue(25.2f,"Со стороны тамбура","[Один удар в ответ]",Sound.ReplyBell),
            new Cue(29,Me,"Она просила меня не отвечать."),new Cue(33,Other,"Мне она ответила. Я поэтому и вышел."),
            new Cue(39,Other,"А тебя кто вытащил?")
        };
        static readonly Cue[] GoingDown={
            new Cue(0,"","",Sound.Cable),new Cue(1.6f,Other,"Кто из нас ей позвонит?"),new Cue(5.4f,Me,"Аои?"),
            new Cue(8.3f,Other,"Маме."),new Cue(11.5f,"",""),new Cue(14.2f,"Старая запись","Встречающих просим освободить первый ряд."),
            new Cue(18.4f,"","",Sound.Brake)
        };
        static readonly Cue[] BeyondSeal={
            new Cue(0,"Жёлтая дверь","[Изнутри по нижней направляющей скребёт плитка]",Sound.Scrape),
            new Cue(4,"Аои  /  за дверью","Кэнто, я отойду. Только скажи, куда."),new Cue(9,Other,"У неё голос рядом."),
            new Cue(12.4f,Me,"Я знаю. Я его под ногами слышал.")
        };
        public bool Tried { get; private set; }
        public bool InGlass => (int)Step>=(int)Beat.SealUp && (int)Step<=(int)Beat.Threshold;
        public bool OnZero => Step==Beat.Hoist ? Age>9 : Step==Beat.Lowering ? Age<=9 : (int)Step>=(int)Beat.OpenZero && (int)Step<=(int)Beat.SealDown;
        public bool RunningLift => Step==Beat.Rise || Step==Beat.Hoist || Step==Beat.Lowering;
        public bool CanTry => !Tried && (Step==Beat.Pressure || Step==Beat.Link || Step==Beat.RouteDrain);
        bool GlassAct(Target k)
        {
            if (k==Target.Pane && Step==Beat.Window) Enter(Beat.Turn,Face);
            else if (k==Target.Pane && CanTry) { Tried=true; Emit?.Invoke(Sound.Handle); }
            else if (k==Target.Loop && Step==Beat.Pressure) Enter(Beat.Link,Card);
            else if (k==Target.Outlet && Step==Beat.Link) Enter(Beat.RouteDrain,Dial);
            else if (k==Target.Outlet && Step==Beat.RouteDrain && Age>=.42f) Enter(Beat.Drain,Falling);
            else if (k==Target.Pane && Step==Beat.Fallen) Enter(Beat.Stooped,Open);
            else if (k==Target.Shoulder && Step==Beat.Stooped && Age>=.65f) Enter(Beat.Rescue,SavedMan);
            else if (k==Target.Twin && Step==Beat.Passes) Enter(Beat.Threads,TwoThreads);
            else if (k==Target.Receiver && Step==Beat.Phone) Enter(Beat.Handset,Dial);
            else if (k==Target.Twin && Step==Beat.Handset) Enter(Beat.Steps,Ninth);
            else if (k==Target.Recorder && Step==Beat.Outside) Enter(Beat.Mix,Dial);
            else if (k==Target.Recorder && Step==Beat.Aligned) Enter(Beat.Search,Dial);
            else if (k==Target.Twin && Step==Beat.Seam) Enter(Beat.Shirts,Card);
            else if (k==Target.Striker && Step==Beat.Flag) Enter(Beat.AnswerGiven,Fourth);
            else if (k==Target.Door && Step==Beat.Threshold) Enter(Beat.Unseal,ReleaseDoor);
            else if (k==Target.Door && Step==Beat.Home) Enter(Beat.KnockDoor,BeyondSeal);
            else return false;
            return true;
        }
        // Indices on the two physical rolls, not screen coordinates or wall-clock timestamps.
        public void Audition(int frame)
        {
            if (Step!=Beat.Mix && Step!=Beat.Search) return;
            Emit?.Invoke(frame==2 || frame==-3 ? Sound.ReplyBell : frame==4 ? Sound.Carrier : Sound.Click);
        }
        // Evidence follows the printed cloth, independent of screen pixels, input rate and orientation.
        public int Clues { get; private set; }
        public bool Sweep(int side,float depth)
        {
            if (Step!=Beat.Shirts) return false;
            int found=side==0 && depth>=.34f && depth<=.62f ? 1 :
                side==1 && depth>=.26f && depth<=.46f ? 2 : side==1 && depth>=.59f && depth<=.8f ? 4 : 0;
            if (found==0 || (Clues&found)!=0) return false;
            Clues|=found; Emit?.Invoke(Sound.Cloth);return true;
        }
        public bool LinkCot(int side)
        {
            if (Step!=Beat.Shirts || Clues!=7 || side!=1) return false;
            Enter(Beat.Flag);return true;
        }
        public bool Pin(int phone,int bed)
        {
            if (Step==Beat.Mix && phone==2 && bed==5) Enter(Beat.Aligned);
            else if (Step==Beat.Search && phone==5 && bed==8) Enter(Beat.Proof,Simultaneous);
            else return false;
            return true;
        }
        void TickGlass()
        {
            switch (Step)
            {
                case Beat.SealUp: if (Age>=2.25f) Enter(Beat.Hoist,ToZero); break;
                case Beat.Hoist: if (Age>=19) Enter(Beat.OpenZero,Open); break;
                case Beat.OpenZero: if (Age>=2.25f) Enter(Beat.Window); break;
                case Beat.Turn: if (Age>=9) Enter(Beat.Pressure); break;
                case Beat.Drain: if (Age>=11.5f) Enter(Beat.Fallen); break;
                case Beat.Rescue: if (Age>=41) Enter(Beat.Passes); break;
                case Beat.Threads: if (Age>=18) Enter(Beat.Phone); break;
                case Beat.Steps: if (Age>=65) Enter(Beat.Outside); break;
                case Beat.Proof: if (Age>=22) Enter(Beat.Seam); break;
                case Beat.AnswerGiven: if (Age>=44) Enter(Beat.GoBack); break;
                case Beat.SealDown: if (Age>=2.25f) Enter(Beat.Lowering,GoingDown); break;
                case Beat.Lowering: if (Age>=19) Enter(Beat.OpenHall,Open); break;
                case Beat.OpenHall: if (Age>=2.25f) Enter(Beat.Home); break;
                case Beat.KnockDoor: if (Age>=17) Enter(Beat.Threshold); break;
            }
        }
        string GlassGoal()
        {
            switch (Step)
            {
                case Beat.SealUp: case Beat.Hoist: case Beat.OpenZero:return "0   /   Верхний пост";
                case Beat.Window:return "Справа от лифта — стекло. Загляни в тамбур";
                case Beat.Turn:return "Посмотри, куда он показывает";
                case Beat.Pressure:return "Проверь сиденье слева от стекла";
                case Beat.Link:return "Надень петлю на рычаг у стекла";
                case Beat.RouteDrain:return "Переведи тягу к белой метке цистерны";
                case Beat.Drain:return "Следи за водой у порога";
                case Beat.Fallen:return "Открой дверь тамбура";
                case Beat.Stooped:return "Присядь и вытяни его за петлю";
                case Beat.Rescue:return "Побудь рядом с ним";
                case Beat.Passes:return "Протяни ему оба пропуска";
                case Beat.Threads:return "Посмотри на красную нитку";
                case Beat.Phone:return "Сними трубку справа от тамбура";
                case Beat.Handset:return "Поднеси трубку второму Рэну";
                case Beat.Steps:return "Выслушай, как он вышел";
                case Beat.Outside: case Beat.Mix:return "Выйди на настил. Самописец под навесом справа";
                case Beat.Aligned: case Beat.Search:return "Сверь слова в трубке с тем, что слышно у койки";
                case Beat.Proof:return "Что можно проверить без часов?";
                case Beat.Seam: case Beat.Shirts:return "Вернись к Рэну. Сравни обе рубашки";
                case Beat.Flag:return "На койке был я. Что за кожух под телефоном?";
                case Beat.AnswerGiven:return "Вспомни тишину после третьего удара";
                case Beat.GoBack:return "Спуститесь вдвоём на -1";
                case Beat.SealDown: case Beat.Lowering: case Beat.OpenHall:return "-1   /   Зал встречи";
                case Beat.Home: case Beat.KnockDoor:return "Прислушайся у жёлтой двери";
                case Beat.Threshold:return "Сдвинь жёлтую дверь вместе с Сато";
                default:return Chapter.Ending;
            }
        }
        // Bits 13–14 are local to their landing. Zero always means the original stable landing.
        // Persist scene boundaries rather than a frame index or a floating point animation clock.
        int Bookmark()
        {
            switch (Step)
            {
                case Beat.Rescue:return Age>=SavedMan[8].At ? 3 : Age>=SavedMan[5].At ? 2 : 1;
                case Beat.Steps:return Age>=Ninth[13].At ? 3 : Age>=Ninth[10].At ? 2 : 1;
                case Beat.AnswerGiven:return Age>=Fourth[8].At ? 2 : 1;
                case Beat.Threads: case Beat.Proof: case Beat.KnockDoor:return 1;
                default:return 0;
            }
        }
        static bool ValidMark(int a,int mark)
        {
            if (mark==0) return true;
            if (a==22 || a==25) return mark<=3;
            if (a==29) return mark<=2;
            return (a==23 || a==27 || a==31) && mark==1;
        }
        void ContinueLine(Beat step,Cue[] cues,int at)
        {
            // Resume AFTER the pull. Don't re-emit effects preceding the current scene cut.
            Enter(step);track=cues;index=at-1;Age=cues[at].At;Select(cues,Age);
        }
        void ContinueGlass(int a,int mark)
        {
            switch (a)
            {
                case 22:ContinueLine(Beat.Rescue,SavedMan,mark==1 ? 1 : mark==2 ? 5 : 8); break;
                case 23:ContinueLine(Beat.Threads,TwoThreads,0); break;
                case 25:ContinueLine(Beat.Steps,Ninth,mark==1 ? 0 : mark==2 ? 10 : 13); break;
                case 27:ContinueLine(Beat.Proof,Simultaneous,0); break;
                case 29:ContinueLine(Beat.AnswerGiven,Fourth,mark==1 ? 0 : 8); break;
                case 31:ContinueLine(Beat.KnockDoor,BeyondSeal,0); break;
            }
        }
        int GlassAnchor()
        {
            switch (Step)
            {
                case Beat.Window:return 16;
                case Beat.Pressure:return 17;
                case Beat.Link:return 18;
                case Beat.RouteDrain:return 19;
                case Beat.Fallen:return 20;
                case Beat.Stooped:return 21;
                case Beat.Rescue: case Beat.Passes:return 22;
                case Beat.Threads: case Beat.Phone:return 23;
                case Beat.Handset:return 24;
                case Beat.Steps: case Beat.Outside: case Beat.Mix:return 25;
                case Beat.Aligned: case Beat.Search:return 26;
                case Beat.Proof: case Beat.Seam: case Beat.Shirts:return 27;
                case Beat.Flag:return 28;
                case Beat.AnswerGiven: case Beat.GoBack:return 29;
                case Beat.Home:return 30;
                case Beat.KnockDoor: case Beat.Threshold:return 31;
                default:return 0;
            }
        }
    }
}
