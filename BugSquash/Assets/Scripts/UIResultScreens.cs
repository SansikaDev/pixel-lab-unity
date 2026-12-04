using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// IMGUI end-of-level screens: game over, level complete and final victory.
    /// Every button also has a keyboard and gamepad shortcut shown in its label.
    /// </summary>
    public sealed class UIResultScreens : MonoBehaviour
    {
        private const int GuiDepth = 0;
        private const float ModalWidth = 420f;
        private const float ModalHeight = 340f;
        private const float CaptionHeight = 16f;
        private const float TitleHeight = 40f;
        private const float ParagraphHeight = 44f;
        private const float ValueHeight = 28f;

        private GameManager game;

        /// <summary>Injects the game manager to read state from and send commands to.</summary>
        public void Initialize(GameManager gameManager)
        {
            game = gameManager;
        }

        private void OnGUI()
        {
            if (game == null || !IsResultState(game.State)) return;

            GUI.depth = GuiDepth;
            UIStyles.EnsureInitialized();
            Vector2 canvas = UIStyles.BeginScaledGUI();
            UIStyles.DrawRect(new Rect(0f, 0f, canvas.x, canvas.y), GamePalette.Scrim);

            switch (game.State)
            {
                case GameState.GameOver: DrawGameOver(canvas); break;
                case GameState.LevelComplete: DrawLevelComplete(canvas); break;
                case GameState.Victory: DrawVictory(canvas); break;
            }
        }

        private static bool IsResultState(GameState state)
        {
            return state == GameState.GameOver || state == GameState.LevelComplete || state == GameState.Victory;
        }

        private void Update()
        {
            if (game == null || !IsResultState(game.State) || game.StateChangedThisFrame) return;

            bool confirm = InputReader.ConfirmPressed;
            if (!confirm && !InputReader.SecondaryPressed) return;

            switch (game.State)
            {
                case GameState.GameOver: if (confirm) game.RestartLevel(); else game.OpenLevelSelect(); break;
                case GameState.LevelComplete: if (confirm) game.StartNextLevel(); else game.OpenLevelSelect(); break;
                case GameState.Victory: if (confirm) game.OpenLevelSelect(); else game.ReturnToMainMenu(); break;
            }
        }

        private void DrawGameOver(Vector2 canvas)
        {
            Rect content = DrawModal(canvas, GamePalette.Red500, "BUILD FAILED", "Game over",
                $"The bugs overran you during {game.CurrentLevel.Name}. Patch up and try again.");
            DrawButtons(content, "Retry", game.RestartLevel, "Map", game.OpenLevelSelect);
        }

        private void DrawLevelComplete(Vector2 canvas)
        {
            LevelConfig next = game.HasNextLevel ? game.Levels[game.CurrentLevelIndex + 1] : null;
            string message = next != null
                ? $"{game.CurrentLevel.Boss.Name} is defeated. Next up: {next.Name}."
                : $"{game.CurrentLevel.Boss.Name} is defeated.";
            Rect content = DrawModal(canvas, GamePalette.Green400, "PHASE SHIPPED", $"Level {game.CurrentLevel.Number} complete", message);
            if (game.NewlyUnlockedWeapon != null) DrawUnlockRow(content, game.NewlyUnlockedWeapon);
            DrawButtons(content, "Next level", game.StartNextLevel, "Map", game.OpenLevelSelect);
        }

        private static void DrawUnlockRow(Rect content, WeaponDefinition weapon)
        {
            float y = content.y + CaptionHeight + TitleHeight + ParagraphHeight + UIStyles.Space2 + CaptionHeight + ValueHeight + UIStyles.Space3;
            Color color = WeaponPresentation.ColorFor(weapon.Type);
            UIStyles.Label(new Rect(content.x, y, content.width, CaptionHeight), "NEW WEAPON UNLOCKED", UIStyles.Caption, color);
            y += CaptionHeight;
            UIStyles.Label(new Rect(content.x, y, content.width, ValueHeight), $"{weapon.Name}  ·  {weapon.Tagline}", UIStyles.Body, GamePalette.Ink100);
        }

        private void DrawVictory(Vector2 canvas)
        {
            Rect content = DrawModal(canvas, GamePalette.Amber400, "SHIPPED TO PRODUCTION", "Victory",
                "All five phases cleared. Project Phoenix is live and the backlog is empty.");
            DrawButtons(content, "Sprint map", game.OpenLevelSelect, "Menu", game.ReturnToMainMenu);
        }

        private Rect DrawModal(Vector2 canvas, Color accent, string caption, string title, string message)
        {
            Rect panel = UIStyles.CenteredRect(canvas, ModalWidth, ModalHeight);
            UIStyles.DrawPanel(panel, accent);
            Rect content = UIStyles.Inset(panel, UIStyles.Space5);
            float y = content.y;

            UIStyles.Label(new Rect(content.x, y, content.width, CaptionHeight), caption, UIStyles.Caption, accent);
            y += CaptionHeight;
            GUI.Label(new Rect(content.x, y, content.width, TitleHeight), title, UIStyles.Title);
            y += TitleHeight;
            GUI.Label(new Rect(content.x, y, content.width, ParagraphHeight), message, UIStyles.Muted);
            y += ParagraphHeight + UIStyles.Space2;
            DrawScoreRow(content, y);
            return content;
        }

        private void DrawScoreRow(Rect content, float y)
        {
            float half = content.width * 0.5f;
            bool isNew = game.Score.IsNewHighScore;
            GUI.Label(new Rect(content.x, y, half, CaptionHeight), "SCORE", UIStyles.Caption);
            UIStyles.Label(new Rect(content.x + half, y, half, CaptionHeight), isNew ? "NEW HIGH SCORE" : "HIGH SCORE", UIStyles.Caption,
                isNew ? GamePalette.Amber400 : (Color?)null);

            y += CaptionHeight;
            GUI.Label(new Rect(content.x, y, half, ValueHeight), game.Score.Score.ToString(), UIStyles.Value);
            UIStyles.Label(new Rect(content.x + half, y, half, ValueHeight), game.Score.HighScore.ToString(), UIStyles.Value, GamePalette.Amber400);
        }

        private static void DrawButtons(Rect content, string primaryLabel, System.Action primary, string secondaryLabel, System.Action secondary)
        {
            float y = content.yMax - UIStyles.ButtonHeight;
            float half = (content.width - UIStyles.Space2) * 0.5f;
            string primaryText = InputPrompts.Label(primaryLabel, InputPrompts.Confirm);
            string secondaryText = InputPrompts.Label(secondaryLabel, InputPrompts.Secondary);
            if (UIStyles.DrawButton(new Rect(content.x, y, half, UIStyles.ButtonHeight), primaryText, primary: true)) primary();
            if (UIStyles.DrawButton(new Rect(content.x + half + UIStyles.Space2, y, half, UIStyles.ButtonHeight), secondaryText)) secondary();
        }
    }
}
