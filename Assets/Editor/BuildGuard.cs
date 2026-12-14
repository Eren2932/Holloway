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
            if (report.summary.platform != BuildTarget.Android)
                throw new BuildFailedException("Select Android in the Cloud build target");
            ValidateProject();
        }

        [MenuItem("Holloway/Validate Android project")]
        public static void ValidateProject()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            if (scenes.Length != 1 || scenes[0].path != "Assets/Scenes/Main.unity")
                throw new BuildFailedException("Enable only Main.unity in Build Settings");
            if (EditorUserBuildSettings.buildAppBundle ||
                EditorUserBuildSettings.exportAsGoogleAndroidProject)
                throw new BuildFailedException("This project requires a single Android APK");
            if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != "com.nur.holloway" ||
                (int)PlayerSettings.Android.targetSdkVersion != 34 ||
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new BuildFailedException("Expected com.nur.holloway / target 34 / ARM64 only / IL2CPP");
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes[0].path))
                throw new BuildFailedException("Cannot import Main.unity");
            foreach (string key in SurfaceLibrary.Maps)
            {
                string path = "Assets/Resources/Surfaces/"+key+".jpg";
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (!tex || tex.mipmapCount<2 || tex.width>2048 || tex.height>2048)
                    throw new BuildFailedException("Missing or invalid texture: "+path);
            }
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/HollowayDiffuse.shader");
            if (!shader || ShaderUtil.ShaderHasError(shader))
                throw new BuildFailedException("Missing or invalid mobile diffuse shader");
            var signs = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Wayfinding.bytes");
            var extra = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Stations.bytes");
            if (!extra || extra.bytes.Length != 512*512*3 || !AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/ChapterFont.ttf") ||
                !AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/ReadingFont.ttf") ||
                !signs || signs.bytes.Length != 512*512*3)
                throw new BuildFailedException("Missing Cyrillic font or invalid RGB sign atlas");
            VerifyChapter();
            PassageGuard.Verify();
            if (AssetDatabase.IsValidFolder("Assets/Resources/VoiceRU") ||
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/VoiceIndex.txt")) VoiceGuard.Verify();
            else Debug.Log("[Holloway] Subtitle edition, no RU recordings installed");
            var depth=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/LampDepth.shader");
            if (!depth || ShaderUtil.ShaderHasError(depth)) throw new BuildFailedException("Lamp depth shader");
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
                var page = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Sheet"+i+".bytes");
                if (state.Page != i || string.IsNullOrEmpty(Chapter.Pages[i]) || !page || page.bytes.Length != 384*512*3)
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
