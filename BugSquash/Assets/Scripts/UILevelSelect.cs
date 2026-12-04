using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// IMGUI overlay for the sprint map: header, node labels, and a card describing the selected level.
    /// </summary>
    public sealed class UILevelSelect : MonoBehaviour
    {
        private const int GuiDepth = 1;
        private const float HeaderWidth = 420f;
        private const float CaptionHeight = 16f;
        private const float TitleHeight = 40f;
        private const float HeadingHeight = 28f;
        private const float BodyHeight = 22f;
        private const float NodeLabelWidth = 160f;
        private const float NodeLabelOffset = 0.85f;
        private const float CardWidth = 640f;
        private const float CardHeight = 148f;
        private const float CardButtonWidth = 150f;
        private const float StatsWidth = 220f;

        private GameManager game;
        private Camera viewCamera;

        /// <summary>Injects the game manager and the camera used to place node labels.</summary>
        public void Initialize(GameManager gameManager, Camera cameraForLabels)
        {
            game = gameManager;
            viewCamera = cameraForLabels;
        }

        private void OnGUI()
        {
            if (game == null || game.State != GameState.LevelSelect) return;

            GUI.depth = GuiDepth;
            UIStyles.EnsureInitialized();
            Vector2 canvas = UIStyles.BeginScaledGUI();

            DrawHeader();
            DrawStats(canvas.x);
            DrawNodeLabels();
            DrawSelectedCard(canvas);
        }

        private void DrawHeader()
        {
            float x = UIStyles.Space5;
            float y = UIStyles.Space4;
            UIStyles.Label(new Rect(x, y, HeaderWidth, CaptionHeight), "PROJECT PHOENIX", UIStyles.Caption, GamePalette.Amber400);
            y += CaptionHeight;
            GUI.Label(new Rect(x, y, HeaderWidth, TitleHeight), "Sprint Map", UIStyles.Title);
            y += TitleHeight;
            GUI.Label(new Rect(x, y, HeaderWidth, BodyHeight), "Beat each phase's boss to unlock the next.", UIStyles.Muted);
        }

        private void DrawStats(float canvasWidth)
        {
            var rect = new Rect(canvasWidth - StatsWidth - UIStyles.Space5, UIStyles.Space4, StatsWidth, CaptionHeight);
            UIStyles.Label(rect, "PHASES SHIPPED", UIStyles.Caption, alignment: TextAnchor.UpperRight);
            rect.y += CaptionHeight;
            rect.height = HeadingHeight;
            UIStyles.Label(rect, $"{game.Progress.CompletedCount} / {game.Progress.TotalLevels}", UIStyles.Value, alignment: TextAnchor.UpperRight);
            rect.y += HeadingHeight + UIStyles.Space2;
            rect.height = CaptionHeight;
            UIStyles.Label(rect, $"HIGH SCORE  {game.Score.HighScore}", UIStyles.Caption, GamePalette.Amber400, TextAnchor.UpperRight);
        }

        private void DrawNodeLabels()
        {
            for (int i = 0; i < game.Map.NodeCount; i++)
            {
                Vector2 node = game.Map.NodePosition(i);
                Vector2 numberPoint = UIStyles.WorldToCanvas(viewCamera, node);
                Vector2 namePoint = UIStyles.WorldToCanvas(viewCamera, node + Vector2.down * NodeLabelOffset);

                var numberRect = new Rect(numberPoint.x - NodeLabelWidth * 0.5f, numberPoint.y - HeadingHeight * 0.5f, NodeLabelWidth, HeadingHeight);
                UIStyles.Label(numberRect, (i + 1).ToString(), UIStyles.Value, GamePalette.Ink900, TextAnchor.MiddleCenter);

                bool locked = !game.Progress.IsUnlocked(i);
                string name = locked ? "LOCKED" : game.Levels[i].Name.ToUpperInvariant();
                Color color = i == game.Map.SelectedIndex ? GamePalette.Amber200 : GamePalette.Ink300;
                var nameRect = new Rect(namePoint.x - NodeLabelWidth * 0.5f, namePoint.y, NodeLabelWidth, CaptionHeight);
                UIStyles.Label(nameRect, name, UIStyles.Caption, color, TextAnchor.UpperCenter);
            }
        }

        private void DrawSelectedCard(Vector2 canvas)
        {
            int index = game.Map.SelectedIndex;
            LevelConfig level = game.Levels[index];
            Color accent = BossVisuals.ColorFor(level.Boss.Appearance);

            float width = Mathf.Min(CardWidth, canvas.x - 2f * UIStyles.Space4);
            var card = new Rect((canvas.x - width) * 0.5f, canvas.y - CardHeight - UIStyles.Space4, width, CardHeight);
            UIStyles.DrawPanel(card, accent);
            Rect content = UIStyles.Inset(card, UIStyles.Space4);
            float textWidth = content.width - CardButtonWidth - UIStyles.Space4;
            float y = content.y;

            string status = game.Progress.IsCompleted(index) ? "SHIPPED" : "IN PROGRESS";
            UIStyles.Label(new Rect(content.x, y, textWidth, CaptionHeight), $"LEVEL {level.Number} · {level.Name.ToUpperInvariant()} · {status}",
                UIStyles.Caption, GamePalette.Amber400);
            y += CaptionHeight + UIStyles.Space1;
            GUI.Label(new Rect(content.x, y, textWidth, HeadingHeight), level.Tagline, UIStyles.Heading);
            y += HeadingHeight + UIStyles.Space1;
            GUI.Label(new Rect(content.x, y, textWidth, BodyHeight), $"Boss: {level.Boss.Name}, {level.Boss.Epithet}", UIStyles.Muted);
            y += BodyHeight;
            DrawThreatLine(new Rect(content.x, y, textWidth, BodyHeight), index);

            float buttonX = content.xMax - CardButtonWidth;
            string start = InputPrompts.Label("Start", InputPrompts.Confirm);
            if (UIStyles.DrawButton(new Rect(buttonX, content.y, CardButtonWidth, UIStyles.ButtonHeight), start, primary: true))
                game.Map.ConfirmSelection();
            string back = InputPrompts.Label("Back", InputPrompts.Back);
            if (UIStyles.DrawButton(new Rect(buttonX, content.yMax - UIStyles.ButtonHeight, CardButtonWidth, UIStyles.ButtonHeight), back))
                game.ReturnToMainMenu();
        }

        private void DrawThreatLine(Rect row, int levelIndex)
        {
            AdaptiveDifficulty difficulty = game.Director.Difficulty;
            DifficultyTier tier = AdaptiveDifficulty.TierFor(difficulty.RatingForLevel(levelIndex));
            string source = difficulty.IsLevelRated(levelIndex) ? "tuned to how you play this level" : "from your overall skill";
            UIStyles.Label(row, $"Threat: {DifficultyPresentation.NameFor(tier)}  ·  {source}", UIStyles.Body, DifficultyPresentation.ColorFor(tier));
        }
    }
}
