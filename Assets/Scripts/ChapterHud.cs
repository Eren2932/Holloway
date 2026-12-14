using UnityEngine;

namespace Holloway
{
    public sealed class ChapterHud
    {
        const float End = 15.2f;
        static readonly string[] Lines = {
            "Холодно… Почему я на полу?",
            "Лазарет. Аои притащила меня сюда?",
            "Она просила не отвечать на стук.",
            "Карман пуст. Куда делся фонарь?"
        };
        static readonly float[] Cuts = { .85f, 4.02f, 7.57f, 11.8f, End };
        readonly Font face = Resources.Load<Font>("ChapterFont");
        readonly Chapter state;
        readonly PaperReader reader;
        static readonly Color Gold = new Color(.91f,.766f,.53f);
        static readonly Color White = new Color(.964f,.957f,.93f);
        GUIStyle label;
        readonly GUIContent content = new GUIContent();
        readonly Texture2D shade;
        readonly Font readingFace = Resources.Load<Font>("ReadingFont");
        readonly Texture2D leaf, dismiss;
        GUIStyle prose;
        Rect safe, skip, close, panel;
        string[] typeset;
        float u, elapsed, skipTime, taskAge, noticeAge, search;
        string task, notice;
        bool skipping, hinted;
        public bool Intro => elapsed < End;
        public string WakeLine
        {
            get
            {
                if (skipping || !Intro) return null;
                for (int i=0;i<Lines.Length;i++) if (elapsed>=Cuts[i] && elapsed<Cuts[i+1]) return Lines[i];
                return null;
            }
        }

        public ChapterHud(Chapter chapter, PaperReader reader)
        {
            state=chapter;
            this.reader=reader;
            leaf=Icon(false);
            dismiss=Icon(true);
            typeset=new string[Chapter.Pages.Length];
            for (int i=0; i<typeset.Length; i++) typeset[i]=Chapter.Pages[i];
            Accent(Item.Memo,"за ширмой, под красной лампой");
            Accent(Item.Evacuation,"Ключ оставляю рядом с приказом");
            Accent(Item.Warning,"позвонил Куросава");
            Accent(Item.Dispatch,"Вызов с уровня -2");
            shade=new Texture2D(64,32,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp };
            for (int y=0;y<32;y++) for (int x=0;x<64;x++)
            {
                float a=Mathf.Sin(x*Mathf.PI/63)*Mathf.Sin(y*Mathf.PI/31);
                shade.SetPixel(x,y,new Color(0,0,0,Mathf.Clamp01(a*1.6f)));
            }
            shade.Apply(false,true);
        }

        public void Resume(CameraRig rig)
        {
            elapsed=End;
            rig.Wake(End);
        }

        void Layout()
        {
            var r=Screen.safeArea;
            if (r.width<1 || r.height<1) r=new Rect(0,0,Screen.width,Screen.height);
            safe=new Rect(r.x,Screen.height-r.yMax,r.width,r.height);
            u=Mathf.Min(safe.height/720f,safe.width/960f);
            float width=Mathf.Min(.438f*safe.width,610*u);
            float margin=Mathf.Max(25*u,(safe.width*.462f-width)*.56f);
            panel=new Rect(safe.xMax-margin-width,safe.center.y-267*u,width,534*u);
            if (state.Page==(int)Item.Dispatch) panel.center=safe.center;
            close=new Rect(panel.xMax-72*u,panel.y-12*u,84*u,84*u);
            skip=new Rect(safe.xMax-231*u,safe.y+15*u,211*u,79*u);
        }

        static bool Tapped(Rect rect)
        {
            for (int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                if (t.phase==TouchPhase.Began && rect.Contains(new Vector2(t.position.x,Screen.height-t.position.y))) return true;
            }
            return false;
        }

        public void Tick(CameraRig rig, float dt, bool owned)
        {
            Layout();
            if (Intro)
            {
                if (Tapped(skip) || Input.GetKeyDown(KeyCode.Space)) skipping=true;
                if (skipping)
                {
                    skipTime+=dt;
                    if (skipTime>=.21f) rig.Wake(End);
                    if (skipTime>=.46f) elapsed=End;
                }
                else
                {
                    elapsed+=dt;
                    rig.Wake(elapsed);
                }
                return;
            }
            if (state.Reading)
            {
                if (Tapped(close) || Input.GetKeyDown(KeyCode.E)) reader.Close();
                reader.Tick(dt);
                return;
            }
            if (!owned && !state.Entered && !hinted && (search+=dt)>14)
            {
                hinted=true;
                state.Tell("За ширмой что-то светится красным…",3);
            }
            string next=state.Objective(owned);
            if (next!=task) { task=next; taskAge=0; }
            taskAge+=dt;
            if (state.Remaining<=0) { notice=null; noticeAge=0; }
            else if (notice!=state.Notice) { notice=state.Notice; noticeAge=0; }
            else noticeAge+=dt;
        }

