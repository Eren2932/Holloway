using System;

namespace Holloway
{
    public enum Beat
    {
        Dormant, Call, Answer, Line, Thread, Number, Fetch, Align, Opening, Board,
        Compare, Pair, Ready, Closing, Rise, Landing, Hall, Names, Reply, Spool,
        Tape, Route, Radio, Sending, Listen, Coast, Wardrobe, Cabinet, Report, Return, Draft, Sleeve, Palm,
        Gallery, Bucket, Cross, Middle, Whisper, Below, Permission, Cleared,
        SealUp, Hoist, OpenZero, Window, Turn, Pressure, Link, RouteDrain, Drain, Fallen, Stooped,
        Rescue, Passes, Threads, Phone, Handset, Steps, Outside, Mix, Aligned, Search, Proof,
        Seam, Shirts, Flag, AnswerGiven, GoBack, SealDown, Lowering, OpenHall, Home, KnockDoor, Threshold,
        Unseal, Survey, Deduce, NoWay, ToBoard, RollCall, AllClear, ByBench, AtLift, WaitRx,
        Cough, Talk, PocketAir, PassVoice, OneMore, Descent,
        Grating, BackRun, WardBack, Sounding, Flex, CrossingLead, Pinched, Rejoined, Notched, Kindness, Cradle,
        Mist, Crossbar, AtMark, WaitEbb, BoardDown, HerVoice
    }
    public enum Target { Log, Second, Lamp, Floor, Photo, Album, Names, Spool, Radio, Door, Rails, Tea, Coats, Pendant, Closer, Tooth, Sight, Mitt, Bypass, Crank, Pane, Loop, Outlet, Shoulder, Twin, Receiver, Recorder, Striker, Beacon, Prints, Concrete, CutWire, Stump, Mouthpiece, SecondVoice, ServiceGate, WardEcho, Inlet, ReturnPipe, ServiceDoor, ServiceTooth, LoopLead, CradleDesk, ShoreSet, PipeHood, LampLeft, LampMiddle, LampRight, StopLeft, StopMiddle, StopRight }
    public enum Sound { None, Cloth, Click, Water, Air, Handle, Cable, Scrape, Paper, Brake, Gate, Chime, Carrier, Dial, Voice, Extract, Rubber, Swell, Rattle, Enamel, Inhale, Rap, Plastic, ReplyBell, Runner, Roster, Teacup, LowerBreath, LampWheel, CartWheel, CartStop }

