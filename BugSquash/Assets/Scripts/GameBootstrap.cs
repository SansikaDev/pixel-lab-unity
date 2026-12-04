using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Entry point. Runs automatically after the first scene loads and builds the whole game in code
    /// (camera, arena, sprint map, managers and UI), so pressing Play in an empty scene works.
    /// </summary>
    public static class GameBootstrap
    {
        private const string GameRootName = "BugSquash";
        private const string ArenaName = "Arena";
        private const string MapName = "WorldMap";
        private const string UiName = "UI";
        private const string FeedbackName = "Feedback";
        private const string CameraName = "Main Camera";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            Camera viewCamera = SetupCamera();
            ScreenShake shake = SetupScreenShake(viewCamera);
            var feedbackSettings = new FeedbackSettings();
            CreateFeedback(feedbackSettings);
            Arena arena = CreateArena();
            LevelConfig[] levels = LevelCatalog.CreateDefaultLevels();
            WorldMap map = CreateMap(viewCamera, levels);

            var score = new ScoreService(new PlayerPrefsHighScoreStore());
            var progress = new LevelProgress(new PlayerPrefsLevelProgressStore(), levels.Length);
            var difficulty = new AdaptiveDifficulty(new PlayerPrefsSkillStore(), levels.Length);

            var gameRoot = new GameObject(GameRootName);
            var spawner = gameRoot.AddComponent<EnemySpawner>();
            var director = gameRoot.AddComponent<LevelDirector>();
            director.Initialize(viewCamera, shake, arena, spawner, score, difficulty);
            var dialogue = gameRoot.AddComponent<DialogueController>();

            var gameManager = gameRoot.AddComponent<GameManager>();
            gameManager.Initialize(director, dialogue, map, arena, score, progress, levels);

            CreateUi(gameManager, viewCamera, feedbackSettings);
        }

        private static void CreateFeedback(FeedbackSettings settings)
        {
            var feedbackObject = new GameObject(FeedbackName);
            feedbackObject.transform.position = GameConstants.Audio.ListenerPosition;
            feedbackObject.AddComponent<AudioListener>();
            var audio = feedbackObject.AddComponent<GameAudio>();
            audio.Initialize(settings);
            var haptics = feedbackObject.AddComponent<Haptics>();
            haptics.Initialize(settings);
            GameFeedback.Initialize(audio, haptics);
        }

        private static Camera SetupCamera()
        {
            Camera viewCamera = Camera.main;
            if (viewCamera == null) viewCamera = new GameObject(CameraName).AddComponent<Camera>();
            RemoveCameraAudioListener(viewCamera);

            viewCamera.orthographic = true;
            viewCamera.orthographicSize = GameConstants.Camera.OrthographicSize;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = GamePalette.Ink900;
            viewCamera.transform.rotation = Quaternion.identity;
            return viewCamera;
        }

        /// <summary>
        /// The listener's editor gizmo is a speaker icon drawn at the camera, i.e. the centre of the screen.
        /// All audio is 2D, so the listener lives on the off-screen Feedback object instead.
        /// </summary>
        private static void RemoveCameraAudioListener(Camera viewCamera)
        {
            var listener = viewCamera.GetComponent<AudioListener>();
            if (listener != null) Object.DestroyImmediate(listener);
        }

        private static ScreenShake SetupScreenShake(Camera viewCamera)
        {
            var shake = viewCamera.GetComponent<ScreenShake>();
            if (shake == null) shake = viewCamera.gameObject.AddComponent<ScreenShake>();
            shake.SetRestPosition(new Vector3(0f, 0f, GameConstants.Camera.DepthZ));
            return shake;
        }

        private static Arena CreateArena()
        {
            var arena = new GameObject(ArenaName).AddComponent<Arena>();
            arena.Build(GameConstants.Arena.Width, GameConstants.Arena.Height, GameConstants.Arena.WallThickness);
            return arena;
        }

        private static WorldMap CreateMap(Camera viewCamera, LevelConfig[] levels)
        {
            var map = new GameObject(MapName).AddComponent<WorldMap>();
            map.Build(viewCamera, levels);
            return map;
        }

        private static void CreateUi(GameManager gameManager, Camera viewCamera, FeedbackSettings feedbackSettings)
        {
            var ui = new GameObject(UiName);
            ui.AddComponent<UIHud>().Initialize(gameManager);
            ui.AddComponent<UIMenus>().Initialize(gameManager, feedbackSettings);
            ui.AddComponent<UIResultScreens>().Initialize(gameManager);
            ui.AddComponent<UIDialogue>().Initialize(gameManager);
            ui.AddComponent<UILevelSelect>().Initialize(gameManager, viewCamera);
        }
    }
}
