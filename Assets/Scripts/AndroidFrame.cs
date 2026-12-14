using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Holloway
{
    // One camera. Never let the world and IMGUI share a persistent color buffer.
    sealed class AndroidFrame
    {
        readonly Camera view;
        readonly UniversalAdditionalCameraData data;
        readonly UniversalRenderPipelineAsset pipeline;
        readonly float scale;
        readonly Font font;
        RenderTexture world;
        GUIStyle label;
        bool requested=true, effects, dirty=true, rendered;
        int width, height, lastFrame, lastBegin, retryAt;
        string firstError, diagnostic;
        public bool Interrupted => diagnostic!=null;
        public bool Waiting => dirty || !rendered || !world || !world.IsCreated() || view.targetTexture!=world;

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
            data.allowHDROutput=false; // SDR display; HDR lighting and grading happen before presentation.
            // URP 14 scales the camera descriptor too. Apply the mobile scale exactly once.
            if (pipeline) pipeline.renderScale=1f;
            view.enabled=false;
        }

        void Begin(ScriptableRenderContext context, Camera camera)
        {
            if (camera==view) lastBegin=Time.frameCount;
        }

        void End(ScriptableRenderContext context, Camera camera)
        {
            if (camera!=view || !view.enabled || !world || view.targetTexture!=world || !world.IsCreated()) return;
            lastFrame=Time.frameCount;
            rendered=true;
            diagnostic=null;
        }

        void Capture(string message,string trace,LogType type)
        {
            if (firstError!=null || (type!=LogType.Exception && type!=LogType.Error)) return;
            if (string.IsNullOrEmpty(message)) return;
            if (type!=LogType.Exception && (trace==null || !trace.Contains("Rendering")) && !message.Contains("shader")) return;
            firstError=message.Split('\n')[0];
            if (firstError.Length>145) firstError=firstError.Substring(0,145);
            if (string.IsNullOrWhiteSpace(trace)) return;
            string site=trace.TrimStart().Split('\n')[0].Split('(')[0].Trim();
            if (site.Length>100) site=site.Substring(site.Length-100);
            if (site.Length>0) firstError+="\n"+site;
        }

        void Interrupt(string reason)
        {
            rendered=false;
            view.enabled=false;
            diagnostic="Holloway "+Application.version+" / "+SystemInfo.graphicsDeviceType+" / "+reason;
            if (firstError!=null) diagnostic+="\n"+firstError;
            Debug.LogWarning("[Holloway/Frame] "+diagnostic);
        }

        // URP 14 takes the intermediate color format from camera.targetTexture. An
        // ARGB32 target would clip emissive values BEFORE bloom and the ACES curve.
        bool Bind(GraphicsFormat format)
        {
            if (world && world.width==width && world.height==height && world.graphicsFormat==format && world.IsCreated())
            {
                if (view.targetTexture!=world) view.targetTexture=world;
                return true;
            }
            if (!SystemInfo.IsFormatSupported(format,FormatUsage.Render) ||
                !SystemInfo.IsFormatSupported(format,FormatUsage.Sample) ||
                !SystemInfo.IsFormatSupported(format,FormatUsage.Linear) ||
                !SystemInfo.IsFormatSupported(format,FormatUsage.Blend)) return false;
            RenderTexture target=null;
            bool complete=false;
            try
            {
                target=new RenderTexture(width,height,24,format) {
                    name="Holloway / World", filterMode=FilterMode.Bilinear, wrapMode=TextureWrapMode.Clamp,
                    useMipMap=false, antiAliasing=1
                };
                if (!target.Create() || !target.IsCreated() || target.graphicsFormat!=format) return false;
                var previous=RenderTexture.active;
                try { RenderTexture.active=target; GL.Clear(true,true,view.backgroundColor); }
                finally { RenderTexture.active=previous; }
                complete=true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[Holloway/Frame] "+format+": "+ex.Message);
                return false;
            }
            finally
            {
                if (!complete) Free(target);
            }
            // Commit only a complete target. A failed mode change must not destroy the last good frame.
            var old=world;
            view.targetTexture=world=target;
            Free(old);
            return true;
        }

        // URP 14 reads the selected texture's width before beginCameraRendering,
        // even without LOD cross-fades. Only fill absent, unused slots in a broken
        // player import. Never substitute a texture used for actual LOD blending.
        void EnsureFrameTextures()
        {
            if (!pipeline || pipeline.enableLODCrossFade) return;
            var textures=pipeline.textures;
            if (textures.blueNoise64LTex && textures.bayerMatrixTex) return;
            if (!textures.blueNoise64LTex) textures.blueNoise64LTex=Texture2D.grayTexture;
            if (!textures.bayerMatrixTex) textures.bayerMatrixTex=Texture2D.grayTexture;
            Debug.LogWarning("[Holloway/Frame] Missing URP dithering texture; protected inactive LOD slots.");
        }

        void Configure(int w,int h)
        {
            EnsureFrameTextures();
            if (Interrupted && world && view.targetTexture==world) view.targetTexture=null;
            width=w; height=h;
            dirty=rendered=false;
            lastFrame=lastBegin=Time.frameCount;
            firstError=diagnostic=null;
            bool hdr=requested && pipeline && pipeline.supportsHDR &&
                (Bind(GraphicsFormat.B10G11R11_UFloatPack32) || Bind(GraphicsFormat.R16G16B16A16_SFloat));
            if (hdr || Bind(GraphicsFormat.R8G8B8A8_SRGB) || Bind(GraphicsFormat.B8G8R8A8_SRGB) ||
                Bind(GraphicsFormat.R8G8B8A8_UNorm))
            {
                effects=hdr;
                if (requested && !effects) Debug.LogWarning("[Holloway/Frame] HDR target unavailable; using SDR. Retry in pause.");
            }
            else if (world && world.IsCreated())
            {
                view.targetTexture=world;
                Debug.LogWarning("[Holloway/Frame] Target change failed; keeping "+world.graphicsFormat);
            }
            else
            {
                view.enabled=false;
                retryAt=Time.frameCount+120;
                Interrupt("нет буфера кадра");
                return;
            }
            view.allowHDR=data.renderPostProcessing=effects;
            retryAt=0;
            view.enabled=true;
            Debug.Log("[Holloway/Frame] "+Application.version+" "+SystemInfo.graphicsDeviceType+" "+
                SystemInfo.graphicsDeviceName+" "+world.width+"x"+world.height+" "+world.graphicsFormat+
                " HDR="+view.allowHDR+" post="+data.renderPostProcessing);
        }

        public void Refresh() { dirty=true; }

        public void Prepare(bool paused)
        {
            if (!Application.isFocused || Screen.width<1 || Screen.height<1)
            {
                view.enabled=false;
                dirty=true;
                return;
            }
            int w=Mathf.Max(1,Mathf.RoundToInt(Screen.width*scale));
            int h=Mathf.Max(1,Mathf.RoundToInt(Screen.height*scale));
            bool available=world && world.IsCreated();
            if (dirty || width!=w || height!=h || (available ? view.targetTexture!=world : Time.frameCount>=retryAt))
            {
                Configure(w,h);
                return;
            }
            if (!available || Interrupted) return;
            // A black pause menu needs no continuous HDR rendering. Render once after
            // a switch or a surface change, then sleep until the player returns.
            if (paused && rendered) { view.enabled=false; return; }
            if (!view.enabled)
            {
                lastFrame=lastBegin=Time.frameCount;
                rendered=false;
                view.enabled=true;
            }
            if (Time.frameCount-lastFrame>30)
                Interrupt(lastBegin>lastFrame ? "URP: кадр не завершён" : "нет прохода камеры");
        }

        public bool Present()
        {
            bool ready=!Waiting;
            Color before=GUI.color;
            GUI.color=Color.white;
            var screen=new Rect(0,0,Screen.width,Screen.height);
            if (ready) GUI.DrawTexture(screen,world,ScaleMode.StretchToFill,false);
            else GUI.DrawTexture(screen,Texture2D.blackTexture,ScaleMode.StretchToFill,false);
            GUI.color=before;
            return ready;
        }

        // Session only. A restart always requests the original full Volume profile.
        Rect Switch => new Rect(Screen.width*.32f,Screen.height*.72f,Screen.width*.36f,Screen.height*.105f);
        public void DrawSwitch()
        {
            Color before=GUI.color;
            GUI.color=new Color(.008f,.011f,.013f,1);
            GUI.DrawTexture(Switch,Texture2D.whiteTexture);
            string mode=effects ? "Эффекты: вкл · HDR" : requested ? "SDR · повторить HDR" : "Эффекты: выкл · SDR";
            if (Interrupted) mode=effects ? "Попробовать SDR" : "Попробовать HDR";
            if (!world || !world.IsCreated()) mode="Повторить вывод";
            Print(Switch,mode);
            Print(new Rect(0,Screen.height*.835f,Screen.width,Screen.height*.065f),"Holloway  "+Application.version);
            if (Interrupted) Print(new Rect(0,0,Screen.width,Screen.height*.28f),diagnostic+"\nНажми треугольник, чтобы повторить запуск камеры");
            else if (Waiting) Print(new Rect(0,0,Screen.width,Screen.height*.25f),"Запуск камеры...");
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
        public bool ReadSwitch()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F8)) { Toggle(); return true; }
#endif
            for (int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                if (t.phase!=TouchPhase.Began || !Switch.Contains(new Vector2(t.position.x,Screen.height-t.position.y))) continue;
                Toggle();
                return true;
            }
            return false;
        }
        internal void Toggle()
        {
            if (world && world.IsCreated()) requested=!effects;
            Refresh();
        }
        static void Free(RenderTexture target)
        {
            if (!target) return;
            target.Release();
            Object.Destroy(target);
        }
        public void Dispose()
        {
            Application.logMessageReceived-=Capture;
            RenderPipelineManager.beginCameraRendering-=Begin;
            RenderPipelineManager.endCameraRendering-=End;
            if (view && view.targetTexture==world) view.targetTexture=null;
            Free(world);
            world=null;
            if (pipeline) pipeline.renderScale=scale;
        }
    }
}