    // No timers in coroutines: modal pages, app suspension and pause all stop the same clock.
    public sealed partial class Passage
    {
        public readonly struct Cue
        {
            public readonly float At;
            public readonly string Source, Text;
            public readonly Sound Effect;
            public Cue(float at,string source,string text,Sound sound=Sound.None)
            { At=at; Source=source; Text=text; Effect=sound; }
        }
        const string Me="Рэн", Live="Мой голос  /  живая линия", Duty="Сато  /  потолочный динамик", Desk="Сато  /  за стеклом", Shore="Мика  /  берег";
        // Last-cue boundaries are shared with Tick, not a second dialogue timeline.
        const float LineEnd=36,NumberEnd=31,PairEnd=7.2f,NamesEnd=5.5f,RouteEnd=41,PalmEnd=14.6f,PermissionEnd=26.5f;
        static readonly Cue[] Silence = Array.Empty<Cue>();
        static readonly Cue[] Call = {
            new Cue(0,"Регистратор","[По микрофону проводят мокрой тканью]",Sound.Cloth),
            new Cue(2.3f,Live,"Сато. Я передумал. Открой, пожалуйста.",Sound.Carrier)
        };
        static readonly Cue[] Line = {
            new Cue(0,Me,"Ты же сам сказал не открывать.",Sound.Click),
            new Cue(3.4f,Live,"Тогда воды было по щиколотку.",Sound.Carrier),
            new Cue(7,"Линия","[Вода плещется у самого микрофона]",Sound.Water),
            new Cue(9.6f,Live,"Сато, кто это у тебя?"),new Cue(13,Me,"Куросава."),
            new Cue(15.2f,"","",Sound.Air),new Cue(19.8f,Live,"А можешь… ещё что-нибудь сказать?"),
            new Cue(24,Me,"Где Аои?"),new Cue(26.8f,Duty,"Кто у лазарета, посмотри под журналом.",Sound.Voice),
            new Cue(31,Duty,"Там карточка торчит. Прочти мне номер.")
        };
        static readonly Cue[] Number = {
            new Cue(0,Me,"Семнадцать.",Sound.Paper),
            new Cue(2.4f,Duty,"Я и вставил. Для тебя вызывал. Ты тогда сам даже сесть не мог.",Sound.Voice),
            new Cue(8.5f,Me,"Я на полу очнулся."),
            new Cue(11.5f,Duty,"Знаю. Это я тебя с койки снял. На матрасе у меня руки проваливались."),
            new Cue(18.5f,"Над шахтой","[С усилием переводят рычаг]",Sound.Handle),
            new Cue(21,Duty,"Снимаю с удержания. Отправляю тебе кабину."),
            new Cue(25.6f,Duty,"Поднимайся на минус первый. Я на посту у скамеек.")
        };
        static readonly Cue[] Fetch = {
            new Cue(0,"Шахта  /  0","[Сверху срывается с тормоза кабина]",Sound.Cable),new Cue(3,"",""),
            new Cue(11.8f,"Шахта  /  -1","[Скрежет повторяется этажом ниже]",Sound.Cable)
        };
        static readonly Cue[] Replay = {
            new Cue(0,"02:26  /  запись","Аои, если увидишь меня наверху, не открывай дверь.",Sound.Carrier),
            new Cue(3.5f,Live,"Выключи, пожалуйста. Я помню, что я ей сказал.",Sound.Water)
        };
        static readonly Cue[] Pair = { new Cue(0,Me,"Сато, у меня их два.",Sound.Paper),new Cue(3.5f,Duty,"Положи в карман. Оба.",Sound.Voice) };
        static readonly Cue[] Rising = {
            new Cue(0,"Кабина","[Натянулся трос]",Sound.Cable),new Cue(2.5f,"",""),
            new Cue(4.4f,"Обшивка у задней стены","[Кто-то скребёт ногтем по металлу]",Sound.Scrape),
            new Cue(7.3f,"","",Sound.Paper),
            new Cue(10,"Зал встречи  /  старая запись","Встречающих просим не занимать первый ряд.",Sound.Chime),
            new Cue(14.7f,"Зал встречи  /  старая запись","Здесь будут ставить носилки."),
            new Cue(18,"","",Sound.Brake)
        };
        static readonly Cue[] Intro = { new Cue(0,Desk,"Подвинь свою фамилию вправо. Мне руку не убрать.",Sound.Cloth) };
        static readonly Cue[] Names = {
            new Cue(0,Me,"И куда мне второго поставить?",Sound.Handle), new Cue(3.6f,"Пост","[Закрывается ящик]",Sound.Brake),
            new Cue(5.6f,Desk,"Сначала вытащим его."),new Cue(8.7f,"Лоток под стеклом","[К прорези подкатывают бумажную ленту]",Sound.Paper)
        };
        static readonly Cue[] Route = {
            new Cue(0,Me,"Это моя дверь.",Sound.Dial),new Cue(3,Desk,"Она ещё попросила меня проверить, держится ли щель."),
            new Cue(8.5f,Desk,"Я два раза толкал. Говорю: держится, Аои, держится."),
            new Cue(14,Me,"А я решил, она ему открыла."),new Cue(17.7f,Desk,"Открой она верхнюю, у нас бы здесь уже рыба плавала."),
            new Cue(23.4f,Desk,"Аои пошла переводить слив на цистерну. Успела отсечь низ."),
            new Cue(29.5f,Desk,"Тут настил под ней и сложился. Я держу, чтоб обратно не пошло.",Sound.Handle),
            new Cue(36,Desk,"Поговори с берегом. Скажи, что я пока держу.")
        };
        static readonly Cue[] Sending = { new Cue(0,"Рэн  /  передача","Берег, это пост. Кэнто просил передать: он пока держит.",Sound.Carrier) };
        static readonly Cue[] Coast = {
            new Cue(0,Shore,"…и если ты опять подложил спички под кнопку, я приеду и сама их съем.",Sound.Carrier),
            new Cue(6.3f,Me,"Это Рэн."),new Cue(8.6f,Shore,"Ой. А я мужу."),new Cue(11.7f,Shore,"Катер идёт к тихому причалу. Рэн, я сама за этим стеклом сидела."),
            new Cue(18,Shore,"За гардеробом приёмный бак. Если в смотровом окне видишь дно, можете принять туда всю воду сверху."),
            new Cue(26.8f,Shore,"Если нет — скажи сразу."),new Cue(30.2f,Me,"А внизу? Слышно, что у нас в зале говорят?"),
            new Cue(35,Shore,"Каждое слово. Там рупор над самой головой."),new Cue(39.6f,Shore,"Чтобы услышать их, вам надо отпустить свою кнопку."),
            new Cue(44.8f,Desk,"Оставь берег в общей линии. Я включу низ.",Sound.Click),
            new Cue(49,"Пост  /  под настил","[Стрелка отклоняется и остаётся на передаче]",Sound.Carrier)
        };
        static readonly Cue[] Dry = {
            new Cue(0,"Приёмный бак","[За толстым стеклом разгорается лампа]",Sound.Click),
            new Cue(2.1f,Me,"Сато, вижу дно. Там чайник. Белый, вверх дном."),
            new Cue(6.6f,Me,"Сухо. Можно принимать.",Sound.Carrier)
        };
        static readonly Cue[] Lifted = {
            new Cue(0,"Вытяжка","[Семь плеч разом поднимаются на крючьях]",Sound.Extract),
            new Cue(1.24f,"У самого уха","[Резина задевает щёку]",Sound.Rubber),
            new Cue(3.9f,"Гардероб","[Вытяжка стихает. Один рукав не опустился.]",Sound.Cloth)
        };
        static readonly Cue[] Behind = {
            new Cue(0,"Приёмная","[По стеклу с той стороны скользит ладонь]",Sound.Rubber),
            new Cue(2.8f,Me,"Сато! Я её вижу!"),
            new Cue(5.1f,Duty,"Тамбур перекосило. Сними воду с верхней двери.",Sound.Carrier),
            new Cue(9.4f,Duty,"Тогда смогу отпустить рычаг и открыть ей отсюда.")
        };
        static readonly Cue[] Demonstration = {
            new Cue(0,"Обходная галерея","[Пена поднимается до полосы соли]"),
            new Cue(2.3f,"Первый пролёт","[Волна срывает ведро с решётки]",Sound.Swell),
            new Cue(3.04f,"За поручнем","[Ведро ударяется о стойку]",Sound.Rattle)
        };
        static readonly Cue[] Lace = {
            new Cue(0,"Аои  /  прямо под ногами","Рэн, у тебя шнурок…"),
            new Cue(3.6f,"Под решёткой","[Вода ударяет снизу]",Sound.Swell),
            new Cue(5.16f,Me,"…Манометр?",Sound.Water)
        };
        static readonly Cue[] Drops = {
            new Cue(0,"Сверху","[Капли проходят по жёлобу]",Sound.Water),
            new Cue(1.8f,"Приёмный бак","[Звенит эмаль]",Sound.Enamel),
            new Cue(4,Me,"Сато. Она только что со мной говорила. Внизу."),
            new Cue(9,Duty,"Ты же видел её в приёмной.",Sound.Carrier),
            new Cue(12.8f,Me,"Да."),new Cue(15,"",""),
            new Cue(18.1f,"Верхний пост","[Короткий захлёбывающийся вдох]",Sound.Inhale),
            new Cue(21.4f,Duty,"Пускаю тебя на ноль. Слив открывай там.",Sound.Click)
        };
        static readonly Cue[] Align = {new Cue(0,"Порог","[Пол ниже площадки]",Sound.Brake),new Cue(1.12f,"Порог","[Второй толчок]",Sound.Brake)};
        static readonly Cue[] Open = {new Cue(0,"","",Sound.Gate)};
        static readonly Cue[] Card = {new Cue(0,"","",Sound.Paper)};
        static readonly Cue[] Dial = {new Cue(0,"","",Sound.Dial)};
        public Beat Step { get; private set; }
        public float Age { get; private set; }
        public bool Active => Step!=Beat.Dormant;
        public bool Inspecting => Step==Beat.Compare || Step==Beat.Tape || Step==Beat.Mix || Step==Beat.Search || Step==Beat.Shirts || Step==Beat.Deduce;
        public bool Locked => Step==Beat.Closing || Step==Beat.Rise || Step==Beat.Landing ||
            Step==Beat.SealUp || Step==Beat.Hoist || Step==Beat.OpenZero || Step==Beat.SealDown || Step==Beat.Lowering || Step==Beat.OpenHall;
        public bool Replayed { get; private set; }
        public bool HasPhoto { get; private set; }
        public bool Mounted { get; private set; }
        public bool AtHall => (int)Step >= (int)Beat.Hall;
        public bool Compared => (int)Step >= (int)Beat.Pair;
        public bool Offered => Step==Beat.Rise ? Age>=7.3f : (int)Step>=(int)Beat.Landing;
        public bool ShowingFirst => Step==Beat.Number && Age<7.8f;
        public bool SatoSpeaking => (Source==Desk || Source==Duty || Source==Kento) && Text!=null && Text!="";
        public float SatoPhase()
        {
            if (!SatoSpeaking || index<0) return 0;
            float start=track[index].At;
            float end=index+1<track.Length ? track[index+1].At :
                Step==Beat.Names ? NamesEnd : Step==Beat.Route ? RouteEnd : Step==Beat.Palm ? PalmEnd :
                Step==Beat.Permission ? PermissionEnd : Step==Beat.Line ? LineEnd :
                Step==Beat.Number ? NumberEnd : Step==Beat.Pair ? PairEnd : Step==Beat.OneMore ? LastCallEnd : start;
            return end>start ? Math.Min(1,(Age-start)/(end-start)) : 0;
        }
        public bool PlayingBack => replay>=0;
        public bool CanRide(bool owns,float x) => (Step==Beat.Ready || Step==Beat.Cleared || Step==Beat.GoBack) && owns && x>=17.12f && x<=19.36f;
        public bool CanInspectPhoto => Offered && !HasPhoto && !Mounted;
        public string Source { get; private set; }
        public string Text { get; private set; }
        public float Fade { get; private set; }
        public event Action<Sound> Emit;
        Cue[] track=Silence;
        int index=-1;
        float replay=-1;
        public void Start() { if (!Active) { ResetWindows();Enter(Beat.Call,Call); } }
        void Enter(Beat step,Cue[] cues=null)
        {
            Step=step; Age=0; replay=-1; Select(cues??Silence,0);
        }
        void Select(Cue[] cues,float clock)
        {
            if (track!=cues || clock==0) { track=cues; index=-1; Source=Text=null; Fade=0; }
            while (index+1<cues.Length && clock>=cues[index+1].At)
            {
                var next=cues[++index]; Source=next.Source; Text=Step==Beat.Rescue && index==3 && Tried ? "Я пробовал." : next.Text;
                if (next.Effect!=Sound.None) Emit?.Invoke(next.Effect);
            }
            if (index>=0) Fade=Math.Min(1,(clock-cues[index].At)*6);
        }
        public void UseLog()
        {
            if (Step==Beat.Answer) Enter(Beat.Line,Line);
            else if (Step==Beat.Thread) Enter(Beat.Number,Number);
            else if (Step==Beat.Fetch && !Replayed && Age>=2.8f && Age<11.8f)
            { Replayed=true; replay=0; Select(Replay,0); }
        }
        public string LogPrompt => Step==Beat.Answer ? "Ответить по связи" : Step==Beat.Thread ? "Потянуть за красную нитку" :
            Step==Beat.Fetch && !Replayed && Age>=2.8f && Age<11.8f ? "Включить запись 02:26" : "Журнал лифта";
        public bool LogAction => Step==Beat.Answer || Step==Beat.Thread || (Step==Beat.Fetch && !Replayed && Age>=2.8f && Age<11.8f);
        public bool Act(Target target,bool owns,float x)
        {
            if (target==Target.ServiceGate) return BeginDescent();
            if (InLow && target!=Target.Photo && target!=Target.Album) return LowAct(target);
            if (InShift && target!=Target.Photo && target!=Target.Album) return ShiftAct(target);
            switch (target)
            {
                case Target.Second: if (Step!=Beat.Board || x<16.9f) return false; Enter(Beat.Compare,Card); break;
                case Target.Floor:
                    if (!CanRide(owns,x)) return false;
                    Enter(Step==Beat.Cleared ? Beat.SealUp : Step==Beat.GoBack ? Beat.SealDown : Beat.Closing,Open); break;
                case Target.Photo: if (!CanInspectPhoto) return false; HasPhoto=true; Emit?.Invoke(Sound.Paper); break;
                case Target.Album: if (!AtHall || !HasPhoto) return false; HasPhoto=false; Mounted=true; Emit?.Invoke(Sound.Paper); break;
                case Target.Names: if (Step!=Beat.Names || Age<4.5f) return false; Enter(Beat.Reply,Names); break;
                case Target.Spool: if (Step!=Beat.Spool) return false; Enter(Beat.Tape,Dial); break;
                case Target.Radio:
                    if (Step==Beat.Radio) Enter(Beat.Sending,Sending);
                    else if (Step==Beat.Listen) Enter(Beat.Coast,Coast);
                    else return false;
                    break;
                default: return GlassAct(target);
            }
            return true;
        }
        public bool Advance(Beat expected)
        {
            if (Step!=expected) return false;
            switch (Step)
            {
                case Beat.Wardrobe: Enter(Beat.Cabinet,Open); break;
                case Beat.Cabinet: Enter(Beat.Report,Dry); break;
                case Beat.Return: Enter(Beat.Draft,Lifted); break;
                case Beat.Sleeve: Enter(Beat.Palm,Behind); break;
                case Beat.Gallery: Enter(Beat.Bucket,Demonstration); break;
                case Beat.Cross: Enter(Beat.Middle); break;
                case Beat.Middle: Enter(Beat.Whisper,Lace); break;
                case Beat.Below: Enter(Beat.Permission,Drops); break;
                default: return false;
            }
            return true;
        }
        public void FinishInspection(bool confirm)
        {
            if (Step==Beat.Compare) { if (confirm) Enter(Beat.Pair,Pair); else Enter(Beat.Board); }
            else if (Step==Beat.Tape) { if (confirm) Enter(Beat.Route,Route); else Enter(Beat.Spool); }
            else if (Step==Beat.Mix) Enter(Beat.Outside);
            else if (Step==Beat.Search) Enter(Beat.Aligned);
            else if (Step==Beat.Shirts && !confirm) Enter(Beat.Seam);
            else if (Step==Beat.Deduce && !confirm) Enter(Beat.Survey);
        }
        public void Tick(float dt,bool nearDesk)
        {
            if (!Active || Inspecting || dt<=0) return;
            // Leave room for the second scrape even for a last-moment replay.
            if (!PlayingBack) Age+=dt;
            if (PlayingBack)
            {
                replay+=dt;
                if (replay>=8.4f)
                {
                    replay=-1; track=Fetch; index=1; Source=Text=null;
                }
            }
            Select(track,PlayingBack ? replay : Age);
            switch (Step)
            {
                case Beat.Call: if (Age>=7) Enter(Beat.Answer); break;
                case Beat.Line: if (Age>=LineEnd) Enter(Beat.Thread); break;
                case Beat.Number: if (Age>=NumberEnd) Enter(Beat.Fetch,Fetch); break;
                case Beat.Fetch: if (Age>=15 && !PlayingBack) Enter(Beat.Align,Align); break;
                case Beat.Align: if (Age>=1.95f) Enter(Beat.Opening,Open); break;
                case Beat.Opening: if (Age>=2.25f) Enter(Beat.Board); break;
                case Beat.Pair: if (Age>=PairEnd) Enter(Beat.Ready); break;
                case Beat.Closing: if (Age>=2.25f) Enter(Beat.Rise,Rising); break;
                case Beat.Rise: if (Age>=19) Enter(Beat.Landing,Open); break;
                case Beat.Landing: if (Age>=2.25f) Enter(Beat.Hall); break;
                case Beat.Hall: if (nearDesk) Enter(Beat.Names,Intro); break;
                case Beat.Names: if (Age>NamesEnd) Text=null; break;
                case Beat.Reply: if (Age>=11.7f) Enter(Beat.Spool); break;
                case Beat.Route: if (Age>=RouteEnd) Enter(Beat.Radio); break;
                case Beat.Sending: if (Age>=6) Enter(Beat.Listen); break;
                case Beat.Coast: if (Age>=52.5f) Enter(Beat.Wardrobe); break;
                case Beat.Report: if (Age>=9.7f) Enter(Beat.Return); break;
                case Beat.Draft: if (Age>=5.8f) Enter(Beat.Sleeve); break;
                case Beat.Palm: if (Age>=PalmEnd) Enter(Beat.Gallery); break;
                case Beat.Bucket: if (Age>=4.8f) Enter(Beat.Cross); break;
                case Beat.Whisper: if (Age>=7.2f) Enter(Beat.Below); break;
                case Beat.Permission: if (Age>=PermissionEnd) Enter(Beat.Cleared); break;
                default: if (InLow) TickLow(); else if (InShift) TickShift(); else if (InGlass) TickGlass(); break;
            }
        }
        public string WorkshopGoal { get; private set; }
        public void Hint(string hint) { WorkshopGoal=hint; }
        public string Goal(bool torch)
        {
            switch (Step)
            {
                case Beat.Call: return "Прислушайся к регистратору";
                case Beat.Answer: return "Ответь по связи у журнала";
                case Beat.Line: return "Выслушай человека наверху";
                case Beat.Thread: return "Достань пропуск из регистратора";
                case Beat.Number: return "Оставайся на линии с Сато";
                case Beat.Fetch: case Beat.Align: case Beat.Opening: return "Дождись кабины";
                case Beat.Board: case Beat.Compare: return "Проверь считыватель «Выход» в кабине";
                case Beat.Pair: case Beat.Ready: return torch ? "Нажми «-1 · Зал встречи» в кабине" : "Сними лампу у поручня или вернись за фонарём";
                case Beat.Closing: case Beat.Rise: case Beat.Landing: return "-1   /   Зал встречи";
                case Beat.Hall: return "Найди Сато за стеклом поста";
                case Beat.Names: return "Передвинь «Куросава» вправо на доске смены";
                case Beat.Reply: case Beat.Spool: case Beat.Tape: return "Проверь ленту под стеклом поста";
                case Beat.Route: return "Выясни, куда Аои отвела воду";
                case Beat.Radio: return "Выйди на связь с берегом у поста";
                case Beat.Sending: return "Передай сообщение Сато";
                case Beat.Listen: return "Отпусти клавишу передачи на радиопосту";
                case Beat.Coast: return "Слушай берег";
                case Beat.Wardrobe: return "Найди гардероб слева от фотостены";
                case Beat.Cabinet: return WorkshopGoal ?? "Найди кнопку у дальней двери";
                case Beat.Report: return "Рассмотри дно бака";
                case Beat.Return: return "Вернись через ряды штормовок";
                case Beat.Draft: return "Подожди, пока стихнет вытяжка";
                case Beat.Sleeve: return "Отведи рукав у армированного стекла";
                case Beat.Palm: return "Не отводи взгляд от стекла";
                case Beat.Gallery: return "Открой решётку напротив окна";
                case Beat.Bucket: return "Смотри на ведро и белую полосу";
                case Beat.Cross: case Beat.Middle: case Beat.Below: return WorkshopGoal ?? "Дойди по решётке до жёлоба";
                case Beat.Whisper: return Age<3.6f ? "Посмотри под ноги" : "Пережди волну у поручня";
                case Beat.Permission: return "Слушай верхний пост";
                case Beat.Cleared: return "Вернись по решётке к лифту. Нажми «0»";
                default: return InLow ? LowGoal() : InShift ? ShiftGoal() : GlassGoal();
            }
        }
        // Only stable landing states are persisted. Never save cabin motion or half a transaction.
        public int Anchor
        {
            get
            {
                switch (Step)
                {
                    case Beat.Board: case Beat.Compare: return 1;
                    case Beat.Ready: return 2;
                    case Beat.Hall: return 3;
                    case Beat.Names: return Age>=NamesEnd ? 4 : 0;
                    case Beat.Spool: case Beat.Tape: return 5;
                    case Beat.Radio: return 6;
                    case Beat.Listen: return 7;
                    case Beat.Wardrobe: return 8;
                    case Beat.Cabinet: return 9;
                    case Beat.Return: return 10;
                    case Beat.Sleeve: return 11;
                    case Beat.Gallery: case Beat.Cross: return 12;
                    case Beat.Middle: return 13;
                    case Beat.Below: return 14;
                    case Beat.Cleared: return 15;
                    default: return InLow ? 47+(int)Step-(int)Beat.Grating : InShift ? ShiftAnchor() : GlassAnchor();
                }
            }
        }
        static readonly Beat[] Saved = { Beat.Dormant,Beat.Board,Beat.Ready,Beat.Hall,Beat.Names,Beat.Spool,Beat.Radio,Beat.Listen,Beat.Wardrobe,Beat.Cabinet,Beat.Return,Beat.Sleeve,Beat.Gallery,Beat.Middle,Beat.Below,Beat.Cleared,
            Beat.Window,Beat.Pressure,Beat.Link,Beat.RouteDrain,Beat.Fallen,Beat.Stooped,Beat.Passes,Beat.Phone,
            Beat.Handset,Beat.Outside,Beat.Aligned,Beat.Seam,Beat.Flag,Beat.GoBack,Beat.Home,Beat.Threshold,
            Beat.Unseal,Beat.Survey,Beat.NoWay,Beat.ToBoard,Beat.RollCall,Beat.AllClear,Beat.ByBench,Beat.AtLift,
            Beat.WaitRx,Beat.Cough,Beat.Talk,Beat.PocketAir,Beat.PassVoice,Beat.OneMore,Beat.Descent,
            Beat.Grating,Beat.BackRun,Beat.WardBack,Beat.Sounding,Beat.Flex,Beat.CrossingLead,Beat.Pinched,
            Beat.Rejoined,Beat.Notched,Beat.Kindness,Beat.Cradle,
            Beat.Mist,Beat.Crossbar,Beat.AtMark,Beat.WaitEbb,Beat.BoardDown,Beat.HerVoice };
        // Preserve all 15 legacy bits. Bit 15 extends the landing, 16..19 store local
        // evidence, 20 is receive, 21..24 the current line of the chapter V conversation.
        public static int Landing(int bits) { return (bits&15) | ((bits>>7)&16) | ((bits>>10)&32); }
        public static int Encode(int stage) { return (stage&15) | ((stage&16)<<7) | ((stage&32)<<10); }
        public int Snapshot(bool owned,bool lit,bool stowed=false)
        {
            if (Anchor==0) return 0;
            int local=InLow ? LowBits() : InShift ? ShiftBits() : (Step==Beat.Seam || Step==Beat.Shirts) ? Clues<<16 : 0;
            return Encode(Anchor) | local | (Bookmark()<<13) | (Tried?4096:0) | (owned?16:0) | (owned && lit?32:0) | (HasPhoto?64:0) | (Mounted?128:0) | (Replayed?256:0) | (owned && stowed?512:0) | (Step==Beat.Cross?1024:0);
        }
        public static bool Valid(int bits)
        {
            int a=Landing(bits);
            return bits>0 && bits<(1<<30) && (a>=57 || bits<(1<<25)) && ValidLocal(a,bits) && (a>=57 || ValidMark(a,(bits>>13)&3)) && ((bits&4096)==0 || a>=17) && ((bits&1024)==0 || a==12) && ((bits&512)==0 || (bits&16)!=0) && a>0 && a<Saved.Length && ((bits&32)==0 || (bits&16)!=0)
                && (bits&192)!=192 && (a<3 ? (bits&192)==0 : (bits&16)!=0);
        }
        public void Restore(int bits)
        {
            if (!Valid(bits)) throw new ArgumentException("Invalid landing");
            Tried=(bits&4096)!=0;
            Replayed=(bits&256)!=0; HasPhoto=(bits&64)!=0; Mounted=(bits&128)!=0;
            int a=Landing(bits),mark=(bits>>13)&3;
            Clues=a==27 ? (bits>>16)&7 : 0;
            Evidence=0; Receiving=false;
            Branches=0;LostContact=FarSide=false;ServiceCloser.Reset();ResetWindows();
            if (a>=47) RestoreLow(Saved[a],bits);
            else if (a>=32) RestoreShift(Saved[a],bits);
            else if (mark!=0) ContinueGlass(a,mark);
            else Enter((bits&1024)!=0 ? Beat.Cross : Saved[Landing(bits)]);
            if (Step==Beat.Names) Age=6;
        }
    }
}
