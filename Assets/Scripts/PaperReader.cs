using UnityEngine;

namespace Holloway
{
    // The camera looks down at the actual desk. Never change the page, its collider or the player pose.
    public sealed class PaperReader
    {
        const int Layer = 30;
        readonly Camera view, capture;
        readonly Chapter state;
        readonly Transform backdrop;
        readonly Material background;
        Interactable subject;
        FlashlightController torch;
        RenderTexture scene, soft;
        Rect framedArea;
        int mask, screenWidth, screenHeight;
        bool returning;
        float progress;
        public float Fade => Mathf.SmoothStep(0,1,(progress-.27f)/.73f);

        public PaperReader(Camera view, Chapter state)
        {
            this.view=view;
            this.state=state;
            capture=Parts.Node(view.transform,"Reading capture",Vector3.zero).gameObject.AddComponent<Camera>();
            capture.enabled=false;
            background=new Material(Resources.Load<Shader>("Focus"));
            backdrop=Parts.Node(view.transform,"Room image",Vector3.forward*4);
            backdrop.gameObject.layer=Layer;
            var quad=new Mesh {
                vertices=new[]{new Vector3(-1,-1,0),new Vector3(-1,1,0),new Vector3(1,1,0),new Vector3(1,-1,0)},
                uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right},
                triangles=new[]{0,1,2,0,2,3}
            };
            backdrop.gameObject.AddComponent<MeshFilter>().sharedMesh=quad;
            backdrop.gameObject.AddComponent<MeshRenderer>().sharedMaterial=background;
            backdrop.gameObject.SetActive(false);
        }

        void Frame(bool document)
        {
            screenWidth=Screen.width;
            screenHeight=Screen.height;
            framedArea=Screen.safeArea;
            Rect area=framedArea;
            if (area.width<1 || area.height<1) area=new Rect(0,0,screenWidth,screenHeight);
            capture.CopyFrom(view);
            capture.enabled=false;
            capture.cullingMask=mask & ~(1<<Layer);
            capture.transform.SetPositionAndRotation(view.transform.position,view.transform.rotation);
            Vector2 centre=new Vector2((area.x+.315f*area.width)/screenWidth,area.center.y/screenHeight);
            background.SetVector("_Centre",new Vector4(centre.x,centre.y,screenWidth/(float)screenHeight,document ? 1 : 0));
            if (!document) return;
            // Start with the target's local frame, so all three desk orientations read upright.
            float span=Mathf.Min(.656f*area.height,.444f*area.width);
            float metresPerPixel=.38f/span;
            var rot=subject.transform.rotation*Quaternion.Euler(76,12,0);
            Vector3 offset=new Vector3((.5f-centre.x)*screenWidth*metresPerPixel,
                (.5f-centre.y)*screenHeight*metresPerPixel,-1.04f);
            capture.orthographic=true;
            capture.orthographicSize=metresPerPixel*screenHeight*.5f;
            capture.transform.SetPositionAndRotation(subject.transform.position+rot*offset,rot);
        }

        void Snapshot()
        {
            bool document=state.Page!=(int)Item.Dispatch;
            Frame(document);
            int h=Mathf.Clamp(screenHeight,256,900);
            int w=Mathf.RoundToInt(h*screenWidth/(float)screenHeight);
            scene=RenderTexture.GetTemporary(w,h,16);
            soft=RenderTexture.GetTemporary(w/8,h/8,0);
            soft.filterMode=scene.filterMode=FilterMode.Bilinear;
            soft.wrapMode=scene.wrapMode=TextureWrapMode.Clamp;
            var previous=RenderTexture.active;
            var half=RenderTexture.GetTemporary(w/2,h/2,0);
            Material ink=document ? subject.GetComponent<MeshRenderer>().sharedMaterial : null;
            var held=torch && torch.Owned ? torch.GetComponentsInChildren<Renderer>() : null;
            try
            {
                if (held!=null) foreach (var part in held) part.forceRenderingOff=true;
                if (ink) ink.SetFloat("_Reading",1);
                capture.targetTexture=scene;
                capture.aspect=screenWidth/(float)screenHeight;
                capture.ResetWorldToCameraMatrix();
                capture.ResetProjectionMatrix();
                capture.Render();
                Graphics.Blit(scene,half);
                Graphics.Blit(half,soft);
            }
            finally
            {
                if (held!=null) foreach (var part in held) part.forceRenderingOff=false;
                if (ink) ink.SetFloat("_Reading",0);
                capture.targetTexture=null;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(half);
            }
            background.mainTexture=scene;
            background.SetTexture("_Soft",soft);
        }

        public void Begin(Interactable target, FlashlightController light)
        {
            mask=view.cullingMask;
            subject=target;
            torch=light;
            progress=0;
            returning=false;
            Snapshot();
            backdrop.gameObject.SetActive(true);
            Pose();
        }

        public void Close() { returning=true; }

        public void Tick(float dt)
        {
            progress=Mathf.MoveTowards(progress,returning ? 0 : 1,dt/(returning ? .27f : .43f));
            if (returning && progress<=0)
            {
                view.cullingMask=mask;
                backdrop.gameObject.SetActive(false);
                Release();
                subject=null;
                torch=null;
                state.Close();
                return;
            }
            if (!scene.IsCreated() || !soft.IsCreated() || screenWidth!=Screen.width ||
                screenHeight!=Screen.height || framedArea!=Screen.safeArea)
            {
                Release();
                Snapshot();
            }
            Pose();
        }

        void Pose()
        {
            float slope=Mathf.Tan(.5f*view.fieldOfView*Mathf.Deg2Rad);
            backdrop.localScale=new Vector3(4*slope*view.aspect,4*slope,1)*1.003f;
            background.SetFloat("_Mix",Mathf.SmoothStep(0,1,progress));
            // During the dissolve draw the room underneath. At rest only the cached image is needed.
            view.cullingMask=(1<<Layer) | (progress<1 ? mask : 0);
        }

        public void Release()
        {
            background.mainTexture=null;
            background.SetTexture("_Soft",(Texture)null);
            if (scene) RenderTexture.ReleaseTemporary(scene);
            if (soft) RenderTexture.ReleaseTemporary(soft);
            scene=soft=null;
        }
    }
}
