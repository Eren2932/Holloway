using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageView
    {
        const string Key="holloway.landing.v1";
        readonly Passage p;
        readonly Texture2D texture;
        readonly Font font=Resources.Load<Font>("ChapterFont");
        readonly GUIContent content=new GUIContent();
        readonly Color warm=new Color(.98f,.8f,.49f), ink=new Color(.098f,.16f,.168f);
        GUIStyle style;
        float u,cx,cy,age,mix,cursor;
        int selected,checkpoint,drag=-1;
        public void ReleaseTouch() { drag=seamFinger=-1; }
#if UNITY_EDITOR
        public int RehearsalBits { get; private set; }
        public bool Rehearsal { get; private set; }
#endif
        float last;
        public bool Choosing { get; private set; }
        public bool Panorama { get; private set; }
        public bool Modal => p.Inspecting || Panorama;
        public void Enlarge() { Begin(); Panorama=true; }
        public PassageView(Passage story,Texture2D art)
        {
            p=story;texture=art;
#if UNITY_EDITOR
            RehearsalBits=UnityEditor.SessionState.GetInt("Holloway.WingOnce",0);
            UnityEditor.SessionState.EraseInt("Holloway.WingOnce");
            Rehearsal=RehearsalBits!=0 || UnityEditor.SessionState.GetBool("Holloway.RecorderOnce",false) ||
                UnityEditor.SessionState.GetBool("Holloway.FrameOnce",false);
            UnityEditor.SessionState.EraseBool("Holloway.RecorderOnce");
            if (Rehearsal) return;
#endif
            checkpoint=PlayerPrefs.GetInt(Key,0);
            Choosing=Passage.Valid(checkpoint);
        }
        public void Save(FlashlightController torch)
        {
#if UNITY_EDITOR
            if (Rehearsal) return;
#endif
            int bits=p.Snapshot(torch.Owned,torch.SwitchOn,torch.Stowed);
            if (bits==0 || bits==checkpoint || !Passage.Valid(bits)) return;
            checkpoint=bits; PlayerPrefs.SetInt(Key,bits); PlayerPrefs.Save();
        }
        void Layout()
        {
            var r=Screen.safeArea;
            if (r.width<1 || r.height<1) r=new Rect(0,0,Screen.width,Screen.height);
            u=Mathf.Min(r.height/720,r.width/1024);cx=r.center.x;cy=Screen.height-r.center.y;
        }
        Rect Area(float x,float y,float w,float h) => new Rect(cx+(x-w*.5f)*u,cy+(y-h*.5f)*u,w*u,h*u);
        static bool Hit(Rect r)
        {
            for(int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                if (t.phase==TouchPhase.Began && r.Contains(new Vector2(t.position.x,Screen.height-t.position.y))) return true;
            }
            return false;
        }
        Rect Left => Area(-213,258,339,86);
        Rect Right => Area(213,258,339,86);
        public int Choose(float dt)
        {
            Layout();age+=dt;
            if (age<.25f) return -1;
            if (Hit(Right) || Input.GetKeyDown(KeyCode.Return)) { Choosing=false;return checkpoint; }
            if (Hit(Left) || Input.GetKeyDown(KeyCode.N))
            {
                // Keep the old landing until the next valid one is reached.
                Choosing=false; return 0;
            }
            return -1;
        }
        public void Begin() { age=cursor=mix=0;pair=0;selected=0;drag=-1; ResetRolls(); }
        public void Cancel()
        {
            if (Panorama) Panorama=false;
            else p.FinishInspection(false);
            drag=-1;
        }
        public void Tick(float dt)
        {
            Layout();age+=dt;
            if (age<.24f) return;
            if (p.Step==Beat.Deduce) { InferenceInput();return; }
            if (p.InGlass && !Panorama) { GlassInput(); return; }
            if (Panorama)
            {
                if (Hit(Right) || Input.GetKeyDown(KeyCode.E)) Cancel();
                return;
            }
            if (Hit(Left) || Input.GetKeyDown(KeyCode.Backspace)) { Cancel();return; }
            bool next=Hit(Right) || Input.GetKeyDown(KeyCode.E);
            if (p.Step==Beat.Compare)
            {
                if (selected==1) mix=Mathf.MoveTowards(mix,1,dt*1.6f);
                if (next && selected==0) selected=1;
                else if (next && mix>=1 && age>1.25f) p.FinishInspection(true);
                return;
            }
            for(int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                if (t.phase==TouchPhase.Began && Area(0,-35,918,209).Contains(new Vector2(t.position.x,Screen.height-t.position.y)))
                { drag=t.fingerId; last=t.position.x; }
                if (drag!=t.fingerId) continue;
                if (t.phase==TouchPhase.Moved)
                {
                    cursor=Mathf.Clamp(cursor+(t.position.x-last)/(296*u),0,2);
                    selected=Mathf.RoundToInt(cursor);last=t.position.x;
                }
                if (t.phase==TouchPhase.Canceled || t.phase==TouchPhase.Ended) drag=-1;
            }
            if (drag<0) cursor=Mathf.MoveTowards(cursor,selected,dt*3.5f);
            if (Input.GetKeyDown(KeyCode.LeftArrow)) selected=Mathf.Max(0,selected-1);
            if (!next || cursor!=selected || drag>=0) return;
            if (selected<2) selected++;
            else p.FinishInspection(true);
        }
        void Fill(Rect r,Color color) { GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture); }
        void Label(Rect r,string text,float size,Color color)
        {
            if (style==null)
            {
                style=new GUIStyle { font=font,wordWrap=true,alignment=TextAnchor.MiddleCenter,clipping=TextClipping.Clip };
                style.normal.textColor=Color.white;
            }
            content.text=text;style.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*u));
            while(style.fontSize>1 && style.CalcHeight(content,r.width)>r.height) style.fontSize--;
            GUI.color=color;GUI.Label(r,content,style);
        }
        void Button(Rect r,string text,bool main)
        {
            Fill(r,main?warm:new Color(.19f,.245f,.25f)); Label(r,text,23,main?ink:Color.white);
        }
        void Card(int index,float x,float y,float w,float a)
        {
            var rect=Area(x,y,w,w*.625f);
            GUI.color=new Color(1,1,1,a);
            GUI.DrawTextureWithTexCoords(rect,texture,new Rect(.5f*index,.6875f,.5f,.3125f));
        }
        void Both()
        {
            float s=Mathf.SmoothStep(0,1,mix);
            Label(Area(0,-278,890,60),"РЭН КУРОСАВА    /    № 17",28,warm);
            Card(0,-235*(1-s),-52,440+74*s,1);
            Card(1,235*(1-s),-52,440+74*s,1-.49f*s);
            if (mix>=1)
            {
                Label(Area(0,137,916,55),"Та же трещина. Тот же ожог. Только эту нитку долго крутили в пальцах.",21,Color.white);
                Label(Area(0,182,916,47),"02:26   /   ВЫЗОВ   -2                 02:19   /   ВЫХОД   0",22,warm);
            }
            else Label(Area(0,143,882,70),"Из регистратора                                    Из кабины",23,Color.white);
            Button(Left,"Отложить",false);Button(Right,selected==0 ? "Совместить на свету" : mix<1 ? "…" : "Убрать оба",true);
        }
        static readonly string[] Tape={"02:19\nР. КУРОСАВА\nВЫХОД","02:26\nПРОПУСК 17\nВЫЗОВ","02:27\nА. МОРИ\nРУЧНОЕ ОТКРЫТИЕ"};
        static readonly string[] Addresses={"0    /    ВЕРХНИЙ ПОСТ","-2    /    ЛИФТ 02","Б-01    /    ЛАЗАРЕТ    /    ИЗНУТРИ"};
        void Route()
        {
            Label(Area(0,-268,900,65),"УЗЕЛ МАРШРУТА",30,warm);
            Label(Area(0,-194,920,61),"Тяни ленту вправо. Совмести отметку 02:27 с прорезью.",22,Color.white);
            Fill(Area(0,-32,934,193),new Color(.79f,.754f,.622f));
            for(int j=0;j<3;j++)
            {
                float x=(cursor-j)*296;
                if (Mathf.Abs(x)>326) continue;
                Label(Area(x,-33,285,151),Tape[j],21,ink);
            }
            for(int i=-1;i<=1;i+=2) Fill(Area(144*i,-32,6,215),new Color(.61f,.165f,.061f));
            if (cursor==selected) Label(Area(0,137,917,61),Addresses[selected],26,warm);
            Button(Left,"Свернуть",false);Button(Right,selected==2 ? "Показать Сато" : "Тянуть вправо",true);
        }
        static string LandingName(int bits)
        {
            int a=Passage.Landing(bits);
            if (a>=57 && (bits&(1<<24))!=0) return a==63?"−2    /    Просьба Аои":"−2    /    Смотровые окна";
            if (a>=51) return "−2    /    "+((bits&(1<<24))!=0 ? "Пульт люльки" : "Две трубы");
            if (a>=49) return "−2    /    За лазаретом";
            if (a>=47) return "−1    /    Лебёдка";
            if (a>=42) return "-1    /    "+(a==46 ? "К служебному спуску" : "Голос под сиденьем");
            if (a>=36) return "-1    /    Три фамилии";
            if (a>=32) return "-1    /    Приёмная насосной";
            if (a==31) return "-1    /    У жёлтой двери";
            if (a==30) return "-1    /    Возвращение в зал";
            if (a==26) return "0    /    Настил · ленты сцеплены";
            if (a==25 && (bits>>13)==0 || a==27 && ((bits>>13)&3)!=0) return "0    /    Настил · самописец";
            if (a>=16) return "0    /    Верхний пост";
            return a<3 ? "-2    /    Грузовой лифт 02" : a>=12 ? "-1    /    Обходная галерея" : a>=9 ? "-1    /    Гардероб" : "-1    /    Зал встречи";
        }
        public void Draw()
        {
            if (!Choosing && !Modal && !p.ShowingFirst) return;
            // Show the reader stroke inside the existing 240 ms input guard.
            if (!Choosing && p.Step==Beat.Compare && age<.16f) return;
            Layout();var before=GUI.color;
            if (Choosing || Modal) Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.016f,.029f,.037f,Choosing?1:.928f));
            if (Choosing)
            {
                Label(Area(0,-99,928,111),"H O L L O W A Y",62,Color.white);
                Label(Area(0,7,880,67),LandingName(checkpoint),27,warm);
                Label(Area(0,127,911,75),"Новая игра заменит сохранение только у следующей площадки.",20,Color.white);
                Button(Left,"Новая игра",false);Button(Right,"Продолжить",true);
            }
            else if (Panorama)
            {
                Label(Area(0,-291,900,64),"ЗАЛ ВСТРЕЧИ    /    СЕМЕЙНЫЙ АЛЬБОМ",23,warm);
                GUI.color=Color.white;
                // The two real prints are adjacent in the atlas, not a substitute image.
                GUI.DrawTextureWithTexCoords(Area(0,-40,806,403),texture,new Rect(0,.375f,.625f,.3125f));
                Label(Area(-190,245,556,109),"Одиннадцать синих ступеней. Лестница шла прямо под эти скамьи.",22,Color.white);
                Button(Right,"Отойти",true);
            }
            else if (p.Step==Beat.Deduce) Inference();
            else if (p.InGlass && p.Inspecting) DrawGlass();
            else if (p.Step==Beat.Compare) Both();
            else if (p.Step==Beat.Tape) Route();
            else Card(0,0,-63,405,Mathf.Clamp01(Mathf.Min(p.Age,7.8f-p.Age)*2.4f));
            GUI.color=before;
        }
    }
}
