using System;
using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Owns the game state machine and the campaign flow: main menu, sprint map, story dialogue,
    /// level play (delegated to <see cref="LevelDirector"/>), results and progress saving.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        private readonly GameStateMachine stateMachine = new GameStateMachine();

        private LevelDirector director;
        private DialogueController dialogue;
        private WorldMap map;
        private Arena arena;
        private int stateChangedFrame = -1;

        /// <summary>The active game state.</summary>
        public GameState State => stateMachine.Current;

        /// <summary>True on the frame the state changed (UI uses this to ignore the key press that caused it).</summary>
        public bool StateChangedThisFrame => Time.frameCount == stateChangedFrame;

        /// <summary>Score of the current level attempt and the persistent high score.</summary>
        public ScoreService Score { get; private set; }

        /// <summary>Which levels are completed and unlocked.</summary>
        public LevelProgress Progress { get; private set; }

        /// <summary>All campaign levels in order.</summary>
        public IReadOnlyList<LevelConfig> Levels { get; private set; }

        /// <summary>Zero-based index of the level being played (or last played).</summary>
        public int CurrentLevelIndex { get; private set; }

        /// <summary>The level being played (or last played).</summary>
        public LevelConfig CurrentLevel => Levels[CurrentLevelIndex];

        /// <summary>True if a level follows the current one.</summary>
        public bool HasNextLevel => CurrentLevelIndex + 1 < Levels.Count;

        /// <summary>Number of weapons available, based on completed levels.</summary>
        public int UnlockedWeaponCount => WeaponCatalog.UnlockedCount(Progress.CompletedCount);

        /// <summary>The weapon unlocked by the level just completed, or null if none was.</summary>
        public WeaponDefinition NewlyUnlockedWeapon { get; private set; }

        /// <summary>Runs the active level.</summary>
        public LevelDirector Director => director;

        /// <summary>Plays story dialogue.</summary>
        public DialogueController Dialogue => dialogue;

        /// <summary>The level-select map.</summary>
        public WorldMap Map => map;

        /// <summary>Injects dependencies. Called once by <see cref="GameBootstrap"/>.</summary>
        public void Initialize(LevelDirector levelDirector, DialogueController dialogueController, WorldMap worldMap, Arena playArena,
            ScoreService scoreService, LevelProgress levelProgress, IReadOnlyList<LevelConfig> levels)
        {
            director = levelDirector;
            dialogue = dialogueController;
            map = worldMap;
            arena = playArena;
            Score = scoreService;
            Progress = levelProgress;
            Levels = levels;

            map.LevelChosen += StartLevel;
            director.WavesCleared += HandleWavesCleared;
            director.BossDefeated += HandleBossDefeated;
            director.PlayerDied += HandlePlayerDied;
            stateMachine.StateChanged += HandleStateChanged;

            Time.timeScale = 1f;
            ApplyView(State);
        }

        /// <summary>Opens the sprint map, focusing the most relevant level.</summary>
        public void OpenLevelSelect()
        {
            if (!stateMachine.CanTransition(GameState.LevelSelect)) return;

            int focus = State == GameState.LevelComplete && HasNextLevel ? CurrentLevelIndex + 1
                : State == GameState.MainMenu ? Progress.UnlockedCount - 1 : CurrentLevelIndex;
            EndLevel();
            map.Refresh(Progress, focus);
            stateMachine.TryTransition(GameState.LevelSelect);
        }

        /// <summary>Starts a level with its intro dialogue (from the map or the level-complete screen).</summary>
        public void StartLevel(int levelIndex)
        {
            if (!Progress.IsUnlocked(levelIndex) || !stateMachine.CanTransition(GameState.Dialogue)) return;

            CurrentLevelIndex = levelIndex;
            NewlyUnlockedWeapon = null;
            director.BeginLevel(CurrentLevel, CurrentLevelIndex, !HasNextLevel, UnlockedWeaponCount);
            PlayDialogue(CurrentLevel.Intro, () => stateMachine.TryTransition(GameState.Playing));
        }

        /// <summary>Starts the next level from the level-complete screen.</summary>
        public void StartNextLevel()
        {
            if (HasNextLevel) StartLevel(CurrentLevelIndex + 1);
        }

        /// <summary>Restarts the current level immediately, skipping its intro (from pause or game over).</summary>
        public void RestartLevel()
        {
            if (!stateMachine.CanTransition(GameState.Playing) || State == GameState.Dialogue) return;

            Score.SaveHighScore();
            dialogue.Cancel();
            director.BeginLevel(CurrentLevel, CurrentLevelIndex, !HasNextLevel, UnlockedWeaponCount);
            stateMachine.TryTransition(GameState.Playing);
        }

        /// <summary>Pauses gameplay.</summary>
        public void Pause() => stateMachine.TryTransition(GameState.Paused);

        /// <summary>Resumes from the pause screen.</summary>
        public void Resume()
        {
            if (State == GameState.Paused) stateMachine.TryTransition(GameState.Playing);
        }

        /// <summary>Returns to the main menu (from the map or the victory screen).</summary>
        public void ReturnToMainMenu()
        {
            if (!stateMachine.CanTransition(GameState.MainMenu)) return;
            EndLevel();
            stateMachine.TryTransition(GameState.MainMenu);
        }

        /// <summary>Clears saved level progress, weapon unlocks and the adaptive skill rating.</summary>
        public void ResetProgress()
        {
            Progress.Reset();
            director.Difficulty.Reset();
            CurrentLevelIndex = 0;
        }

        /// <summary>Saves and exits the application (stops Play Mode in the editor).</summary>
        public void QuitApplication()
        {
            Score.SaveHighScore();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Update()
        {
            if (StateChangedThisFrame) return;

            if (State == GameState.Playing && InputReader.PausePressed) Pause();
            else if (State == GameState.Paused && (InputReader.PausePressed || InputReader.BackPressed)) Resume();
            else if (State == GameState.LevelSelect && InputReader.BackPressed) ReturnToMainMenu();
        }

        private void OnApplicationQuit()
        {
            Score?.SaveHighScore();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            stateMachine.StateChanged -= HandleStateChanged;
            if (map != null) map.LevelChosen -= StartLevel;
            if (director == null) return;
            director.WavesCleared -= HandleWavesCleared;
            director.BossDefeated -= HandleBossDefeated;
            director.PlayerDied -= HandlePlayerDied;
        }

        private void PlayDialogue(IReadOnlyList<DialogueLine> lines, Action completed)
        {
            stateMachine.TryTransition(GameState.Dialogue);
            dialogue.Play(lines, completed);
        }

        private void EndLevel()
        {
            Score.SaveHighScore();
            dialogue.Cancel();
            director.Teardown();
        }

        private void HandleWavesCleared()
        {
            PlayDialogue(CurrentLevel.BossIntro, () =>
            {
                director.BeginBossFight();
                stateMachine.TryTransition(GameState.Playing);
            });
        }

        private void HandleBossDefeated()
        {
            int weaponsBefore = UnlockedWeaponCount;
            Progress.MarkCompleted(CurrentLevelIndex);
            NewlyUnlockedWeapon = UnlockedWeaponCount > weaponsBefore ? WeaponCatalog.All[UnlockedWeaponCount - 1] : null;
            Score.SaveHighScore();
            GameState result = HasNextLevel ? GameState.LevelComplete : GameState.Victory;
            PlayDialogue(CurrentLevel.Outro, () => stateMachine.TryTransition(result));
        }

        private void HandlePlayerDied()
        {
            Score.SaveHighScore();
            stateMachine.TryTransition(GameState.GameOver);
        }

        private void HandleStateChanged(GameState previous, GameState next)
        {
            stateChangedFrame = Time.frameCount;
            Time.timeScale = next == GameState.Paused || next == GameState.Dialogue ? 0f : 1f;
            director.SetPlayerControl(next == GameState.Playing);
            ApplyView(next);
            PlayTransitionFeedback(previous, next);
        }

        private static void PlayTransitionFeedback(GameState previous, GameState next)
        {
            bool keepsRumble = next == GameState.Playing || next == GameState.GameOver;
            if (!keepsRumble) GameFeedback.StopRumble();

            switch (next)
            {
                case GameState.GameOver: GameFeedback.Play(SoundId.GameOver); break;
                case GameState.LevelComplete: GameFeedback.Play(SoundId.LevelComplete); break;
                case GameState.Victory: GameFeedback.Play(SoundId.Victory); break;
                case GameState.Paused: GameFeedback.Play(SoundId.UiBack); break;
                case GameState.MainMenu: GameFeedback.Play(SoundId.UiBack); break;
                case GameState.LevelSelect: GameFeedback.Play(SoundId.UiConfirm); break;
                case GameState.Playing when previous == GameState.Paused || previous == GameState.GameOver:
                    GameFeedback.Play(SoundId.UiConfirm);
                    break;
            }
        }

        private void ApplyView(GameState state)
        {
            bool showMap = state == GameState.LevelSelect;
            map.SetVisible(showMap);
            arena.gameObject.SetActive(!showMap);
        }
    }
}
