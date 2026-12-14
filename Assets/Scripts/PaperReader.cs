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
        public float Fade => Mathf.SmoothStep(0,1,(progress-.27f)/.73f);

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
            progress = Mathf.MoveTowards(progress,returning ? 0 : 1,dt/(returning ? .27f : .43f));
            if (returning && progress<=0)
            {
                sheet = null;
                state.Close();
            }
        }

        public void Draw(Rect area)
        {
            var previous = GUI.color;
            // The paper settles before the transcript comes in, without a capture camera.
            float a = Mathf.SmoothStep(0,1,progress);
            GUI.color = new Color(.016f,.028f,.034f,.76f*a);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            if (sheet)
            {
                float h = Mathf.Min(area.height*.656f,area.width*.444f)/(.918f+.082f*a);
                var bounds = new Rect(area.x+area.width*.315f-h*.375f,area.center.y-h*.5f,h*.75f,h);
                GUI.color = new Color(.95f,.96f,.93f,a);
                GUI.DrawTexture(bounds,sheet);
            }
            GUI.color = previous;
        }
    }
}
