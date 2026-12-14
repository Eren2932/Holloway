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
            for (int i=0;i<icons.Length;i++) icons[i] = SurfaceLibrary.Image("HUD/"+(Icon)i);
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
                // Replace every pixel, including the unsafe area. No tint or previous HUD in Linear.
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.blackTexture,ScaleMode.StretchToFill,false);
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
    }
}
