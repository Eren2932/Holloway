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
        Chapter chapter;
        ChapterHud storyHud;
        CorridorCues cues;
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
            chapter = new Chapter();
            storyHud = new ChapterHud(chapter);
            floor = new FloorPlan(site,m,player,audio,chapter);
            air = new Atmosphere(site,m,audio);
            cues = new CorridorCues(site,audio,air);
            torch = FlashlightController.Create(floor.Bench,rig,m,audio);
            LightBake.Finish(site);
            Physics.SyncTransforms();
            // Settle before the first visible frame, not on the first joystick tap.
            player.Capsule.Move(Vector3.down*.09f);
            input = new TouchControls();
            input.Layout();
            hud = new TouchHud();
            SceneCheck.Validate(site,floor,player,torch);
        }

        void Pause(bool value)
        {
            paused = value;
            input.ReleaseFingers();
            rig.StopLook();
            player.Stop();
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
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!paused && chapter.Reading) chapter.Close();
                else Pause(!paused);
                return;
            }
            if (paused)
            {
                input.Read(true,false,false);
                if (input.Resume) Pause(false);
                else if (input.Quit) Application.Quit();
                return;
            }
            float dt = Mathf.Min(Time.deltaTime,.05f);
            if (dt<=0) return;
            bool modal = storyHud.Intro || chapter.Reading;
            storyHud.Tick(rig,dt);
            if (modal)
            {
                // Never route a skip/close tap through to the object underneath.
                input.Layout();
                if (!storyHud.Intro && !chapter.Reading) focus = Interactable.Trace(rig.View);
                return;
            }
            input.Read(false,focus!=null,torch.Owned);
            rig.Look(input.Swipe,dt);
            player.Move(input.Movement,input.Low,input.Run,dt);
            rig.Pose(dt);
            if (input.Interact && focus!=null && Interactable.Trace(rig.View)==focus)
            {
                focus.Use();
                if (chapter.Reading)
                {
                    input.ReleaseFingers();
                    rig.StopLook();
                    player.Stop();
                    return;
                }
            }
            foreach (var door in floor.Doors) door.Tick(dt);
            Physics.SyncTransforms();
            var feet = player.Body.position;
            torch.Tick(dt,feet,input.ToggleLight);
            air.Tick(dt);
            chapter.Tick(dt,floor.Entrance.Depth(feet),floor.Airlock.Depth(feet),torch.Owned);
            cues.Tick(chapter,feet,torch.Owned && torch.Lit,dt);
            focus = Interactable.Trace(rig.View);
            hud.Tick(focus!=null,dt);
        }

        void OnGUI()
        {
            if (hud == null || Event.current.type != EventType.Repaint) return;
            if (paused || (!storyHud.Intro && !chapter.Reading))
                hud.Draw(input,paused,focus!=null,torch.Owned,torch.Lit);
            if (!paused) storyHud.Draw(focus,torch.Owned);
        }

        void OnDestroy()
        {
            Time.timeScale = 1;
            AudioListener.pause = false;
        }
    }
}
