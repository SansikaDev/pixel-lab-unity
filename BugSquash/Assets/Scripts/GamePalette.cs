using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Named color system shared by world sprites and the IMGUI layer.
    /// Neutrals form a dark "ink" ramp; accents are amber (brand), blue (player),
    /// red (bugs) and green (features).
    /// </summary>
    public static class GamePalette
    {
        // Neutral ramp, darkest to lightest.
        public static readonly Color Ink900 = Hex(0x0B0E13);
        public static readonly Color Ink800 = Hex(0x11161D);
        public static readonly Color Ink700 = Hex(0x171D26);
        public static readonly Color Ink600 = Hex(0x222A36);
        public static readonly Color Ink500 = Hex(0x323C4B);
        public static readonly Color Ink300 = Hex(0x8A96A8);
        public static readonly Color Ink100 = Hex(0xE7ECF3);

        // Brand amber ramp.
        public static readonly Color Amber600 = Hex(0xC98A1E);
        public static readonly Color Amber400 = Hex(0xF2B84B);
        public static readonly Color Amber200 = Hex(0xF8DA9E);

        // Player blue ramp.
        public static readonly Color Blue600 = Hex(0x2F6FD6);
        public static readonly Color Blue400 = Hex(0x4C9AFF);
        public static readonly Color Blue200 = Hex(0xA9CCFF);

        // Bug red ramp.
        public static readonly Color Red700 = Hex(0xA8323A);
        public static readonly Color Red500 = Hex(0xF25F5C);
        public static readonly Color Red300 = Hex(0xFF9A8F);

        // Feature green ramp.
        public static readonly Color Green600 = Hex(0x1FA971);
        public static readonly Color Green400 = Hex(0x3DDC97);
        public static readonly Color Green200 = Hex(0xA6F0CD);

        // Boss accent ramps.
        public static readonly Color Violet600 = Hex(0x6B4FD8);
        public static readonly Color Violet300 = Hex(0xB9A8FF);
        public static readonly Color Orange500 = Hex(0xF07F3C);

        /// <summary>Overlay used behind modal menus.</summary>
        public static readonly Color Scrim = new Color(0.03f, 0.04f, 0.06f, 0.78f);

        private static Color Hex(int rgb)
        {
            const float channelMax = 255f;
            return new Color(((rgb >> 16) & 0xFF) / channelMax, ((rgb >> 8) & 0xFF) / channelMax, (rgb & 0xFF) / channelMax, 1f);
        }
    }
}
