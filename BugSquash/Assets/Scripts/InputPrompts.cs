namespace BugSquash
{
    /// <summary>
    /// Button names for on-screen hints. Shows keyboard keys, or Xbox / PlayStation buttons when the
    /// gamepad was used last, so every hint matches the device in the player's hands.
    /// </summary>
    public static class InputPrompts
    {
        private static bool Pad => InputReader.UsingGamepad;
        private static bool PlayStation => GamepadReader.Style == GamepadStyle.PlayStation;

        /// <summary>Primary action.</summary>
        public static string Confirm => Pad ? (PlayStation ? "Cross" : "A") : "Enter";

        /// <summary>Back / cancel.</summary>
        public static string Back => Pad ? (PlayStation ? "Circle" : "B") : "Esc";

        /// <summary>Pause / resume and dialogue skip.</summary>
        public static string Pause => Pad ? (PlayStation ? "Options" : "Menu") : "Esc";

        /// <summary>Secondary action (map / menu).</summary>
        public static string Secondary => Pad ? (PlayStation ? "Triangle" : "Y") : "M";

        /// <summary>Restart level.</summary>
        public static string Restart => Pad ? (PlayStation ? "Square" : "X") : "R";

        /// <summary>Toggle sound.</summary>
        public static string ToggleSound => Pad ? (PlayStation ? "L1" : "LB") : "N";

        /// <summary>Toggle vibration.</summary>
        public static string ToggleVibration => Pad ? (PlayStation ? "R1" : "RB") : "V";

        /// <summary>Previous weapon (during play).</summary>
        public static string PreviousWeapon => Pad ? (PlayStation ? "L1" : "LB") : "Q";

        /// <summary>Next weapon (during play).</summary>
        public static string NextWeapon => Pad ? (PlayStation ? "R1" : "RB") : "E";

        /// <summary>Advance dialogue.</summary>
        public static string Advance => Pad ? Confirm : "Space / Click";

        /// <summary>Formats a button label such as "Retry [Enter]".</summary>
        public static string Label(string text, string prompt) => $"{text}  [{prompt}]";
    }
}
