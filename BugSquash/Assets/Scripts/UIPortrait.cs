using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Draws animated (blinking) IMGUI portraits for dialogue speakers using runtime shapes,
    /// matching the in-world character designs.
    /// </summary>
    public static class UIPortrait
    {
        private const float BlinkPeriodSeconds = 3.2f;
        private const float BlinkClosedFraction = 0.06f;
        private const float BodyInset = 0.16f;
        private const float EyeSize = 0.2f;
        private const float EyeSpacing = 0.17f;
        private const float EyeHeight = 0.38f;
        private const float PupilSize = 0.5f;
        private const float ClosedEyeHeight = 0.15f;
        private const string NarratorPrompt = ">_";

        /// <summary>Draws the portrait for <paramref name="speaker"/>; <paramref name="boss"/> is used for boss lines.</summary>
        public static void Draw(Rect rect, Speaker speaker, BossDefinition boss)
        {
            UIStyles.DrawPanel(rect);
            Rect inner = UIStyles.Inset(rect, rect.width * BodyInset);

            switch (speaker)
            {
                case Speaker.Hero: DrawHero(inner); break;
                case Speaker.Boss: DrawBoss(inner, boss); break;
                default: DrawNarrator(inner); break;
            }
        }

        /// <summary>Name shown above a line for <paramref name="speaker"/>.</summary>
        public static string NameFor(Speaker speaker, BossDefinition boss)
        {
            switch (speaker)
            {
                case Speaker.Hero: return "Dev";
                case Speaker.Boss: return boss != null ? boss.Name : "???";
                default: return "Narrator";
            }
        }

        /// <summary>Accent color used for a speaker's name and panel.</summary>
        public static Color ColorFor(Speaker speaker, BossDefinition boss)
        {
            switch (speaker)
            {
                case Speaker.Hero: return GamePalette.Blue400;
                case Speaker.Boss: return boss != null ? BossVisuals.ColorFor(boss.Appearance) : GamePalette.Red500;
                default: return GamePalette.Amber400;
            }
        }

        private static void DrawHero(Rect body)
        {
            UIStyles.DrawRect(body, GamePalette.Blue400);
            UIStyles.DrawRect(new Rect(body.x - body.width * 0.04f, body.y, body.width * 1.08f, body.height * 0.13f), GamePalette.Blue600);
            DrawEyes(body, angry: false);
        }

        private static void DrawBoss(Rect body, BossDefinition boss)
        {
            BossAppearance appearance = boss != null ? boss.Appearance : BossAppearance.ScopeCreep;
            Texture circle = SpriteFactory.Circle.texture;

            switch (appearance)
            {
                case BossAppearance.ScopeCreep:
                    UIStyles.DrawTinted(body, circle, GamePalette.Orange500);
                    break;
                case BossAppearance.NullPointer:
                    UIStyles.DrawTinted(UIStyles.Inset(body, -body.width * 0.05f), circle, GamePalette.Red500);
                    UIStyles.DrawTinted(body, circle, GamePalette.Ink600);
                    break;
                case BossAppearance.MergeConflict:
                    float half = body.width * 0.5f;
                    UIStyles.DrawRect(new Rect(body.x, body.y, half, body.height), GamePalette.Blue400);
                    UIStyles.DrawRect(new Rect(body.x + half, body.y, half, body.height), GamePalette.Red500);
                    break;
                case BossAppearance.FlakyTest:
                    bool green = Mathf.Repeat(Time.unscaledTime * GameConstants.Animation.FlickerHz, 1f) < 0.5f;
                    UIStyles.DrawRect(body, green ? GamePalette.Green600 : GamePalette.Red500);
                    break;
                default:
                    UIStyles.DrawRect(body, BossVisuals.ColorFor(appearance));
                    break;
            }
            DrawEyes(body, angry: true);
        }

        private static void DrawNarrator(Rect body)
        {
            UIStyles.DrawRect(body, GamePalette.Ink900);
            bool cursorOn = Mathf.Repeat(Time.unscaledTime, 1f) < 0.5f;
            UIStyles.Label(body, cursorOn ? NarratorPrompt : ">", UIStyles.Title, GamePalette.Amber400, TextAnchor.MiddleCenter);
        }

        private static void DrawEyes(Rect body, bool angry)
        {
            bool blinking = Mathf.Repeat(Time.unscaledTime, BlinkPeriodSeconds) < BlinkPeriodSeconds * BlinkClosedFraction;
            float size = body.width * EyeSize;
            float centerY = body.y + body.height * EyeHeight;
            Texture circle = SpriteFactory.Circle.texture;

            foreach (float side in new[] { -1f, 1f })
            {
                float centerX = body.center.x + side * body.width * EyeSpacing;
                var eye = new Rect(centerX - size * 0.5f, centerY - size * 0.5f, size, size);
                if (blinking)
                {
                    UIStyles.DrawRect(new Rect(eye.x, eye.center.y, eye.width, eye.height * ClosedEyeHeight), GamePalette.Ink900);
                    continue;
                }

                UIStyles.DrawTinted(eye, circle, Color.white);
                float pupil = size * PupilSize;
                UIStyles.DrawTinted(new Rect(eye.center.x - pupil * 0.5f, eye.center.y - pupil * 0.5f, pupil, pupil), circle, GamePalette.Ink900);
                if (angry) UIStyles.DrawRect(new Rect(eye.x, eye.y - size * 0.25f, eye.width, size * 0.22f), GamePalette.Ink900);
            }
        }
    }
}
