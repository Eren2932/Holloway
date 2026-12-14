namespace Holloway
{
    public enum Item { Memo, Evacuation, Warning, Line, Breaker, Dispatch, Key }

    public sealed class Chapter
    {
        public const string FirstTask = "Найди фонарик в лазарете";
        public const string Ending = "Глава I    /    Третий стук";
        public static readonly string[] Titles = {
            "Записка Аои", "Приказ об эвакуации", "Журнал дежурного",
            "Перевести линию на резерв", "Подать питание", "Журнал лифта", "Взять ключ Б-02"
        };
        public static readonly string[] Pages = {
            "Рэн, дверь я оставила приоткрытой. Если в трубах стукнут трижды, не отвечай.\n\nТвой фонарь на полке за ширмой, под красной лампой.\n\nАои Мори",
            "02:14   /   Крыло Б\n\nНасосная затоплена. Персоналу подняться на грузовом лифте.\n\nШлюз Б-02: включить щиток и перевести линию на резерв в диспетчерской. Ключ оставляю рядом с приказом.\n\nНачальник смены Сато",
            "02:17   /   Кэнто Сато\n\nЯ отключил насосную от сети. Через минуту оттуда позвонил Куросава. Спросил, где Аои.\n\nЯ стоял у его койки. Он не дышал. А в трубке кто-то трижды постучал.",
            null, null,
            "02:19   /   Рэн Куросава, пропуск 17. Выход на поверхность.\n02:26   /   Пропуск 17. Вызов с уровня -2.\n\nШум на линии. Потом мой голос: «Аои, если увидишь меня наверху, не открывай дверь».\n\n02:27   /   Дверь открыта. Ручное управление: А. Мори.", null
        };
        public bool Routed { get; private set; }
        public bool HasKey { get; private set; }
        public bool Ready => Power && Routed && HasKey;
        public string Blocked => !Power ? "Нет питания. Включи щиток в щитовой." :
            !HasKey ? "Нужен ключ Б-02 со стола в щитовой." : "Включи резерв в диспетчерской.";
        public bool Power { get; private set; }
        public bool Entered { get; private set; }
        public bool Beyond { get; private set; }
        public bool Complete { get; private set; }
        public int Page { get; private set; } = -1;
        public string Notice { get; private set; }
        public float Remaining { get; private set; }
        public bool Reading => Page >= 0;

        float lockFeedback;
        public void ReportLock()
        {
            lockFeedback = 0;
            Tell(Blocked);
            lockFeedback = 1.4f;
        }

        public void KeepNotice(float seconds)
        {
            if (Remaining>0 && Remaining<seconds) Remaining=seconds;
        }

        public void Tell(string text, float seconds = 2.6f)
        {
            if (lockFeedback>0) return;
            if (Notice!=text || Remaining<seconds) Remaining = seconds;
            Notice = text;
        }

        public void Tick(float dt, float entranceDepth, float airlockDepth, bool torch)
        {
            if (Remaining > 0) Remaining -= dt;
            if (lockFeedback > 0) lockFeedback -= dt;
            if (!Entered && entranceDepth > .32f)
            {
                Entered = true;
                if (!torch) Tell("Без света далеко не уйду. Фонарь остался в лазарете.");
            }
            if (Entered && Ready && airlockDepth > .32f) Beyond = true;
        }

        public readonly Passage Next = new Passage();
        public void Close()
        {
            bool call = Page==(int)Item.Dispatch && Complete && Beyond;
            Page = -1;
            if (call) Next.Start();
        }

        public void Resume(int bits)
        {
            Next.Restore(bits);
            Entered = Beyond = Complete = Power = Routed = HasKey = true;
            Page = -1;
            Remaining = lockFeedback = 0;
        }
        public void Use(Item item)
        {
            if (Reading) return;
            switch (item)
            {
                case Item.Key:
                    if (HasKey) return;
                    HasKey = true;
                    Tell(Ready ? "Ключ Б-02. Теперь к шлюзу." : "Ключ от шлюза Б-02.");
                    break;
                case Item.Line:
                    if (Routed) return;
                    Routed = true;
                    Tell(Ready ? "Линия ожила. Слышу, как пошёл лифт." : "Резерв подключён. " + Blocked,3);
                    break;
                case Item.Breaker:
                    if (Power) return;
                    Power = true;
                    Tell(Ready ? "Сработало. Теперь к шлюзу." : "Питание есть. " + Blocked,3);
                    break;
                default:
                    if (item == Item.Dispatch)
                    {
                        if (!Beyond) return;
                        Complete = true;
                    }
                    Remaining = 0;
                    Page = (int)item;
                    break;
            }
        }

        public bool CanOpen(bool terminal) => !terminal || Ready;
        public string Objective(bool torch)
        {
            if (Complete) return Next.Goal(torch);
            if (!Entered) return torch ? "Выйди из лазарета" : FirstTask;
            if (!Power) return "Подай питание в щитовой";
            if (!HasKey) return "Возьми ключ Б-02 со стола в щитовой";
            if (!Routed) return "Включи резерв в диспетчерской";
            if (!Beyond) return "Пройди через шлюз за поворотом";
            return "Проверь журнал у лифта";
        }
    }
}
