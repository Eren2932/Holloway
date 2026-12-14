using UnityEngine;

namespace Holloway
{
    // The car is already on the surface. Only the recorder advances this chapter.
    public sealed class LiftCall : Interactable
    {
        Chapter state;
        AudioSource button;
        AudioClip click;
        float next;
        public override string Prompt => state.Complete ? "Лифт на поверхности" : "Лифт недоступен · журнал слева";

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
            button.PlayOneShot(click,.57f);
            state.Tell(state.Complete ? "Лифт так и не спустился." : "Кабины нет. Слева ещё работает журнал.");
        }
    }
}
