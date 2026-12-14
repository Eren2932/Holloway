using UnityEngine;

namespace Holloway
{
    public sealed class SurfaceLibrary
    {
        public readonly Material Wall, Floor, Ceiling, Door, Rust, Trim, Band, Ochre, Bulb, Lens;
        public readonly Material Wood, Canvas, WardDoor, Bulkhead, Tile, Hall, Rubber, Tread, Paper, Brine, Wash;
        public static readonly string[] Maps = {
            "Lime", "Floor", "Slab", "Enamel", "Steel", "Oak", "Cotton", "Ward", "Lock", "Trim",
            "Dado", "Ochre", "Bulb", "Lens", "Tile", "Hall", "Rubber", "Tread", "Paper", "Brine", "Wash"
        };
        public SurfaceLibrary()
        {
            Wall = Map("Lime"); Floor = Map("Floor"); Ceiling = Map("Slab");
            Door = Map("Enamel"); Rust = Map("Steel"); Wood = Map("Oak"); Canvas = Map("Cotton");
            WardDoor = Map("Ward"); Bulkhead = Map("Lock"); Trim = Map("Trim"); Band = Map("Dado");
            Ochre = Map("Ochre"); Bulb = Map("Bulb"); Lens = Map("Lens"); Tile = Map("Tile");
            Hall = Map("Hall"); Rubber = Map("Rubber"); Tread = Map("Tread");
            Paper = Map("Paper"); Brine = Map("Brine"); Wash = Map("Wash");
        }
        static Material Map(string key)
        {
            var mat = Resources.Load<Material>("Finishes/"+key);
            if (!mat || !mat.shader || !mat.shader.isSupported)
                throw new System.InvalidOperationException("Holloway: missing or unsupported URP finish "+key);
            return mat;
        }
        public Material Print(Texture2D ink)
        {
            var copy = new Material(Paper) { name = ink.name };
            copy.SetTexture("_BaseMap",ink);
            copy.SetTexture("_EmissionMap",ink); // keep ink legible, never add flat white over lettering
            return copy;
        }
        public static Texture2D Image(string path)
        {
            var image = Resources.Load<Texture2D>(path);
            if (!image) throw new System.InvalidOperationException("Holloway: missing image "+path);
            return image;
        }
    }

    // Only call on per-instance copies, never change the shared Resources assets in Play Mode.
    static class SurfaceLight
    {
        static readonly int Emission = Shader.PropertyToID("_EmissionColor");
        public static void Emit(this Material instance, Color linear)
        {
            if (!instance.IsKeywordEnabled("_EMISSION")) instance.EnableKeyword("_EMISSION");
            instance.SetColor(Emission,linear);
        }
    }
}
