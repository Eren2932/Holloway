using UnityEngine;

namespace Holloway
{
    // Reuse the actual sheet texture; no second camera, RenderTexture or blur passes.
    public sealed class PaperReader
    {
        readonly Chapter state;
        Texture sheet;
        bool returning;
        float progress;
        public float Fade => Mathf.SmoothStep(0,1,progress);

        public PaperReader(Chapter state) { this.state = state; }

        public void Begin(Interactable target)
        {
            sheet = state.Page==(int)Item.Dispatch ? null : target.GetComponent<MeshRenderer>().sharedMaterial.mainTexture;
            progress = 0;
            returning = false;
        }

        public void Close() { returning = true; }

        public void Tick(float dt)
        {
            progress = Mathf.MoveTowards(progress,returning ? 0 : 1,dt/(returning ? .19f : .28f));
            if (returning && progress<=0)
            {
                sheet = null;
                state.Close();
            }
        }

        public void Draw(Rect area)
        {
            var previous = GUI.color;
            float a = Fade;
            GUI.color = new Color(.016f,.028f,.034f,.76f*a);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            if (sheet)
            {
                float h = Mathf.Min(area.height*.76f,area.width*.53f)*(.92f+.08f*a);
                var bounds = new Rect(area.x+area.width*.268f-h*.375f,area.center.y-h*.5f+(1-a)*h*.14f,h*.75f,h);
                GUI.color = new Color(.95f,.96f,.93f,a);
                GUI.DrawTexture(bounds,sheet);
            }
            GUI.color = previous;
        }
    }
}
