namespace Holloway
{
    public enum Item { Evacuation, Warning, Memo, Key, Breaker, Dispatch }

    // Pure state: neither the order of pickups nor closing a door can undo progress.
    public sealed class Chapter
    {
        public const string FirstTask = "Найди фонарик";
        public const string MissingKey = "Заперто. Нужен ключ";
        public const string NoPower = "Нет питания. Щиток в подсобке слева от входа в коридор.";
        public const string Ending = "Конец главы 1   /   Третий стук";
        public static readonly string[] Titles = {
            "01   /   Приказ об эвакуации", "02   /   Оборот схемы питания", "03   /   Записка Миши",
            "Взять ключ от крыла", "Подать питание на шлюз", "Открыть журнал лифта"
        };
        public static readonly string[] Pages = {
            "02:14. В крыле Б погас свет. Из нижней насосной поступили два вызова. Второй пришёл уже после того, как мы сняли линию.\n\nВсей смене покинуть «Нур» через грузовой лифт. Двери крыла закрыть.",
            "В темноте из труб стучат два раза. Не отвечай. Я ответил, и третий удар раздался у меня за спиной.\n\nВозьми фонарь. Щиток в подсобке слева, рядом со стеллажом. Подними рычаг, и шлюз за поворотом откроется вручную.",
            "Лёша, ты опять оставил ключ в двери. Я оставил его на ближнем краю стола. Ищи жёлтую бирку.\n\nСвой пропуск № 17 не потеряй. Лифт пишет в журнал каждого, кто вышел на поверхность.",
            null, null,
            "02:19   /   Пропуск № 17. Алексей Воронцов. Выход на поверхность подтверждён.\n02:26   /   Тот же пропуск. Вызов с уровня -2.\n\nЯ достал пропуск из кармана. Семнадцать. Из динамика донёсся мой голос: «Лёша, только не спускайся сюда»."
        };
        public bool HasKey { get; private set; }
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
            if (!Entered && HasKey && entranceDepth > .32f)
            {
                Entered = true;
                if (!torch) Tell("Я оставил фонарик на столе.");
            }
            if (Power && airlockDepth > .32f) Beyond = true;
        }

        public void Close() { Page = -1; }
        public void Use(Item item)
        {
            if (Reading) return;
            switch (item)
            {
                case Item.Key:
                    if (!HasKey) Tell("Ключ от крыла Б");
                    HasKey = true;
                    break;
                case Item.Breaker:
                    if (!Power) Tell("Загорелась лампа шлюза. Теперь к повороту.",3);
                    Power = true;
                    break;
                default:
                    if (item == Item.Dispatch) Complete = true;
                    Remaining = 0;
                    Page = (int)item;
                    break;
            }
        }

        public bool CanOpen(bool terminal) => terminal ? Power : HasKey;
        public string Objective(bool torch)
        {
            if (Complete) return Ending;
            if (!torch && !Entered) return FirstTask;
            if (!HasKey) return "Найди ключ от крыла Б";
            if (!Entered) return "Открой дверь и выйди в коридор";
            if (!Power) return "Включи щиток в подсобке слева";
            if (!Beyond) return "Пройди через шлюз за поворотом";
            return "Проверь журнал у лифта";
        }
    }
}
