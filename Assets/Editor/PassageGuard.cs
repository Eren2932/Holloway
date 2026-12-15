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
        static void Jump(int stage)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Scenes/Main.unity")
            { Debug.LogWarning("Open Main.unity first"); return; }
            SessionState.SetInt("Holloway.WingOnce",stage|48);
            EditorApplication.isPlaying=true;
        }
        static void Check(bool pass,string reason)
        {
            if (!pass) throw new BuildFailedException("Passage: "+reason);
        }
        static void Until(Passage p,Beat target,float dt)
        {
            for (int i=0;i<Mathf.CeilToInt(65/dt) && p.Step!=target;i++) p.Tick(dt,true);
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
            for (int bits=0;bits<2048;bits++) if (Passage.Valid(bits))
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
                Until(p,Beat.Cleared,dt);
            }
            Debug.Log("[Holloway] Passage: checkpoint round trips and 32 progressions OK");
        }
    }
}
