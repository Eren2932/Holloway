using UnityEngine;

namespace Holloway
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        PlayerController player;
        CameraRig rig;
        FlashlightController torch;
        FloorPlan floor;
        Atmosphere air;
        TouchControls input;
        TouchHud hud;
        Interactable focus;
        bool paused;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            var game = new GameObject("Holloway").AddComponent<GameBootstrapper>();
            game.Build();
        }

        void Build()
        {
            Input.multiTouchEnabled = true;
            Input.simulateMouseWithTouches = false;
            Input.backButtonLeavesApp = false;
            Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
            Atmosphere.Configure();
            var m = new SurfaceLibrary();
            var audio = new SoundBank();
            var site = Parts.Node(transform,"Service level",Vector3.zero);
            player = new PlayerController(transform);
            rig = new CameraRig(player,audio);
            floor = new FloorPlan(site,m,player,audio);
            air = new Atmosphere(site,m,audio);
            torch = FlashlightController.Create(site,rig,m,audio);
            LightBake.Finish(site);
            Physics.SyncTransforms();
            input = new TouchControls();
            input.Layout();
            hud = new TouchHud();
            focus = Interactable.Trace(rig.View);
        }

        void Pause(bool value)
        {
            paused = value;
            input.Clear();
            Time.timeScale = value ? 0 : 1;
            AudioListener.pause = value;
        }

        void OnApplicationPause(bool suspended)
        {
            if (suspended && input != null) Pause(true);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && input != null) Pause(true);
        }

        void Update()
        {
            // Android maps system Back (including gesture navigation) to Escape.
            if (Input.GetKeyDown(KeyCode.Escape)) { Pause(!paused); return; }
            input.Read(paused,focus!=null,torch.Owned);
            if (paused)
            {
                if (input.Resume) Pause(false);
                else if (input.Quit) Application.Quit();
                return;
            }
            float dt = Mathf.Min(Time.deltaTime,.05f);
            if (dt<=0) return;
            rig.Look(input.Swipe,dt);
            player.Move(input.Movement,input.Low,input.Run,dt);
            rig.Pose(dt);
            // The object under the reticle must still be the one shown when the button was tapped.
            if (input.Interact && focus!=null && Interactable.Trace(rig.View)==focus) focus.Use();
            foreach (var door in floor.Doors) door.Tick(dt);
            Physics.SyncTransforms();
            torch.Tick(dt,player.Body.position,input.ToggleLight);
            air.Tick(dt);
            focus = Interactable.Trace(rig.View);
            hud.Tick(focus!=null,dt);
        }

        void OnGUI()
        {
            if (hud!=null && Event.current.type==EventType.Repaint)
                hud.Draw(input,paused,focus!=null,torch.Owned,torch.Lit);
        }

        void OnDestroy()
        {
            Time.timeScale = 1;
            AudioListener.pause = false;
        }
    }
}
