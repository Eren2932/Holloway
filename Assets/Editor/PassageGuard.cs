using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Holloway.Editor
{
    public static class PassageGuard
    {
        [MenuItem("Holloway/Play from recorder (no saves)")]
        public static void Rehearse()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Scenes/Main.unity")
            {
                Debug.LogWarning("[Holloway] Open Assets/Scenes/Main.unity first.");
                return;
            }
            SessionState.SetBool("Holloway.RecorderOnce",true);
            EditorApplication.isPlaying=true;
        }

        [MenuItem("Holloway/Play from lift (no saves)")]
        static void Lift() { Jump(2); }
        [MenuItem("Holloway/Play at Sato (no saves)")]
        static void Keeper() { Jump(3); }
        [MenuItem("Holloway/Play after Mika (no saves)")]
        static void Coats() { Jump(8); }
        [MenuItem("Holloway/Play at gallery (no saves)")]
        static void Gallery() { Jump(12); }
        [MenuItem("Holloway/Play IV from gallery exit (no saves)")]
        static void FromCrank() { Jump(15); }
        [MenuItem("Holloway/Play IV at glass (no saves)")]
        static void AtGlass() { Jump(16); }
        [MenuItem("Holloway/Play IV at recorder (no saves)")]
        static void AtPier() { Jump(25); }
        [MenuItem("Holloway/Play IV on return (no saves)")]
        static void FromZero() { Jump(29); }
        [MenuItem("Holloway/Play IV after rescue (no saves)")]
        static void Rescued() { Jump(22,1); }
        [MenuItem("Holloway/Play IV after sync (no saves)")]
        static void Linked() { Jump(26); }
        [MenuItem("Holloway/Play IV at shirts (no saves)")]
        static void Shirts() { Jump(27); }
        [MenuItem("Holloway/Play IV at yellow door (no saves)")]
        static void AtDoor() { Jump(31,1); }
        [MenuItem("Holloway/Play V at intake (no saves)")]
        static void Survey() { Jump(33); }
        [MenuItem("Holloway/Play V at roster (no saves)")]
        static void Roster() { Jump(35,0,5<<16); }
        [MenuItem("Holloway/Play V at lift (no saves)")]
        static void LiftStop() { Jump(39,0,5<<16); }
        [MenuItem("Holloway/Play V at bench (no saves)")]
        static void Seat() { Jump(42,0,21<<16); }
        [MenuItem("Holloway/Play VI from hall (no saves)")]
        static void Descent() { Jump(46,0,21<<16); }
        [MenuItem("Holloway/Play VI at the pipes (no saves)")]
        static void AtCap() { Jump(51,0,21<<16); }
        [MenuItem("Holloway/Play VI after interruption (no saves)")]
        static void AfterPinch() { Jump(53,0,(21<<16)|(3<<23)); }
        [MenuItem("Holloway/Play VI at windows (no saves)")]
        static void Windows() { Jump(57,0,(21<<16)|(1<<24)); }
        [MenuItem("Holloway/Play VI at the mark (no saves)")]
        static void Mark() { Jump(60,0,(21<<16)|(1<<24)|(3<<25)|(3<<27)); }
        static void Jump(int stage,int mark=0,int local=0)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Scenes/Main.unity")
            { Debug.LogWarning("Open Main.unity first"); return; }
            int bits=Passage.Encode(stage)|48|(mark<<13)|local;
            Check(Passage.Valid(bits),"invalid rehearsal "+stage);
            SessionState.SetInt("Holloway.WingOnce",bits);
            EditorApplication.isPlaying=true;
        }
        static void Check(bool pass,string reason)
        {
            if (!pass) throw new BuildFailedException("Passage: "+reason);
        }
        static void Until(Passage p,Beat target,float dt)
        {
            for (int i=0;i<Mathf.CeilToInt(70/dt) && p.Step!=target;i++) p.Tick(dt,true);
            Check(p.Step==target,"expected "+target+", got "+p.Step);
        }
        static void CheckSpeech(Passage p)
        {
            var jaw=new SatoSpeech();
            jaw.Prepare(p.Text);
            Check(jaw.Sample(p.SatoPhase())==0 && jaw.Sample(1)==0,"speech boundaries");
            float quiet=0;
            bool open=false,pause=false,restart=false;
            for (int i=0;i<220 && p.SatoSpeaking;i++)
            {
                p.Tick(.025f,true);
                float phase=p.SatoPhase(),weight=jaw.Sample(phase);
                Check(weight>=0 && weight<=100,"invalid speech shape");
                if (weight>30)
                {
                    open=true;
                    if (pause) restart=true;
                    p.Tick(0,true);
                    Check(p.SatoPhase()==phase && jaw.Sample(phase)==weight,"speech advanced on pause");
                }
                quiet=open && weight<1 ? quiet+.025f : 0;
                if (quiet>=.15f) pause=true;
            }
            Check(restart,"expected two sentences separated by silence");
            jaw.Prepare("Мбп");
            Check(jaw.Sample(.4f)==0,"bilabial closure");
        }
        static void Restart(Passage p,Beat expected)
        {
            int data=p.Snapshot(true,false,true);
            var fresh=new Passage();fresh.Restore(data);
            Check(fresh.Step==expected && fresh.Tried==p.Tried && fresh.Snapshot(true,false,true)==data,"restore "+expected);
            p.Restore(data);
        }
        static void CheckGlass(Passage p,float dt,bool tryHandle)
        {
            bool Hit(Target k) => p.Act(k,true,18);
            Check(!p.Act(Target.Floor,true,16.8f) && Hit(Target.Floor) && !Hit(Target.Floor),"interlock at -1");
            Until(p,Beat.Window,dt);Check(p.OnZero && !p.Locked && Hit(Target.Pane),"upper landing");
            Until(p,Beat.Pressure,dt);
            if (tryHandle) Check(Hit(Target.Pane) && !Hit(Target.Pane),"tug once");
            Check(Hit(Target.Loop) && Hit(Target.Outlet) && !Hit(Target.Outlet),"hang before turn");
            p.Restore(p.Snapshot(true,true,true));p.Tick(.5f,false);
            Check(p.Tried==tryHandle && Hit(Target.Outlet),"restored link");
            Until(p,Beat.Fallen,dt);Check(Hit(Target.Pane) && !Hit(Target.Shoulder),"door stroke");
            p.Tick(.7f,false);Check(Hit(Target.Shoulder) && !Hit(Target.Shoulder),"rescue");
            Restart(p,Beat.Rescue);
            while (p.Age<11) p.Tick(dt,false);
            Check(p.Text==(tryHandle?"Я пробовал.":"Я боялся."),"handle line");
            Until(p,Beat.Passes,dt);Check(Hit(Target.Twin),"passes");Restart(p,Beat.Threads);Until(p,Beat.Phone,dt);
            Check(Hit(Target.Receiver) && Hit(Target.Twin),"receiver");Restart(p,Beat.Steps);Until(p,Beat.Outside,dt);
            Check(Hit(Target.Recorder) && !p.Pin(2,0) && !p.Pin(4,7) && p.Pin(2,5),"relay alignment");
            p.Restore(p.Snapshot(true,false));Check(Hit(Target.Recorder) && !p.Pin(7,10) && p.Pin(5,8),"paired search");
            Restart(p,Beat.Proof);
            Until(p,Beat.Seam,dt);Check(Hit(Target.Twin),"shirt");p.FinishInspection(true);
            Check(p.Step==Beat.Shirts && !p.LinkCot(1) && !p.Sweep(1,.1f),"no guessed proof");
            Check(p.Sweep(0,.48f) && p.Sweep(1,.36f) && p.Sweep(1,.69f),"three cloth traces");
            Check(!p.LinkCot(0) && p.LinkCot(1) && !p.LinkCot(1),"identify once");
            Check(Hit(Target.Striker),"striker");Restart(p,Beat.AnswerGiven);Until(p,Beat.GoBack,dt);
            Check(Hit(Target.Floor) && !Hit(Target.Floor),"return once");Until(p,Beat.Home,dt);
            Check(!p.OnZero && !p.Locked && Hit(Target.Door),"arrival");Restart(p,Beat.KnockDoor);Until(p,Beat.Threshold,dt);
            Check(Passage.Landing(p.Snapshot(true,true))==31,"handoff");
        }
        static void CheckShift(Passage p,float dt,int mode)
        {
            bool Hit(Target k) => p.Act(k,true,10);
            int coughs=0;
            p.Emit+=fx=>{if (fx==Sound.LowerBreath) coughs++;};
            void Resume(Beat s)
            {
                string text=p.Text;
                Restart(p,s);
                Check(p.InShift && !p.InGlass && p.Text==text && p.Goal(true).Length>0,"shift restore "+s);
            }
            Check(Hit(Target.Door) && !p.ReceiveLower(),"yellow door");
            p.Tick(5,false); if (mode==0) Check(p.ReceiveLower(),"early radio");
            Resume(Beat.Unseal);Until(p,Beat.Survey,dt);
            Check(Hit(Target.CutWire) && Hit(Target.Stump) && Hit(Target.Concrete) && Hit(Target.Concrete),"seal");
            Check(!p.Explain(6),"phone is not proof");p.FinishInspection(false);Resume(Beat.Survey);
            Check(Hit(Target.Prints) && Hit(Target.Concrete) && p.Explain(5),"foot direction");
            Resume(Beat.NoWay);Until(p,Beat.ToBoard,dt);Check(Hit(Target.Names),"board");
            p.Tick(10,false);if (mode==1) Check(p.ReceiveLower(),"during roster");Resume(Beat.RollCall);
            if (mode>=2)
            {
                Until(p,Beat.AllClear,dt);
                if (mode==2) Check(p.ReceiveLower() && !p.ApproachCabin(),"simultaneous receive");
                else
                {
                    Check(p.ApproachCabin(),"threshold");p.Tick(5.2f,false);
                    if (mode==3) Check(p.ReceiveLower() && p.Step==Beat.AtLift,"preserve line");
                    Resume(Beat.AtLift);
                    if (mode==4) { Until(p,Beat.WaitRx,dt);Resume(Beat.WaitRx);Check(p.ReceiveLower(),"late radio"); }
                }
            }
            if (mode<3) { Until(p,Beat.ByBench,dt);Resume(Beat.ByBench); }
            Until(p,Beat.Cough,dt);Resume(Beat.Cough);Check(!p.ReceiveLower(),"duplicate radio");
            Until(p,Beat.Talk,dt);Check(Hit(Target.Mouthpiece) && !Hit(Target.Mouthpiece),"one microphone");
            Until(p,Beat.PassVoice,dt);Check(Hit(Target.SecondVoice),"pass");
            p.Tick(27.3f,false);Resume(Beat.OneMore);Until(p,Beat.Descent,dt);Resume(Beat.Descent);
            Check(coughs==1,"cough must only play once");
        }
        static void CheckLow(Passage p,float dt,bool lose)
        {
            bool Hit(Target k) => p.Act(k,true,1.15f);
            void Walk(float x,float y,float z,float seconds)
            {
                for(int i=0;i<Mathf.CeilToInt(seconds/dt);i++) { p.Tick(dt,false);p.WalkLow(dt,x,y,z); }
            }
            void Cold(int slot)
            {
                int bits=p.Snapshot(true,false,true);var copy=new Passage();int sounds=0;
                copy.Emit+=fx=>sounds++;copy.Restore(bits);
                Check(copy.InLow && !copy.InShift && !copy.InGlass && copy.Anchor==slot && copy.Step==p.Step &&
                    copy.Snapshot(true,false,true)==bits && sounds==0,"low restart "+slot);
            }
            Check(Hit(Target.ServiceGate) && !Hit(Target.ServiceGate),"grille once");Cold(47);
            Walk(8,0,5,1.8f);Cold(48);Walk(8,-5.4f,-8.35f,dt);Cold(49);
            Walk(-7.5f,-5.4f,2,dt);Cold(50);Walk(-2,-8.1f,9,dt);Cold(51);
            Check(Hit(Target.Inlet) && Hit(Target.ReturnPipe) && p.Branches==3,"two tubes");
            Check(!Hit(Target.ServiceTooth) && Hit(Target.ServiceDoor),"closed latch");
            Walk(1.15f,-8.1f,9,1);Walk(2.4f,-8.1f,8.92f,6);
            Check(p.ServiceCloser.Opening>1.2f && !p.CutOff,"sill occupied");
            if (lose)
            {
                Walk(3.68f,-8.1f,9,dt);Cold(52);Walk(3.68f,-8.1f,9,3);Cold(53);
                Check(p.CutOff && Hit(Target.ServiceDoor),"inside release");Walk(3.68f,-8.1f,9,.9f);Cold(54);
            }
            Check(Hit(Target.ServiceTooth) && !Hit(Target.ServiceTooth),"tooth once");Cold(55);
            Walk(3.68f,-8.1f,9,5.6f);Cold(56);Walk(3.68f,-8.1f,9,6);Cold(57);
            Check(p.FarSide && p.LostContact==lose && Mathf.Approximately(p.ServiceCloser.Opening,.16f),"first tooth");
            Check(Hit(Target.ServiceDoor),"return release");Walk(3.68f,-8.1f,9,1);Walk(1.15f,-8.1f,9,6);Cold(57);
            Check(!p.FarSide && !p.CutOff,"return from desk");
        }
        [MenuItem("Holloway/Check passage logic")]
        public static void Verify()
        {
            var rehearsal=new Chapter();
            rehearsal.Resume(3|48);
            Check(rehearsal.Next.Step==Beat.Hall && !rehearsal.Next.SatoSpeaking,"kiosk rehearsal landing");
            rehearsal.Next.Tick(.02f,true);
            Check(rehearsal.Next.Step==Beat.Names && rehearsal.Next.SatoSpeaking,"kiosk rehearsal cue");
            CheckSpeech(rehearsal.Next);
            RenderGuard.Print("PassagePrint",1024,1024);
            RenderGuard.Print("TidePrint",1024,1024);
            RenderGuard.Print("TideSigns",512,512);
            RenderGuard.Print("ZeroSigns",512,512);
            RenderGuard.Print("Seams",512,512);
            RenderGuard.Print("ShiftSigns",512,512);
            foreach (string key in new[]{"StationFoley","TideFoley"})
            {
                var file=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/"+key+".bytes");
                Check(file && file.bytes.Length==(key=="StationFoley"?662382:524790),key);
            }
            float last=0;
            for(int k=0;k<=1900;k++)
            {
                float h=PassageWorld.Travel(k*.01f);
                Check(h>=last-.000002f && h<=last+.0035f,"travel discontinuity");last=h;
            }
            Check(Mathf.Abs(last-PassageWorld.Deck)<.00001f,"level drift");
            foreach (bool useNotch in new[]{false,true})
            {
                var door=new IntakeDoor();Check(!door.Catch() && door.Open(),"door release");
                for(int n=0;n<90;n++) door.Tick(.02f,5.6f,21.61f);
                if (useNotch) Check(door.Catch(),"first notch");
                for(int n=0;n<240;n++) door.Tick(.02f,5.51f,22.78f);
                Check(door.Opening>1,"closer pinched the capsule");
                for(int n=0;n<170;n++) door.Tick(.02f,5.71f,23.99f);
                Check(Mathf.Approximately(door.Opening,useNotch ? .16f : 0) && door.Open(),"inside release");
            }
            for (int bits=0;bits<32768;bits++) if (Passage.Valid(bits))
            {
                var c=new Chapter();c.Resume(bits);
                Check(c.Complete && c.Ready && c.Beyond && c.Next.Snapshot((bits&16)!=0,(bits&32)!=0,(bits&512)!=0)==bits,"landing "+bits);
            }
            for(int k=0;k<32;k++)
            {
                float dt=new[]{.05f,1f/30,1f/60,1f/120}[k&3];
                var p=new Passage();p.Start();p.Start();Until(p,Beat.Answer,dt);
                p.UseLog();p.UseLog();Until(p,Beat.Thread,dt);p.UseLog();Until(p,Beat.Fetch,dt);
                if ((k&4)!=0)
                {
                    while (p.Age<10) p.Tick(dt,false);
                    p.UseLog();p.UseLog();Check(p.PlayingBack,"replay");
                }
                Until(p,Beat.Board,dt);Check(!p.Act(Target.Floor,true,18),"no pass");
                Check(p.Act(Target.Second,false,18),"collect");p.FinishInspection(false);
                Check(p.Act(Target.Second,false,18),"retry");p.FinishInspection(true);Until(p,Beat.Ready,dt);
                Check(!p.Act(Target.Floor,false,18) && !p.Act(Target.Floor,true,16.6f),"unsafe departure");
                Check(p.Act(Target.Floor,true,18) && !p.Act(Target.Floor,true,18),"departure");
                Until(p,Beat.Rise,dt);while (p.Age<8) p.Tick(dt,false);
                if ((k&8)!=0) Check(p.Act(Target.Photo,true,18),"loose photo");
                Until(p,Beat.Hall,dt);
                if ((k&16)!=0) { int bits=p.Snapshot(true,false); p=new Passage();p.Restore(bits); }
                if (!p.HasPhoto) Check(p.Act(Target.Photo,true,18),"late photo");
                Check(p.Act(Target.Album,true,10) && !p.Act(Target.Album,true,10),"mount once");
                Until(p,Beat.Names,dt);Check(p.SatoSpeaking,"Sato at glass");Check(!p.Act(Target.Radio,true,13),"early radio");
                Check(!p.Act(Target.Names,true,10),"do not cut off Sato");
                while(p.Age<4.6f) p.Tick(dt,true);
                Check(p.Act(Target.Names,true,10),"name");Check(!p.SatoSpeaking && p.SatoPhase()==0,"Ren is not Sato");
                while(p.Age<5.8f) p.Tick(dt,true);
                Check(p.SatoSpeaking,"Sato reply");Until(p,Beat.Spool,dt);
                Check(!p.SatoSpeaking,"Sato at rest");
                Check(p.Act(Target.Spool,true,12),"tape");p.FinishInspection(false);
                Check(p.Act(Target.Spool,true,12),"retry tape");p.FinishInspection(true);
                while(p.Age<3.2f) p.Tick(dt,true);
                string caption=p.Text;Check(p.SatoSpeaking,"first phrase");
                while(p.Age<8.8f) p.Tick(dt,true);
                Check(p.SatoSpeaking && caption!=p.Text && p.SatoPhase()>0 && p.SatoPhase()<.1f,"adjacent phrases");Until(p,Beat.Radio,dt);
                Check(p.Act(Target.Radio,true,13) && !p.Act(Target.Radio,true,13),"PTT bounce");
                Until(p,Beat.Listen,dt);Check(p.Act(Target.Radio,true,13),"listen");Check(!p.SatoSpeaking,"Mika on radio");Until(p,Beat.Wardrobe,dt);
                foreach (var step in new[]{Beat.Wardrobe,Beat.Cabinet,Beat.Return,Beat.Sleeve,Beat.Gallery,Beat.Cross,Beat.Middle,Beat.Below})
                {
                    Until(p,step,dt);
                    Check(p.Advance(step) && !p.Advance(step),"duplicate "+step);
                }
                Until(p,Beat.Cleared,dt); CheckGlass(p,dt,(k&4)!=0); CheckShift(p,dt,k%5); CheckLow(p,dt,(k&8)!=0);
            }
            Debug.Log("[Holloway] Passage: checkpoint round trips and 32 progressions through VI.16 OK");
        }
    }
}
