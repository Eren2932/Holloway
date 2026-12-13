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
        PaperReader reader;
        bool paused, ready;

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
            reader = new PaperReader(rig.View,chapter);
            storyHud = new ChapterHud(chapter,reader);
            floor = new FloorPlan(site,m,player,audio,chapter);
            air = new Atmosphere(site,m,audio);
            cues = new CorridorCues(site,audio,air);
            torch = FlashlightController.Create(floor.Shelf,rig,m,audio);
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
                if (!paused && chapter.Reading) reader.Close();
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
            storyHud.Tick(rig,dt,torch.Owned);
            if (modal)
            {
                // Never route a skip/close tap through to the object underneath.
                input.Layout();
                if (!storyHud.Intro && !chapter.Reading) focus = Interactable.Trace(rig.View);
                return;
            }
            if (floor.Entrance.Introducing)
            {
                floor.Entrance.Tick(dt);
                Physics.SyncTransforms();
                rig.Pose(dt);
                rig.Push(floor.Entrance.Push);
                torch.Tick(dt,player.Body.position,false);
                air.Tick(dt);
                focus = Interactable.Trace(rig.View);
                return;
            }
            input.Read(false,focus!=null,torch.Owned);
            rig.Look(input.Swipe,dt);
            player.Move(input.Movement,input.Low,input.Run,dt);
            rig.Pose(dt);
            if (input.Interact && focus!=null && Interactable.Trace(rig.View)==focus)
            {
                focus.Use();
                if (chapter.Reading || floor.Entrance.Introducing)
                {
                    input.ReleaseFingers();
                    rig.StopLook();
                    player.Stop();
                    if (chapter.Reading) reader.Begin(focus,torch);
                    return;
                }
            }
            foreach (var door in floor.Doors) door.Tick(dt);
            Physics.SyncTransforms();
            var feet = player.Body.position;
            torch.Tick(dt,feet,input.ToggleLight);
            air.Tick(dt);
            chapter.Tick(dt,floor.Entrance.Depth(feet),floor.Airlock.Depth(feet),torch.Owned);
            if (!ready && chapter.Ready)
            {
                ready=true;
                floor.Indicator.SetColor("_Glow",new Color(.11f,.84f,.49f));
                air.Surge();
            }
            cues.Tick(chapter,feet,torch.Owned && torch.Lit,dt);
            focus = Interactable.Trace(rig.View);
            hud.Tick(focus!=null,dt);
        }

        void OnGUI()
        {
            if (hud == null || Event.current.type != EventType.Repaint) return;
            if (!paused && floor.Entrance.Introducing) return;
            if (paused || (!storyHud.Intro && !chapter.Reading))
                hud.Draw(input,paused,focus!=null,torch.Owned,torch.Lit);
            if (!paused) storyHud.Draw(focus);
        }

        void OnDestroy()
        {
            if (reader!=null) reader.Release();
            Time.timeScale = 1;
            AudioListener.pause = false;
        }
    }
}
