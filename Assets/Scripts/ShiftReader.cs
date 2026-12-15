using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageView
    {
        // Top right, clear of the right thumb's light/use arc. Only TouchControls claims a finger.
        public static Rect Portable(Rect safe)
        {
            float ratio=Mathf.Min(safe.height/720,safe.width/1024);
            return new Rect(safe.xMax-271*ratio,safe.yMax-116*ratio,249*ratio,100*ratio);
        }
        public static float FieldPulse(float t)
        {
            float phase=Mathf.Repeat(t,3.8f);
            float pulse=Mathf.Sin(Mathf.PI*Mathf.Clamp01((phase-.26f)/.96f));
            return pulse+.55f*Mathf.Sin(Mathf.PI*Mathf.Clamp01((phase-1.56f)/1.36f));
        }
        public void ShowMeter(float fieldTime)
        {
            if (!p.HasPortable || Choosing || Modal) return;
            Layout();var before=GUI.color;
            var r=Portable(Screen.safeArea);r.y=Screen.height-r.yMax;
            var pivot=r.center+new Vector2(-74,23)*u;
            Fill(r,new Color(.025f,.058f,.064f,.91f));
            Fill(new Rect(r.x,r.y,r.width,2*u),warm);
            for(int j=-3;j<=3;j++)
            {
                float angle=.31f*j;
                Fill(new Rect(pivot.x+41*u*Mathf.Sin(angle),pivot.y-41*u*Mathf.Cos(angle),3*u,(j%3==0?9:4)*u),warm);
            }
            var saved=GUI.matrix;
            float breath=p.InLow ? FieldPulse(fieldTime) : 0;
            GUIUtility.RotateAroundPivot(p.CutOff ? 0 : p.Receiving ? -32+17*breath : 32-52*Pulse(p),pivot);
            Fill(new Rect(pivot.x-2*u,pivot.y-36*u,4*u,38*u),Color.white);GUI.matrix=saved;
            Label(new Rect(r.x+88*u,r.y+7*u,152*u,39*u),"ПОД НАСТИЛ",18,warm);
            var key=new Rect(r.x+88*u,r.y+47*u,152*u,44*u);
            Fill(key,p.CutOff?new Color(.22f,.23f,.23f):p.Receiving?new Color(.19f,.36f,.33f):new Color(.49f,.19f,.12f));
            Label(key,p.CutOff?"ТИШИНА":p.Receiving?"ПРИЁМ":p.Step==Beat.WaitRx?"ОТПУСТИТЬ":"ПЕРЕДАЧА",18,Color.white);
            GUI.color=before;
        }
        // Same impulse for the cup and the moving-coil meter. Not driven by Time.time.
        public static float Pulse(Passage story)
        {
            if (story.Step!=Beat.AllClear && story.Step!=Beat.WaitRx &&
                (story.Step!=Beat.RollCall || story.Age<35.2f)) return 0;
            float t=Mathf.Repeat(story.Age-(story.Step==Beat.RollCall?35.2f:0),3.8f);
            if (t>.67f) t-=.67f;
            return Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.55f));
        }
        static readonly string[] Observations={
            "Пятки у стены. Обе дорожки идут к двери. Обратных следов нет.",
            "Обрыв у самого телефона. В пыли на проводе ещё свежая штукатурка.",
            "Ступени срезаны. Пломбе на бетоне двадцать один год. Проволока цела.",
            "Поручень той же высоты, что на старой лестнице. Дальше полметра — обрыв."
        };
        int pair;
        Rect Fact(int i) => Area(i%2==0?-226:226,-129+142*(i/2),429,122);
        void InferenceInput()
        {
            if (Hit(Left) || Input.GetKeyDown(KeyCode.Backspace)) { Cancel();return; }
            for(int i=0;i<4;i++)
            {
                if (!Hit(Fact(i)) && !Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) continue;
                int bit=1<<i;
                if ((p.Evidence&bit)==0) { objection="Вернись в приёмную. Это нужно увидеть самому.";return; }
                if ((pair&bit)==0 && (pair&(pair-1))!=0) { objection="Убери одно наблюдение, коснувшись его ещё раз."; return; }
                pair^=bit;objection=null;return;
            }
            if (!Hit(Right) && !Input.GetKeyDown(KeyCode.E)) return;
            if (p.Explain(pair)) return;
            objection=(pair&(pair-1))==0 ? "Выбери два наблюдения." : (pair&Passage.Soles)==0 ?
                "А если они вошли из зала и развернулись у стены? Ищи направление движения." :
                "Пятки показывают направление. Но что доказывает, что лестницы уже не было?";
        }
        void Inference()
        {
            Label(Area(0,-296,935,47),"НАСОСНАЯ    /    ЗАПАДНАЯ ЛЕСТНИЦА",23,warm);
            Label(Area(0,-236,929,62),"Что исключает оба пути — по лестнице и из зала?",28,Color.white);
            for(int i=0;i<4;i++)
            {
                Rect r=Fact(i);bool on=(pair&(1<<i))!=0,known=(p.Evidence&(1<<i))!=0;
                Fill(r,on?warm:new Color(.13f,.19f,.2f));
                r.x+=15*u;r.width-=30*u;
                Label(r,known ? (i+1)+"   /   "+Observations[i] : "Не осмотрено",21,on?ink:known?Color.white:Color.gray);
            }
            Label(Area(0,147,902,94),objection??"Отметь две улики. Не все детали одинаково важны.",22,warm);
            Button(Left,"Вернуться",false);Button(Right,"Объяснить Сато",true);
        }
    }
}
