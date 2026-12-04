using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// In-level heads-up display: HP, score, high score, level and wave info, bugs remaining,
    /// rapid-fire timer, boss health bar and the between-wave banner.
    /// </summary>
    public sealed class UIHud : MonoBehaviour
    {
        private const int GuiDepth = 1;
        private const float StatusPanelWidth = 280f;
        private const float StatusPanelHeight = 132f;
        private const float WavePanelWidth = 260f;
        private const float WavePanelHeight = 152f;
        private const float WeaponSlotMaxWidth = 128f;
        private const float WeaponSlotHeight = 52f;
        private const float WeaponHintHeight = 20f;
        private const float WeaponSwatchSize = 10f;
        private const float ToastWidth = 560f;
        private const float ToastHeight = 48f;
        private const float RapidFireRowHeight = 36f;
        private const float BannerWidth = 620f;
        private const float BannerHeight = 112f;
        private const float BannerVerticalAnchor = 0.28f;
        private const float BossBarWidth = 440f;
        private const float BossBarHeight = 72f;
        private const float CaptionHeight = 16f;
        private const float ValueHeight = 28f;
        private const float TitleHeight = 40f;
        private const float HealthyThreshold = 0.5f;
        private const float WarningThreshold = 0.25f;

        private GameManager game;
        private string toastMessage;
        private Color toastAccent;
        private float toastHideTime;

        /// <summary>Injects the game manager to read state from.</summary>
        public void Initialize(GameManager gameManager)
        {
            game = gameManager;
            game.Director.DifficultyTierChanged += HandleTierChanged;
        }

        private void OnDestroy()
        {
            if (game != null && game.Director != null) game.Director.DifficultyTierChanged -= HandleTierChanged;
        }

        private LevelDirector Director => game.Director;

        private void HandleTierChanged(DifficultyTier previous, DifficultyTier next)
        {
            toastMessage = DifficultyPresentation.ChangeMessage(previous, next);
            toastAccent = DifficultyPresentation.ColorFor(next);
            toastHideTime = Time.unscaledTime + GameConstants.Difficulty.ToastSeconds;
            GameFeedback.Play(next > previous ? SoundId.ThreatUp : SoundId.ThreatDown);
        }

        private void OnGUI()
        {
            if (game == null || Director.Level == null || !IsLevelState(game.State)) return;

            GUI.depth = GuiDepth;
            UIStyles.EnsureInitialized();
            Vector2 canvas = UIStyles.BeginScaledGUI();

            DrawStatusPanel();
            DrawLevelPanel(canvas.x);
            if (Director.Phase == LevelPhase.BossFight && Director.Boss != null) DrawBossBar(canvas.x);
            if (Director.IsBannerVisible && game.State == GameState.Playing) DrawBanner(canvas);
            if (Director.PlayerShooting != null) DrawWeaponBar(canvas);
            DrawToast(canvas.x);
        }

        private static bool IsLevelState(GameState state)
        {
            return state == GameState.Playing || state == GameState.Paused || state == GameState.Dialogue;
        }

        private void DrawStatusPanel()
        {
            bool rapid = Director.PlayerShooting != null && Director.PlayerShooting.HasRapidFire;
            float height = StatusPanelHeight + (rapid ? RapidFireRowHeight : 0f);
            var panel = new Rect(UIStyles.Space3, UIStyles.Space3, StatusPanelWidth, height);
            UIStyles.DrawPanel(panel);

            Rect content = UIStyles.Inset(panel, UIStyles.Space3);
            float y = content.y;

            Health health = Director.PlayerHealth != null ? Director.PlayerHealth.Model : null;
            int current = health?.Current ?? 0;
            int max = health?.Max ?? GameConstants.Player.MaxHealth;
            float fraction = health?.Fraction ?? 0f;

            var labelRow = new Rect(content.x, y, content.width, CaptionHeight);
            GUI.Label(labelRow, "HP", UIStyles.Caption);
            UIStyles.Label(labelRow, $"{current} / {max}", UIStyles.Caption, alignment: TextAnchor.UpperRight);
            y += CaptionHeight + UIStyles.Space1;
            UIStyles.DrawBar(new Rect(content.x, y, content.width, UIStyles.BarHeight), fraction, HealthColor(fraction));
            y += UIStyles.BarHeight + UIStyles.Space3;

            float half = content.width * 0.5f;
            GUI.Label(new Rect(content.x, y, half, CaptionHeight), "SCORE", UIStyles.Caption);
            GUI.Label(new Rect(content.x + half, y, half, CaptionHeight), "BEST", UIStyles.Caption);
            y += CaptionHeight;
            GUI.Label(new Rect(content.x, y, half, ValueHeight), game.Score.Score.ToString(), UIStyles.Value);
            GUI.Label(new Rect(content.x + half, y, half, ValueHeight), game.Score.HighScore.ToString(), UIStyles.Value);
            y += ValueHeight + UIStyles.Space2;

            if (rapid) DrawRapidFireRow(new Rect(content.x, y, content.width, RapidFireRowHeight));
        }

        private void DrawRapidFireRow(Rect row)
        {
            float remaining = Director.PlayerShooting.RapidFireRemaining;
            var labelRect = new Rect(row.x, row.y, row.width, CaptionHeight);
            UIStyles.Label(labelRect, "RAPID FIRE", UIStyles.Caption, GamePalette.Green400);
            UIStyles.Label(labelRect, $"{remaining:0.0}s", UIStyles.Caption, GamePalette.Green400, TextAnchor.UpperRight);
            UIStyles.DrawBar(new Rect(row.x, row.y + CaptionHeight + UIStyles.Space1, row.width, UIStyles.BarHeight * 0.5f),
                remaining / GameConstants.Pickups.RapidFireSeconds, GamePalette.Green400);
        }

        private void DrawLevelPanel(float canvasWidth)
        {
            var panel = new Rect(canvasWidth - WavePanelWidth - UIStyles.Space3, UIStyles.Space3, WavePanelWidth, WavePanelHeight);
            UIStyles.DrawPanel(panel, GamePalette.Amber400);

            Rect content = UIStyles.Inset(panel, UIStyles.Space3);
            float y = content.y;
            LevelConfig level = Director.Level;
            WaveProgression waves = Director.Waves;
            bool bossPhase = Director.Phase == LevelPhase.BossIntro || Director.Phase == LevelPhase.BossFight || Director.Phase == LevelPhase.Cleared;

            string stage = bossPhase ? "BOSS" : $"WAVE {waves.CurrentWaveNumber}/{waves.TotalWaves}";
            GUI.Label(new Rect(content.x, y, content.width, CaptionHeight), $"LEVEL {level.Number} · {stage}", UIStyles.Caption);
            y += CaptionHeight;
            string heading = bossPhase ? level.Boss.Name : waves.CurrentWave?.Name;
            GUI.Label(new Rect(content.x, y, content.width, ValueHeight), heading, UIStyles.Heading);
            y += ValueHeight + UIStyles.Space1;

            DrawThreatRow(content);
            if (bossPhase) return;
            GUI.Label(new Rect(content.x, y, content.width, CaptionHeight), "BUGS REMAINING", UIStyles.Caption);
            UIStyles.Label(new Rect(content.x, y - UIStyles.Space1, content.width, ValueHeight), waves.EnemiesRemaining.ToString(),
                UIStyles.Value, alignment: TextAnchor.UpperRight);
        }

        private void DrawThreatRow(Rect content)
        {
            AdaptiveDifficulty difficulty = Director.Difficulty;
            DifficultyTier tier = difficulty.Tier;
            Color color = DifficultyPresentation.ColorFor(tier);
            float barHeight = UIStyles.BarHeight * 0.5f;
            float y = content.yMax - barHeight - UIStyles.Space1 - CaptionHeight;

            var labelRow = new Rect(content.x, y, content.width, CaptionHeight);
            GUI.Label(labelRow, "LEVEL THREAT", UIStyles.Caption);
            UIStyles.Label(labelRow, DifficultyPresentation.NameFor(tier).ToUpperInvariant(), UIStyles.Caption, color, TextAnchor.UpperRight);
            UIStyles.DrawBar(new Rect(content.x, y + CaptionHeight + UIStyles.Space1, content.width, barHeight), difficulty.Rating, color);
        }

        private void DrawWeaponBar(Vector2 canvas)
        {
            WeaponLoadout loadout = Director.PlayerShooting.Loadout;
            int count = WeaponCatalog.All.Count;
            float gap = UIStyles.Space2;
            float slotWidth = Mathf.Min(WeaponSlotMaxWidth, (canvas.x - 2f * UIStyles.Space3 - gap * (count - 1)) / count);
            float totalWidth = slotWidth * count + gap * (count - 1);
            float x = (canvas.x - totalWidth) * 0.5f;
            float y = canvas.y - UIStyles.Space3 - WeaponSlotHeight;

            DrawWeaponHint(new Rect(x, y - WeaponHintHeight - UIStyles.Space1, totalWidth, WeaponHintHeight), loadout);
            for (int i = 0; i < count; i++)
            {
                DrawWeaponSlot(new Rect(x + i * (slotWidth + gap), y, slotWidth, WeaponSlotHeight), i, loadout);
            }
        }

        private static void DrawWeaponHint(Rect row, WeaponLoadout loadout)
        {
            WeaponDefinition current = loadout.Current;
            UIStyles.Label(row, $"{current.Name.ToUpperInvariant()} · {current.Tagline}", UIStyles.Caption, WeaponPresentation.ColorFor(current.Type));
            if (loadout.UnlockedCount <= 1) return;

            string keys = InputReader.UsingGamepad
                ? $"{InputPrompts.PreviousWeapon} / {InputPrompts.NextWeapon} to switch"
                : $"{InputPrompts.PreviousWeapon} / {InputPrompts.NextWeapon} · 1-{loadout.UnlockedCount} · wheel";
            UIStyles.Label(row, keys, UIStyles.Caption, alignment: TextAnchor.UpperRight);
        }

        private static void DrawWeaponSlot(Rect slot, int index, WeaponLoadout loadout)
        {
            WeaponDefinition weapon = WeaponCatalog.All[index];
            bool unlocked = loadout.IsUnlocked(index);
            bool selected = index == loadout.CurrentIndex;
            Color color = WeaponPresentation.ColorFor(weapon.Type);

            UIStyles.DrawPanel(slot, selected ? color : (Color?)null);
            Rect content = UIStyles.Inset(slot, UIStyles.Space2);
            content.xMin += UIStyles.Space1;

            var keyRow = new Rect(content.x, content.y, content.width, CaptionHeight);
            UIStyles.Label(keyRow, (index + 1).ToString(), UIStyles.Caption, selected ? GamePalette.Ink100 : (Color?)null);
            if (unlocked) UIStyles.DrawRect(new Rect(content.xMax - WeaponSwatchSize, content.y + UIStyles.Space1, WeaponSwatchSize, WeaponSwatchSize), color);

            var nameRow = new Rect(content.x, content.y + CaptionHeight, content.width, CaptionHeight + UIStyles.Space1);
            if (unlocked) UIStyles.Label(nameRow, weapon.Name, UIStyles.Body, selected ? color : GamePalette.Ink300);
            else UIStyles.Label(nameRow, $"Clear level {index}", UIStyles.Caption, GamePalette.Ink300);
        }

        private void DrawToast(float canvasWidth)
        {
            if (string.IsNullOrEmpty(toastMessage) || Time.unscaledTime >= toastHideTime) return;

            float y = UIStyles.Space3 + BossBarHeight + UIStyles.Space2;
            var panel = new Rect((canvasWidth - ToastWidth) * 0.5f, y, ToastWidth, ToastHeight);
            UIStyles.DrawPanel(panel, toastAccent);
            UIStyles.Label(UIStyles.Inset(panel, UIStyles.Space3), toastMessage, UIStyles.Body, GamePalette.Ink100, TextAnchor.MiddleCenter);
        }

        private void DrawBossBar(float canvasWidth)
        {
            Boss boss = Director.Boss;
            float width = Mathf.Min(BossBarWidth, canvasWidth - 2f * (StatusPanelWidth + UIStyles.Space4));
            var panel = new Rect((canvasWidth - width) * 0.5f, UIStyles.Space3, width, BossBarHeight);
            Color accent = boss.IsEnraged ? GamePalette.Orange500 : GamePalette.Red500;
            UIStyles.DrawPanel(panel, accent);

            Rect content = UIStyles.Inset(panel, UIStyles.Space3);
            var labelRow = new Rect(content.x, content.y, content.width, CaptionHeight);
            UIStyles.Label(labelRow, $"{boss.Definition.Name.ToUpperInvariant()} · {boss.Definition.Epithet.ToUpperInvariant()}", UIStyles.Caption, GamePalette.Ink100);
            int bonusAttacks = boss.Definition.Attacks.Count - Director.Level.Boss.Attacks.Count;
            if (boss.IsEnraged) UIStyles.Label(labelRow, "ENRAGED", UIStyles.Caption, GamePalette.Orange500, TextAnchor.UpperRight);
            else if (bonusAttacks > 0) UIStyles.Label(labelRow, $"ADAPTED +{bonusAttacks}", UIStyles.Caption, GamePalette.Amber400, TextAnchor.UpperRight);

            float fraction = boss.Health != null ? boss.Health.Fraction : 0f;
            UIStyles.DrawBar(new Rect(content.x, content.y + CaptionHeight + UIStyles.Space2, content.width, UIStyles.BarHeight * 1.5f), fraction, accent);
        }

        private void DrawBanner(Vector2 canvas)
        {
            var panel = new Rect((canvas.x - BannerWidth) * 0.5f, canvas.y * BannerVerticalAnchor, BannerWidth, BannerHeight);
            UIStyles.DrawPanel(panel, GamePalette.Amber400);

            Rect content = UIStyles.Inset(panel, UIStyles.Space4);
            WaveConfig wave = Director.Waves.CurrentWave;
            if (wave == null) return;

            GUI.Label(new Rect(content.x, content.y, content.width, CaptionHeight), $"{wave.TotalEnemies} BUGS INCOMING", UIStyles.Caption);
            GUI.Label(new Rect(content.x, content.y + CaptionHeight, content.width, TitleHeight), $"Wave {Director.Waves.CurrentWaveNumber}: {wave.Name}", UIStyles.Title);
            UIStyles.DrawBar(new Rect(content.x, content.yMax - UIStyles.Space1, content.width, UIStyles.Space1), Director.BannerProgress, GamePalette.Amber400);
        }

        private static Color HealthColor(float fraction)
        {
            if (fraction > HealthyThreshold) return GamePalette.Green400;
            if (fraction > WarningThreshold) return GamePalette.Amber400;
            return GamePalette.Red500;
        }
    }
}
