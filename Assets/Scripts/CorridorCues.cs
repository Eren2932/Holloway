using UnityEngine;

namespace Holloway
{
    // Poll the same post-Move pose as the torch. No trigger scheduling or Rigidbody needed.
    public sealed class CorridorCues
    {
        readonly AudioSource pipe, behind, gate;
        readonly SoundBank sound;
        readonly Atmosphere air;
        bool first, relay, last, answered;
        float second = -1, third = -1;

        public CorridorCues(Transform site, SoundBank sound, Atmosphere air)
        {
            this.sound = sound;
            this.air = air;
            pipe = sound.Source(Parts.Node(site,"Feed",new Vector3(.81f,2.57f,6.05f)),true);
            behind = sound.Source(Parts.Node(site,"Echo",new Vector3(-.14f,1.65f,8.85f)),true);
            gate = sound.Source(Parts.Node(site,"Return",new Vector3(14.7f,1.55f,10)),true);
        }

        public void Tick(Chapter chapter, Vector3 p, bool lit, float dt)
        {
            if (!first && p.z > 1.95f)
            {
                first = true;
                pipe.PlayOneShot(sound.Knock,.57f);
                second = .69f;
            }
            if (second > 0 && (second -= dt) <= 0) pipe.PlayOneShot(sound.Knock,.7f);
            if (!relay && chapter.Power)
            {
                relay = true;
                air.Surge();
                pipe.PlayOneShot(sound.Crackle,.58f);
            }
            if (!answered && p.z > 8.7f && p.x > 1.58f)
            {
                answered = true;
                third = lit ? .62f : .12f;
            }
            if (third > 0 && (third -= dt) <= 0)
            {
                behind.pitch = .83f;
                behind.PlayOneShot(sound.Knock,.89f);
                air.Surge();
                chapter.Tell("Третий. Прямо за спиной…");
            }
            if (!last && chapter.Beyond)
            {
                last = true;
                gate.pitch = .69f;
                gate.PlayOneShot(sound.Hinge,.46f);
                chapter.Tell("Лифт уже наверху. Тогда кто его вызвал?",3.6f);
            }
        }
    }
}
