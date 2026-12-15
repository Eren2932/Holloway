using UnityEngine;

namespace Holloway
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        PlayerController player;
        CameraRig rig;
        AndroidFrame frame;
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
        bool paused, ready, framingDoor, resumePending;
        PassageWorld world;
        PassageView overlay;
        VoiceTrack speech;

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
            speech = new VoiceTrack(transform,audio);
            reader = new PaperReader(chapter);
            storyHud = new ChapterHud(chapter,reader);
            floor = new FloorPlan(site,m,player,audio,chapter);
            air = new Atmosphere(site,m,audio);
            cues = new CorridorCues(site,audio,air);
            torch = FlashlightController.Create(floor.Shelf,rig,m,audio);
            world=new PassageWorld(site,floor,m,audio,chapter,player,torch);
            overlay=new PassageView(chapter.Next,world.Sheet);
            LightBake.Finish(site);
            Physics.SyncTransforms();
            StationLight.Install(rig.View);
            bool androidFrame=Application.platform==RuntimePlatform.Android;
#if UNITY_EDITOR
            androidFrame=UnityEditor.SessionState.GetBool("Holloway.FrameOnce",false);
            UnityEditor.SessionState.EraseBool("Holloway.FrameOnce");
#endif
            if (androidFrame) frame=new AndroidFrame(rig.View);
            // Settle before the first visible frame, not on the first joystick tap.
            player.Capsule.Move(Vector3.down*.09f);
            input = new TouchControls();
            input.Layout();
            hud = new TouchHud();
            SceneCheck.Validate(site,floor,player,torch);
            if (overlay.Choosing) AudioListener.pause=true;
#if UNITY_EDITOR
            if (androidFrame)
            {
                storyHud.Resume(rig);
                StartCoroutine(FrameProbe.Check(rig.View,frame,Pause));
            }
            else if (overlay.Rehearsal)
            {
                ResumeLanding(overlay.RehearsalBits);
                if (chapter.Next.Step==Beat.Hall) StartCoroutine(SatoProbe.Check(world,chapter.Next,rig.View));
            }
