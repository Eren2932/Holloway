using UnityEngine;

namespace Holloway
{
    public sealed class ChapterItem : Interactable
    {
        public Item Kind { get; private set; }
        public override string Prompt => Kind==Item.Dispatch ? chapter.Next.LogPrompt : Chapter.Titles[(int)Kind];
        Chapter chapter;
        AudioSource source;
        AudioClip effect;
        BoxCollider target;
        Transform lever;
        Material lamp;
        internal PushKey PlaybackKey;
        bool switching;
        float logDelay;
        float travel;
        Quaternion initial;

        void Update()
        {
            if (!switching || chapter.Reading) return;
            travel = Mathf.Min(1,travel+Time.deltaTime*3.7f);
            lever.localRotation = Quaternion.Slerp(initial,Quaternion.Euler(-28,0,0),Mathf.SmoothStep(0,1,travel));
            if (travel>=1) switching=false;
        }

        public static ChapterItem Bind(Transform node, Chapter state, Item kind, Vector3 size,
            SoundBank sound, Transform lever = null, Material lamp = null)
        {
            var item = node.gameObject.AddComponent<ChapterItem>();
            item.Kind = kind;
            item.chapter = state;
            item.lever = lever;
            item.lamp = lamp;
            item.target = node.gameObject.AddComponent<BoxCollider>();
            item.target.size = size;
            item.target.isTrigger = true; // sight only: no physics lip on the desk or panel
            item.source = sound.Source(node,true);
            item.effect = (kind == Item.Key || lever!=null) ? sound.Latch :
                kind == Item.Dispatch ? sound.Click : sound.Paper;
            return item;
        }

        public void RestoreUsed()
        {
            if (Kind!=Item.Key && Kind!=Item.Breaker && Kind!=Item.Line) return;
            target.enabled=false;
            if (lever)
            {
                lever.localRotation=Quaternion.Euler(-28,0,0);
                lamp.Emit(new Color(.082f,1.84f,.61f));
            }
            else foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled=false;
        }

        public override void Use()
        {
            if (chapter.Reading || !target.enabled) return;
            if (Kind==Item.Dispatch)
            {
                if (Time.time<logDelay) return;
                logDelay=Time.time+.48f;
                if (PlaybackKey) PlaybackKey.Tap();
            }
            if (Kind==Item.Dispatch && chapter.Next.LogAction)
            {
                chapter.Next.UseLog();
                return;
            }
            chapter.Use(Kind);
            if (Kind == Item.Key)
            {
                target.enabled = false;
                foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
            }
            else if (Kind == Item.Breaker || Kind == Item.Line)
            {
                target.enabled = false;
                initial = lever.localRotation;
                switching = true;
                lamp.Emit(new Color(.082f,1.84f,.61f));
            }
            source.PlayOneShot(effect,lever ? .77f : .42f);
        }
    }
}
