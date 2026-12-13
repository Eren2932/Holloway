namespace Holloway
{
    public enum Item { Memo, Evacuation, Warning, Line, Breaker, Dispatch }

    public sealed class Chapter
    {
        public const string FirstTask = "Найди фонарик в лазарете";
        public const string Ending = "Глава I    /    Третий стук";
        public static readonly string[] Titles = {
            "Записка Аои", "Приказ об эвакуации", "Журнал дежурного",
            "Перевести линию на резерв", "Подать питание", "Проверить журнал лифта"
        };
        public static readonly string[] Pages = {
            "Рэн, я оставила дверь приоткрытой. Не хлопай. Здесь даже шёпот слышно в трубах.\n\nТвой фонарь на полке за ширмой, под красной лампой.\n\nАои Мори",
            "02:14   /   Крыло Б\n\nНасосная затоплена. Персоналу подняться на грузовом лифте.\n\nДля запуска шлюза нужны питание из щитовой и резервная линия из диспетчерской.\n\nНачальник смены Сато",
            "02:17   /   Кэнто Сато\n\nЯ отключил насосную от сети. Через минуту оттуда позвонил Куросава. Спросил, где Аои.\n\nА ведь я сам отнёс его в лазарет. Он так и не пришёл в себя.",
            null, null,
            "02:19   /   Рэн Куросава, пропуск 17. Выход на поверхность.\n02:26   /   Пропуск 17. Вызов с уровня -2.\n\nШум на линии. Потом мой голос: «Аои, если увидишь меня наверху, не открывай дверь»."
        };
        public bool Routed { get; private set; }
        public bool Ready => Power && Routed;
        public string Blocked => Power ? "Нужно перевести линию на резерв." : "Нет питания. Где здесь щитовая?";
        public bool Power { get; private set; }
        public bool Entered { get; private set; }
        public bool Beyond { get; private set; }
        public bool Complete { get; private set; }
        public int Page { get; private set; } = -1;
        public string Notice { get; private set; }
        public float Remaining { get; private set; }
        public bool Reading => Page >= 0;

        public void Tell(string text, float seconds = 2.6f)
        {
            Notice = text;
            Remaining = seconds;
        }

        public void Tick(float dt, float entranceDepth, float airlockDepth, bool torch)
        {
            if (Remaining > 0) Remaining -= dt;
            if (!Entered && entranceDepth > .32f)
            {
                Entered = true;
                if (!torch) Tell("Без света далеко не уйду. Фонарь остался в лазарете.");
            }
            if (Ready && airlockDepth > .32f) Beyond = true;
        }

        public void Close() { Page = -1; }
        public void Use(Item item)
        {
            if (Reading) return;
            switch (item)
            {
                case Item.Line:
                    if (Routed) return;
                    Routed = true;
                    Tell(Power ? "Шлюз разблокирован. Слышу, как пошёл лифт." : "Резерв подключён. Осталось подать питание.",3);
                    break;
                case Item.Breaker:
                    if (Power) return;
                    Power = true;
                    Tell(Routed ? "Сработало. Теперь к шлюзу." : "Питание есть. Но линия молчит.",3);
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
            if (Complete) return Ending;
            if (!Entered) return torch ? "Выйди из лазарета" : FirstTask;
            if (!Power) return "Подай питание в щитовой";
            if (!Routed) return "Включи резерв в диспетчерской";
            if (!Beyond) return "Пройди через шлюз за поворотом";
            return "Проверь журнал у лифта";
        }
    }
}
