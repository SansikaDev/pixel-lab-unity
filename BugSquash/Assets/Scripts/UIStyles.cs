using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Shared IMGUI styles, type scale, spacing scale and drawing helpers.
    /// The UI is laid out against a 720px-high virtual canvas and scaled to the real screen.
    /// </summary>
    public static class UIStyles
    {
        /// <summary>Virtual canvas height that all UI coordinates are authored against.</summary>
        public const float ReferenceHeight = 720f;

        /// <summary>Spacing scale on a 4/8px grid.</summary>
        public const float Space1 = 4f;
        public const float Space2 = 8f;
        public const float Space3 = 16f;
        public const float Space4 = 24f;
        public const float Space5 = 32f;
        public const float Space6 = 48f;

        /// <summary>Standard control heights.</summary>
        public const float ButtonHeight = 44f;
        public const float BarHeight = 8f;
        public const float BorderWidth = 1f;
        public const float AccentWidth = 4f;

        // Type scale (px on the virtual canvas).
        private const int DisplaySize = 56;
        private const int TitleSize = 30;
        private const int HeadingSize = 20;
        private const int BodySize = 15;
        private const int CaptionSize = 11;
        private const int ValueSize = 22;
        private const int ButtonSize = 15;

        private static readonly string[] MonoFontCandidates = { "JetBrains Mono", "SF Mono", "Menlo", "Consolas", "DejaVu Sans Mono", "Courier New" };
        private static readonly string[] SansFontCandidates = { "Avenir Next", "Segoe UI", "Helvetica Neue", "Ubuntu", "DejaVu Sans", "Arial" };

        private static Texture2D initializedMarker;

        /// <summary>Large monospace title.</summary>
        public static GUIStyle Display { get; private set; }

        /// <summary>Screen/modal title.</summary>
        public static GUIStyle Title { get; private set; }

        /// <summary>Section heading.</summary>
        public static GUIStyle Heading { get; private set; }

        /// <summary>Paragraph text.</summary>
        public static GUIStyle Body { get; private set; }

        /// <summary>Secondary paragraph text.</summary>
        public static GUIStyle Muted { get; private set; }

        /// <summary>Small uppercase label.</summary>
        public static GUIStyle Caption { get; private set; }

        /// <summary>Prominent numeric value.</summary>
        public static GUIStyle Value { get; private set; }

        /// <summary>Secondary button.</summary>
        public static GUIStyle Button { get; private set; }

        /// <summary>Primary (amber) button.</summary>
        public static GUIStyle PrimaryButton { get; private set; }

        /// <summary>Builds styles on first use. Must be called from OnGUI.</summary>
        public static void EnsureInitialized()
        {
            if (initializedMarker != null) return;

            Font mono = LoadFont(MonoFontCandidates, BodySize);
            Font sans = LoadFont(SansFontCandidates, BodySize);

            Display = CreateLabel(mono, DisplaySize, FontStyle.Bold, GamePalette.Ink100);
            Title = CreateLabel(mono, TitleSize, FontStyle.Bold, GamePalette.Ink100);
            Heading = CreateLabel(sans, HeadingSize, FontStyle.Bold, GamePalette.Ink100);
            Body = CreateLabel(sans, BodySize, FontStyle.Normal, GamePalette.Ink100);
            Body.wordWrap = true;
            Muted = CreateLabel(sans, BodySize, FontStyle.Normal, GamePalette.Ink300);
            Muted.wordWrap = true;
            Caption = CreateLabel(mono, CaptionSize, FontStyle.Bold, GamePalette.Ink300);
            Value = CreateLabel(mono, ValueSize, FontStyle.Bold, GamePalette.Ink100);

            Button = CreateButton(sans, GamePalette.Ink600, GamePalette.Ink500, GamePalette.Ink700, GamePalette.Ink100);
            PrimaryButton = CreateButton(sans, GamePalette.Amber400, GamePalette.Amber200, GamePalette.Amber600, GamePalette.Ink900);

            initializedMarker = SpriteFactory.WhiteTexture;
        }

        /// <summary>Applies the UI scale matrix and returns the virtual canvas size.</summary>
        public static Vector2 BeginScaledGUI()
        {
            float scale = Mathf.Max(Screen.height / ReferenceHeight, Mathf.Epsilon);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            return new Vector2(Screen.width / scale, ReferenceHeight);
        }

        /// <summary>Fills a rectangle with a solid color.</summary>
        public static void DrawRect(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, SpriteFactory.WhiteTexture);
            GUI.color = previous;
        }

        /// <summary>Draws a panel with a 1px border and an optional colored left accent.</summary>
        public static void DrawPanel(Rect rect, Color? accent = null)
        {
            DrawRect(rect, GamePalette.Ink500);
            DrawRect(Inset(rect, BorderWidth), GamePalette.Ink700);
            if (accent.HasValue) DrawRect(new Rect(rect.x, rect.y, AccentWidth, rect.height), accent.Value);
        }

        /// <summary>Draws a horizontal progress bar filled to <paramref name="fraction"/>.</summary>
        public static void DrawBar(Rect rect, float fraction, Color fill)
        {
            DrawRect(rect, GamePalette.Ink900);
            float width = rect.width * Mathf.Clamp01(fraction);
            if (width > 0f) DrawRect(new Rect(rect.x, rect.y, width, rect.height), fill);
        }

        /// <summary>Draws a label, optionally overriding the style's text color and alignment for this call only.</summary>
        public static void Label(Rect rect, string text, GUIStyle style, Color? color = null, TextAnchor? alignment = null)
        {
            Color previousColor = style.normal.textColor;
            TextAnchor previousAlignment = style.alignment;
            if (color.HasValue) style.normal.textColor = color.Value;
            if (alignment.HasValue) style.alignment = alignment.Value;

            GUI.Label(rect, text, style);

            style.normal.textColor = previousColor;
            style.alignment = previousAlignment;
        }

        /// <summary>Draws a button and returns true when clicked.</summary>
        public static bool DrawButton(Rect rect, string label, bool primary = false)
        {
            return GUI.Button(rect, label, primary ? PrimaryButton : Button);
        }

        /// <summary>A rectangle of the given size centered on the canvas (width clamped to fit).</summary>
        public static Rect CenteredRect(Vector2 canvas, float width, float height)
        {
            float clampedWidth = Mathf.Min(width, canvas.x - 2f * Space3);
            return new Rect((canvas.x - clampedWidth) * 0.5f, (canvas.y - height) * 0.5f, clampedWidth, height);
        }

        /// <summary>Converts a world position to virtual-canvas coordinates (see <see cref="BeginScaledGUI"/>).</summary>
        public static Vector2 WorldToCanvas(Camera viewCamera, Vector3 world)
        {
            float scale = Mathf.Max(Screen.height / ReferenceHeight, Mathf.Epsilon);
            Vector3 screen = viewCamera.WorldToScreenPoint(world);
            return new Vector2(screen.x / scale, (Screen.height - screen.y) / scale);
        }

        /// <summary>Draws a tinted texture (e.g. a circle) in a rectangle.</summary>
        public static void DrawTinted(Rect rect, Texture texture, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, texture);
            GUI.color = previous;
        }

        /// <summary>Shrinks a rectangle by <paramref name="amount"/> on every side.</summary>
        public static Rect Inset(Rect rect, float amount)
        {
            return new Rect(rect.x + amount, rect.y + amount, rect.width - 2f * amount, rect.height - 2f * amount);
        }

        private static GUIStyle CreateLabel(Font font, int size, FontStyle fontStyle, Color color)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                font = font,
                fontSize = size,
                fontStyle = fontStyle,
                wordWrap = false,
                richText = false,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            style.normal.textColor = color;
            return style;
        }

        private static GUIStyle CreateButton(Font font, Color normal, Color hover, Color pressed, Color text)
        {
            var style = new GUIStyle
            {
                font = font,
                fontSize = ButtonSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset((int)Space3, (int)Space3, (int)Space2, (int)Space2)
            };
            SetState(style.normal, normal, text);
            SetState(style.hover, hover, text);
            SetState(style.focused, hover, text);
            SetState(style.active, pressed, text);
            return style;
        }

        private static void SetState(GUIStyleState state, Color background, Color text)
        {
            state.background = SpriteFactory.CreateSolidTexture(background);
            state.textColor = text;
        }

        private static Font LoadFont(string[] candidates, int size)
        {
            string[] installed = Font.GetOSInstalledFontNames();
            if (installed == null) return null;

            foreach (string candidate in candidates)
            {
                if (System.Array.IndexOf(installed, candidate) >= 0)
                {
                    return Font.CreateDynamicFontFromOSFont(candidate, size);
                }
            }
            return null;
        }
    }
}
