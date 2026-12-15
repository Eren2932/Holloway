using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageView
    {
        // The bed recorder was started three divisions earlier. Neither scale is a timestamp.
        static readonly string[] Mouth={
            "[Одиночный щелчок]", "Сато: Алло?", "[Реле: два щелчка, затем длинный звон]",
            "[Вдох у микрофона]", "[Помехи]", "Рэн: Кэнто, где Аои? Она там у тебя?",
            "Сато: Откуда ты звонишь?", "Рэн: Из насосной. Она услышала.", "[Три удара по пластмассе]", "[Щелчок. Линия открыта.]"
        };
        static readonly string[] Cot={
            "[Реле: два щелчка, затем длинный звон]", "[Шорох ткани]", "Сато: Сними с него куртку.", "[Одиночный щелчок]", "[Звякнули ножницы]",
            "[Реле: два щелчка, затем длинный звон]", "Сато: Аои, подойди.", "[Помехи]", "Сато: Аои! Рэн не дышит!",
            "[Шорох провода у койки]", "Аои: На пол его. Я держу.", "[Удар ножки о плитку]", "[Кто-то плачет]"
        };
        int mouth,bed;
        string objection;
        bool Paired => p.Step==Beat.Search;
        void ResetRolls()
        {
            if (p.Step==Beat.Shirts)
            {
                if (!cloth) cloth=SurfaceLibrary.Image("Print/Seams");
                beamDepth=.14f;seamFinger=-1;
            }
            mouth=Paired ? 2 : 0; bed=Paired ? 5 : 0; objection=null;
        }
        Rect Knob(int side,int y) => Area(415*side,y,111,105);
        bool SpoolKey(int side,int y,KeyCode key) => Hit(Knob(side,y)) || Input.GetKeyDown(key);
        void GlassInput()
        {
            if (Hit(Left) || Input.GetKeyDown(KeyCode.Backspace)) { Cancel();return; }
            bool commit=Hit(Right) || Input.GetKeyDown(KeyCode.E);
            if (p.Step==Beat.Shirts)
            {
                ReadCloth(commit);return;
            }
            // Consume at most one press. A second finger cannot pin the result of a turn it hasn't seen.
            int a=SpoolKey(-1,-106,KeyCode.LeftArrow)?-1:SpoolKey(1,-106,KeyCode.RightArrow)?1:0;
            int b=SpoolKey(-1,53,KeyCode.DownArrow)?-1:SpoolKey(1,53,KeyCode.UpArrow)?1:0;
            if (a!=0 || b!=0)
            {
                if (Paired)
                {
                    mouth=Mathf.Clamp(mouth+(a!=0?a:b),0,Mouth.Length-1);bed=mouth+3;
                }
                else if (a!=0) mouth=Mathf.Clamp(mouth+a,0,Mouth.Length-1);
                else bed=Mathf.Clamp(bed+b,0,Cot.Length-1);
                objection=null;p.Audition(a!=0?mouth:bed-3);return;
            }
            if (!commit) return;
            if (p.Pin(mouth,bed))
            {
                // Checkpoint between the two operations. Close the reader so leaving never costs the sync.
                return;
            }
            objection=Paired ? mouth==7 ? "Он говорит. Но что в этот миг слышно у койки?" : "Найди слова, которые не мог произнести человек в таком состоянии." :
                mouth==2 && bed==0 ? "Такой же звон. Но через два деления у койки голос, а в трубке треск. Реле сработало не один раз." :
                mouth==4 && bed==7 ? "Треск совпал. Отмотай обе ленты назад до реле." : "Нужны два щелчка и долгий звон. Что слышно следом?";
        }
        void Roll(int y,string name,int at,string[] strips)
        {
            Button(Knob(-1,y),"<",false);Button(Knob(1,y),">",false);
            Fill(Area(0,y,690,126),new Color(.77f,.759f,.66f));
            Label(Area(0,y-36,634,36),name+"     /     "+(at+1)+" : "+strips.Length,19,ink);
            Label(Area(0,y+14,638,67),strips[at],24,ink);
            for(int i=-6;i<=6;i++) Fill(Area(i*49,y+55,i==0?6:2,i==0?15:7),ink);
        }
        Texture2D cloth;
        float beamDepth;
        int seamFinger=-1;
        static float Column(int side) => side==0 ? -171 : 171;
        Rect ClothZone(int side) => Area(Column(side),-37,297,350);
        void ReadCloth(bool commit)
        {
            bool moved=false;
            for(int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                var point=new Vector2(t.position.x,Screen.height-t.position.y);
                if (t.phase==TouchPhase.Began && seamFinger<0 && (ClothZone(0).Contains(point) || ClothZone(1).Contains(point)))
                    seamFinger=t.fingerId;
                if (t.fingerId!=seamFinger) continue;
                if (t.phase==TouchPhase.Canceled || t.phase==TouchPhase.Ended) { seamFinger=-1;continue; }
                selected=point.x<cx ? 0 : 1;
                var panel=ClothZone(selected);
                beamDepth=Mathf.Clamp01((point.y-panel.yMin)/panel.height);moved=true;
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow)) { selected=0;moved=true; }
            if (Input.GetKeyDown(KeyCode.RightArrow)) { selected=1;moved=true; }
            float dy=Input.GetKey(KeyCode.UpArrow)?-1:Input.GetKey(KeyCode.DownArrow)?1:0;
            if (dy!=0) { beamDepth=Mathf.Clamp01(beamDepth+dy*Mathf.Min(Time.deltaTime,.05f)*.81f);moved=true; }
            if (moved)
            {
                if (p.Sweep(selected,beamDepth)) objection=null;
                if (p.Clues==7) objection=null;
                return;
            }
            if (!commit) return;
            if (p.Clues!=7) objection=(p.Clues&1)==0 ? "У него к пуговице что-то прилипло. Проведи светом по планке." :
                (p.Clues&2)==0 ? "Проверь, где начинается разрез у меня под воротом." : "Внизу края тоже чем-то стянуты.";
            else if (!p.LinkCot(selected)) objection="Его рубашка цела. Сато говорил, что пришлось резать ткань.";
        }
        void Shirt(int side)
        {
            float x=Column(side);bool focused=side==selected;
            Fill(Area(x,-37,230,358),focused?warm:ink);
            GUI.color=focused ? new Color(.52f,.59f,.61f) : new Color(.34f,.42f,.45f);
            GUI.DrawTextureWithTexCoords(Area(x,-37,222,350),cloth,new Rect(.5f*side+.002f,.002f,.496f,.996f));
            if (focused)
            {
                // Relight a strip, sampling only the corresponding part of this shirt's UVs.
                for(int i=3;i>=0;i--)
                {
                    float radius=.088f+.034f*i;
                    float a=Mathf.Max(0,beamDepth-radius),b=Mathf.Min(1,beamDepth+radius);
                    float light=1-.125f*i;
                    GUI.color=new Color(light,light*.957f,light*.858f);
                    GUI.DrawTextureWithTexCoords(Area(x,-212+175*(a+b),222,350*(b-a)),cloth,
                        new Rect(.5f*side+.002f,.002f+.996f*(1-b),.496f,.996f*(b-a)));
                }
                Fill(Area(x-125,-212+350*beamDepth,15,5),warm);
            }
            Label(Area(x,-240,311,40),side==0?"У НЕГО":"У МЕНЯ",21,focused?warm:Color.white);
            string found=side==0 ? ((p.Clues&1)!=0 ? "Нитка. Шов цел." : "…") :
                (p.Clues&6)==6 ? "Разрез. Два пластыря." : (p.Clues&6)!=0 ? "Край пластыря" : "…";
            Label(Area(x,168,335,45),found,21,Color.white);
        }
        void DrawGlass()
        {
            if (p.Step==Beat.Shirts)
            {
                Label(Area(0,-304,957,75),objection??(p.Clues==7 ? "Сато: «На койке я разрезал ему рубашку». Направь свет на того, кто лежал на койке." :
                    "Проведи светом по обеим рубашкам. Сато сказал, что на койке ему пришлось разрезать ткань."),23,warm);
                Shirt(0);Shirt(1);
                Button(Left,"Отойти",false);Button(Right,p.Clues==7 ? (selected==0?"На койке был он":"На койке был я") : "Куда смотреть?",true);return;
            }
            Label(Area(0,-292,945,52),Paired?"02:17    /    ОБЩИЙ ХОД":"02:17    /    ДВА САМОПИСЦА",28,warm);
            Label(Area(0,-225,935,78),Paired?"Теперь ленты идут вместе. В каком месте Сато точно не мог перепутать время?":"Мика: «После реле всегда трещало в ушах». Найди один и тот же звон на обеих лентах.",23,Color.white);
            Roll(-106,"ТРУБКА    /    ПРИЁМНАЯ",mouth,Mouth);Roll(53,"МИКРОФОН    /    КОЙКА",bed,Cot);
            Label(Area(0,163,922,75),objection??(Paired?"Обе ленты сдвигаются вместе.":"Сверь и то, что идёт после звона. У каждой ленты свои деления."),21,warm);
            Button(Left,"Отойти",false);Button(Right,Paired?"Отметить момент":"Сцепить ленты",true);
        }
    }
}
