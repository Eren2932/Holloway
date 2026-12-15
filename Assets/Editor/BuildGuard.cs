using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Holloway.Editor
{
    public sealed class BuildGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            Validate(report.summary.platform);
        }

        [MenuItem("Holloway/Validate Android project")]
        public static void ValidateProject() { Validate(BuildTarget.Android); }

        [MenuItem("Holloway/Validate iOS project")]
        public static void ValidateIOS() { Validate(BuildTarget.iOS); }

        static void Validate(BuildTarget platform)
        {
            bool android=platform==BuildTarget.Android;
            if (!android && platform!=BuildTarget.iOS)
                throw new BuildFailedException("Select Android or iOS in the Cloud build target");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            if (scenes.Length != 1 || scenes[0].path != "Assets/Scenes/Main.unity")
                throw new BuildFailedException("Enable only Main.unity in Build Settings");
            if (android && (EditorUserBuildSettings.buildAppBundle ||
                EditorUserBuildSettings.exportAsGoogleAndroidProject))
                throw new BuildFailedException("This project requires a single Android APK");
            if (android && (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != "com.nur.holloway" ||
                (int)PlayerSettings.Android.targetSdkVersion != 34 ||
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64))
                throw new BuildFailedException("Expected com.nur.holloway / target 34 / ARM64 only / IL2CPP");
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes[0].path))
                throw new BuildFailedException("Cannot import Main.unity");
            if (!android && (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS)!="com.nur.holloway" ||
                string.IsNullOrWhiteSpace(PlayerSettings.iOS.buildNumber) ||
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.iOS)!=ScriptingImplementation.IL2CPP))
                throw new BuildFailedException("Expected com.nur.holloway / iOS build number / IL2CPP");
            RenderGuard.Check();
            SatoImporter.Validate();
            if (!AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/ChapterFont.ttf") ||
                !AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/ReadingFont.ttf"))
                throw new BuildFailedException("Missing Cyrillic font");
            VerifyChapter();
            PassageGuard.Verify();
            if (AssetDatabase.IsValidFolder("Assets/Resources/VoiceRU") ||
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/VoiceIndex.txt")) VoiceGuard.Verify();
            else Debug.Log("[Holloway] Subtitle edition, no RU recordings installed");
            Debug.Log("[Holloway] I - III.08: resources and progression OK");
        }

        static void VerifyChapter()
        {
            var state = new Chapter();
            if (!state.CanOpen(false) || state.CanOpen(true) || state.Objective(false) != Chapter.FirstTask)
                throw new BuildFailedException("Expected a free entrance and sealed airlock");
            for (int i=0;i<3;i++)
            {
                state.Use((Item)i);
                var page = RenderGuard.Print("Sheet"+i,384,512);
                if (state.Page != i || string.IsNullOrEmpty(Chapter.Pages[i]) || !page)
                    throw new BuildFailedException("Missing note: "+i);
                state.Close();
            }
            var actions = new[]{Item.Line,Item.Breaker,Item.Key};
            for (int a=0;a<3;a++)
            for (int b=0;b<3;b++)
            {
                if (a==b) continue;
                state = new Chapter();
                state.Tick(.02f,1,-12,a==0);
                if (!state.Entered) throw new BuildFailedException("Entrance progression failed");
                foreach (int i in new[]{a,b})
                {
                    state.Use(actions[i]);
                    string before = state.Objective(true);
                    state.Use(actions[i]);
                    state.Use(Item.Dispatch);
                    state.Tick(.02f,-2,2,true);
                    if (state.CanOpen(true) || state.Beyond || state.Reading || state.Complete || before!=state.Objective(true))
                        throw new BuildFailedException("Partial bypass or regression: "+actions[i]);
                }
                state.Use(actions[3-a-b]);
                state.Use(Item.Dispatch);
                if (!state.CanOpen(true) || state.Reading || state.Complete)
                    throw new BuildFailedException("Dispatch before crossing");
                state.Tick(.02f,10,2,true);
                state.Tick(.02f,-1,-12,false);
                if (!state.Beyond || !state.Entered) throw new BuildFailedException("Progress lost on return");
                state.Use(Item.Dispatch);
                if (!state.Complete || state.Page!=(int)Item.Dispatch || state.Next.Active)
                    throw new BuildFailedException("Missing lift journal");
                state.Close();
                if (!state.Complete || state.Next.Step!=Beat.Call)
                    throw new BuildFailedException("Call must start only after dispatch closes");
                state.Next.Tick(1,false);
                state.Use(Item.Dispatch);
                state.Close();
                state.Use(Item.Memo);
                state.Close();
                if (state.Reading || !state.Complete || state.Next.Step!=Beat.Call || state.Next.Age!=1 || state.Objective(false)==Chapter.Ending)
                    throw new BuildFailedException("Rereading reset the live call");
            }
        }
    }
}
