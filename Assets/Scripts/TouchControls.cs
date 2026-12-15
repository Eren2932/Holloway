using UnityEngine;

namespace Holloway
{
    public sealed class TouchControls
    {
        public Vector3 Movement { get; private set; }
        public Vector2 Swipe { get; private set; }
        public bool Run { get; private set; }
        public bool Low { get; private set; }
        public bool Interact { get; private set; }
        public bool LowerLine { get; private set; }
        public bool Pocket { get; private set; }
        public bool ToggleLight { get; private set; }
        public bool Resume { get; private set; }
        public bool Quit { get; private set; }
        public Vector2 UseAt, PocketAt, TorchAt, RunAt, LowAt, ResumeAt, QuitAt;
        public float Radius { get; private set; }
        Rect safe;
        int moveId = -1, viewId = -1;
        Vector2 anchor;
        public bool Dragging => moveId >= 0;
        public Vector2 Origin => anchor;
        public Vector2 Thumb { get; private set; }
        public float Reach => safe.height*.124f;

        public void ReleaseFingers()
        {
            moveId = viewId = -1;
            Movement = Vector3.zero;
            Swipe = Vector2.zero;
            LowerLine = Interact = Pocket = ToggleLight = Resume = Quit = false;
        }

        public void Clear()
        {
            ReleaseFingers();
            Run = Low = false;
        }

        public void Layout()
        {
            var rect = Screen.safeArea;
            if (rect.height<1 || rect.width<1) rect = new Rect(0,0,Screen.width,Screen.height);
            if (rect == safe) return;
            // Android may adjust system insets while a finger is down.
            if (safe.height>0 && safe.width>0)
                anchor = rect.min + Vector2.Scale(anchor-safe.min,new Vector2(rect.width/safe.width,rect.height/safe.height));
            safe = rect;
            Radius = Mathf.Min(safe.height*.069f,safe.width*.054f);
            var corner = new Vector2(safe.xMax,safe.yMin);
            UseAt = corner + new Vector2(-3.95f,4.36f)*Radius;
            PocketAt = corner + new Vector2(-1.55f,4.16f)*Radius;
            TorchAt = corner + new Vector2(-1.55f,6.62f)*Radius;
            RunAt = corner + new Vector2(-4.2f,1.64f)*Radius;
            LowAt = corner + new Vector2(-1.55f,1.64f)*Radius;
            ResumeAt = safe.center + new Vector2(-2.1f,-.85f)*Radius;
            QuitAt = safe.center + new Vector2(2.1f,-.85f)*Radius;
        }

        bool Hit(Vector2 p, Vector2 button) => (p-button).sqrMagnitude <= Radius*Radius*1.27f;

        public void Read(bool paused, bool canUse, bool hasTorch, bool buttons = true, bool portable = false)
        {
            Layout();
            LowerLine = Interact = Pocket = ToggleLight = Resume = Quit = false;
            Swipe = Vector2.zero;
            bool hasMove = false, hasView = false;
            // Non-allocating equivalent of Input.touches. Ownership is assigned only at Began.
            for (int i=0; i<Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                int id = touch.fingerId;
                Vector2 p = touch.position;
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (id == moveId) moveId = -1;
                    if (id == viewId) viewId = -1;
                    continue;
                }
                if (touch.phase == TouchPhase.Began)
                {
                    if (paused)
                    {
                        if (Hit(p,ResumeAt)) Resume = true;
                        else if (Hit(p,QuitAt)) Quit = true;
                        continue;
                    }
                    if (buttons)
                    {
                        if (portable && PassageView.Portable(safe).Contains(p)) { LowerLine=true; continue; }
                        if (canUse && Hit(p,UseAt)) { Interact = true; continue; }
                        if (hasTorch && Hit(p,PocketAt)) { Pocket=true; continue; }
                        if (hasTorch && Hit(p,TorchAt)) { ToggleLight = true; continue; }
                        if (Hit(p,RunAt)) { Run = !Run; Low = false; continue; }
                        if (Hit(p,LowAt)) { Low = !Low; Run = false; continue; }
                    }
                    if (moveId < 0 && p.x < safe.xMin+safe.width*.46f && p.y < safe.yMin+safe.height*.64f)
                    {
                        moveId = id;
                        anchor = p;
                    }
                    else if (viewId < 0 && p.x >= Screen.width*.5f) viewId = id;
                }
                if (paused) continue;
                if (id == moveId)
                {
                    hasMove = true;
                    float reach = Reach;
                    Vector2 stick = Vector2.ClampMagnitude(p-anchor,reach);
                    Thumb = anchor+stick;
                    float power = Mathf.InverseLerp(.085f,1,stick.magnitude/reach);
                    Vector2 input = stick.normalized*power;
                    Movement = new Vector3(input.x,0,input.y);
                }
                if (id == viewId)
                {
                    hasView = true;
                    if (touch.phase == TouchPhase.Moved) Swipe += Vector2.ClampMagnitude(touch.deltaPosition/safe.height,.42f);
                }
            }
            if (!hasMove || moveId<0) { moveId = -1; Movement = Vector3.zero; }
            if (!hasView) viewId = -1;
#if UNITY_EDITOR
            if (paused) { Resume |= Input.GetKeyDown(KeyCode.Return); return; }
            if (!hasMove)
            {
                float x = (Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0);
                float z = (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0);
                Movement = Vector3.ClampMagnitude(new Vector3(x,0,z),1);
                Low = Input.GetKey(KeyCode.LeftControl);
                Run = Input.GetKey(KeyCode.LeftShift);
            }
            float turn = 1.02f*Time.unscaledDeltaTime;
            if (Input.GetKey(KeyCode.LeftArrow)) Swipe += Vector2.left*turn;
            if (Input.GetKey(KeyCode.RightArrow)) Swipe += Vector2.right*turn;
            if (Input.GetKey(KeyCode.UpArrow)) Swipe += Vector2.up*turn;
            if (Input.GetKey(KeyCode.DownArrow)) Swipe += Vector2.down*turn;
            LowerLine |= buttons && portable && Input.GetKeyDown(KeyCode.R);
            Interact |= buttons && canUse && Input.GetKeyDown(KeyCode.E);
            Pocket |= buttons && hasTorch && Input.GetKeyDown(KeyCode.H);
            ToggleLight |= buttons && hasTorch && Input.GetKeyDown(KeyCode.F);
#endif
        }
    }
}