#endif
        }

        void Pause(bool value)
        {
            // Retrying must not hide the controls or start the story/audio in the dark.
            if (!value && frame!=null && (frame.Interrupted || frame.Waiting))
            {
                if (frame.Interrupted) frame.Refresh();
                resumePending=true;
                return;
            }
            resumePending=false;
            paused = value;
            overlay.ReleaseTouch();
            input.ReleaseFingers();
            rig.StopLook();
            player.Stop();
            Time.timeScale = value ? 0 : 1;
            AudioListener.pause = value || overlay.Choosing;
        }

        void OnApplicationPause(bool suspended)
        {
            if (suspended && input != null) Pause(true);
            if (!suspended) frame?.Refresh();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && input != null) Pause(true);
            if (focused) frame?.Refresh();
        }

        void ResumeLanding(int bits)
        {
#if UNITY_EDITOR
            if (overlay.Rehearsal && bits==0)
            {
                chapter.Tick(.02f,1,-12,false);
                chapter.Use(Item.Breaker); chapter.Use(Item.Key); chapter.Use(Item.Line);
                chapter.Tick(4,1,2,false);
            }
            else
#endif
                chapter.Resume(bits);
            ready=true;
            foreach (var item in floor.Items) item.RestoreUsed();
            StationLight.Unlock();
            floor.Indicator.Emit(new Color(.082f,1.84f,.61f));
            cues.Resume();
            storyHud.Resume(rig);
            var next=chapter.Next;
            bool atDesk=next.AtHall && next.Step!=Beat.Hall;
#if UNITY_EDITOR
            if (overlay.Rehearsal && next.Step==Beat.Hall) atDesk=true;
#endif
            player.Capsule.enabled=false;
            player.Body.position=next.AtHall ? (atDesk ? new Vector3(11.76f,PassageWorld.Deck+.025f,6.51f) :
                new Vector3(14.77f,PassageWorld.Deck+.025f,10)) : new Vector3(15.23f,.025f,9.91f);
            player.Capsule.enabled=true;
            rig.Face(next.AtHall ? (atDesk ? 180 : -90) : 90);
#if UNITY_EDITOR
            if (overlay.Rehearsal && bits==0)
            {
                player.Capsule.enabled=false;
                player.Body.position=new Vector3(14.65f,.025f,10.71f);
                player.Capsule.enabled=true;
                rig.Face(78);
            }
#endif
            int anchor=Passage.Landing(bits);
            if (anchor>=16) world.RestoreZero(anchor,rig);
            else if (anchor>=8) world.RestoreWing(anchor,rig);
            if ((bits&16)!=0) { torch.TakeAt(rig.Eye,true,(bits&32)!=0); if ((bits&512)!=0) torch.Stow(true,true); }
            world.Apply();
            Physics.SyncTransforms();
            player.Capsule.Move(Vector3.down*.09f);
            focus=Interactable.Trace(rig.View);
        }

        void Update()
        {
            // Android maps system Back (including gesture navigation) to Escape.
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!paused && overlay.Modal) { overlay.Cancel(); if (chapter.Next.InGlass || chapter.Next.InShift) overlay.Save(torch); }
                else if (!paused && chapter.Reading) reader.Close();
                else Pause(!paused);
                return;
            }
            if (paused)
            {
                input.Read(true,false,false);
                if (input.Resume) Pause(false);
                else if (input.Quit) Application.Quit();
                else if (frame!=null && frame.ReadSwitch()) resumePending=false;
                return;
            }
            // Do not advance the story or take blind input before the first valid frame.
            if (frame!=null && frame.Waiting) return;
            float dt = Mathf.Min(Time.deltaTime,.05f);
            if (dt<=0) return;
            if (overlay.Choosing)
            {
                int load=overlay.Choose(dt);
                if (load>=0)
                {
                    AudioListener.pause=false;
                    input.Clear();
                    if (load>0) ResumeLanding(load);
                }
                return;
            }
            var next=chapter.Next;
            if (overlay.Modal)
            {
                overlay.Tick(dt);
                if (next.Step==Beat.Shirts) overlay.Save(torch);
                if (!overlay.Modal)
                {
                    if (next.InGlass || next.InShift) overlay.Save(torch);
                    world.Apply();
                    Physics.SyncTransforms();
                    focus=Interactable.Trace(rig.View);
                }
                return;
            }
            bool modal = storyHud.Intro || chapter.Reading;
            storyHud.Tick(rig,speech.Delta(storyHud.WakeLine,dt),torch.Owned);
            if (modal)
            {
                // Never route a skip/close tap through to the object underneath.
                input.Layout();
                if (!storyHud.Intro && !chapter.Reading) focus = Interactable.Trace(rig.View);
                return;
            }
            input.Read(false,focus!=null,torch.Owned,!framingDoor,next.CanListen);
            // The portable key wins a simultaneous threshold crossing. No second action on that tap.
            if (input.LowerLine && next.ReceiveLower()) overlay.Save(torch);
            if (!input.Interact && input.Pocket && torch.Owned)
            {
                if (world.Carrying) world.ReturnSwitch();
                else torch.Stow(!torch.Stowed);
            }
            // Act on the target the player actually saw, before turning or advancing this frame.
            if (!input.LowerLine && input.Interact && focus!=null && Interactable.Trace(rig.View)==focus)
            {
                focus.Use();
                if (focus is StationTarget point && point.Kind==Target.Album && next.Mounted)
                {
                    overlay.Enlarge();
                    overlay.Save(torch);
                }
                if (overlay.Modal)
                {
                    overlay.Begin(); input.ReleaseFingers(); rig.StopLook(); player.Stop();
                    return;
                }
                if (focus==floor.Entrance) framingDoor = floor.Entrance.Introducing;
                if (chapter.Reading)
                {
                    input.ReleaseFingers();
                    rig.StopLook();
                    player.Stop();
                    reader.Begin(focus);
                    return;
                }
            }
            // The last rescue sample still owns this frame's CharacterController.Move.
            bool pulling=world.HoldingRail;
            if (next.Active)
            {
                bool locked=next.Locked;
                var previous=next.Step;
                next.Tick(speech.Delta(next.Text,dt),world.NearDesk);
                bool lowMoved=world.TickLowWorld(dt,previous);
                world.Apply();
                bool wingMoved=world.TickWing(dt);
                if (next.Step==Beat.Unseal) wingMoved=true;
                if (lowMoved || wingMoved || locked || previous!=next.Step || next.Step==Beat.Opening || input.Interact) Physics.SyncTransforms();
                // The interlock closes the threshold; feet and view remain live inside.
            }
            rig.Look(input.Swipe,dt);
            if (!pulling && !world.HoldingRail) player.Move(input.Movement,input.Low,input.Run,dt);
            bool changed = false;
            if (!world.Upper)
            {
                foreach (var door in floor.Doors)
                {
                    float angle = door.Angle;
                    door.Tick(dt);
                    changed |= angle!=door.Angle;
                }
            }
            // Return the HUD on movement, without dropping either touch or stopping the leaf.
            if (framingDoor && (!floor.Entrance.Introducing || input.Movement.sqrMagnitude>0 || input.Swipe.sqrMagnitude>0))
                framingDoor = false;
            float push = floor.Entrance.Push;
            if (push>0 && !framingDoor)
            {
                var toDoor = floor.Entrance.transform.parent.position-player.Body.position;
                if (chapter.Entered || toDoor.sqrMagnitude>6.25f || Vector3.Dot(player.Body.forward,toDoor)<=0) push = 0;
            }
            rig.Pose(dt,push);
            if (next.RunningLift) rig.Hoist(next.Age);
            if (world.Upper) world.AfterPose();
            if (changed) Physics.SyncTransforms();
            var feet = player.Body.position;
            torch.Tick(dt,feet,!input.Interact && !world.Carrying && input.ToggleLight && !input.Pocket);
            if (world.Upper && !torch.Stowed) world.ClearReturnedSwitch();
            if (!world.Upper) air.Tick(dt);
            chapter.Tick(dt,floor.Entrance.Depth(feet),floor.Airlock.Depth(feet),torch.Owned);
            if (!ready && chapter.Ready)
            {
                ready=true;
                StationLight.Unlock();
                floor.Indicator.Emit(new Color(.082f,1.84f,.61f));
                air.Surge();
            }
            if (!world.Upper) cues.Tick(chapter,feet,torch.Owned && torch.Lit,dt);
            if (next.Active) overlay.Save(torch);
            focus = Interactable.Trace(rig.View);
            if (focus==floor.Entrance && floor.Entrance.Introducing) focus = null;
            if ((next.Locked || next.AtHall) && focus is LiftCall) focus=null;
            hud.Tick(focus!=null,dt);
        }

        void LateUpdate()
        {
            if (frame!=null)
            {
                frame.Prepare(paused && !resumePending);
                if (frame.Interrupted)
                {
                    resumePending=false;
                    if (!paused) Pause(true);
                }
                else if (resumePending && !frame.Waiting) Pause(false);
            }
            if (paused || input==null) return;
            StationLight.Update(rig.Eye.position,Time.deltaTime);
            float dt=Mathf.Min(Time.deltaTime,.05f);
            bool blocked=overlay.Choosing || overlay.Modal || chapter.Reading;
            speech.Sync(chapter,storyHud,blocked,dt);
            world.SyncKeeper(speech,blocked,dt);
            air.MixVoice(speech.Talking,dt);
        }

        void OnGUI()
        {
            if (hud == null || Event.current.type != EventType.Repaint) return;
            if (paused)
            {
                hud.Draw(input,true,false,false,false,false,false);
                frame?.DrawSwitch();
                return;
            }
            if (frame!=null && !frame.Present()) return;
            if (overlay.Choosing || overlay.Modal) { overlay.Draw(); return; }
            if (framingDoor) return;
            if (!storyHud.Intro && !chapter.Reading)
                hud.Draw(input,false,focus!=null,torch.Owned,torch.Lit,torch.Stowed,world.Carrying);
            storyHud.Draw(focus);
            if (!chapter.Reading) { overlay.Draw(); overlay.ShowMeter(world.FieldTime); }
        }

        void OnDestroy()
        {
            frame?.Dispose();
            StationLight.Release();
            Time.timeScale = 1;
            AudioListener.pause = false;
        }
    }
}
