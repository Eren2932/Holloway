using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Holloway
{
    // One camera. On Android, keep IMGUI out of the world target and replace the
    // entire display before blending any icons, captions, pause or intro fades.
    sealed class AndroidFrame
    {
        readonly Camera view;
        readonly UniversalAdditionalCameraData data;
        readonly UniversalRenderPipelineAsset pipeline;
        readonly float scale;
        readonly Font font;
        RenderTexture world;
        GUIStyle label;
        bool effects, failed;
        int lastFrame, lastBegin;
        string firstError, diagnostic;

        public AndroidFrame(Camera camera)
        {
            view=camera;
            data=camera.GetUniversalAdditionalCameraData();
            pipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            scale=pipeline ? pipeline.renderScale : 1f;
            font=Resources.Load<Font>("ChapterFont");
            Application.logMessageReceived+=Capture;
            RenderPipelineManager.beginCameraRendering+=Begin;
            RenderPipelineManager.endCameraRendering+=End;
            data.renderType=CameraRenderType.Base;
            data.SetRenderer(0);
            data.allowHDROutput=false; // SDR display; HDR scene lighting is independent.
            Apply(false);
        }

        void Apply(bool enabled)
        {
            effects=enabled;
            lastFrame=lastBegin=Time.frameCount;
            firstError=diagnostic=null;
            view.allowHDR=data.renderPostProcessing=effects;
            // Do not rescale a second time inside URP. In normal mode restore the original path.
            if (pipeline) pipeline.renderScale=effects ? scale : 1f;
            if (effects) ReleaseTarget();
            else Prepare();
            Debug.Log("[Holloway/Frame] "+Application.version+" "+SystemInfo.graphicsDeviceType+" "+
                SystemInfo.graphicsDeviceName+" mode="+(effects ? "HDR" : world ? "SDR target" : "SDR direct"));
        }

        void Begin(ScriptableRenderContext context, Camera camera)
        {
            if (camera==view) lastBegin=Time.frameCount;
        }

        void End(ScriptableRenderContext context, Camera camera)
        {
            if (camera!=view) return;
            lastFrame=Time.frameCount;
            diagnostic=null;
        }

        void Capture(string message,string trace,LogType type)
        {
            if (firstError!=null || (type!=LogType.Exception && type!=LogType.Error)) return;
            if (string.IsNullOrEmpty(message)) return;
            if (type!=LogType.Exception && (trace==null || !trace.Contains("Rendering")) && !message.Contains("shader")) return;
            firstError=message.Split('\n')[0];
            if (firstError.Length>145) firstError=firstError.Substring(0,145);
        }

        public void Prepare()
        {
            if (Time.frameCount-lastFrame>12 && Application.isFocused && diagnostic==null)
            {
                if (effects) { Apply(false); return; }
                diagnostic="Holloway 0.6.2 / "+SystemInfo.graphicsDeviceType+
                    (lastBegin>lastFrame ? " / URP incomplete" : " / no camera pass")+"\n"+firstError;
                Debug.LogWarning("[Holloway/Frame] "+diagnostic);
            }
            if (effects || failed || Screen.width<1 || Screen.height<1) return;
            int w=Mathf.Max(1,Mathf.RoundToInt(Screen.width*scale));
            int h=Mathf.Max(1,Mathf.RoundToInt(Screen.height*scale));
            if (world && world.width==w && world.height==h && world.IsCreated()) return;
            ReleaseTarget();
            world=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB) {
                name="Holloway / World", filterMode=FilterMode.Bilinear, useMipMap=false, antiAliasing=1
            };
            if (!world.Create())
            {
                ReleaseTarget();
                failed=true; // Native SDR instead of retrying allocation on every frame.
                Debug.LogWarning("[Holloway/Frame] SDR direct: target unavailable");
                return;
            }
            // A newly allocated color buffer has undefined contents until the first successful draw.
            var previous=RenderTexture.active;
            try { RenderTexture.active=world; GL.Clear(true,true,view.backgroundColor); }
            finally { RenderTexture.active=previous; }
            view.targetTexture=world;
        }

        public void Present()
        {
            Color before=GUI.color;
            if (world && world.IsCreated())
            {
                GUI.color=Color.white;
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),world,ScaleMode.StretchToFill,false);
            }
            if (diagnostic!=null)
            {
                var box=new Rect(0,Screen.height*.26f,Screen.width,Screen.height*.25f);
                GUI.color=Color.black;
                GUI.DrawTexture(box,Texture2D.whiteTexture);
                Print(box,diagnostic);
            }
            GUI.color=before;
        }

        // Session only. A restart always boots with the compatibility path.
        Rect Switch => new Rect(Screen.width*.32f,Screen.height*.72f,Screen.width*.36f,Screen.height*.105f);
        public void DrawSwitch()
        {
            Color before=GUI.color;
            GUI.color=new Color(.08f,.11f,.12f,1);
            GUI.DrawTexture(Switch,Texture2D.whiteTexture);
            Print(Switch,effects ? "Эффекты: вкл" : "Эффекты: выкл");
            GUI.color=before;
        }
        void Print(Rect rect,string text)
        {
            if (label==null) label=new GUIStyle { font=font, alignment=TextAnchor.MiddleCenter, wordWrap=true };
            label.normal.textColor=Color.white;
            label.fontSize=Mathf.Max(14,Screen.height/32);
            GUI.color=Color.white;
            GUI.Label(rect,text,label);
        }
        public void ReadSwitch()
        {
            for (int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                if (t.phase!=TouchPhase.Began || !Switch.Contains(new Vector2(t.position.x,Screen.height-t.position.y))) continue;
                Apply(!effects);
                return;
            }
        }
        void ReleaseTarget()
        {
            if (!world) return;
            if (view && view.targetTexture==world) view.targetTexture=null;
            world.Release();
            Object.Destroy(world);
            world=null;
        }
        public void Dispose()
        {
            Application.logMessageReceived-=Capture;
            RenderPipelineManager.beginCameraRendering-=Begin;
            RenderPipelineManager.endCameraRendering-=End;
            ReleaseTarget();
            if (pipeline) pipeline.renderScale=scale;
        }
    }
}
