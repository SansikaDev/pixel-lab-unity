using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// IMGUI main menu and pause menu, including the sound and vibration toggles. Every button also has a
    /// keyboard and gamepad shortcut, shown in its label for whichever device was used last.
    /// </summary>
    public sealed class UIMenus : MonoBehaviour
    {
        private const int GuiDepth = 0;
        private const float MenuColumnWidth = 460f;
        private const float MenuTopAnchor = 0.18f;
        private const float WideLayoutMinWidth = 960f;
        private const float InfoPanelWidth = 340f;
        private const float InfoPanelHeight = 456f;
        private const float EachLevelRows = 3f;
        private const float InfoRowHeight = 22f;
        private const float InfoKeyColumnWidth = 130f;
        private const float PauseModalWidth = 400f;
        private const float PauseModalHeight = 340f;
        private const float MainButtonWidth = 200f;
        private const float SecondaryButtonWidth = 120f;
        private const float ToggleButtonWidth = 200f;
        private const float CaptionHeight = 16f;
        private const float DisplayHeight = 64f;
        private const float TitleHeight = 40f;
        private const float HeadingHeight = 28f;
        private const float ParagraphHeight = 44f;
        private const float ValueHeight = 28f;
        private const float ToastWidth = 520f;
        private const float ToastHeight = 48f;
        private const float ToastSeconds = 2.5f;

        private static readonly string[,] KeyboardControls =
        {
            { "WASD / Arrows", "Move" },
            { "Mouse", "Aim" },
            { "Click / Space", "Shoot" },
            { "Q / E · 1-5", "Switch weapon" },
            { "Space / Click", "Next dialogue line" },
            { "Esc", "Pause / skip dialogue" },
        };

        private static readonly string[,] GamepadControls =
        {
            { "Left stick", "Move" },
            { "Right stick", "Aim and shoot" },
            { "Right trigger", "Shoot" },
            { "LB / RB", "Switch weapon" },
            { "A / Cross", "Next dialogue line" },
            { "Menu / Options", "Pause / skip dialogue" },
        };

        private GameManager game;
        private FeedbackSettings settings;
        private string toastMessage;
        private float toastHideTime;

        /// <summary>Injects the game manager and the feedback preferences the toggles change.</summary>
        public void Initialize(GameManager gameManager, FeedbackSettings feedbackSettings)
        {
            game = gameManager;
            settings = feedbackSettings;
        }

        private void Update()
        {
            if (game == null || game.StateChangedThisFrame) return;

            if (game.State == GameState.MainMenu)
            {
                if (InputReader.ConfirmPressed) game.OpenLevelSelect();
                else HandleToggleInput();
            }
            else if (game.State == GameState.Paused)
            {
                if (InputReader.RestartPressed) game.RestartLevel();
                else if (InputReader.SecondaryPressed) game.OpenLevelSelect();
                else HandleToggleInput();
            }
        }

        private void HandleToggleInput()
        {
            if (InputReader.ToggleSoundPressed) ToggleSound();
            else if (InputReader.ToggleVibrationPressed) ToggleVibration();
        }

        private void ToggleSound()
        {
            settings.ToggleSound();
            GameFeedback.Play(SoundId.UiToggle);
            ShowToast(settings.SoundEnabled ? "Sound on" : $"Sound off  ·  press {InputPrompts.ToggleSound} to turn it back on");
        }

        private void ToggleVibration()
        {
            settings.ToggleVibration();
            if (settings.VibrationEnabled)
            {
                GameFeedback.Play(SoundId.UiToggle, RumblePresets.StartupTest);
                ShowToast("Vibration on · you should feel a buzz now");
            }
            else
            {
                GameFeedback.StopRumble();
                GameFeedback.Play(SoundId.UiToggle);
                ShowToast($"Vibration off  ·  press {InputPrompts.ToggleVibration} to turn it back on");
            }
        }

        private void ShowToast(string message)
        {
            toastMessage = message;
            toastHideTime = Time.unscaledTime + ToastSeconds;
        }

        private void DrawToast(Vector2 canvas)
        {
            if (Time.unscaledTime >= toastHideTime) return;

            var panel = new Rect((canvas.x - ToastWidth) * 0.5f, UIStyles.Space4, ToastWidth, ToastHeight);
            UIStyles.DrawPanel(panel, GamePalette.Amber400);
            UIStyles.Label(UIStyles.Inset(panel, UIStyles.Space3), toastMessage, UIStyles.Body, GamePalette.Ink100, TextAnchor.MiddleCenter);
        }

        private void OnGUI()
        {
            if (game == null || (game.State != GameState.MainMenu && game.State != GameState.Paused)) return;

            GUI.depth = GuiDepth;
            UIStyles.EnsureInitialized();
            Vector2 canvas = UIStyles.BeginScaledGUI();
            UIStyles.DrawRect(new Rect(0f, 0f, canvas.x, canvas.y), GamePalette.Scrim);

            if (game.State == GameState.MainMenu) DrawMainMenu(canvas);
            else DrawPauseMenu(canvas);
            DrawToast(canvas);
        }

        private void DrawMainMenu(Vector2 canvas)
        {
            bool wide = canvas.x >= WideLayoutMinWidth;
            float x = wide ? UIStyles.Space6 * 2f : UIStyles.Space5;
            float width = Mathf.Min(MenuColumnWidth, canvas.x - 2f * x);
            float y = canvas.y * MenuTopAnchor;

            UIStyles.Label(new Rect(x, y, width, CaptionHeight), "A FIVE-PHASE STORY SPRINT", UIStyles.Caption, GamePalette.Amber400);
            y += CaptionHeight + UIStyles.Space2;
            GUI.Label(new Rect(x, y, width, DisplayHeight), "BUG SQUASH", UIStyles.Display);
            y += DisplayHeight;
            UIStyles.Label(new Rect(x, y, width, TitleHeight), "Sprint Survival", UIStyles.Title, GamePalette.Ink300);
            y += TitleHeight + UIStyles.Space3;
            GUI.Label(new Rect(x, y, width, ParagraphHeight),
                "Project Phoenix ships on Friday. Guide Dev through five phases and defeat the boss bug guarding each one.",
                UIStyles.Muted);
            y += ParagraphHeight + UIStyles.Space5;

            y = DrawMainButtons(x, y);
            y = DrawToggles(x, y, ToggleButtonWidth);
            GUI.Label(new Rect(x, y, width, CaptionHeight), "HIGH SCORE", UIStyles.Caption);
            y += CaptionHeight;
            UIStyles.Label(new Rect(x, y, width, ValueHeight), game.Score.HighScore.ToString(), UIStyles.Value, GamePalette.Amber400);

            if (wide) DrawInfoPanel(new Rect(canvas.x - InfoPanelWidth - UIStyles.Space6 * 2f, canvas.y * MenuTopAnchor, InfoPanelWidth, InfoPanelHeight));
        }

        private float DrawMainButtons(float x, float y)
        {
            string playText = game.Progress.CompletedCount > 0 ? "Continue" : "Play";
            var playRect = new Rect(x, y, MainButtonWidth, UIStyles.ButtonHeight);
            if (UIStyles.DrawButton(playRect, InputPrompts.Label(playText, InputPrompts.Confirm), primary: true)) game.OpenLevelSelect();

            float nextX = x + MainButtonWidth + UIStyles.Space3;
            if (game.Progress.CompletedCount > 0)
            {
                if (UIStyles.DrawButton(new Rect(nextX, y, SecondaryButtonWidth, UIStyles.ButtonHeight), "Reset"))
                {
                    game.ResetProgress();
                    GameFeedback.Play(SoundId.UiToggle);
                }
                nextX += SecondaryButtonWidth + UIStyles.Space2;
            }
            if (UIStyles.DrawButton(new Rect(nextX, y, SecondaryButtonWidth, UIStyles.ButtonHeight), "Quit")) game.QuitApplication();
            return y + UIStyles.ButtonHeight + UIStyles.Space3;
        }

        private float DrawToggles(float x, float y, float buttonWidth)
        {
            string sound = InputPrompts.Label(settings.SoundEnabled ? "Sound: On" : "Sound: Off", InputPrompts.ToggleSound);
            string vibration = InputPrompts.Label(settings.VibrationEnabled ? "Vibration: On" : "Vibration: Off", InputPrompts.ToggleVibration);

            if (UIStyles.DrawButton(new Rect(x, y, buttonWidth, UIStyles.ButtonHeight), sound)) ToggleSound();
            if (UIStyles.DrawButton(new Rect(x + buttonWidth + UIStyles.Space2, y, buttonWidth, UIStyles.ButtonHeight), vibration)) ToggleVibration();
            return y + UIStyles.ButtonHeight + UIStyles.Space5;
        }

        private void DrawInfoPanel(Rect panel)
        {
            UIStyles.DrawPanel(panel);
            Rect content = UIStyles.Inset(panel, UIStyles.Space4);
            float y = content.y;

            bool pad = InputReader.UsingGamepad;
            GUI.Label(new Rect(content.x, y, content.width, HeadingHeight), "How to play", UIStyles.Heading);
            y += HeadingHeight;
            GUI.Label(new Rect(content.x, y, content.width, CaptionHeight), pad ? "GAMEPAD" : "KEYBOARD & MOUSE", UIStyles.Caption);
            y += CaptionHeight + UIStyles.Space2;

            string[,] controls = pad ? GamepadControls : KeyboardControls;
            for (int i = 0; i < controls.GetLength(0); i++)
            {
                UIStyles.Label(new Rect(content.x, y, InfoKeyColumnWidth, InfoRowHeight), controls[i, 0], UIStyles.Caption, GamePalette.Amber200);
                GUI.Label(new Rect(content.x + InfoKeyColumnWidth, y - UIStyles.Space1, content.width - InfoKeyColumnWidth, InfoRowHeight), controls[i, 1], UIStyles.Body);
                y += InfoRowHeight;
            }

            y += UIStyles.Space3;
            GUI.Label(new Rect(content.x, y, content.width, CaptionHeight), "EACH LEVEL", UIStyles.Caption);
            y += CaptionHeight + UIStyles.Space1;
            GUI.Label(new Rect(content.x, y, content.width, InfoRowHeight * EachLevelRows), "Two bug waves, then a boss. Clear a level to unlock a new weapon; the threat level adapts to how well you play.", UIStyles.Body);
            y += InfoRowHeight * EachLevelRows + UIStyles.Space3;

            GUI.Label(new Rect(content.x, y, content.width, CaptionHeight), "FEATURES (GREEN DROPS)", UIStyles.Caption);
            y += CaptionHeight + UIStyles.Space1;
            UIStyles.Label(new Rect(content.x, y, content.width, InfoRowHeight), $"Circle: +{GameConstants.Pickups.HealAmount} HP", UIStyles.Body, GamePalette.Green400);
            y += InfoRowHeight;
            UIStyles.Label(new Rect(content.x, y, content.width, InfoRowHeight), $"Diamond: rapid fire for {GameConstants.Pickups.RapidFireSeconds:0}s", UIStyles.Body, GamePalette.Green200);
        }

        private void DrawPauseMenu(Vector2 canvas)
        {
            Rect panel = UIStyles.CenteredRect(canvas, PauseModalWidth, PauseModalHeight);
            UIStyles.DrawPanel(panel, GamePalette.Amber400);
            Rect content = UIStyles.Inset(panel, UIStyles.Space5);
            float y = content.y;

            LevelConfig level = game.CurrentLevel;
            GUI.Label(new Rect(content.x, y, content.width, CaptionHeight), $"LEVEL {level.Number} · {level.Name.ToUpperInvariant()}", UIStyles.Caption);
            y += CaptionHeight;
            GUI.Label(new Rect(content.x, y, content.width, TitleHeight), "Paused", UIStyles.Title);
            y += TitleHeight + UIStyles.Space4;

            if (StackedButton(content, ref y, InputPrompts.Label("Resume", InputPrompts.Pause), primary: true)) game.Resume();
            if (StackedButton(content, ref y, InputPrompts.Label("Restart level", InputPrompts.Restart))) game.RestartLevel();
            if (StackedButton(content, ref y, InputPrompts.Label("Sprint map", InputPrompts.Secondary))) game.OpenLevelSelect();
            DrawToggles(content.x, y, (content.width - UIStyles.Space2) * 0.5f);
        }

        private static bool StackedButton(Rect content, ref float y, string label, bool primary = false)
        {
            bool clicked = UIStyles.DrawButton(new Rect(content.x, y, content.width, UIStyles.ButtonHeight), label, primary);
            y += UIStyles.ButtonHeight + UIStyles.Space2;
            return clicked;
        }
    }
}