        void Gradient(Rect r, float alpha)
        {
            GUI.color=new Color(1,1,1,alpha);
            GUI.DrawTexture(r,shade);
        }

        void Text(Rect rect, string value, float size, Color tint, float alpha, TextAnchor align=TextAnchor.MiddleCenter)
        {
            if (label==null)
            {
                label=new GUIStyle { font=face, wordWrap=true, richText=false, clipping=TextClipping.Clip };
                label.normal.textColor=Color.white;
            }
            label.alignment=align;
            content.text=value;
            label.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*u));
            while (label.fontSize>16*u && label.CalcHeight(content,rect.width)>rect.height) label.fontSize--;
            GUI.color=new Color(0,0,0,.94f*alpha);
            var shadow=rect;
            shadow.y+=Mathf.Max(1,1.85f*u);
            GUI.Label(shadow,content,label);
            tint.a*=alpha;
            GUI.color=tint;
            GUI.Label(rect,content,label);
        }

        void Caption(string line, float fade, bool intro, string speaker="Вы")
        {
            float w=Mathf.Min(790*u,safe.width*(intro ? .9f : .59f));
            float y=safe.yMax-119*u+(1-fade)*5*u;
            var r=new Rect(safe.center.x-.5f*w,y,w,80*u);
            Gradient(new Rect(r.x-w*.12f,y-45*u,1.24f*w,153*u),.59f*fade);
            Text(new Rect(r.x,y-18*u,w,33*u),speaker,18,Gold,fade);
            Text(r,line,25,White,fade);
        }

        void IntroOverlay()
        {
            float dark=1-Mathf.SmoothStep(0,1,elapsed/2.17f);
            dark=Mathf.Max(dark,.89f*Mathf.SmoothStep(0,1,1-Mathf.Abs(elapsed-2.46f)/.32f));
            dark=Mathf.Max(dark,.53f*Mathf.SmoothStep(0,1,1-Mathf.Abs(elapsed-8.54f)/.25f));
            if (skipping) dark=Mathf.Max(skipTime<.21f ? dark : 0,Mathf.SmoothStep(0,1,1-Mathf.Abs(skipTime-.21f)/.25f));
            GUI.color=new Color(0,0,0,dark);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            if (skipping) return;
            Text(skip,"Пропустить",21,White,.79f);
            for (int i=0;i<Lines.Length;i++)
            {
                float fade=Mathf.Min(elapsed-Cuts[i],Cuts[i+1]-elapsed);
                if (fade>0) Caption(Lines[i],Mathf.SmoothStep(0,1,fade/.33f),true);
            }
        }

        void Accent(Item item, string key)
        {
            int i=(int)item;
            typeset[i]=typeset[i].Replace(key,"<color=#E2D29D>"+key+"</color>");
        }

        // Compact line icons, independent of the Android system font.
        static Texture2D Icon(bool cross)
        {
            var tex=new Texture2D(64,64,TextureFormat.RGBA32,true) { wrapMode=TextureWrapMode.Clamp };
            for (int y=0;y<64;y++) for (int x=0;x<64;x++)
            {
                bool mark;
                if (cross) mark=x>=11 && x<=52 && y>=11 && y<=52 &&
                    (Mathf.Abs(x-y)<=2 || Mathf.Abs(x+y-63)<=2);
                else
                {
                    bool sheet=x>=13 && x<=51 && y>=6 && y<=57 && x+y<=95;
                    bool edge=x<=15 || x>=49 || y<=8 || y>=55 || x+y>=92;
                    bool corner=(x>=36 && x<=38 && y>=42) || (x>=36 && y>=42 && y<=44);
                    bool lines=x>=22 && ((x<=42 && y>=30 && y<=32) || (x<=36 && y>=21 && y<=23));
                    mark=sheet && (edge || corner || lines);
                }
                tex.SetPixel(x,y,new Color(1,1,1,mark ? 1 : 0));
            }
            tex.Apply(true,true);
            return tex;
        }

        static void Paint(Rect area, Color colour, float alpha, Texture texture=null)
        {
            colour.a*=alpha;
            GUI.color=colour;
            GUI.DrawTexture(area,texture ? texture : Texture2D.whiteTexture);
        }

        void Transcript()
        {
            float a=reader.Fade;
            if (a<=0) return;
            if (prose==null)
            {
                prose=new GUIStyle { font=readingFace ? readingFace : face, richText=true,
                    alignment=TextAnchor.UpperLeft, wordWrap=true, clipping=TextClipping.Clip };
                prose.normal.textColor=Color.white;
            }
            var r=panel;
            float px=Mathf.Max(1,Mathf.Round(u));
            float inset=Mathf.Min(52*u,r.width*.092f);
            Color silver=new Color(.86f,.904f,.923f);
            Paint(r,new Color(.029f,.045f,.061f),.42f*a);
            Paint(new Rect(r.x,r.y,r.width,px),silver,.24f*a);
            Paint(new Rect(r.x,r.yMax-px,r.width,px),silver,.15f*a);
            Paint(new Rect(r.x,r.y,px,r.height),silver,.21f*a);
            Paint(new Rect(r.xMax-px,r.y,px,r.height),silver,.16f*a);
            Paint(new Rect(close.center.x-12*u,close.center.y-12*u,24*u,24*u),silver,.8f*a,dismiss);
            Paint(new Rect(r.center.x-17*u,r.y+44*u,34*u,34*u),silver,.9f*a,leaf);
            int page=state.Page;
            Text(new Rect(r.x+inset,r.y+85*u,r.width-2*inset,45*u),Chapter.Titles[page],24,White,a);
            Paint(new Rect(r.x+inset,r.y+148*u,r.width-2*inset,px),silver,.23f*a);
            var body=new Rect(r.x+inset,r.y+(181+7*(1-a))*u,r.width-2*inset,319*u);
            content.text=typeset[page];
            prose.fontSize=Mathf.Max(1,Mathf.RoundToInt(22*u));
            while (prose.fontSize>1 && prose.CalcHeight(content,body.width)>body.height) prose.fontSize--;
            GUI.color=new Color(.929f,.938f,.944f,a);
            GUI.Label(body,content,prose);
        }

        void Objective()
        {
            if (task==null) return;
            float show=Mathf.SmoothStep(0,1,taskAge/.49f);
            float compact=Mathf.SmoothStep(0,1,(taskAge-3.8f)/.65f);
            float x=safe.x+38*u-(1-show)*29*u;
            float y=safe.y+(32-18*compact)*u;
            float w=Mathf.Min(safe.width*.56f,572*u);
            Gradient(new Rect(x-159*u,y-55*u,w+200*u,175*u),show*(.47f-.2f*compact));
            Text(new Rect(x,y,w,29*u),state.Next.Active ? (state.Next.AtHall ? "III   /   ЗАЛ ВСТРЕЧИ" : "II   /   ЧЕЛОВЕК НАВЕРХУ") : "ТЕКУЩАЯ ЦЕЛЬ",16,Gold,show*(1-compact),TextAnchor.MiddleLeft);
            var line=new Rect(x,y+(34-22*compact)*u,w,51*u);
            Text(line,task,25-3*compact,White,show*(1-.28f*compact),TextAnchor.MiddleLeft);
            GUI.color=new Color(Gold.r,Gold.g,Gold.b,.88f*show);
            GUI.DrawTexture(new Rect(x,line.yMax+3*u,Mathf.Lerp(149,37,compact)*u*Mathf.SmoothStep(0,1,taskAge/.71f),Mathf.Max(1,1.5f*u)),Texture2D.whiteTexture);
        }

        public void Draw(Interactable focus)
        {
            Layout();
            Color saved=GUI.color;
            if (Intro) IntroOverlay();
            else if (state.Reading) { reader.Draw(safe); Transcript(); }
            else
            {
                Objective();
                if (focus!=null)
                {
                    var hint=new Rect(Screen.width*.5f-211*u,Screen.height*.5f+25*u,422*u,63*u);
                    Gradient(hint,.51f);
                    Text(hint,focus.Prompt,21,White,1);
                }
                if (!string.IsNullOrEmpty(state.Next.Text)) Caption(state.Next.Text,state.Next.Fade,false,state.Next.Source);
                else if (state.Remaining>0) Caption(state.Notice,Mathf.SmoothStep(0,1,Mathf.Min(noticeAge,state.Remaining)/.23f),false);
            }
            GUI.color=saved;
        }
    }
}
