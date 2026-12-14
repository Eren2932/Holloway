using UnityEngine;

namespace Holloway
{
    public sealed class StationTarget : Interactable
    {
        PassageWorld world;
        public Target Kind { get; private set; }
        public override string Prompt => world.Prompt(Kind);
        public override void Use() => world.Use(Kind);
        public void Init(PassageWorld model,Target kind,Vector3 size)
        {
            world=model; Kind=kind;
            var box=gameObject.AddComponent<BoxCollider>();
            box.size=size; box.isTrigger=true;
        }
    }
}
