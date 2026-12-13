using UnityEngine;

namespace Holloway
{
    public sealed class SurfaceLibrary
    {
        enum Skin { Concrete, Tile, Slab, Paint, Iron }
        const int N = 512;
        readonly Shader diffuse;
        public readonly Material Wall, Floor, Ceiling, Door, Rust, Trim, Band, Ochre, Bulb, Lens;

        public SurfaceLibrary()
        {
            diffuse = Resources.Load<Shader>("HollowayDiffuse");
            if (!diffuse) throw new System.InvalidOperationException("Mobile shader missing");
            Wall = Bake(Skin.Concrete, new Color(.54f,.54f,.48f));
            Floor = Bake(Skin.Tile, new Color(.37f,.42f,.40f));
            Ceiling = Bake(Skin.Slab, new Color(.36f,.35f,.32f));
            Door = Bake(Skin.Paint, new Color(.24f,.38f,.35f));
            Rust = Bake(Skin.Iron, new Color(.43f,.40f,.33f));
            Trim = Tint(Rust, new Color(.38f,.43f,.46f));
            Band = Tint(Wall, new Color(.42f,.63f,.61f));
            Ochre = Tint(Wall, new Color(1f,.66f,.24f));
            Bulb = Glow(new Color(.95f,.80f,.58f), 1.8f);
            Lens = Glow(new Color(.86f,.94f,1f), 1.2f);
        }

        static Material Tint(Material original, Color tint)
        {
            return new Material(original) { color = tint };
        }

        Material Glow(Color color, float intensity)
        {
            var material = new Material(diffuse) { color = color };
            material.SetColor("_Glow", color * intensity);
            return material;
        }

        static float Grain(int x, int y, int key)
        {
            unchecked
            {
                uint n = (uint)(x * 374761393 + y * 668265263 + key * 1274126177);
                n = (n ^ (n >> 13)) * 1274126177u;
                return ((n ^ (n >> 16)) & 65535) / 65535f;
            }
        }

        // Periodic value noise. Independent vertical frequency for seepage and brush marks.
        static float Noise(float u, float v, int w, int h, int key)
        {
            float x = u*w, y = v*h;
            int i = (int)x, j = (int)y, a = (i+1)%w, b = (j+1)%h;
            float tx = Mathf.SmoothStep(0,1,x-i), ty = Mathf.SmoothStep(0,1,y-j);
            return Mathf.Lerp(Mathf.Lerp(Grain(i,j,key),Grain(a,j,key),tx),
                Mathf.Lerp(Grain(i,b,key),Grain(a,b,key),tx),ty);
        }

        static Texture2D Map(Color32[] data, string label)
        {
            var t = new Texture2D(N,N,TextureFormat.RGBA32,true,false)
            {
                name = label, wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear, anisoLevel = 1
            };
            t.SetPixels32(data);
            t.Apply(true,true);
            return t;
        }

        Material Bake(Skin kind, Color paint)
        {
            var albedo = new Color32[N*N];
            int key = 13 + 41*(int)kind;
            for (int y=0; y<N; ++y)
            for (int x=0; x<N; ++x)
            {
                int k = x + y*N;
                float u = x/(float)N, v = y/(float)N;
                float grit = Grain(x,y,key);
                float damp = Noise(u,v,5,5,key);
                float veins = Noise(u,v,57,8,key+1);
                float pores = Noise(u,v,91,91,key+2);
                float damage = .43f*damp + .28f*Noise(u,v,18,18,key+3) + .19f*pores + .1f*grit;
                float chip = Mathf.SmoothStep(0,1,(damage-.665f)*15);
                float h = .23f*pores + .08f*grit;
                Color color = paint;
                if (kind == Skin.Tile)
                {
                    int edge = Mathf.Min(Mathf.Min(x%64,63-x%64), Mathf.Min(y%64,63-y%64));
                    float seam = Mathf.SmoothStep(0,1,(edge+pores*.6f)/2.2f);
                    color *= (.94f + .12f*Grain(x/64,y/64,key)) * (.27f+.73f*seam);
                    h = h*.21f + seam*.72f - .065f*chip;
                }
                else if (kind == Skin.Iron || kind == Skin.Paint)
                {
                    bool iron = kind == Skin.Iron;
                    float rust = iron ? Mathf.SmoothStep(0,1,(damage-.49f)*11) : chip;
                    color = Color.Lerp(paint,new Color(.36f,.17f,.075f),rust);
                    float scratch = veins > .87f && pores > .52f ? 1f : 0;
                    color *= .86f+.22f*veins+.32f*scratch;
                    h = h*(.26f+rust) - .32f*rust - .1f*scratch;
                }
                else
                {
                    float stain = Mathf.Clamp01((veins-.46f)*damp*2);
                    color = Color.Lerp(paint,new Color(.29f,.265f,.235f),chip*.64f) * (1-.21f*stain);
                    h += .09f*veins - .4f*chip;
                    if (kind == Skin.Slab && (x%256<3 || y%256<3)) { h -= .32f; color *= .56f; }
                }
                color *= .735f+.124f*damp+.15f*pores+.14f*grit+.19f*h;
                color.a = 1;
                albedo[k] = color;
            }
            return new Material(diffuse) { name = kind.ToString(), mainTexture = Map(albedo,kind.ToString()) };
        }
    }
}
