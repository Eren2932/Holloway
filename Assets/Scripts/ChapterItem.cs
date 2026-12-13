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
            item.effect = kind == Item.Breaker ? sound.Latch : sound.Click;
            return item;
        }

        public override void Use()
        {
            if (chapter.Reading || !target.enabled) return;
            chapter.Use(Kind);
            if (Kind == Item.Key)
            {
                target.enabled = false;
                foreach (var surface in GetComponentsInChildren<Renderer>()) surface.enabled = false;
            }
            else if (Kind == Item.Breaker)
            {
                target.enabled = false;
                lever.localRotation = Quaternion.Euler(-38,0,0);
                lamp.SetColor("_Glow",new Color(.11f,.84f,.49f));
            }
            source.PlayOneShot(effect,Kind == Item.Breaker ? .77f : .29f);
        }
    }
}
