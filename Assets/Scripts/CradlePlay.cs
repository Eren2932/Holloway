using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        float knockClock;
        void WindowSpawn(int slot,out Vector3 feet,out float yaw)
        {
            int bay=slot>57?3:p.LampBay==0?2:p.LampBay;
            feet=V(BayX(bay),Pit,9.85f);yaw=0;
        }
        string WindowPrompt(Target k)
        {
            int i=(int)k-(int)Target.LampLeft;
            if (i<3)
            {
                if (p.Step!=Beat.Cradle) return i==2?"Рассмотреть след":"Проверить стекло";
                if (p.LampBay!=p.LampTo) return "Лампа движется";
                if (p.LampBay==i+1) return "Всмотреться";
                return i==0?"Свет  /  влево":i==1?"Свет  /  в центр":"Свет  /  вправо";
            }
            if (p.Step==Beat.AtMark) return "Опустить борт";
            if (p.CartBay!=p.CartTo) return "Люлька движется";
            if (p.CartBay==i-2) return "Проверить остановку";
            return i==3?"Люльку влево":i==4?"Люльку в центр":"Люльку вправо";
        }
        void UseWindow(Target k)
        {
            if (!p.AtWindows || !p.FarSide || p.Act(k,torch.Owned,walker.Body.position.x)) return;
            if (!string.IsNullOrEmpty(p.Text)) return;
            int i=(int)k-(int)Target.LampLeft;
            if (i>=3)
            {
                chapter.Tell(p.CartBay!=p.CartTo?"[Колёса ещё идут по рельсу.]":
                    p.Step==Beat.Crossbar?"Риски совпали. Стекло над люлькой чистое.":"Колёса в пазах. Борт пока поднят.");return;
            }
            if (p.LampBay!=p.LampTo) return;
            if (i==0) chapter.Tell(p.SawCuff?"Белая полоса. Рукав идёт за волной. А когда вода уходит, он тянется обратно под лист.":
                "За листом снова качнулось что-то светлое.",4.8f);
            else if (i==1) chapter.Tell("Язычок под трубой вздрагивает вместе с двумя соседними. Стекло сухое.",4.4f);
            else if (From(Beat.Crossbar)) chapter.Tell("Черта с длинным хвостом вправо. Так она перечёркивала «А» в своём имени.",4.6f);
        }
        bool WindowAudio(Sound fx)
        {
            switch(fx)
            {
                case Sound.LampWheel:workRoll.PlayOneShot(foley.Latch,.63f);break;
                case Sound.CartWheel:cartRoll.pitch=.78f;cartRoll.PlayOneShot(foley.Hinge,.57f);break;
                case Sound.CartStop:cartRoll.PlayOneShot(foley.Lock,.67f);break;
                case Sound.Brake:cartRoll.PlayOneShot(foley.Latch,.8f);break;
                case Sound.Air:glassAir.PlayOneShot(foley.Breath,.93f);break;
                default:return false;
            }
            return true;
        }
        void TickSightSound(float dt)
        {
            if (!p.AtWindows || !p.FarSide || p.Step!=Beat.Cradle) return;
            knockClock+=dt;
            // One physical pipe, not three phase-shifted samples. No stereo giveaway.
            if (knockClock>=3.79f) { knockClock-=3.79f;mainKnock.PlayOneShot(foley.Knock,.29f); }
        }
        static float MistPulse(float t) => Ease(0,.59f,t)*(1-Ease(.81f,1.62f,t));
        void PoseCradle()
        {
            bool open=p.AtWindows && p.FarSide;
            float time=p.Step==Beat.Mist?p.MistTime():From(Beat.Crossbar)?8.23f:0;
            float breath=MistPulse(time-3.01f)+MistPulse(time-4.89f)+Ease(6.61f,7.32f,time);
            float wipe=Ease(7.34f,8.21f,time);
            float phase=p.WaterPhase*(2*Mathf.PI/Passage.WavePeriod);
            float swell=.5f-.5f*Mathf.Cos(phase-2*Mathf.PI/Passage.WavePeriod);
            // The glass spans y=.8895..2.0305. The real hinge is at 1.08 m.
            float water=(.968f+.31f*swell-.8895f)/1.141f;
            float clack=p.Step==Beat.Cradle && knockClock<1?Mathf.Sin(28*knockClock)*Mathf.Exp(-4*knockClock):0;
            for(int i=0;i<3;i++)
            {
                Show(targets[PaneKey(i)].transform,open);
                Show(targets[StopKey(i)].transform,open && (!From(Beat.AtMark) || p.Step==Beat.AtMark && i==2));
                tellTales[i].localRotation=Quaternion.Euler(0,0,42*clack);
                float pull=From(Beat.WaitEbb) && i==2?69:p.CartTo==i+1?31:0;
                tripArms[i].localRotation=Quaternion.Euler(pull,0,0);
                films[i].SetVector(FilmData,new Vector4(water,phase+i*.74f,i==2?breath:0,i==2?wipe:0));
            }
            workTruck.localPosition=V(BayX(p.LampRail),2.13f,11.258f);
            Show(workLens,p.LampTo!=0);
            basket.localPosition=V(BayX(p.CartRail),1.08f,11.68f);
            float fold=p.Step==Beat.BoardDown?Ease(0,.63f,p.Age):From(Beat.HerVoice)?1:0;
            apron.localRotation=Quaternion.Euler(90*fold,0,0);
            oldCuff.localRotation=Quaternion.Euler(0,7*Mathf.Sin(phase),-7+17*swell);
            Show(frameHands,breath>.01f || From(Beat.Crossbar));
        }
    }
}
