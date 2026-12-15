using UnityEngine;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        float handleTime=-5,passengerZ;
        float companionX=18.88f,stepPhase;
        bool atDoor;
        AudioClip relay;
        static AudioClip Surf()
        {
            const int hz=22050;
            var clip=AudioClip.Create("Lee side",hz*9,1,hz,false);
            var data=new float[clip.samples];var rng=new System.Random(1512);float low=0,mid=0;
            for(int i=0;i<data.Length;i++)
            {
                float a=i*(2*Mathf.PI/data.Length),n=(float)rng.NextDouble()*2-1;
                low+=.023f*(n-low);mid+=.17f*(n-mid);
                float crest=Mathf.Pow(.5f+.5f*Mathf.Sin(2*a+Mathf.Sin(a)),3);
                data[i]=Mathf.Clamp((2.4f*low+.46f*mid)*(.27f+.66f*crest)+n*(.009f+.046f*crest),-.98f,.98f);
            }
            clip.SetData(data,0);return clip;
        }
        AudioClip RelaySample()
        {
            if (relay) return relay;
            relay=AudioClip.Create("Double contact",22050,1,22050,false);
            var data=new float[relay.samples];
            for(int i=0;i<data.Length;i++)
            {
                float time=i/22050f, t=time-.24f;
                data[i]=t>=0 ? (.5f*Mathf.Sin(t*4563)+.22f*Mathf.Sin(t*7111))*Mathf.Exp(-t*5) :
                    Mathf.Sin(8250*time)*Mathf.Exp(-Mathf.Repeat(time,.12f)*145)*.86f;
            }
            relay.SetData(data,0);return relay;
        }
        bool ZeroAudio(Sound fx)
        {
            if (!p.InGlass && !p.InShift) return false; // IV and V share handheld foley.
            switch (fx)
            {
                case Sound.Rap:PlayNear(foley.Knock,.55f);break;
                case Sound.Plastic:PlayNear(foley.Latch,.54f);break;
                case Sound.ReplyBell:PlayNear(p.Inspecting ? RelaySample() : foley.Lock,.73f);break;
                case Sound.Dial:PlayNear(foley.Latch,.57f);break;
                case Sound.Handle:PlayNear(foley.Lock,.67f);break;
                case Sound.Paper:PlayNear(foley.Paper,.52f);break;
                case Sound.Cloth:PlayNear(foley.Soft,.63f);break;
                case Sound.Scrape:PlayNear(foley.Hinge,.61f);break;
                case Sound.Gate:if (p.Step!=Beat.Stooped) return false;PlayNear(foley.Hinge,.63f);break;
                default:return false;
            }
            return true;
        }
        string ZeroPrompt(Target k)
        {
            switch (k)
            {
                case Target.Pane:return p.Step==Beat.Window ? "Всмотреться в стекло" : p.Step==Beat.Fallen ? "Открыть тамбур" : p.CanTry ? "Потянуть ручку" : "Дверь под давлением";
                case Target.Loop:return "Подобрать тягу с петлёй";
                case Target.Outlet:return p.Step==Beat.Link ? "Надеть петлю" : p.Step==Beat.RouteDrain ? "Перевести на цистерну" : "Слив";
                case Target.Shoulder:return walker.Crouched && walker.EyeHeight<1.25f ? "Помочь подняться" : "Сначала присядь рядом";
                case Target.Twin:return p.Step==Beat.Passes ? "Протянуть оба пропуска" : p.Step==Beat.Handset ? "Поднести трубку" : "Сравнить рубашки";
                case Target.Receiver:return "Снять трубку";
                case Target.Recorder:return p.Step==Beat.Aligned ? "Искать на двух дорожках" : "Сверить ленты";
                case Target.Striker:return "Снять кожух под телефоном";
                case Target.Beacon:return "Рассмотреть огонь за волноломом";
                default:return "";
            }
        }
        void UseZero(Target k)
        {
            if (k==Target.Beacon)
            {
                chapter.Tell(p.Mounted ? "Как на снимке мальчика. Раньше встречали прямо у воды." : "На корме светится одно окно. Катер держится за волноломом.",5);return;
            }
            if (k==Target.Shoulder && (!walker.Crouched || walker.EyeHeight>=1.25f)) { chapter.Tell("Не достаю петлю. Надо присесть.");return; }
            bool tug=k==Target.Pane && p.CanTry;
            if (!p.Act(k,torch.Owned,walker.Body.position.x))
            {
                if (k==Target.Pane) chapter.Tell("С той стороны держит и он. Вода не даёт открыть.");
                else if (k==Target.Outlet && p.Step==Beat.Pressure) chapter.Tell("Нет тяги. Он показывает на откидное сиденье.");
                return;
            }
            if (tug) { handleTime=Time.time;chapter.Tell("Мы тянем вдвоём. Он отпускает первым.",3.8f); }
        }
        public void RestoreZero(int anchor,CameraRig rig)
        {
            // Rebuild the released winch too: after a reload at 0, -1 must still be traversable on return.
            RestoreWing(15,rig);
            var feet=V(11.4f,2*Deck+.025f,11.43f);float yaw=0;
            if (anchor==16) { feet.x=14.65f;feet.z=10; yaw=-45; }
            if (anchor==17 || anchor==18 || anchor==19) feet.x=anchor==17?9.01f:9.925f;
            if (p.Step==Beat.Phone || anchor==28 || p.Step==Beat.AnswerGiven) feet.x=13.87f;
            if (p.Step==Beat.Outside || p.Step==Beat.Proof || anchor==26) { feet.x=8.65f;feet.z=-.83f;yaw=180; }
            if (p.Step==Beat.GoBack) { feet.x=14.77f;feet.z=10;yaw=90; }
            if (anchor==30) { feet=V(14.77f,Deck+.025f,10);yaw=-90; }
            if (anchor==31) { feet=V(5,Deck+.025f,10);yaw=-90;companionX=6.13f;atDoor=true; }
            if (anchor>=47) LowSpawn(anchor,out feet,out yaw);
            else if (anchor>=32) ShiftSpawn(anchor,out feet,out yaw);
            walker.Capsule.enabled=false;walker.Body.position=feet;walker.Capsule.enabled=true;
            rig.Face(yaw);
        }
        void ReturnTogether(Vector3 feet,float clock)
        {
            if (passengerZ==0) passengerZ=feet.z>=10 ? 9.26f : 10.74f;
            bool landed=From(Beat.Home);
            // Follow the clear central lane once the player has left the cabin. The two roots
            // coincide at -1. Reparent only after the car has stopped and the doors have opened.
            float before=companionX;
            if (landed && feet.x<15.95f && !atDoor)
            {
                float stop=Mathf.Max(6.13f,feet.x+1.04f);
                companionX=Mathf.MoveTowards(before,Mathf.Min(stop,before),Mathf.Min(.05f,Time.deltaTime)*1.62f);
                if (companionX<=6.13f) atDoor=true;
            }
            float side=passengerZ<10 ? -1 : 1;
            float z=10+side*(.26f+.48f*Ease(17.32f,18.88f,companionX)+.32f*(1-Ease(6.13f,7.42f,companionX)));
            float old=stepPhase;stepPhase+=(before-companionX)*5.76f;
            if (Mathf.FloorToInt(old/Mathf.PI)!=Mathf.FloorToInt(stepPhase/Mathf.PI))
                companionSteps.PlayOneShot(foley.Soft,.46f);
            float stride=before>companionX ? Mathf.Sin(stepPhase) : 0;
            var hip=V(companionX,.89f+.025f*stride*stride,z);
            twin.Place(landed?hall:car,hip,landed?-90:side<0?-45:-135,0,0,0,0,torch.Eye.position,clock,stride);
            if (landed) companionSteps.transform.localPosition=V(hip.x,.1f,hip.z);
        }
        void ApplyZero()
        {
            Beat s=p.Step;float t=p.Age,clock=Time.time;
            var feet=walker.Body.position;
            twin.HasThread(From(Beat.Threads) && (s!=Beat.Threads || t>=9.2f));
            if (From(Beat.SealDown))
            {
                ReturnTogether(feet,clock);
                return;
            }
            if (!p.OnZero) return;
            if (!breakers.isPlaying && !AudioListener.pause) breakers.Play();
            bool dry=From(Beat.Fallen), rescued=From(Beat.Rescue);
            float fall=s==Beat.Drain ? Ease(.96f,8.64f,t) : dry?1:0;
            float lift=s==Beat.Rescue ? Ease(.13f,2.63f,t) : rescued?1:0;
            float crack=s==Beat.Stooped ? Ease(0,.62f,t) : rescued?1:0;
            float pull=1-Ease(1.24f,2.18f,clock-handleTime);
            float lever=s==Beat.Drain ? Ease(0,.62f,t) : dry?1:0;
            float drop=s==Beat.Drain ? Ease(8.5f,9.2f,t) : dry?1:0;
            shutter.localPosition=V(11.4f+.56f*crack+1.18f*lift,0,13.58f);
            paneHandle.localRotation=Quaternion.Euler(0,0,33*drop+7*pull);
            Show(flood,!dry);flood.localPosition=V(11.4f,1.99f-1.95f*fall+.012f*Mathf.Sin(clock*3),13.754f);
            Show(arrow,s==Beat.Turn ? t>=6.8f : From(Beat.Pressure) && !dry);
            Show(wetTrail,s==Beat.Drain && t>1.4f && t<8.65f);
            wetTrail.localScale=V(1,1,Mathf.Max(.01f,1-fall));
            Show(looseLoop,!From(Beat.Link));Show(onPin,From(Beat.RouteDrain));
            outlet.localRotation=Quaternion.Euler(0,0,-62*lever);onPin.localRotation=outlet.localRotation;
            Show(telephone,!From(Beat.Outside));Show(coil,!From(Beat.Outside));
            telephone.localPosition=From(Beat.Handset)?V(11.67f,1.02f,13.15f):V(13.78f,1.469f,13.2f);
            coil.localPosition=From(Beat.Handset)?V(14.06f,1.42f,13.172f):V(14.11f,1.42f,13.19f);
            coil.localRotation=Quaternion.Euler(0,0,From(Beat.Handset)?-78:0);
            coil.localScale=V(1,From(Beat.Handset)?5.53f:1,1);
            float peel=s==Beat.AnswerGiven ? Ease(0,.57f,t) : From(Beat.GoBack)?1:0;
            cover.localPosition=V(13.87f,.815f-.444f*peel,13.15f-.082f*peel);
            cover.localRotation=Quaternion.Euler(-52*peel,0,0);
            Show(flag,From(Beat.AnswerGiven));Show(threadPass,s==Beat.Threads && t>=9.2f || From(Beat.Phone) && !From(Beat.GoBack));
            Show(shoreGate,!From(Beat.Outside));
            Show(targets[Target.Pane].transform,s==Beat.Window || p.CanTry || s==Beat.Fallen);
            Show(targets[Target.Loop].transform,s==Beat.Pressure);
            Show(targets[Target.Outlet].transform,s==Beat.Pressure || s==Beat.Link || s==Beat.RouteDrain);
            Show(targets[Target.Shoulder].transform,s==Beat.Stooped);
            Show(targets[Target.Twin].transform,s==Beat.Passes || s==Beat.Handset || s==Beat.Seam);
            Show(targets[Target.Receiver].transform,s==Beat.Phone);
            Show(targets[Target.Recorder].transform,s==Beat.Outside || s==Beat.Aligned);
            Show(targets[Target.Striker].transform,s==Beat.Flag);
            drumA.localRotation=Quaternion.Euler(0,0,From(Beat.Aligned)?-44:clock*-8);
            drumB.localRotation=Quaternion.Euler(0,0,From(Beat.Aligned)?-44:clock*13);
            float flash=s==Beat.Rescue ? Ease(16.9f,17.08f,t)*(1-Ease(17.09f,17.69f,t)) : 0;
            whiteCap.Emit(new Color(.11f,.16f,.172f)*(1+10*flash));
            float wave=.19f*Mathf.Sin(clock*1.37f);
            seaLevel.localPosition=V(10,-1.02f+wave,0);spray.localPosition=V(10,-.949f+wave,.73f*Mathf.Sin(clock*1.52f));
            boatLamp.localPosition=V(14+.44f*Mathf.Sin(clock*.53f),.7f+wave,-19);
            boatLamp.localRotation=Quaternion.Euler(0,5,5*Mathf.Sin(clock*1.37f));
            float rain=Mathf.Repeat(clock*6.4f,1.05f);storm.localPosition=V(.29f*rain,-rain,.16f*rain);
            float wipe=s==Beat.Rescue?Ease(3,3.63f,t)*(1-Ease(4.1f,4.97f,t)):0;
            float offer=s==Beat.Threads?Ease(.1f,.91f,t)*(1-Ease(10.3f,11.52f,t)):0;
            Show(wrist,wipe>0 || offer>0);
            if (wrist.gameObject.activeSelf)
            {
                wrist.localPosition=V(-.156f+.115f*wipe,-.271f+.206f*wipe+.178f*offer,.224f+.093f*offer);
                wrist.localRotation=Quaternion.Euler(4,-8,17-74*wipe);
                Show(myThread,offer>0 && t>=9.2f);
                Show(myPass,offer>0);Show(hisPass,offer>0 && t<9.2f);
                float scale=1;
                var reach=wrist.position-torch.Eye.position;
                if (Physics.SphereCast(torch.Eye.position,.095f,reach.normalized,out var hit,reach.magnitude,1,QueryTriggerInteraction.Ignore))
                    scale=Mathf.Clamp(hit.distance/reach.magnitude,.26f,1);
                wrist.localPosition*=scale;wrist.localScale=Vector3.one*scale;
            }
            if ((s==Beat.Drain && t>1.71f) || s==Beat.Fallen) twin.Hide();
            else if (!From(Beat.Stooped))
            {
                float turn=s==Beat.Turn?Ease(.13f,2.7f,t):From(Beat.Pressure)?1:0;
                float sink=s==Beat.Drain?Ease(.56f,1.72f,t):0;
                twin.Place(pier,V(11.41f,1.365f-.71f*sink,14.103f),180*turn,0,0,pull,0,torch.Eye.position,clock);
            }
            else
            {
                float stand=s==Beat.AnswerGiven?Ease(37,42,t):s==Beat.GoBack?1:0;
                twin.Place(pier,V(11.81f-.41f*lift,.421f+.032f*lift+.57f*stand,13.546f-.157f*lift),180,1-lift,lift-stand,0,wipe,torch.Eye.position,clock);
                if (threadPass.gameObject.activeSelf) threadPass.position=twin.Fingers+V(-.027f,-.089f,-.059f);
            }
        }
    }
}
