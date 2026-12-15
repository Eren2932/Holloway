using UnityEngine;

namespace Holloway
{
    // The recorder, not the gates, releases the landing interlock.
    public sealed class LiftCall : Interactable
    {
        Chapter state;
        AudioSource button;
        AudioClip click;
        float next;
        internal PushKey Key;
        public override string Prompt => state.Complete ? (state.Next.Locked ? "Рейс на -1" : "Управление у регистратора") : "Лифт недоступен · журнал слева";

        public static void Bind(Transform lift, Chapter chapter, SoundBank bank)
        {
            var call = lift.gameObject.AddComponent<LiftCall>();
            call.state = chapter;
            call.button = bank.Source(lift,true);
            call.click = bank.Lock;
        }

        public override void Use()
        {
            if (Time.time<next) return;
            next = Time.time+.5f;
            if (Key && Key.gameObject.activeInHierarchy) Key.Tap();
            button.PlayOneShot(click,.57f);
            state.Tell(state.Complete ? state.Next.Goal(false) : "Кабины нет. Слева ещё работает журнал.");
        }
    }
}
