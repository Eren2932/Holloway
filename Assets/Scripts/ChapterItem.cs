using UnityEngine;

namespace Holloway
{
    public sealed class ChapterItem : Interactable
    {
        public Item Kind { get; private set; }
        public override string Prompt => Chapter.Titles[(int)Kind];
        Chapter chapter;
        AudioSource source;
        AudioClip effect;
        BoxCollider target;
        Transform lever;
        Material lamp;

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
            item.effect = lever ? sound.Latch : kind == Item.Dispatch ? sound.Click : sound.Paper;
            return item;
        }

        public override void Use()
        {
            if (chapter.Reading || !target.enabled) return;
            chapter.Use(Kind);
            if (Kind == Item.Breaker || Kind == Item.Line)
            {
                target.enabled = false;
                lever.localRotation = Quaternion.Euler(-38,0,0);
                lamp.SetColor("_Glow",new Color(.11f,.84f,.49f));
            }
            source.PlayOneShot(effect,lever ? .77f : .42f);
        }
    }
}
