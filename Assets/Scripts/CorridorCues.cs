using UnityEngine;

namespace Holloway
{
    // Poll the same post-Move pose as the torch. No trigger scheduling or Rigidbody needed.
    public sealed class CorridorCues
    {
        readonly AudioSource pipe, behind, gate, receiver, ward;
        readonly SoundBank sound;
        readonly Atmosphere air;
        bool first, relay, last, answered, routed, enteredRoom, found, alternate;
        float second = -1, third = -1;

        public CorridorCues(Transform site, SoundBank sound, Atmosphere air)
        {
            this.sound = sound;
            this.air = air;
            receiver = sound.Source(Parts.Node(site,"Monitor return",new Vector3(5.42f,1.22f,5.84f)),true);
            ward = sound.Source(Parts.Node(site,"Rail noise",new Vector3(-3.3f,.84f,-4.3f)),true);
            pipe = sound.Source(Parts.Node(site,"Feed",new Vector3(.81f,2.57f,6.05f)),true);
            behind = sound.Source(Parts.Node(site,"Echo",new Vector3(-.14f,1.65f,8.85f)),true);
            gate = sound.Source(Parts.Node(site,"Return",new Vector3(14.7f,1.55f,10)),true);
        }

        public void Resume()
        {
            first=relay=last=answered=routed=enteredRoom=found=true;
        }

        public void Tick(Chapter chapter, Vector3 p, bool lit, float dt)
        {
            if (!found && lit && p.z < 0)
            {
                found=true;
                ward.pitch=.79f;
                ward.PlayOneShot(sound.Latch,.66f);
            }
            if (!enteredRoom && p.x>3.12f && p.x<9 && p.z>2 && p.z<8.57f)
            {
                enteredRoom=true;
                receiver.pitch=.73f;
                receiver.PlayOneShot(sound.Breath,.85f);
            }
            if (!routed && chapter.Routed)
            {
                routed=true;
                receiver.pitch=.86f;
                receiver.PlayOneShot(sound.Crackle,.74f);
            }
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
                alternate = p.x>5;
                third = lit ? .62f : .12f;
            }
            if (third > 0 && (third -= dt) <= 0)
            {
                if (alternate) behind.transform.position=new Vector3(7.4f,1.66f,6.5f);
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
