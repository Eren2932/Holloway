using UnityEngine;

namespace Holloway
{
    public sealed class ChapterHud
    {
        const float End = 15.6f;
        static readonly string[] Lines = {
            "Что за гул?.. Я на полу?",
            "«Нур». Закрытое крыло. Как я сюда попал?",
            "Помню, Миша крикнул: «Не отвечай!» А потом…",
            "Свет опять гаснет. Где мой фонарик?"
        };
        static readonly float[] Cuts = { .72f, 3.69f, 7.5f, 11.97f, End };
        readonly Font face = Resources.Load<Font>("ChapterFont");
        readonly Chapter state;
        static readonly Color Gold = new Color(1,.766f,.414f);
        static readonly Color White = new Color(.964f,.947f,.89f);
        static readonly Color Dark = new Color(.028f,.052f,.06f,.87f);
        GUIStyle label;
        readonly GUIContent content = new GUIContent();
        Rect safe, skip, card, close;
        float u, elapsed, rise, taskFade;
        bool skipping;
        public bool Intro => elapsed < End;

        public ChapterHud(Chapter chapter) { state = chapter; }

        void Layout()
        {
            var r = Screen.safeArea;
            if (r.width < 1 || r.height < 1) r = new Rect(0,0,Screen.width,Screen.height);
            safe = new Rect(r.x,Screen.height-r.yMax,r.width,r.height);
            u = Mathf.Min(safe.height/720f,safe.width/960f);
            float w = Mathf.Min(safe.width-56*u,960*u);
            card = new Rect(safe.center.x-w*.5f,safe.center.y-308*u,w,616*u);
            close = new Rect(card.xMax-255*u,card.yMax-102*u,211*u,76*u);
            skip = new Rect(safe.xMax-248*u,safe.y+19*u,222*u,76*u);
        }

        static bool Tapped(Rect rect)
        {
            for (int i=0;i<Input.touchCount;i++)
            {
                var t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began && rect.Contains(new Vector2(t.position.x,Screen.height-t.position.y))) return true;
            }
            return false;
        }

        public void Tick(CameraRig rig, float dt)
        {
            Layout();
            if (!Intro)
            {
                if (state.Reading && Tapped(close)) state.Close();
                taskFade = Mathf.Min(1,taskFade+dt*3);
                return;
            }
            if (Tapped(skip)) skipping = true;
            if (skipping)
            {
                rise = Mathf.MoveTowards(rise,1,dt*2.5f);
                elapsed = rise >= 1 ? End : Mathf.Min(End,elapsed+dt*4);
            }
            else
            {
                elapsed += dt;
                rise = Mathf.InverseLerp(9.35f,11.87f,elapsed);
            }
            rig.Wake(rise);
        }

        void Fill(Rect r, Color tint, float opacity = 1)
        {
            tint.a *= opacity;
            GUI.color = tint;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
        }

        void Text(Rect rect, string value, float size, Color tint, bool center = false, float alpha = 1)
        {
            if (label == null)
            {
                label = new GUIStyle { font = face, wordWrap = true, richText = false, clipping = TextClipping.Clip };
                label.normal.textColor = Color.white;
            }
            label.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            content.text = value;
            label.fontSize = Mathf.Max(1,Mathf.RoundToInt(size*u));
            while (label.fontSize > 16*u && label.CalcHeight(content,rect.width)>rect.height) label.fontSize--;
            tint.a *= alpha;
            GUI.color = tint;
            GUI.Label(rect,content,label);
        }

        void Caption(string line, float opacity, bool intro)
        {
            float buttonRadius = Mathf.Min(safe.height*.069f,safe.width*.054f);
            float w = intro ? Mathf.Min(1020*u,safe.width*.93f) :
                Mathf.Min(720*u,safe.width-11*buttonRadius);
            float h = (intro ? 122 : 106)*u;
            var box = new Rect(safe.center.x-w*.5f,safe.yMax-h-39*u,w,h);
            Fill(box,Dark,opacity);
            Fill(new Rect(box.x,box.y,4*u,box.height),Gold,opacity);
            Text(new Rect(box.x+17*u,box.y,box.width-34*u,h),line,intro ? 36 : 27,White,true,opacity);
        }

        void IntroOverlay()
        {
            Fill(new Rect(0,0,Screen.width,Screen.height),Color.black,1-Mathf.SmoothStep(0,1,elapsed/2.35f));
            if (skipping) return;
            Fill(skip,Dark,.82f);
            Text(skip,"Пропустить",26,Gold,true);
            for (int i=0;i<Lines.Length;i++)
            {
                float fade = Mathf.Min(elapsed-Cuts[i],Cuts[i+1]-elapsed);
                if (fade>0) Caption(Lines[i],Mathf.SmoothStep(0,1,fade/.36f),true);
            }
        }

        void Paper()
        {
            Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,.012f,.019f,.78f));
            Fill(card,new Color(.065f,.098f,.103f,.99f));
            Fill(new Rect(card.x,card.y,card.width,6*u),Gold);
            float x = card.x+44*u, y = card.y, w = card.width-88*u;
            Text(new Rect(x,y+25*u,w,44*u),"НУР     /     КРЫЛО Б     /     НОЧНАЯ СМЕНА",21,Gold);
            Text(new Rect(x,y+76*u,w,68*u),Chapter.Titles[state.Page],37,White);
            Fill(new Rect(x,y+155*u,w,1.5f*u),Gold,.48f);
            Text(new Rect(x,y+169*u,w,319*u),Chapter.Pages[state.Page],30,White);
            Fill(close,Gold);
            Text(close,"Закрыть",28,new Color(.054f,.083f,.084f),true);
        }

        public void Draw(Interactable focus, bool owned)
        {
            Layout();
            Color saved = GUI.color;
            if (Intro) IntroOverlay();
            else if (state.Reading) Paper();
            else
            {
                float w = Mathf.Min(612*u,safe.width*.54f);
                var task = new Rect(safe.x+22*u,safe.y+20*u,w,76*u);
                Fill(task,Dark,.86f*taskFade);
                Fill(new Rect(task.x,task.y,4*u,task.height),Gold,taskFade);
                Text(new Rect(task.x+22*u,task.y,w-36*u,task.height),state.Objective(owned),26,Gold,false,taskFade);
                if (focus != null)
                {
                    var hint = new Rect(Screen.width*.5f-195*u,Screen.height*.5f+31*u,390*u,59*u);
                    Fill(hint,Dark,.82f);
                    Text(hint,focus.Prompt,24,White,true);
                }
                if (state.Remaining>0) Caption(state.Notice,Mathf.Clamp01(state.Remaining*4),false);
            }
            GUI.color = saved;
        }
    }
}
