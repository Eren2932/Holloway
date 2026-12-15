using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        // Keep scene-specific positions out of the general-purpose save decoder.
        void ShiftSpawn(int a,out Vector3 feet,out float yaw)
        {
            feet=V(5.37f,Deck+.025f,10);yaw=-90;
            if (a==33 || a==34) feet.x=1.71f;
            if (a==35) { feet.x=5.46f;yaw=90; }
            if (a==36 || a==37) { feet.x=10.26f;feet.z=6.624f;yaw=180; }
            if (a==39 || a==40) { feet.x=14.77f;yaw=90; }
            if (a==38 || a>=41) { feet.x=a>=43 ? 9.59f:8.71f;feet.z=10.36f;yaw=180; }
        }
        string ShiftPrompt(Target k)
        {
            switch(k)
            {
                case Target.Prints:return "Проверить, куда вели следы";
                case Target.CutWire:return "Осмотреть телефон и обрыв";
                case Target.Concrete:return p.CanDeduce ? "Сопоставить улики у пломбы" : torch.Lit ? "Прочитать пломбу" : "Направь сюда включённый фонарь";
                case Target.Stump:return "Проверить конец поручня";
                case Target.Names:return p.Step==Beat.ToBoard ? "Уступить место Аои" : "Сверить три фамилии";
                case Target.Mouthpiece:return "Взять микрофон у Аои";
                case Target.SecondVoice:return "Передать Рэну микрофон";
                case Target.Tea:return From(Beat.RollCall) ? "Присмотреться к чаю" : "Проверить сдачу";
                case Target.Radio:return p.CanListen ? "Отпустить «Под настил»" : "Радиопост";
                default:return "";
            }
        }
        bool UseShift(Target k)
        {
            if (k==Target.Concrete && !p.CanDeduce && !torch.Lit)
            { chapter.Tell("Ничего не разобрать. Включи фонарь и подними луч к пломбе.",4);return true; }
            if (k==Target.Names && p.Step!=Beat.ToBoard)
            {
                chapter.Tell(From(Beat.RollCall)?"Сато. Куросава. Мори. Три планки, а в зале нас четверо.":"У лифта Сато и Куросава. Мори пока слева.",5);return true;
            }
            if (k==Target.Radio)
            {
                if (!p.ReceiveLower()) chapter.Tell(p.Receiving ? "Передача снята. Снизу пока только шум воды." : "Низ на моём аппарате.");
                return true;
            }
            if (k==Target.Tea && From(Beat.RollCall))
            {
                chapter.Tell(p.Receiving ? "На поверхности чая расходятся круги. Толчки приходят снизу." :
                    "Чай дрогнул. И стрелка на моём аппарате тоже. Но клавиша всё ещё нажата.",5);return true;
            }
            if ((int)k<(int)Target.Prints && k!=Target.Names) return false;
            if (!p.Act(k,torch.Owned,walker.Body.position.x)) return true;
            switch(k)
            {
                case Target.Concrete:if (!p.Inspecting) chapter.Tell("«Западная лестница. Проём залит». Судя по дате — двадцать один год назад. Пломба цела.",6);break;
                case Target.CutWire:chapter.Tell("«Насосная». Обрыв свежий. По этому проводу звонили до того, как рухнул настил.",5.6f);break;
                case Target.Prints:chapter.Tell("Пятки к стене, носки к двери. У одной дорожки вместо правого ботинка — босая ступня. Назад следов нет.",7);break;
                case Target.Stump:chapter.Tell(p.Mounted ? "Такой же поручень на снимке мальчика. Там он уходил под скамейки." : "Полметра поручня. На конце ровный срез. А дальше стена.",5);break;
            }
            return true;
        }
        void AnimateShift()
        {
            var feet=walker.Body.position;
            if (p.Step==Beat.AllClear && feet.x>=15.27f && Mathf.Abs(feet.z-10)<1.07f) p.ApproachCabin();
            var s=p.Step;float age=p.Age;
            Show(receivingRoom,true);
            float opened=s==Beat.Unseal ? Ease(4.8f,7.62f,age) : 1;
            for(int i=0;i<2;i++) yellowLeaves[i].localPosition=V(0,0,(2*i-1)*1.04f*opened);
            Show(targets[Target.Door].transform,false);
            bool survey=s==Beat.Survey;
            Show(targets[Target.Concrete].transform,survey);Show(targets[Target.Prints].transform,survey);
            Show(targets[Target.Stump].transform,survey);Show(targets[Target.CutWire].transform,survey);
            Show(targets[Target.Mouthpiece].transform,s==Beat.Talk);
            Show(targets[Target.SecondVoice].transform,s==Beat.PassVoice);
            Show(targets[Target.Spool].transform,false);
            Show(shard,s!=Beat.Unseal || age>=8.6f);
            float slide=s==Beat.RollCall ? Ease(.4f,1.66f,age) : From(Beat.AllClear)?1:0;
            moriTag.localPosition=V(10.598f-.731f*slide,1.288f,5.502f);
            Show(assembled,slide>=1);
            bool tea=s==Beat.RollCall ? age>=5.3f : From(Beat.AllClear);
            Show(cup,tea);
            if (tea)
            {
                float fall=s==Beat.RollCall ? Ease(5.3f,5.78f,age) : 1;
                cup.localPosition=V(14.825f,.886f-.202f*fall,5.437f);
                float pulse=PassageView.Pulse(p);
                Show(ripple,pulse>.02f);ripple.localScale=V(.11f+.87f*pulse,1,.11f+.87f*pulse);
            }
            Show(microphone,s==Beat.Cough || s==Beat.Talk);
            // Aoi stops the car. There is no call or automatic door closure, not even
            // if the player stepped inside before the roster finished speaking.
            if (s==Beat.AtLift || s==Beat.WaitRx) indicator.Emit(new Color(.97f,.034f,.018f));
            twin.HasThread(true);
            if (!p.InLow && s!=Beat.Descent) StageGroup(s,age);
        }
        void StageGroup(Beat s,float age)
        {
            // Move along the two unobstructed aisles, using scene time so loading a cue
            // also restores the actor blocking, rather than starting a separate walk cycle.
            float clock=Time.time;
            bool board=From(Beat.ToBoard),seat=From(Beat.ByBench) && s!=Beat.AtLift && s!=Beat.WaitRx;
            float release=s==Beat.Unseal ? Ease(6.65f,9.5f,age) : 1;
            float onward=s==Beat.NoWay ? Ease(12,25,age) : board ? 1:0;
            float turn=s==Beat.RollCall ? Ease(7,18,age) : From(Beat.AllClear)?1:0;
            float route=Mathf.Clamp01(onward*1.57f), across=Mathf.Clamp01((onward-.637f)*2.755f);
            float toLift=Mathf.Clamp01(turn*1.67f),back=Mathf.Clamp01((turn-.60f)*2.5f);
            float sit=0,reach=0,pace=0;
            var aoi=V(2.98f+1.43f*release,.842f,10.39f+.96f*release);
            var ren=V(6.13f,.89f,9.42f);
            var sato=V(4.57f,0,8.86f);
            float yaw=111,otherYaw=-90,staffYaw=-17;
            if (s==Beat.Unseal || s==Beat.Survey || s==Beat.Deduce || (s==Beat.NoWay && onward==0))
            {
                sit=s==Beat.Unseal ? Ease(17,21,age) : 1;
                aoi.z=10.38f+.71f*release;aoi.x+=.37f*release;
                aoi.y-=.386f*sit;
                reach=s==Beat.Unseal ? Ease(8.6f,10,age)*(1-Ease(13,14.2f,age)):0;
            }
            else
            {
                // Two corners: past the rails before turning toward the board.
                aoi=V(4.78f+6.67f*route-1.92f*across+4.96f*toLift,.842f,10.28f-4.14f*across+2.95f*back);
                if (onward>0 && onward<1)
                {
                    // Travel down x=11.45 before stepping sideways: do not cut through bench 3.
                    aoi.x=4.78f+6.67f*route-1.92f*Ease(.83f,1,across);
                    aoi.z=10.28f+.81f*(1-Ease(0,.19f,onward))-4.14f*Mathf.Min(1,across*1.21f);
                }
                yaw=turn>0 ? (back>.06f?35:85) : route<1?90:across<.84f?180:194;
                ren=V(6.13f+7.49f*onward,.89f,9.52f);
                sato=V(4.57f,0,8.86f);
                if (onward>0) sato=V(4.57f+8.22f*onward,0,9.95f-1.032f*(1-Ease(0,.14f,onward)));
                otherYaw=-80;staffYaw=85;
                pace=onward<1 || turn>0 && turn<1 ? Mathf.Sin(age*7):0;
            }
            if (s==Beat.AtLift || s==Beat.WaitRx)
            {
                aoi=V(16.52f,.842f,9.49f);yaw=-81;reach=.55f;
            }
            if (seat)
            {
                float sitDown=s==Beat.ByBench?Ease(.1f,2.7f,age):1;
                sit=sitDown;aoi=V(7.881f,.842f-.39f*sit,8.541f);yaw=59;
                reach=s==Beat.Talk || s==Beat.Cough && age>9 ? .83f:0;
                float low=s==Beat.PocketAir?Ease(19,25,age):From(Beat.PassVoice)?1:0;
                ren=V(9.635f,.89f-.435f*low,8.736f);otherYaw=-56;staffYaw=-100;
                sato=V(11.57f,0,9.6f);
            }
            keeper.transform.localPosition=sato;keeper.transform.localRotation=Quaternion.Euler(0,staffYaw,0);
            float crouch=Mathf.Clamp01((.89f-ren.y)/.435f);
            twin.Place(hall,ren,otherYaw,0,crouch,0,0,torch.Eye.position,clock,pace);
            mori.Pose(aoi,yaw,sit,reach,pace,s==Beat.Unseal && age<8.6f,p.Source!=null && p.Source.StartsWith("Аои  /  в зале") && p.Text!=null && !p.Text.StartsWith("["),clock);
        }
        static AudioClip ShiftEffect(bool chime)
        {
            const int hz=22050;
            float[] samples=new float[hz*(chime ? 3 : 2)];
            var tone=new[]{392f,493.88f,587.33f,783.99f};
            var random=new System.Random(23);float low=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)hz,value=0;
                if (chime)
                {
                    for(int j=0;j<4;j++)
                    {
                        float u=t-.39f*j;if (u<0) break;
                        float phase=2*Mathf.PI*tone[j]*u;
                        value+=(.43f*Mathf.Sin(phase)+.116f*Mathf.Sin(phase*2.017f))*Mathf.Min(1,120*u)*Mathf.Exp(-4.2f*u);
                    }
                }
                else
                {
                    float n=(float)random.NextDouble()*2-1;low+=.18f*(n-low);
                    float burst=t<.59f?t:t-.59f;
                    float env=Mathf.Min(1,42*burst)*Mathf.Exp(-5*burst);
                    value=env*(1.77f*low+.14f*n+.28f*Mathf.Sin(1131*burst-289*burst*burst))+.19f*low*Mathf.Sin(1.57f*t);
                }
                samples[i]=Mathf.Clamp(value,-.94f,.94f);
            }
            var clip=AudioClip.Create(chime?"All present":"Return air",samples.Length,1,hz,false);clip.SetData(samples,0);return clip;
        }
        bool ShiftAudio(Sound fx)
        {
            if (!p.InShift) return false;
            switch(fx)
            {
                case Sound.Runner:doorRail.PlayOneShot(foley.Hinge,.91f);break;
                case Sound.Roster:if (!fourNotes) fourNotes=ShiftEffect(true);officeBell.PlayOneShot(fourNotes,.78f);break;
                case Sound.Teacup:atCup.PlayOneShot(foley.Paper,.64f);atCup.PlayOneShot(foley.Latch,.54f);break;
                case Sound.LowerBreath:if (!cough) cough=ShiftEffect(false);underSeat.PlayOneShot(cough,.91f);break;
                default:return false;
            }
            return true;
        }
    }
}
