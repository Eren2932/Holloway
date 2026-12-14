using UnityEngine;

namespace Holloway
{
    // Built-in forward, no dependency on Unity's shadow quality settings or depth texture formats.
    // Camera forward +Z, linear axial distance. UV basis follows the camera even during wrist roll.
    public sealed class LampShadow
    {
        const float Far=16.5f, Fov=62;
        readonly Shader replacement;
        readonly Camera view;
        readonly RenderTexture map;
        readonly int width;
        public LampShadow(Transform emitter)
        {
            Disable();
            replacement=Resources.Load<Shader>("LampDepth");
            if (!replacement || !replacement.isSupported || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32)) return;
            width=SystemInfo.systemMemorySize>0 && SystemInfo.systemMemorySize<4000 ? 256 : 512;
            map=new RenderTexture(width,width,16,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear)
            { name="Hand lamp / occlusion",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,antiAliasing=1,useMipMap=false };
            view=Parts.Node(emitter,"Lamp depth",Vector3.zero).gameObject.AddComponent<Camera>();
            view.enabled=false; view.allowHDR=false; view.allowMSAA=false; view.useOcclusionCulling=false;
            view.clearFlags=CameraClearFlags.SolidColor; view.backgroundColor=Color.white;
            view.cullingMask=1; view.nearClipPlane=.024f; view.farClipPlane=Far;
            view.fieldOfView=Fov; view.aspect=1; view.targetTexture=map;
        }
        public void Disable() { Shader.SetGlobalVector("_ShadowInfo",Vector4.zero); }
        public void Draw(Transform t)
        {
            if (!view || !view.gameObject.activeInHierarchy || (!map.IsCreated() && !map.Create())) { Disable(); return; }
            float scale=.5f/Mathf.Tan(.5f*Fov*Mathf.Deg2Rad);
            view.RenderWithShader(replacement,"");
            Shader.SetGlobalTexture("_LampMap",map);
            Shader.SetGlobalVector("_LampRight",t.right*scale);
            Shader.SetGlobalVector("_LampUp",t.up*scale);
            Shader.SetGlobalVector("_ShadowInfo",new Vector4(1f/width,width,1f/Far,1));
        }
        public void Release()
        {
            Disable(); Shader.SetGlobalTexture("_LampMap",Texture2D.whiteTexture);
            if (map) { map.Release(); Object.Destroy(map); }
        }
    }
}
