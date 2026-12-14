#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Universal;

namespace Holloway
{
    // Only the explicit editor rehearsal reads GPU pixels, never the player build.
    static class FrameProbe
    {
        const string Tag="[Holloway/FrameCheck] ";
        static void Need(bool ok,string message)
        {
            if (!ok) throw new System.InvalidOperationException(Tag+message);
        }

        // Sample the Game View, not just the camera callback. Both bands avoid the
        // reticle, objective, subtitles, controls and all pause buttons.
        static void Pixels(bool black)
        {
            int w=Screen.width/5,h=Screen.height/5;
            Need(w>0 && h>0,"Game View has no surface");
            var pixels=new Texture2D(w,h,TextureFormat.RGBA32,false);
            int lo=255,hi=0;
            try
            {
                for (int side=0;side<2;side++)
                {
                    int x=side==0 ? w/4 : Screen.width-w-w/4;
                    pixels.ReadPixels(new Rect(x,(Screen.height-h)/2,w,h),0,0,false);
                    foreach (var c in pixels.GetPixels32())
                    {
                        int v=Mathf.Max(c.r,Mathf.Max(c.g,c.b));
                        if (v<lo) lo=v;
                        if (v>hi) hi=v;
                    }
                }
            }
            finally { Object.Destroy(pixels); }
            Need(black ? hi<=1 : hi-lo>=3,(black ? "Pause not black" : "Flat game image")+"; range="+lo+".."+hi);
        }
        static void Scene(Camera camera,AndroidFrame frame,bool hdr)
        {
            var target=camera.targetTexture;
            Need(!frame.Interrupted && !frame.Waiting && camera.enabled && target && target.IsCreated(),"No world target");
            Need(RenderTexture.active!=target,"IMGUI still points at world");
            bool floating=target.graphicsFormat==GraphicsFormat.B10G11R11_UFloatPack32 ||
                          target.graphicsFormat==GraphicsFormat.R16G16B16A16_SFloat;
            Need(floating==hdr && camera.allowHDR==hdr && camera.GetUniversalAdditionalCameraData().renderPostProcessing==hdr,
                "Unexpected effects mode: "+target.graphicsFormat);
            Pixels(false);
        }
        public static IEnumerator Check(Camera camera,AndroidFrame frame,System.Action<bool> pause)
        {
            var end=new WaitForEndOfFrame();
            Debug.Log(Tag+"Keep Game View focused. Do not touch controls until PASS.");
            for (int i=0;i<12;i++) yield return end;
            Scene(camera,frame,true);
            foreach (bool hdr in new[]{false,true})
            {
                pause(true);
                yield return end;
                Pixels(true);
                frame.Toggle();
                yield return end;
                yield return end;
                Pixels(true);
                Need(!camera.enabled,"World camera still running in pause");
                pause(false);
                yield return end;
                Scene(camera,frame,hdr);
            }
            pause(true);
            yield return end;
            camera.targetTexture.Release();
            yield return end;
            Pixels(true);
            pause(false);
            yield return end;
            Scene(camera,frame,true);
            Debug.Log(Tag+"PASS: Game View, pause, HDR / SDR / HDR, surface recovery. Editor GPU only.");
        }
    }
}
#endif
