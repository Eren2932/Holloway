using UnityEngine;

namespace Holloway
{
    // Kinematic cap, stationary sight trigger. A second press retargets this stroke,
    // never starts a competing coroutine or moves the rest position.
    public sealed class PushKey : MonoBehaviour
    {
        Vector3 rest,travel;
        Material lamp;
        Color idle;
        bool down,release;
        float fraction;
        public static PushKey Mount(Transform cap,Vector3 stroke,Material led)
        {
            var key=cap.gameObject.AddComponent<PushKey>();
            key.rest=cap.localPosition;key.travel=stroke;key.lamp=led;key.idle=led.GetColor("_EmissionColor");
            key.enabled=false;
            return key;
        }
        public void Tap() { down=release=true;enabled=true; }
        public void Hold(bool pressed,bool instant=false)
        {
            if (!instant && down==pressed && !release) return;
            release=false;down=pressed;enabled=!instant;
            if (instant) { fraction=down?1:0; Apply(); }
        }
        void LateUpdate()
        {
            fraction=Mathf.MoveTowards(fraction,down?1:0,Mathf.Min(Time.deltaTime,.05f)/.1f);
            Apply();
            if (down && fraction==1 && release) { down=release=false;return; }
            if (fraction==(down?1:0)) enabled=false;
        }
        void Apply()
        {
            float t=Mathf.SmoothStep(0,1,fraction);
            transform.localPosition=rest+travel*t;
            lamp.Emit(Color.Lerp(idle,new Color(2.85f,1.04f,.16f),t));
        }
    }
}
