using UnityEngine;

namespace Holloway
{
    public sealed class SurfaceLibrary
    {
        readonly Shader diffuse;
        public readonly Material Wall, Floor, Ceiling, Door, Rust, Trim, Band, Ochre, Bulb, Lens;
        public readonly Material Wood, Canvas, WardDoor, Bulkhead;
        public static readonly string[] Maps = { "Lime", "Floor", "Slab", "Enamel", "Steel", "Oak", "Cotton", "Ward", "Lock" };

        public SurfaceLibrary()
        {
            diffuse = Resources.Load<Shader>("HollowayDiffuse");
            if (!diffuse) throw new System.InvalidOperationException("Mobile shader missing");
            Wall = Map("Lime");
            Floor = Map("Floor");
            Ceiling = Map("Slab");
            Door = Map("Enamel");
            Rust = Map("Steel");
            Trim = new Material(Rust) { name="Trim", color=new Color(.43f,.51f,.56f) };
            Band = new Material(Wall) { name="Dado", color=new Color(.43f,.68f,.68f) };
            Ochre = new Material(Wall) { name="Ochre", color=new Color(1.31f,.89f,.33f) };
            Wood = Map("Oak");
            Canvas = Map("Cotton");
            WardDoor = Map("Ward");
            Bulkhead = Map("Lock");
            Bulb = Glow(new Color(.95f,.80f,.58f), 1.8f);
            Lens = Glow(new Color(.86f,.94f,1f), 1.2f);
        }

        Material Map(string key)
        {
            var tex = Resources.Load<Texture2D>("Surfaces/"+key);
            if (!tex) throw new System.InvalidOperationException("Missing surface: "+key);
            return new Material(diffuse) { name=key, mainTexture=tex };
        }

        Material Glow(Color color, float intensity)
        {
            var material = new Material(diffuse) { color = color };
            material.SetColor("_Glow", color * intensity);
            return material;
        }
    }
}
