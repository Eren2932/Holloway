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
            for (int bits=0;bits<512;bits++) if (Passage.Valid(bits))
            {
                var c=new Chapter();c.Resume(bits);
                Check(c.Complete && c.Ready && c.Beyond && c.Next.Snapshot((bits&16)!=0,(bits&32)!=0)==bits,"landing "+bits);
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
                Until(p,Beat.Listen,dt);Check(p.Act(Target.Radio,true,13),"listen");Until(p,Beat.End,dt);
            }
            Debug.Log("[Holloway] Passage: checkpoint round trips and 32 progressions OK");
        }
    }
}
