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
        }
    }
}
