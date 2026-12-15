using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        void LowSpawn(int a,out Vector3 feet,out float yaw)
        {
            // Restores always land on a flat, never on the blade or the edge of a flight.
            yaw=180;
            if (a==47) feet=V(8,0,5.37f);
            else if (a==48) feet=V(8,0,2.48f);
            else if (a==49) { feet=V(7.87f,-5.4f,-9.45f);yaw=-90; }
            else if (a==50) { feet=V(-7.48f,-5.4f,2.21f);yaw=0; }
            else if (p.FarSide && a>=57) WindowSpawn(a,out feet,out yaw);
            else if (p.FarSide) { feet=V(3.68f,Pit,9.18f);yaw=-104; }
            else { feet=V(1.17f,Pit,9.24f);yaw=108; }
            feet.y+=Deck+.025f;
        }
        public bool TickLowWorld(float dt,Beat previous)
        {
            if (!p.InLow) return false;
            var feet=hall.InverseTransformPoint(walker.Body.position);
            float gap=p.ServiceCloser.Opening;
            p.WalkLow(dt,feet.x,feet.y,feet.z);
            TickPost(dt);
            TickEvidence(dt);
            TickSightSound(dt);
            return previous==Beat.Grating || p.Step==Beat.Grating || gap!=p.ServiceCloser.Opening;
        }
        bool LowAudio(Sound fx)
        {
            if (!p.InLow) return false;
            if (p.AtWindows && WindowAudio(fx)) return true;
            switch(fx)
            {
                case Sound.Runner:gateRoll.PlayOneShot(foley.Hinge,.78f);break;
                case Sound.Handle:slideRail.PlayOneShot(foley.Hinge,.64f);break;
                case Sound.Plastic:slideRail.PlayOneShot(p.ServiceCloser.Latched?foley.Lock:foley.Latch,.85f);break;
                case Sound.Carrier:PlayNear(foley.Crackle,.38f);break;
                default:return false;
            }
            return true;
        }
        string LowPrompt(Target k)
        {
            if ((int)k>=(int)Target.LampLeft) return WindowPrompt(k);
            switch(k)
            {
                case Target.ServiceGate:return "Дать Сато знак";
                case Target.WardEcho:return "Послушать за жалюзи";
                case Target.PipeHood:return "Качнуть шайбу под колпаком";
                case Target.Inlet:return "Прислушаться  /  три кольца";
                case Target.ReturnPipe:return "Прислушаться  /  одно кольцо";
                case Target.ServiceDoor:return p.ServiceCloser.Opening>.98f?"Придержать дверь":"Отвести дверь";
                case Target.ServiceTooth:return p.ServiceCloser.Latched?"Скоба держит":"Откинуть скобу";
                case Target.LoopLead:return "Обвести шнур поверх косяка";
                case Target.Radio:return "Послушать береговую линию";
                case Target.Tea:return "Посмотреть на чай";
                case Target.Names:return "Пересчитать планки";
                default:return "Проверить связь с пульта";
            }
        }
        void UseLow(Target k)
        {
            if ((int)k>=(int)Target.LampLeft) { UseWindow(k);return; }
            if (k==Target.ServiceGate || k==Target.ServiceDoor || k==Target.ServiceTooth)
            {
                if (p.Act(k,torch.Owned,walker.Body.position.x)) return;
                if (k==Target.ServiceTooth) chapter.Tell(p.ServiceCloser.Latched?"Держится. Шнур свободен.":"Скоба упирается в дверь.");
                return;
            }
            if (!p.InLow) return;
            switch(k)
            {
                case Target.Inlet:case Target.ReturnPipe:case Target.PipeHood:ListenPipe(k);break;
                case Target.WardEcho:
                    wardSpring.pitch=.79f;wardSpring.PlayOneShot(foley.Latch,.66f);
                    chapter.Tell(p.Branches==3?"За стеной та же пружина. У койки я слышал её справа. Здесь она слева.":
                        "[За жалюзи скрипнула пружина] Я слышал её, когда тянулся за фонарём.",5);break;
                case Target.LoopLead:
                    if (p.ServiceCloser.Latched) { chapter.Tell("Теперь хватает. Даже петля осталась.");break; }
                    if (reroute<0) { reroute=0;PlayNear(foley.Soft,.73f); }
                    chapter.Tell("Через верх дотянул. До пульта теперь больше метра.",4);break;
                case Target.CradleDesk:
                    chapter.Tell(p.CutOff?"На пульте есть питание. В трубке даже шума воды нет.":
                        p.ServiceCloser.Latched?(p.LostContact?"Теперь и после щелчка слышно воду. Тогда она не замолкала.":
                        "Дверь щёлкнула. Вода в трубке всё так же шумит."):"В трубке слышно воду. За спиной двигается дверь.",4);break;
                case Target.Names:chapter.Tell("Куросава. Мори. Сато. Свободных планок нет.",4);break;
                case Target.Radio:chapter.Tell("На берег выходит мой голос. Я ничего не говорил.",4);break;
                case Target.Tea:chapter.Tell("Круги всё ещё идут. Чай уже остыл.");break;
            }
        }
        void AnimateLow()
        {
            Show(backRun,true);
            bool waiting=p.Step==Beat.Descent;
            Show(targets[Target.ServiceGate].transform,waiting);
            float travel=waiting?0:p.Step==Beat.Grating?Ease(0,1.65f,p.Age):1;
            serviceGrille.localPosition=V(8-2.15f*travel,0,3.97f);
            bool near=From(Beat.Flex);
            Show(targets[Target.WardEcho].transform,From(Beat.WardBack));
            PosePost();
            PoseCradle();
            Show(targets[Target.PipeHood].transform,near);
            Show(targets[Target.Inlet].transform,near);Show(targets[Target.ReturnPipe].transform,near);
            Show(targets[Target.LoopLead].transform,near);Show(targets[Target.ServiceDoor].transform,near);
            Show(targets[Target.ServiceTooth].transform,near);Show(targets[Target.CradleDesk].transform,near);
            float gap=p.ServiceCloser.Opening;
            serviceLeaf.localPosition=V(Passage.SillX,0,Passage.SillZ+gap);
            float fold=p.ServiceCloser.Latched? (p.Step==Beat.Notched && gap>.161f?Ease(0,.26f,p.Age):1):0;
            pawl.localRotation=Quaternion.Euler(0,-90,72*(1-fold));
            Show(ribbon,p.ServiceCloser.Latched && gap<.18f);
            Show(lineLamp,p.FarSide && !p.CutOff);
            LowCast(travel);
        }
        void LowCast(float travel)
        {
            float t=p.Step==Beat.OneMore?p.Age-26:6;
            float time=Time.time;
            StaffRoute(t,travel);
            float rise=Ease(0,.86f,t),aisle=Ease(.86f,2.28f,t),desk=Ease(2.28f,4.65f,t);
            var ren=V(9.635f+2.46f*aisle+.88f*Ease(4.65f,5.9f,t),.455f+.435f*rise,8.736f+.894f*rise-3.558f*desk);
            twin.Place(hall,ren,Mathf.Lerp(-56,90,rise)+90*Ease(1.98f,2.55f,t),0,1-rise,Ease(5.2f,6,t),0,torch.Eye.position,time,t>.86f && t<5.9f?Mathf.Sin(8*t):0);
            float lead=haulClock;
            float toGate=Ease(.32f,1.93f,lead),toWinch=Ease(1.94f,3.82f,lead);
            var aoi=V(7.881f-1.42f*Ease(3.15f,4.31f,t)+2.10f*toGate+.224f*Ease(3.5f,4.2f,lead),
                .452f+.39f*rise,8.541f-2.78f*Ease(.86f,3.33f,t)-3.416f*toWinch);
            float yaw=Mathf.Lerp(59,180,rise)+90*Ease(3.05f,3.67f,t)-180*Ease(.03f,.53f,lead)+90*Ease(1.56f,2.16f,lead)-90*Ease(3.47f,4.07f,lead);
            float walk=t>.86f && t<4.31f || lead>.32f && lead<3.82f?Mathf.Sin(time*8):0;
            float reach=Ease(3.62f,4.36f,lead);
            mori.Pose(aoi,yaw,1-rise,reach,walk,false,false,time);
            if (reach>0) mori.Brake(brakeGrip.position,reach);
        }
    }
}
