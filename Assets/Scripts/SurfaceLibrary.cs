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
            Wood = Map("Oak");
            Canvas = Map("Cotton");
            WardDoor = Map("Ward");
            Bulkhead = Map("Lock");

            // Specular strength is separate from albedo. Broad wet-film highlights on deck plates.
            Rust.SetFloat("_Glint",.33f);
            Floor.SetFloat("_Glint",.21f);
            Door.SetFloat("_Glint",.18f);
            Wood.SetFloat("_Glint",.067f);
            Bulkhead.SetFloat("_Glint",.24f);
            Wall.color = Grey(.70f);
            Floor.color = Grey(.84f);
            Ceiling.color = Grey(.58f);
            Door.color = Bulkhead.color = Grey(.71f);
            Rust.color = Grey(.51f);
            Wood.color = Grey(.84f);
            Canvas.color = Grey(.74f);
            WardDoor.color = Grey(.72f);
            Trim = new Material(Rust) { name="Trim", color=Rust.color*new Color(.38f,.43f,.46f) };
            Band = new Material(Wall) { name="Dado", color=Wall.color*new Color(.42f,.63f,.61f) };
            Ochre = new Material(Wall) { name="Ochre", color=Wall.color*new Color(1f,.66f,.24f) };
            Bulb = Glow(new Color(.95f,.80f,.58f), 1.8f);
            Lens = Glow(new Color(.86f,.94f,1f), 1.2f);
        }

        static Color Grey(float level) => new Color(level,level,level);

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
