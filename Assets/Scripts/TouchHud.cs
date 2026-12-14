using UnityEngine;

namespace Holloway
{
    // Touch hit-testing lives in TouchControls. IMGUI only blits small, cached icons on repaint.
    public sealed class TouchHud
    {
        enum Icon { Dot, Use, Lamp, Run, Low, Resume, Quit, Pause, Pocket }
        readonly Texture2D[] icons = new Texture2D[9];
        float emphasis;

        public TouchHud()
        {
            for (int i=0;i<icons.Length;i++) icons[i] = DrawIcon((Icon)i);
        }

        public void Tick(bool active, float dt)
        {
            emphasis = Mathf.MoveTowards(emphasis,active?1:0,dt*8);
        }

        public void Draw(TouchControls c, bool paused, bool showUse, bool owned, bool lit, bool stowed, bool cable)
        {
            Color before = GUI.color;
            float r = c.Radius;
            if (paused)
            {
                GUI.color = new Color(.01f,.018f,.023f,.83f);
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
                Blit(Icon.Pause,(c.ResumeAt+c.QuitAt)*.5f+Vector2.up*r*3,r*.74f,false);
                Blit(Icon.Resume,c.ResumeAt,r,true);
                Blit(Icon.Quit,c.QuitAt,r,false);
            }
            else
            {
                if (c.Dragging)
                {
                    Blit(Icon.Dot,c.Origin,c.Reach,false,.15f);
                    Blit(Icon.Dot,c.Thumb,.53f*r,true,.61f);
                }
                Blit(Icon.Dot,new Vector2(Screen.width,Screen.height)*.5f,r*(.038f+.046f*emphasis),showUse);
                if (showUse) Blit(Icon.Use,c.UseAt,r,true);
                if (owned)
                {
                    Blit(Icon.Pocket,c.PocketAt,r,stowed && !cable);
                    if (!cable) Blit(Icon.Lamp,c.TorchAt,r,lit);
                }
                Blit(Icon.Run,c.RunAt,r,c.Run);
                Blit(Icon.Low,c.LowAt,r,c.Low);
            }
            GUI.color = before;
        }

        void Blit(Icon id, Vector2 center, float radius, bool active, float opacity=1)
        {
            GUI.color = active ? new Color(1,.82f,.51f,.94f*opacity) : new Color(.92f,.96f,1,.61f*opacity);
            GUI.DrawTexture(new Rect(center.x-radius,Screen.height-center.y-radius,2*radius,2*radius),icons[(int)id]);
        }

        static Vector4 L(float x1,float y1,float x2,float y2) => new Vector4(x1,y1,x2,y2);

        static Vector4[] Strokes(Icon id)
        {
            switch (id)
            {
                case Icon.Use: return new[]{L(36,21,23,40),L(23,40,24,46),L(24,46,35,41),L(35,41,35,70),
                    L(35,70,41,70),L(41,70,42,49),L(43,49,51,55),L(51,55,69,49),L(69,49,64,27),L(64,27,57,21),L(57,21,36,21)};
                case Icon.Pocket: return new[]{L(28,53,28,31),L(28,31,48,21),L(48,21,68,31),L(68,31,68,53),
                    L(28,53,36,53),L(60,53,68,53),L(48,74,48,42),L(37,53,48,42),L(59,53,48,42)};
                case Icon.Lamp: return new[]{L(41,21,55,21),L(41,21,41,45),L(55,21,55,45),L(41,45,33,55),L(55,45,63,55),
                    L(33,55,33,61),L(63,55,63,61),L(33,61,63,61),L(48,69,48,77),L(34,68,30,74),L(62,68,66,74)};
                case Icon.Run: return new[]{L(53,70,55,69),L(49,59,39,43),L(38,43,55,36),L(55,36,60,21),L(40,43,30,30),
                    L(30,30,18,30),L(32,51,38,60),L(38,60,49,59),L(49,59,58,49),L(58,49,71,52)};
                case Icon.Low: return new[]{L(58,61,60,60),L(53,51,34,38),L(34,38,55,37),L(55,37,47,24),L(47,24,29,24),
                    L(53,51,61,42),L(61,42,72,44),L(26,73,69,73)};
                case Icon.Resume: return new[]{L(36,25,36,71),L(36,71,69,48),L(69,48,36,25)};
                case Icon.Quit: return new[]{L(31,31,65,65),L(31,65,65,31)};
                case Icon.Pause: return new[]{L(39,31,39,65),L(57,31,57,65)};
                default: return new Vector4[0];
            }
        }

        static Texture2D DrawIcon(Icon id)
        {
            const int n = 96;
            var tex = new Texture2D(n,n,TextureFormat.RGBA32,false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[n*n];
            var lines = Strokes(id);
            for (int y=0;y<n;y++)
            for (int x=0;x<n;x++)
            {
                Vector2 p = new Vector2(x+.5f,y+.5f);
                float r = Vector2.Distance(p,new Vector2(48,48));
                float ink = id == Icon.Dot ? 1 : .62f*Mathf.Clamp01(2-Mathf.Abs(r-45));
                foreach (var line in lines)
                {
                    var a = new Vector2(line.x,line.y);
                    var v = new Vector2(line.z,line.w)-a;
                    float t = Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude);
                    float dist = (p-a-v*t).magnitude;
                    ink = Mathf.Max(ink,Mathf.Clamp01((v.sqrMagnitude<10 ? 6 : 2.7f)-dist));
                }
                pixels[x+n*y] = new Color(ink,ink,ink,Mathf.Clamp01(47-r)*(.27f+.73f*ink));
            }
            tex.SetPixels32(pixels);
            tex.Apply(false,true);
            return tex;
        }
    }
}
