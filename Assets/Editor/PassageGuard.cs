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
        [MenuItem("Holloway/Check passage logic")]
        public static void Verify()
        {
            foreach (string k in new[]{"PassagePrint","StationFoley"})
            {
                var file=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/"+k+".bytes");
                Check(file && file.bytes.Length==(k=="PassagePrint" ? 3145728 : 662382),k);
            }
            foreach (string key in new[]{"TideSigns","TideFoley","TidePrint"})
            {
                var file=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/"+key+".bytes");
                Check(file && file.bytes.Length==(key=="TidePrint"?3145728:key=="TideSigns"?786432:524790),key);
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
                Until(p,Beat.Names,dt);Check(!p.Act(Target.Radio,true,13),"early radio");
                Check(!p.Act(Target.Names,true,10),"do not cut off Sato");
                while(p.Age<4.6f) p.Tick(dt,true);
                Check(p.Act(Target.Names,true,10),"name");Until(p,Beat.Spool,dt);
                Check(p.Act(Target.Spool,true,12),"tape");p.FinishInspection(false);
                Check(p.Act(Target.Spool,true,12),"retry tape");p.FinishInspection(true);Until(p,Beat.Radio,dt);
                Check(p.Act(Target.Radio,true,13) && !p.Act(Target.Radio,true,13),"PTT bounce");
                Until(p,Beat.Listen,dt);Check(p.Act(Target.Radio,true,13),"listen");Until(p,Beat.Wardrobe,dt);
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
