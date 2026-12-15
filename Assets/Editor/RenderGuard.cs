using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Holloway.Editor
{
    public static class RenderGuard
    {
        const string Root="Assets/Resources/";
        static void Need(bool pass,string message)
        {
            if (!pass) throw new BuildFailedException("[Holloway / Rendering] "+message);
        }
        static T Get<T>(string path) where T:UnityEngine.Object
        {
            var asset=AssetDatabase.LoadAssetAtPath<T>(path);
            Need(asset,"Could not import "+path);
            return asset;
        }
        // Don't call pipeline.textures: the editor getter can repair a missing slot in memory.
        static void FrameTexture(SerializedObject asset,string field,string path)
        {
            var texture=Get<Texture2D>("Packages/com.unity.render-pipelines.universal/Textures/"+path);
            var slot=asset.FindProperty("m_Textures."+field);
            Need(slot!=null && slot.objectReferenceValue==texture && texture.width>0,
                "Missing or incorrect URP frame texture: HollowayMobile.m_Textures."+field);
        }
        public static Texture2D Print(string key,int width,int height)
        {
            var t=Get<Texture2D>(Root+"Print/"+key+".png");
            Need(t.width==width && t.height==height && t.wrapMode==TextureWrapMode.Clamp,key+" atlas size/wrap");
            return t;
        }
        [MenuItem("Holloway/Play Android frame check (no saves)")]
        static void CheckFrame()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Scenes/Main.unity")
            { Debug.LogWarning("[Holloway] Open Assets/Scenes/Main.unity first."); return; }
            SessionState.SetBool("Holloway.FrameOnce",true);
            EditorApplication.isPlaying=true;
        }
        [MenuItem("Holloway/Check mobile rendering")]
        public static void Check()
        {
            Need(PlayerSettings.colorSpace==ColorSpace.Linear,"Use Linear color space");
            var pipeline=Get<UniversalRenderPipelineAsset>("Assets/Rendering/HollowayMobile.asset");
            Need(GraphicsSettings.defaultRenderPipeline==pipeline && QualitySettings.renderPipeline==pipeline,"Pipeline override mismatch");
            Need(pipeline.supportsHDR && !pipeline.supportsMainLightShadows && pipeline.supportsSoftShadows &&
                pipeline.additionalLightsRenderingMode==LightRenderingMode.PerPixel && pipeline.supportsAdditionalLightShadows &&
                pipeline.additionalLightsShadowmapResolution==1024 && pipeline.maxAdditionalLightsCount==4,"Unexpected mobile light budget");
            var data=Get<UniversalRendererData>("Assets/Rendering/HollowayForward.asset");
            var serialized=new SerializedObject(pipeline);
            FrameTexture(serialized,"blueNoise64LTex","BlueNoise64/L/LDR_LLL1_0.png");
            FrameTexture(serialized,"bayerMatrixTex","BayerMatrix.png");
            var renderers=serialized.FindProperty("m_RendererDataList");
            Need(renderers!=null && renderers.arraySize==1 && renderers.GetArrayElementAtIndex(0).objectReferenceValue==data &&
                data.postProcessData!=null,"Missing renderer or URP post processing resources");
            // Editor [Reload] hooks are not a substitute for serialized player resources.
            var forward=new SerializedObject(data);
            foreach (string field in new[]{"coreBlitPS","coreBlitColorAndDepthPS","blitHDROverlay","copyDepthPS","samplingPS"})
            {
                var slot=forward.FindProperty("shaders."+field);
                Need(slot!=null && slot.objectReferenceValue is Shader,"Forward shader missing: "+field);
            }
            var overlay=Get<Shader>(Root+"HollowayDiffuse.shader");
            Need(overlay.name=="Holloway/Runoff Multiply" && !ShaderUtil.ShaderHasError(overlay),"Stain shader");
            Get<Texture2D>(Root+"Surfaces/Runoff.png");
            var finishes=new System.Collections.Generic.List<string>(SurfaceLibrary.Maps) { "Kiosk", "Sato" };
            foreach (var name in finishes)
            {
                var mat=Get<Material>(Root+"Finishes/"+name+".mat");
                Need(mat.shader && mat.shader.name=="Universal Render Pipeline/Lit" && !ShaderUtil.ShaderHasError(mat.shader),name+" shader");
                Need(mat.GetTexture("_BaseMap") && mat.GetTexture("_BumpMap") && mat.GetTexture("_MetallicGlossMap") &&
                    mat.IsKeywordEnabled("_NORMALMAP") && mat.IsKeywordEnabled("_METALLICSPECGLOSSMAP"),name+" missing PBR variant");
                Need(mat.GetFloat("_BumpScale")>=.8f && mat.GetFloat("_BumpScale")<=1.2f,name+" normal strength");
                if (name=="Bulb" || name=="Paper" || name=="Lens" || name=="Wash") Need(mat.IsKeywordEnabled("_EMISSION"),name+" emission");
            }
            foreach (var id in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(id);
                var imp=AssetImporter.GetAtPath(path) as TextureImporter;
                if (!imp) continue;
                var tex=Get<Texture2D>(path);
                bool normal=path.EndsWith("_N.jpg",StringComparison.Ordinal);
                bool mask=path.EndsWith("_MS.png",StringComparison.Ordinal);
                bool hud=path.Contains("/HUD/");
                bool detail=path.EndsWith("/Sato.png",StringComparison.Ordinal) || path.EndsWith("/Kiosk.png",StringComparison.Ordinal);
                bool linear=mask || normal || path.EndsWith("/Runoff.png",StringComparison.Ordinal);
                Need(!imp.isReadable && imp.sRGBTexture!=linear && (hud || (imp.mipmapEnabled && tex.mipmapCount>1)),path+" import flags");
                Need((imp.textureType==TextureImporterType.NormalMap)==normal,path+" normal flag");
                if (mask) Need(imp.alphaSource==TextureImporterAlphaSource.FromInput,path+" smoothness lost");
                foreach (string platform in new[]{"Android","iPhone"})
                {
                    var p=imp.GetPlatformTextureSettings(platform);
                    var format=hud || detail || path.Contains("/Print/") ? TextureImporterFormat.ASTC_4x4 :
                        normal ? TextureImporterFormat.ASTC_5x5 : TextureImporterFormat.ASTC_6x6;
                    Need(p.overridden && p.format==format && p.maxTextureSize<=1024 && p.maxTextureSize<=imp.maxTextureSize,
                        platform+" ASTC: "+path);
                }
            }
            foreach (var name in new[]{"Shade","Leaf","Dismiss","Dot","Use","Lamp","Run","Low","Resume","Quit","Pause","Pocket"})
                Get<Texture2D>(Root+"HUD/"+name+".png");
            Print("Wayfinding",512,512); Print("Stations",512,512);
            Debug.Log("[Holloway] Imported URP assets, Lit, print, HUD and mobile ASTC overrides OK");
        }
    }
}
