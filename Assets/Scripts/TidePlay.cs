using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        public bool Carrying { get; private set; }
        public bool HoldingRail => rescue>0;
        readonly IntakeDoor intake=new IntakeDoor();
        float gateTravel, grilleTravel, windClock, wheel, detent, nextTurn;
        bool From(Beat s) => (int)p.Step>=(int)s;
        static float Ease(float a,float b,float t) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        public void RestoreWing(int a,CameraRig rig)
        {
            // Restore on solid plate. Never reconstruct part of a sliding leaf, a live cable or a fall.
            Vector3 spawn=V(5.73f,Deck+.025f,14.56f);float yaw=0;
            if (a>=9) { spawn.z=20.03f;gateTravel=1; }
            if (a>=10) { intake.Restore(); spawn.z=21.73f;yaw=180; }
            if (a==11) { spawn.z=18.57f;yaw=-90;cloth[1]=cloth[8]=1; }
            if (a==12) { spawn.z=17.98f;yaw=90; if (p.Step==Beat.Cross) { spawn.x=8.52f;grilleTravel=1; } }
            if (a>=13) { spawn=V(13.33f,Deck+.025f,17.89f);yaw=90;grilleTravel=1; }
            if (a==15) { spawn.x=24; yaw=-90;wheel=detent=3; }
            walker.Capsule.enabled=false;walker.Body.position=spawn;walker.Capsule.enabled=true;
            rig.Face(yaw);TickWing(0);
        }
        string WingPrompt(Target k)
        {
            switch(k)
            {
                case Target.Coats:return p.Step==Beat.Wardrobe ? "Сдвинуть дверь гардероба" : "Гардероб";
                case Target.Pendant:return torch.Stowed ? "Взять выносную кнопку" : "Сначала убери фонарь в карман";
                case Target.Closer:return intake.Opening>.94f ? "Придержать дверь" : "Отодвинуть дверь";
                case Target.Tooth:return intake.Latched ? "Скоба на первом зубце" : "Откинуть скобу";
                case Target.Sight:return From(Beat.Report)?"Рассмотреть дно":Carrying?"Нажать выносную кнопку":"Заглянуть в бак";
                case Target.Mitt:return "Отвести рукав";
                case Target.Bypass:return p.Step==Beat.Gallery ? "Разблокировать решётку" : "Обходная галерея";
                case Target.Crank:return From(Beat.Permission)?"Жёлоб закреплён":detent>=3?"Защёлкнуть фиксатор":"Повернуть на одно деление";
                default:return "";
            }
        }
        void UseWing(Target k)
        {
            switch(k)
            {
                case Target.Coats:
                    if (!p.Advance(Beat.Wardrobe)) chapter.Tell("На засове. Сначала надо связаться с берегом.");
                    break;
                case Target.Closer:
                    if (intake.Open()) PlayNear(foley.Hinge,.55f);
                    break;
                case Target.Tooth:
                    if (intake.Latched) chapter.Tell("Один зубец. Как раз под провод.");
                    else if (!intake.Catch()) chapter.Tell("Скоба упирается в дверь. Сначала надо открыть.");
                    else { PlayNear(foley.Lock,.78f);chapter.Tell("Первый зубец. Теперь провод не пережмёт."); }
                    break;
                case Target.Pendant:
                    if (p.Step!=Beat.Cabinet || Carrying) return;
                    if (!torch.Stowed) { chapter.Tell("Нужна свободная рука. Нажми значок кармана.");return; }
                    Carrying=true; PlayNear(foley.Click,.7f); break;
                case Target.Sight:
                    if (From(Beat.Report)) { chapter.Tell("Чайник сухой. На ободке ни капли."); break; }
                    if (!Carrying) { chapter.Tell(torch.Lit ? "Слепит. Вижу только своё отражение." : "Лампа внутри. А кнопка осталась по ту сторону двери."); break; }
                    if (!intake.Latched) { chapter.Tell("Провод натянулся. Дверь сейчас выдернет вилку!"); break; }
                    if (p.Advance(Beat.Cabinet))
                    {
                        // Commit gameplay immediately. Keep only the visual in the hand for the return stroke.
                        remoteKey.Tap();remoteReturn=.29f;
                        PlayNear(foley.Click,.84f);Carrying=false;
                    }
                    break;
                case Target.Mitt: p.Advance(Beat.Sleeve);break;
                case Target.Bypass:
                    gateKey.Tap();
                    if (!p.Advance(Beat.Gallery)) chapter.Tell("Решётку отпирают с поста.");
                    else PlayNear(foley.Lock,.85f);
                    break;
                case Target.Crank:
                    if (p.Step!=Beat.Below || HoldingRail || p.Age<nextTurn) return;
                    if (detent<3) { detent++; PlayNear(foley.Lock,.77f); nextTurn=p.Age+.56f; }
                    else if (wheel>=3) p.Advance(Beat.Below);
                    break;
            }
        }
        public void ClearReturnedSwitch()
        {
            if (remoteReturn<=0 || Carrying) return;
            remoteReturn=0;Show(held,false);Show(handRoot,false);Show(pendant,true);
        }
        public void ReturnSwitch()
        {
            if (!Carrying) return;
            Carrying=false;PlayNear(foley.Latch,.71f);chapter.Tell("Кнопка втянулась обратно к разъёму.");
        }
        public bool TickWing(float dt)
        {
            if (!From(Beat.Wardrobe) || (dt>0 && p.InGlass && (p.OnZero || p.Locked))) return false;
            var feet=walker.Body.position;
            Show(wing,true);
            bool ready=From(Beat.Cabinet);
            bool proved=From(Beat.Report);
            bool gateOpen=From(Beat.Cross);
            Show(targets[Target.Coats].transform,!ready);
            float g=gateTravel,b=grilleTravel;
            gateTravel=Mathf.MoveTowards(g,ready?1:0,dt*.89f);
            grilleTravel=Mathf.MoveTowards(b,gateOpen?1:0,dt*.93f);
            cloakGate.localPosition=V(5.73f+1.8f*Ease(0,1,gateTravel),1.201f,15.968f);
            galleryGate.localPosition=V(7.44f,2.48f*Ease(0,1,grilleTravel),17.98f);
            Show(cloakGate,gateTravel<1);Show(galleryGate,grilleTravel<1);
            Show(targets[Target.Bypass].transform,!From(Beat.Bucket));
            bool changed=g!=gateTravel || b!=grilleTravel;
            windClock+=dt;
            float gap=intake.Opening;
            if (intake.Tick(dt,feet.x,feet.z))
            {
                PlayNear(foley.Latch,.71f);
                if (!intake.Latched && Carrying && feet.z>22.8f)
                { ReturnSwitch();chapter.Tell("Вилка вылетела. Открой дверь изнутри и поставь скобу у пола.",4); }
            }
            changed|=gap!=intake.Opening;
            closer.localPosition=V(5.73f+intake.Opening,0,22.8f);
            float latch=intake.Latched?1:0;
            notchTravel=dt==0?latch:Mathf.MoveTowards(notchTravel,latch,dt*3.8f);
            notch.localRotation=Quaternion.Euler(0,0,72*(1-Mathf.SmoothStep(0,1,notchTravel)));
            if (Carrying && (feet.z<19.44f || feet.x>7.21f)) ReturnSwitch();
            remoteReturn=torch.Stowed?Mathf.Max(0,remoteReturn-dt):0;
            bool inHand=Carrying || remoteReturn>0;
            Show(held,inHand);Show(handRoot,inHand);
            Show(pendant,!inHand);Show(targets[Target.Pendant].transform,!Carrying && !proved);
            Show(targets[Target.Mitt].transform,p.Step==Beat.Sleeve);
            Show(targets[Target.Crank].transform,From(Beat.Below));
            float power=p.Step==Beat.Report ? Ease(.19f,1.06f,p.Age) : proved?1:0;
            tankFace.color=Color.Lerp(new Color(.018f,.023f,.026f),new Color(.92f,.95f,1f),power);
            tankFace.SetFloat("_Smoothness",proved ? .23f : .83f);
            tankFace.Emit(new Color(.46f,.57f,.63f)*power);
            if (p.Step==Beat.Cabinet)
                p.Hint(Carrying ? (!intake.Latched?"Зацепи скобу у пола слева":"Внеси кнопку и осмотри окно бака") :
                    feet.z>22.8f ? "Кнопка снаружи. Открой дверь" : !torch.Stowed ? "Убери фонарь. Кнопка слева у двери" : "Возьми кнопку слева у двери");
            // Do not spend the scare while the player is still looking into the tank.
            if (p.Step==Beat.Return && feet.x>4.07f && feet.x<7.39f && feet.z<=22.38f && feet.z>16.31f)
            {
                float look=torch.Eye.forward.z;
                if ((feet.z>18.94f && look<-.34f) || (feet.z<19.85f && look>.34f)) p.Advance(Beat.Return);
            }
            Blow(dt);
            bool palm=From(Beat.Palm);
            float wipe=p.Step==Beat.Palm ? Ease(.91f,3.17f,p.Age) : palm?1:0;
            Show(mitten,p.Step==Beat.Palm && p.Age<3.6f);Show(streak,palm);
            mitten.localPosition=V(.018f*Mathf.Sin(wipe*6),.29f-.81f*wipe,.102f);
            mitten.localRotation=Quaternion.Euler(0,0,7-21*wipe);
            streak.localScale=V(1,.022f+.84f*wipe,1);
            Tide(dt,feet);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            ProbeWing();
#endif
            return changed;
        }
        public void AfterPose()
        {
            if (!wing.gameObject.activeSelf) return;
            var eye=torch.Eye;
            if (HoldingRail) eye.localRotation*=Quaternion.Euler(3,0,-6*Mathf.Sin(rescue*Mathf.PI));
            if (p.Step==Beat.Draft) eye.localRotation*=Quaternion.Euler(0,0,2.1f*Mathf.Exp(-Mathf.Abs(p.Age-1.27f)*12));
            if (!Carrying && remoteReturn<=0) return;
            var grip=V(.181f+.007f*Mathf.Sin(3*windClock),-.158f,.361f);
            float scale=1;
            if (Physics.SphereCast(eye.position,.079f,eye.TransformDirection(grip.normalized),out var hit,grip.magnitude,1,QueryTriggerInteraction.Ignore))
                scale=Mathf.Clamp(hit.distance/grip.magnitude,.23f,1);
            held.localScale=Vector3.one*scale;held.localPosition=grip*scale;
            var end=wing.InverseTransformPoint(held.TransformPoint(V(0,-.077f,0)));
            bool inside=end.z>22.74f;
            var corner=inside?V(4.99f,.125f,22.8f):(jack+end)*.5f;
            Vector3 prev=jack;
            for(int i=0;i<cord.Length;i++)
            {
                bool first=i<6;
                float t=(i%6+1)/6f;
                Vector3 to=Vector3.Lerp(first?jack:corner,first?corner:end,t);
                to.y=Mathf.Max(.023f,to.y-.123f*Mathf.Sin(t*Mathf.PI));
                var v=to-prev;
                cord[i].localPosition=(to+prev)*.5f;
                if (v.sqrMagnitude>.000001f) cord[i].localRotation=Quaternion.FromToRotation(Vector3.up,v);
                cord[i].localScale=V(1,Mathf.Max(.002f,v.magnitude+.003f),1);prev=to;
            }
        }
    }
}
