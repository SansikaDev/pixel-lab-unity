using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
#endif

namespace BugSquash
{
    /// <summary>Which face-button names to show in prompts.</summary>
    public enum GamepadStyle
    {
        Xbox,
        PlayStation
    }

    /// <summary>
    /// Reads the current gamepad. Uses the Input System package whenever it is enabled. Rumble goes through
    /// <see cref="MacNativeHaptics"/> on macOS and the Input System elsewhere. With only the legacy Input Manager,
    /// buttons fall back to <c>JoystickButtonN</c> key codes (layouts vary by platform) and the sticks and
    /// triggers are unavailable.
    /// </summary>
    internal static class GamepadReader
    {
        /// <summary>True if a gamepad is connected.</summary>
        public static bool IsConnected
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Gamepad.current != null;
#else
                return false;
#endif
            }
        }

        /// <summary>Button naming for prompts.</summary>
        public static GamepadStyle Style
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Gamepad.current is DualShockGamepad ? GamepadStyle.PlayStation : GamepadStyle.Xbox;
#else
                return GamepadStyle.Xbox;
#endif
            }
        }

        /// <summary>Left stick with a radial dead zone (legacy: zero; the Horizontal/Vertical axes already include it).</summary>
        public static Vector2 LeftStick
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Gamepad.current != null ? ApplyDeadzone(Gamepad.current.leftStick.ReadValue(), GameConstants.Gamepad.MoveDeadzone) : Vector2.zero;
#else
                return Vector2.zero;
#endif
            }
        }

        /// <summary>Right stick with a radial aim dead zone.</summary>
        public static Vector2 RightStick
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Gamepad.current != null ? ApplyDeadzone(Gamepad.current.rightStick.ReadValue(), GameConstants.Gamepad.AimDeadzone) : Vector2.zero;
#else
                return Vector2.zero;
#endif
            }
        }

        /// <summary>True while the right trigger is held.</summary>
        public static bool TriggerHeld
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Gamepad.current != null && Gamepad.current.rightTrigger.ReadValue() > GameConstants.Gamepad.TriggerPressPoint;
#elif ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetKey(KeyCode.JoystickButton5);
#else
                return false;
#endif
            }
        }

        /// <summary>Bottom face button (A / Cross) pressed this frame.</summary>
        public static bool SouthPressed => Pressed(Button.South);

        /// <summary>Right face button (B / Circle) pressed this frame.</summary>
        public static bool EastPressed => Pressed(Button.East);

        /// <summary>Left face button (X / Square) pressed this frame.</summary>
        public static bool WestPressed => Pressed(Button.West);

        /// <summary>Top face button (Y / Triangle) pressed this frame.</summary>
        public static bool NorthPressed => Pressed(Button.North);

        /// <summary>Start / Menu / Options pressed this frame.</summary>
        public static bool StartPressed => Pressed(Button.Start);

        /// <summary>Left shoulder pressed this frame.</summary>
        public static bool LeftShoulderPressed => Pressed(Button.LeftShoulder);

        /// <summary>Right shoulder pressed this frame.</summary>
        public static bool RightShoulderPressed => Pressed(Button.RightShoulder);

        /// <summary>-1 / +1 on the frame the d-pad or left stick is pushed left / right.</summary>
        public static int NavigateHorizontal
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Gamepad pad = Gamepad.current;
                if (pad == null) return 0;
                bool left = pad.dpad.left.wasPressedThisFrame || pad.leftStick.left.wasPressedThisFrame;
                bool right = pad.dpad.right.wasPressedThisFrame || pad.leftStick.right.wasPressedThisFrame;
                return (right ? 1 : 0) - (left ? 1 : 0);
#else
                return 0;
#endif
            }
        }

        /// <summary>True if any button was pressed or a stick/trigger was pushed this frame.</summary>
        public static bool HadActivityThisFrame
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Gamepad pad = Gamepad.current;
                if (pad == null) return false;
                float threshold = GameConstants.Gamepad.ActivityThreshold;
                if (pad.leftStick.ReadValue().magnitude > threshold || pad.rightStick.ReadValue().magnitude > threshold) return true;
                if (pad.rightTrigger.ReadValue() > threshold || pad.leftTrigger.ReadValue() > threshold) return true;
                foreach (InputControl control in pad.allControls)
                {
                    if (control is UnityEngine.InputSystem.Controls.ButtonControl button && button.wasPressedThisFrame) return true;
                }
                return false;
#elif ENABLE_LEGACY_INPUT_MANAGER
                for (KeyCode key = KeyCode.JoystickButton0; key <= KeyCode.JoystickButton19; key++)
                {
                    if (Input.GetKeyDown(key)) return true;
                }
                return false;
#else
                return false;
#endif
            }
        }

        /// <summary>
        /// Sets rumble motor speeds (0..1). On macOS the native plugin is tried first, because the Input System
        /// can't rumble Xbox controllers there. No effect without a rumble-capable pad.
        /// </summary>
        public static void SetMotorSpeeds(float lowFrequency, float highFrequency)
        {
            if (MacNativeHaptics.TrySetMotorSpeeds(lowFrequency, highFrequency)) return;
#if ENABLE_INPUT_SYSTEM
            Gamepad.current?.SetMotorSpeeds(lowFrequency, highFrequency);
#endif
            // TODO: the legacy Input Manager has no rumble API; on Windows/Linux vibration needs the Input System package.
        }

        /// <summary>Stops all rumble on every connected gamepad.</summary>
        public static void StopRumble()
        {
            MacNativeHaptics.Stop();
#if ENABLE_INPUT_SYSTEM
            foreach (Gamepad pad in Gamepad.all) pad.ResetHaptics();
#endif
        }

        private enum Button
        {
            South,
            East,
            West,
            North,
            Start,
            LeftShoulder,
            RightShoulder
        }

        private static bool Pressed(Button button)
        {
#if ENABLE_INPUT_SYSTEM
            Gamepad pad = Gamepad.current;
            if (pad == null) return false;
            switch (button)
            {
                case Button.South: return pad.buttonSouth.wasPressedThisFrame;
                case Button.East: return pad.buttonEast.wasPressedThisFrame;
                case Button.West: return pad.buttonWest.wasPressedThisFrame;
                case Button.North: return pad.buttonNorth.wasPressedThisFrame;
                case Button.Start: return pad.startButton.wasPressedThisFrame;
                case Button.LeftShoulder: return pad.leftShoulder.wasPressedThisFrame;
                default: return pad.rightShoulder.wasPressedThisFrame;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(LegacyKey(button));
#else
            return false;
#endif
        }

#if !ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
        /// <summary>Xbox-style mapping used by the legacy Input Manager on Windows; other platforms may differ.</summary>
        private static KeyCode LegacyKey(Button button)
        {
            switch (button)
            {
                case Button.South: return KeyCode.JoystickButton0;
                case Button.East: return KeyCode.JoystickButton1;
                case Button.West: return KeyCode.JoystickButton2;
                case Button.North: return KeyCode.JoystickButton3;
                case Button.LeftShoulder: return KeyCode.JoystickButton4;
                case Button.RightShoulder: return KeyCode.JoystickButton5;
                default: return KeyCode.JoystickButton7;
            }
        }
#endif

        private static Vector2 ApplyDeadzone(Vector2 value, float deadzone)
        {
            float magnitude = value.magnitude;
            if (magnitude <= deadzone) return Vector2.zero;
            float scaled = Mathf.Clamp01((magnitude - deadzone) / (1f - deadzone));
            return value / magnitude * scaled;
        }
    }
}
