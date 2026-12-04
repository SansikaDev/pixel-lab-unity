using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// IMGUI dialogue box: speaker portrait, colored name, typewriter text and advance/skip hints.
    /// </summary>
    public sealed class UIDialogue : MonoBehaviour
    {
        private const int GuiDepth = 0;
        private const float BoxMaxWidth = 900f;
        private const float BoxHeight = 168f;
        private const float PortraitSize = 120f;
        private const float NameHeight = 24f;
        private const float HintHeight = 16f;
        private const float HintBlinkHz = 1.5f;
        private const float HintVisibleFraction = 0.7f;

        private GameManager game;

        /// <summary>Injects the game manager to read dialogue state from.</summary>
        public void Initialize(GameManager gameManager)
        {
            game = gameManager;
        }

        private void OnGUI()
        {
            if (game == null || game.State != GameState.Dialogue) return;

            DialogueLine line = game.Dialogue.CurrentLine;
            if (line == null) return;

            GUI.depth = GuiDepth;
            UIStyles.EnsureInitialized();
            Vector2 canvas = UIStyles.BeginScaledGUI();

            BossDefinition boss = game.Director.Level?.Boss;
            Color accent = UIPortrait.ColorFor(line.Speaker, boss);
            float width = Mathf.Min(BoxMaxWidth, canvas.x - 2f * UIStyles.Space4);
            var box = new Rect((canvas.x - width) * 0.5f, canvas.y - BoxHeight - UIStyles.Space4, width, BoxHeight);
            UIStyles.DrawPanel(box, accent);

            Rect content = UIStyles.Inset(box, UIStyles.Space4);
            var portrait = new Rect(content.x, content.y, PortraitSize, PortraitSize);
            UIPortrait.Draw(portrait, line.Speaker, boss);

            float textX = portrait.xMax + UIStyles.Space4;
            var textArea = new Rect(textX, content.y, content.xMax - textX, content.height);
            DrawText(textArea, line, boss, accent);
            DrawHints(textArea);
        }

        private void DrawText(Rect area, DialogueLine line, BossDefinition boss, Color accent)
        {
            string name = UIPortrait.NameFor(line.Speaker, boss).ToUpperInvariant();
            UIStyles.Label(new Rect(area.x, area.y, area.width, NameHeight), name, UIStyles.Caption, accent);
            UIStyles.Label(new Rect(area.x, area.y, area.width, NameHeight), $"{game.Dialogue.LineNumber} / {game.Dialogue.LineCount}",
                UIStyles.Caption, alignment: TextAnchor.UpperRight);

            var textRect = new Rect(area.x, area.y + NameHeight, area.width, area.height - NameHeight - HintHeight);
            GUI.Label(textRect, game.Dialogue.VisibleText, UIStyles.Body);
        }

        private void DrawHints(Rect area)
        {
            var hintRect = new Rect(area.x, area.yMax - HintHeight, area.width, HintHeight);
            UIStyles.Label(hintRect, $"{InputPrompts.Pause.ToUpperInvariant()}  SKIP", UIStyles.Caption);

            bool showContinue = game.Dialogue.IsLineComplete && Mathf.Repeat(Time.unscaledTime * HintBlinkHz, 1f) < HintVisibleFraction;
            if (showContinue)
            {
                UIStyles.Label(hintRect, $"{InputPrompts.Advance.ToUpperInvariant()}  >", UIStyles.Caption, GamePalette.Amber400, TextAnchor.UpperRight);
            }
        }
    }
}
