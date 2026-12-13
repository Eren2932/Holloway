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
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            if (scenes.Length != 1 || scenes[0].path != "Assets/Scenes/Main.unity")
                throw new BuildFailedException("Enable only Main.unity in Build Settings");
            if (report.summary.platform != BuildTarget.Android || EditorUserBuildSettings.buildAppBundle ||
                EditorUserBuildSettings.exportAsGoogleAndroidProject)
                throw new BuildFailedException("This project requires a single Android APK");
            if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != "com.nur.holloway" ||
                (int)PlayerSettings.Android.targetSdkVersion != 34 ||
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new BuildFailedException("Expected com.nur.holloway / target 34 / ARM64 only / IL2CPP");
            if (!AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/HollowayDiffuse.shader"))
                throw new BuildFailedException("Missing mobile diffuse shader");
            var signs = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Wayfinding.bytes");
            var extra = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Stations.bytes");
            if (!extra || extra.bytes.Length != 512*512*3 || !AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/ChapterFont.ttf") ||
                !signs || signs.bytes.Length != 512*512*3)
                throw new BuildFailedException("Missing Cyrillic font or invalid RGB sign atlas");
            VerifyChapter();
            Debug.Log("[Holloway] Chapter 1: resources and progression OK");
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
            if (!AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Focus.shader"))
                throw new BuildFailedException("Missing reading shader");
            foreach (bool reverse in new[]{false,true})
            {
                state = new Chapter();
                state.Tick(.02f,1,-12,!reverse);
                state.Use(reverse ? Item.Line : Item.Breaker);
                if (!state.Entered || state.CanOpen(true)) throw new BuildFailedException("Partial bypass");
                state.Use(reverse ? Item.Breaker : Item.Line);
                state.Tick(.02f,10,2,true);
                if (!state.CanOpen(true) || !state.Beyond || state.Complete)
                    throw new BuildFailedException("Airlock progression failed");
            }
            state.Use(Item.Dispatch);
            if (!state.Complete || state.Objective(true) != Chapter.Ending || !state.Reading)
                throw new BuildFailedException("Missing lift journal");
        }
    }
}
