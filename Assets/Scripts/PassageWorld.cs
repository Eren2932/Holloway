using System.Collections.Generic;
using UnityEngine;
using static Holloway.Parts;

namespace Holloway
{
    public sealed partial class PassageWorld
    {
        public const float Deck=5.4f;
        readonly Chapter chapter;
        readonly Passage p;
        readonly PlayerController walker;
        readonly FlashlightController torch;
        readonly Transform lower, car, hall, door, slot, tail, dock, snap, zero, bottom, top;
        readonly SurfaceLibrary m;
        readonly Material print, red, button, indicator;
        readonly PushKey floorKey,readerKey;
        readonly Transform landingKey, levelZero, warning, clearPlate;
        readonly Material floorLegend;
        readonly Transform[] leaves=new Transform[2];
        readonly Dictionary<Target,StationTarget> targets=new Dictionary<Target,StationTarget>();
        readonly BoxCollider barrier;
        readonly PassageAudio sound;
        public readonly Texture2D Sheet;
        // Integrated smooth velocity ramp. Both acceleration and speed vanish at rest.
        public static float Travel(float t)
        {
            const float run=17.75f, ramp=2.15f;
            float time=Mathf.Clamp(t-.35f,0,run);
            float d=Mathf.Min(time,run-time), u=d/ramp;
            float area=d<ramp ? ramp*u*u*u*(1-.5f*u) : d-ramp*.5f;
            float h=Deck*area/(run-ramp);
            return time<=run*.5f ? h : Deck-h;
        }
        public bool Upper => !lower.gameObject.activeSelf;
        public StationTarget Find(Target k) => targets[k];
        public Transform Car => car;
        public Transform Hall => hall;
        public bool NearDesk => walker.Body.position.z<7.25f && walker.Body.position.x>9 && walker.Body.position.x<14.1f;
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        static void Show(Transform t,bool on) { if (t.gameObject.activeSelf!=on) t.gameObject.SetActive(on); }
        void Hot(Transform parent,Target k,Vector3 pos,Vector3 size)
        {
            var point=Node(parent,k.ToString(),pos).gameObject.AddComponent<StationTarget>();
            point.Init(this,k,size); targets.Add(k,point);
        }
        // Atlas rectangles use top-left pixels. Local +Z faces the viewer, so X is reversed.
        Transform Ink(Transform root,int id,Vector3 at,float w,float h,float yaw=0)
        {
            int x=id<0 ? (id==-1 ? 0 : id==-2 ? 512 : id==-3 ? 0 : id==-4 ? 320 : 640) : id%4*256;
            int y=id<0 ? (id>=-2 ? 0 : 320) : 640+id/4*64;
            int sw=id<0 ? (id>=-2 ? 512 : id==-5 ? 384 : 320) : 256;
            int sh=id<0 ? 320 : 64;
            var t=Box(root,"Print "+id,at,V(w,h,.009f),print);
            t.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=t.GetComponent<MeshFilter>().sharedMesh;
            var v=mesh.vertices; var uv=new Vector2[v.Length];
            for (int i=0;i<v.Length;i++) uv[i]=new Vector2((x+sw*.5f-v[i].x/w*(sw-3))/1024f,1-(y+sh*.5f-v[i].y/h*(sh-3))/1024f);
            mesh.uv=uv;
            if (id>=0 && id!=4 && id!=23) Hardware.Frame(t,w,h,m);
            return t;
        }
        public PassageWorld(Transform level,FloorPlan floor,SurfaceLibrary mats,SoundBank bank,Chapter state,PlayerController player,FlashlightController light)
        {
            lower=level; m=mats; chapter=state; p=state.Next; walker=player; torch=light;
            Sheet=SurfaceLibrary.Image("Print/PassagePrint");
            print=m.Print(Sheet);
            print.Emit(new Color(.055f,.049f,.036f));
            red=new Material(m.Ochre){color=new Color(.9f,.05f,.02f)};
            red.Emit(new Color(.48f,.016f,.009f));
            var log=floor.Items[(int)Item.Dispatch].transform;
            button=floor.Items[(int)Item.Dispatch].PlaybackKey.GetComponent<MeshRenderer>().sharedMaterial;
            var fixedParts=Node(level.parent,"Landing -2",Vector3.zero);
            zero=Ink(fixedParts,0,V(16.18f,2.444f,10),.43f,.141f,-90);
            tail=Node(fixedParts,"Thread in recorder",log.position+V(-.102f,-.267f,0));
            Box(tail,"Thread",V(0,-.05f,0),V(.018f,.129f,.014f),red).localRotation=Quaternion.Euler(-17,0,0);
            Box(tail,"Thread",V(0,-.14f,.009f),V(.018f,.081f,.014f),red).localRotation=Quaternion.Euler(38,0,0);
            LightBake.Finish(fixedParts,false,tail,zero);
            car=Node(level.parent,"Freight 02",Vector3.zero);
            Box(car,"Subfloor",V(17.925f,-.1f,10),V(3.15f,.2f,2.8f),m.Tread,true);
            Box(car,"Roof",V(17.925f,2.58f,10),V(3.15f,.16f,2.8f),m.Ceiling,true);
            Box(car,"Back",V(19.43f,1.25f,10),V(.14f,2.5f,2.8f),m.Door,true);
            door=Node(car,"Gate",V(16.46f,0,10));
            LiftCall.Bind(door,state,bank);
            // The interlock still belongs to LiftCall. This panel only requests status.
            landingKey=Node(door,"Landing indicator",V(-.284f,1.31f,-1.045f),-90);
            Box(landingKey,"Call station",Vector3.zero,V(.294f,.412f,.06f),m.Trim);
            var call=door.GetComponent<LiftCall>();
            call.Key=Hardware.RoundKey(landingKey,V(0,0,.063f),.066f,m,m.Ochre);
            var sight=landingKey.gameObject.AddComponent<BoxCollider>();sight.isTrigger=true;
            sight.size=V(.42f,.59f,.226f);sight.center=V(0,0,.016f);
            LightBake.NoCast(landingKey);
            barrier=door.gameObject.AddComponent<BoxCollider>(); barrier.center=V(0,1.22f,0); barrier.size=V(.14f,2.44f,1.52f);
            for (int i=0;i<2;i++)
            {
                int side=2*i-1;
                var leaf=leaves[i]=Node(door,"Sliding leaf",V(0,0,side*.38f));
                Box(leaf,"Metal",V(0,1.25f,0),V(.119f,2.5f,.76f),m.Door,true);
                for (int k=-2;k<=2;k++) Box(leaf,"Flute",V(0,1.23f,k*.14f),V(.134f,2.42f,.023f),m.Rust);
                Box(leaf,"Seal",V(0,1.25f,-side*.37f),V(.141f,2.5f,.02f),m.Trim);
                Box(car,"Fixed return",V(16.62f,1.25f,10+side*1.053f),V(.14f,2.5f,.61f),m.Trim,true);
                Box(car,"Cab side",V(18.04f,1.25f,10+side*1.31f),V(2.94f,2.5f,.14f),m.Door,true);
                for(int k=0;k<5;k++) Box(car,"Pressed joint",V(16.82f+.56f*k,1.25f,10+side*1.231f),V(.034f,2.49f,.024f),m.Trim);
                Tube(car,"Handrail",V(17.95f,.85f,10+side*1.087f),.036f,2.36f,V(0,0,90),m.Rust);
                for (int k=0;k<3;k++) Tube(car,"Standoff",V(16.85f+1.1f*k,.85f,10+side*1.17f),.024f,.17f,V(90,0,0),m.Trim);
                Box(car,"Bumper",V(17.99f,.37f,10+side*1.19f),V(2.66f,.095f,.106f),m.Trim,true);
                Box(car,"Kick stripe",V(17.99f,.37f,10+side*1.134f),V(2.66f,.025f,.01f),m.Ochre);
            }
            Box(car,"Transom",V(16.62f,2.36f,10),V(.15f,.3f,1.53f),m.Trim,true);
            bottom=Ink(car,1,V(16.707f,2.35f,10),.57f,.215f,90);
            top=Ink(car,2,V(16.71f,2.35f,10),.57f,.215f,90);
            levelZero=Ink(car,0,V(16.71f,2.35f,10),.57f,.215f,90);
            Box(car,"Inspection light",V(18,2.447f,10),V(1.32f,.09f,.45f),m.Lens);
            for(int k=-4;k<=4;k++) Box(car,"Guard",V(18+.15f*k,2.391f,10),V(.019f,.025f,.49f),m.Trim);
            for(int k=0;k<7;k++) Box(car,"Tread",V(16.73f+.393f*k,.002f,10),V(.02f,.004f,2),m.Rust);
            Box(car,"Panel",V(18,1.46f,11.158f),V(1.72f,.91f,.153f),m.Trim,true);
            Ink(car,3,V(18.45f,1.726f,11.067f),.598f,.154f,180);
            Box(car,"Reader",V(18.45f,1.525f,11.053f),V(.48f,.062f,.078f),m.Rust);
            var pickup=Node(car,"Reader release",V(18.45f,1.532f,11.007f),180);
            readerKey=Hardware.RectKey(pickup,Vector3.zero,.382f,.047f,m,m.Trim);
            slot=Node(car,"Output card",V(18.45f,1.413f,10.992f));
            Ink(slot,-2,Vector3.zero,.31f,.194f,180);
            Box(slot,"Loose end",V(.106f,-.15f,-.01f),V(.015f,.165f,.02f),red).localRotation=Quaternion.Euler(0,0,-16);
            Hot(car,Target.Second,V(18.45f,1.442f,10.995f),V(.68f,.69f,.245f));
            warning=Ink(car,5,V(17.58f,1.76f,11.064f),.715f,.165f,180);
            var keywell=Node(car,"Floor selector",V(17.58f,1.481f,11.042f),180);
            floorKey=Hardware.RectKey(keywell,Vector3.zero,.736f,.196f,m,m.Ochre);
            var legend=Ink(floorKey.transform,4,V(0,0,.0315f),.715f,.178f);
            floorLegend=new Material(print);
            legend.GetComponent<MeshRenderer>().sharedMaterial=floorLegend;
            LightBake.NoCast(legend);
            zeroPrint=m.Print(SurfaceLibrary.Image("Print/ZeroSigns"));
            zeroPrint.Emit(new Color(.087f,.08f,.069f));
            clearPlate=Plaque(car,13,V(17.58f,1.76f,11.064f),.715f,180);
            indicator=new Material(m.Bulb){color=Color.black};
            Box(car,"Interlock",V(17.58f,1.298f,11.055f),V(.41f,.045f,.071f),indicator);
            Hot(car,Target.Floor,V(17.58f,1.487f,11),V(.821f,.715f,.214f));
            dock=Node(car,"Lamp clip",V(17.65f,1.22f,8.994f));
            Ink(car,6,V(17.65f,1.6f,8.85f),.61f,.157f);
            Box(car,"Charger",V(17.65f,1.22f,8.87f),V(.32f,.49f,.18f),m.Trim);
            // Lens up; roll the side key towards the aisle (+Z), not into the charger.
            dock.localRotation=Quaternion.Euler(-90,0,180);
            FlashlightController.Model(dock,m,out _,false);
            Hot(car,Target.Lamp,V(17.65f,1.243f,8.983f),V(.51f,.72f,.23f));
            for (int k=0;k<3;k++) Box(car,"Back joint",V(19.341f,1.25f,9.29f+.71f*k),V(.045f,2.5f,.037f),m.Trim);
            // The worn polish on the inside pulls the eye back toward the seam.
            Box(car,"Rear rub",V(19.323f,1.21f,9.635f),V(.025f,.021f,.469f),m.Rust);
            Box(car,"Vent",V(19.32f,1.62f,9.64f),V(.096f,.06f,.542f),m.Trim);
            snap=Node(car,"Loose print",V(19.253f,1.59f,9.64f));
            Ink(snap,-3,V(0,-.182f,0),.364f,.364f,-90);
            Hot(car,Target.Photo,V(19.24f,1.39f,9.64f),V(.19f,.63f,.59f));
            StationLight.Cabin(car);
            LightBake.Finish(car,true,leaves[0],leaves[1],slot,dock,snap,bottom,top,landingKey,levelZero,warning,clearPlate);
            hall=Node(level.parent,"Arrivals   /   -1",Vector3.zero);
            BuildHall(); BuildWing(bank); hall.position=V(0,Deck,0);
            BuildZero(); BuildShift(); BuildLow();
            sound=new PassageAudio(bank,car,log,hall,snap);
            p.Emit+=fx=>{ if (!LowAudio(fx) && !ShiftAudio(fx) && !ZeroAudio(fx) && !WingAudio(fx)) sound.Play(fx,p.Step); };
            Apply();
        }
        public string Prompt(Target k)
        {
            if ((int)k>=(int)Target.ServiceGate || p.InLow && (k==Target.Radio || k==Target.Names || k==Target.Tea)) return LowPrompt(k);
            if (p.InShift)
            {
                string specific=ShiftPrompt(k);if (specific.Length>0) return specific;
            }
            if (k==Target.Door && p.Step==Beat.Threshold) return "Сдвинуть дверь вместе с Сато";
            if ((int)k>=(int)Target.Pane) return ZeroPrompt(k);
            if (k==Target.Door && p.Step==Beat.Home) return "Прислушаться у щели";
            if ((int)k>=(int)Target.Coats) return WingPrompt(k);
            switch (k)
            {
                case Target.Lamp:return "Снять лампу осмотра";
                case Target.Second:return "Вытянуть второй пропуск";
                case Target.Floor:return p.Step==Beat.Cleared ? "0   /   Верхний пост" : !p.Compared ? "Сначала проверь «Выход»" : !torch.Owned ? "Нужна лампа у поручня" : walker.Body.position.x<17.12f ? "Отойди от створок" : p.Step==Beat.Pair ? "Сато на связи" : "-1   /   Зал встречи";
                case Target.Photo:return "Взять фотографию мальчика";
                case Target.Album:return p.Mounted ? "Рассмотреть лестницу" : p.HasPhoto ? "Вернуть снимок под уголки" : "Пустые уголки";
                case Target.Names:return p.Step==Beat.Names ? (p.Age<4.5f ? "Выслушать Сато" : "Сдвинуть «Куросава» вправо") : "Сверить фамилии";
                case Target.Spool:return p.Step==Beat.Spool ? "Размотать ленту" : "Узел маршрута";
                case Target.Radio:return p.Step==Beat.Listen ? "Отпустить передачу" : p.Step==Beat.Sending ? "Клавиша нажата" : p.Step==Beat.Radio ? "Передать сообщение" : "Радиопост";
                case Target.Door:return "Проверить уплотнение";
                case Target.Rails:return "Прочитать надпись на рельсе";
                case Target.Tea:return "Проверить сдачу";
                default:return "Гардероб";
            }
        }
        public void Use(Target k)
        {
            if (!targets[k].gameObject.activeInHierarchy || chapter.Reading || p.Inspecting) return;
            if ((int)k>=(int)Target.ServiceGate || p.InLow && (k==Target.Radio || k==Target.Names || k==Target.Tea))
            { UseLow(k);return; }
            if (p.InShift && UseShift(k)) return;
            if ((int)k>=(int)Target.Pane) { UseZero(k); return; }
            if ((int)k>=(int)Target.Coats) { UseWing(k); return; }
            if (k==Target.Lamp && !torch.Owned)
            {
                torch.TakeAt(dock); chapter.Tell("Лампа заряжена."); return;
            }
            if (k==Target.Floor) floorKey.Tap(); // tactile feedback even when interlocked
            if (k==Target.Second) readerKey.Tap();
            if (k==Target.Tea) SelectTea();
            if (k==Target.Door) TestSeal();
            if (k==Target.Floor && Mathf.Abs(walker.Body.position.z-10)>1.08f)
            { chapter.Tell("Встань между поручнями."); return; }
            if (p.Act(k,torch.Owned,walker.Body.position.x))
            {
                if (k==Target.Album) chapter.Tell("Смотри. Лестница шла под зал. Прямо под эти скамьи.",5);
                if (k==Target.Photo) chapter.Tell("Мальчишка в каске. На обороте: «Первый ряд».",4);
                return;
            }
            switch (k)
            {
                case Target.Second: chapter.Tell("Надо войти в кабину."); break;
                case Target.Floor:chapter.Tell(!torch.Owned ? "Обернись. У другого поручня есть лампа. Или вернись в лазарет." : p.Goal(true));break;
                case Target.Album:if (!p.Mounted) chapter.Tell("На стене две пары уголков. Один снимок выпал.",4.3f);break;
                case Target.Names:if (p.Step!=Beat.Names) chapter.Tell("Сато и Куросава у лифта. Мори всё ещё слева.",4);break;
                case Target.Spool:chapter.Tell("02:27. А. Мори. Б-01. Лазарет. Изнутри.",5);break;
                case Target.Radio:chapter.Tell("На стекле: «Кэн, отпусти клавишу. М.»",4);break;
                case Target.Door:chapter.Tell("Вода выходит из-под резины. За дверью что-то подпирает раму.",4.4f);break;
                case Target.Rails:chapter.Tell("«Не ставить сумки. Оставить место для носилок». Здесь пол стёрт до металла.",5);break;
                case Target.Tea:chapter.Tell("Две монеты в лотке. Кто-то заплатил за чай и не дождался стаканчика.",4);break;

            }
        }
        public void Apply()
        {
            Beat s=p.Step; float t=p.Age;
            bool upstairs=p.AtHall || s==Beat.Landing || s==Beat.Rise && t>9;
            bool high=p.OnZero;
            Show(lower,!upstairs); Show(hall,upstairs && !high); Show(pier,high);
            float y=s==Beat.Hoist ? Deck+Travel(t) : s==Beat.Lowering ? 2*Deck-Travel(t) :
                high ? 2*Deck : p.AtHall || s==Beat.Landing ? Deck : s==Beat.Rise ? Travel(t) :
                s==Beat.Align ? -.078f*(1-Mathf.SmoothStep(0,1,(t-1.1f)/.47f)) : 0;
            // Carry both frames before SyncTransforms + Move; never add a floor on restore.
            float delta=y-car.localPosition.y;
            if (delta!=0)
            {
                car.localPosition=V(0,y,0);
                if (p.RunningLift || s==Beat.Landing || s==Beat.OpenZero || s==Beat.OpenHall) walker.Body.position+=Vector3.up*delta;
            }
            float opening=s==Beat.Closing || s==Beat.SealUp || s==Beat.SealDown ? 1-Mathf.SmoothStep(0,1,t/2.1f) :
                p.RunningLift ? 0 :
                s==Beat.Opening || s==Beat.Landing || s==Beat.OpenZero || s==Beat.OpenHall ? Mathf.SmoothStep(0,1,t/2.1f) :
                p.AtHall || s==Beat.Board || s==Beat.Compare || s==Beat.Pair || s==Beat.Ready ? 1 : 0;
            barrier.enabled=opening<1 || p.Locked;
            for(int i=0;i<2;i++)
            {
                float z=(2*i-1)*(.38f+.79f*opening);
                if (leaves[i].localPosition.z!=z) leaves[i].localPosition=V(0,0,z);
            }
            Show(landingKey,!upstairs && s!=Beat.Rise);
            Show(zero,(int)s<(int)Beat.Fetch); Show(bottom,!upstairs); Show(top,upstairs && !high); Show(levelZero,high);
            Show(warning,!From(Beat.Fallen)); Show(clearPlate,From(Beat.Fallen));
            bool requestZero=s==Beat.Cleared || s==Beat.SealUp || s==Beat.Hoist;
            if (requestZero!=zeroLabel)
            {
                zeroLabel=requestZero;
                var uv=new Vector2(0,zeroLabel?64f/1024:0);
                floorLegend.SetTextureOffset("_BaseMap",uv); floorLegend.SetTextureOffset("_EmissionMap",uv);
            }
            Show(tail,s==Beat.Thread); Show(slot,!p.Compared && s!=Beat.Compare);
            Show(dock,!torch.Owned);
            Show(targets[Target.Lamp].transform,!torch.Owned && opening==1);
            Show(targets[Target.Second].transform,s==Beat.Board);
            Show(targets[Target.Floor].transform,!p.Locked && (!p.AtHall || s==Beat.Cleared || s==Beat.GoBack) && opening==1);
            Show(snap,!p.HasPhoto && !p.Mounted && (p.Offered || s==Beat.Rise && t>=4.4f));
            float feed=s==Beat.Rise ? Mathf.SmoothStep(0,1,(t-4.4f)/2.9f) : 1;
            snap.localScale=V(1,Mathf.Max(.005f,feed),1);
            snap.localRotation=Quaternion.Euler(0,0,-3-4*Mathf.Sin(Time.time*2.8f));
            Show(targets[Target.Photo].transform,p.CanInspectPhoto && (!p.InGlass || !p.Locked));
            button.Emit(s==Beat.Answer ? Color.white*2.1f : p.Active ? Color.black : new Color(.33f,.19f,.035f));
            indicator.Emit(s==Beat.Ready || s==Beat.Cleared || s==Beat.GoBack ? new Color(2.4f,1.71f,.68f) : new Color(.27f,.09f,.02f));
            if (upstairs && !high) AnimateHall();
            if (p.InGlass) ApplyZero();
            sound.Mix(s,t);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            CheckLanding();
#endif
        }
    }
}
