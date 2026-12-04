using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BugSquash
{
    /// <summary>
    /// Single point of access for input. Keyboard and mouse use the legacy <see cref="Input"/> class whenever
    /// "Active Input Handling" includes the old Input Manager, and fall back to the Input System package when
    /// the project is set to the new system only (the Unity 6 template default), because the legacy API throws
    /// in that configuration. Gamepads are read through <see cref="GamepadReader"/>. Actions are semantic
    /// (Confirm, Back, ...) so every screen supports keyboard, mouse and gamepad the same way.
    /// </summary>
    public static class InputReader
    {
        private static int deviceCheckFrame = -1;
        private static bool usingGamepad;
        private static Vector2 lastPointerPosition;

        /// <summary>Movement from WASD / arrow keys and the left stick, clamped to length 1.</summary>
        public static Vector2 Move => Vector2.ClampMagnitude(ReadRawMove() + GamepadReader.LeftStick, 1f);

        /// <summary>Right-stick aim direction with dead zone applied (zero when idle).</summary>
        public static Vector2 AimStick => GamepadReader.RightStick;

        /// <summary>Mouse position in screen pixels.</summary>
        public static Vector2 PointerScreenPosition
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.mousePosition;
#elif ENABLE_INPUT_SYSTEM
                return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
                return Vector2.zero;
#endif
            }
        }

        /// <summary>True while firing: left mouse / Space, right trigger, or the right stick pushed far (twin-stick).</summary>
        public static bool FireHeld =>
            KeyboardFireHeld || GamepadReader.TriggerHeld || AimStick.magnitude >= GameConstants.Gamepad.AimFireThreshold;

        /// <summary>Pause / resume: Esc or Start.</summary>
        public static bool PausePressed => Key(KeyCode.Escape) || GamepadReader.StartPressed;

        /// <summary>Back / cancel: Esc or B (Circle).</summary>
        public static bool BackPressed => Key(KeyCode.Escape) || GamepadReader.EastPressed;

        /// <summary>Skip a whole dialogue: Esc or Start.</summary>
        public static bool SkipPressed => PausePressed;

        /// <summary>Confirm the primary action: Enter or A (Cross). Space is excluded because it also fires.</summary>
        public static bool ConfirmPressed => Key(KeyCode.Return) || Key(KeyCode.KeypadEnter) || GamepadReader.SouthPressed;

        /// <summary>Advance dialogue: Confirm, Space or left click.</summary>
        public static bool AdvancePressed => ConfirmPressed || Key(KeyCode.Space) || PointerPressed;

        /// <summary>Secondary action (map / menu): M or Y (Triangle).</summary>
        public static bool SecondaryPressed => Key(KeyCode.M) || GamepadReader.NorthPressed;

        /// <summary>Restart the level: R or X (Square).</summary>
        public static bool RestartPressed => Key(KeyCode.R) || GamepadReader.WestPressed;

        /// <summary>Toggle sound: N or the left shoulder.</summary>
        public static bool ToggleSoundPressed => Key(KeyCode.N) || GamepadReader.LeftShoulderPressed;

        /// <summary>Toggle vibration: V or the right shoulder.</summary>
        public static bool ToggleVibrationPressed => Key(KeyCode.V) || GamepadReader.RightShoulderPressed;

        /// <summary>
        /// +1 / -1 on the frame the next / previous weapon is requested (E / Q, mouse wheel down / up, RB / LB), otherwise 0.
        /// Shoulder buttons only toggle sound and vibration on menus, so they are free for this during play.
        /// </summary>
        public static int WeaponCycle
        {
            get
            {
                int next = Key(KeyCode.E) || GamepadReader.RightShoulderPressed ? 1 : 0;
                int previous = Key(KeyCode.Q) || GamepadReader.LeftShoulderPressed ? 1 : 0;
                int buttons = next - previous;
                return buttons != 0 ? buttons : -System.Math.Sign(ScrollDelta);
            }
        }

        /// <summary>Zero-based weapon slot picked with the number keys 1-5 this frame, or -1.</summary>
        public static int WeaponSlotPressed
        {
            get
            {
                for (int i = 0; i < WeaponSlotKeys.Length; i++)
                {
                    if (Key(WeaponSlotKeys[i])) return i;
                }
                return -1;
            }
        }

        private static readonly KeyCode[] WeaponSlotKeys = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5 };

        private static float ScrollDelta
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.mouseScrollDelta.y;
#elif ENABLE_INPUT_SYSTEM
                return Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
#else
                return 0f;
#endif
            }
        }

        /// <summary>True on the frame the left mouse button is pressed.</summary>
        public static bool PointerPressed
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetMouseButtonDown(0);
#elif ENABLE_INPUT_SYSTEM
                return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
                return false;
#endif
            }
        }

        /// <summary>-1 / +1 on the frame left / right is pressed (A / D, arrows, d-pad, left stick), otherwise 0.</summary>
        public static int NavigateHorizontal
        {
            get
            {
                int keys = (Key(KeyCode.RightArrow) || Key(KeyCode.D) ? 1 : 0) - (Key(KeyCode.LeftArrow) || Key(KeyCode.A) ? 1 : 0);
                return keys != 0 ? keys : GamepadReader.NavigateHorizontal;
            }
        }

        /// <summary>True if the gamepad was used more recently than the keyboard and mouse (drives aiming and prompts).</summary>
        public static bool UsingGamepad
        {
            get
            {
                if (deviceCheckFrame == Time.frameCount) return usingGamepad;
                deviceCheckFrame = Time.frameCount;

                if (!GamepadReader.IsConnected && !GamepadReader.HadActivityThisFrame) usingGamepad = false;
                else if (GamepadReader.HadActivityThisFrame) usingGamepad = true;
                else if (KeyboardOrMouseActivity()) usingGamepad = false;
                return usingGamepad;
            }
        }

        private static bool KeyboardOrMouseActivity()
        {
            Vector2 pointer = PointerScreenPosition;
            bool moved = (pointer - lastPointerPosition).sqrMagnitude > GameConstants.Gamepad.MouseActivityPixels * GameConstants.Gamepad.MouseActivityPixels;
            lastPointerPosition = pointer;
            if (moved || PointerPressed) return true;
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.anyKeyDown;
#elif ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
#else
            return false;
#endif
        }

        private static bool KeyboardFireHeld
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
#elif ENABLE_INPUT_SYSTEM
                bool mouse = Mouse.current != null && Mouse.current.leftButton.isPressed;
                bool key = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
                return mouse || key;
#else
                return false;
#endif
            }
        }

        /// <summary>True on the frame <paramref name="key"/> is pressed.</summary>
        private static bool Key(KeyCode key)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(key);
#elif ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && ToInputSystemKey(keyboard, key).wasPressedThisFrame;
#else
            return false;
#endif
        }

#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
        private static UnityEngine.InputSystem.Controls.KeyControl ToInputSystemKey(Keyboard keyboard, KeyCode key)
        {
            switch (key)
            {
                case KeyCode.Escape: return keyboard.escapeKey;
                case KeyCode.Return: return keyboard.enterKey;
                case KeyCode.KeypadEnter: return keyboard.numpadEnterKey;
                case KeyCode.Space: return keyboard.spaceKey;
                case KeyCode.M: return keyboard.mKey;
                case KeyCode.R: return keyboard.rKey;
                case KeyCode.N: return keyboard.nKey;
                case KeyCode.V: return keyboard.vKey;
                case KeyCode.Q: return keyboard.qKey;
                case KeyCode.E: return keyboard.eKey;
                case KeyCode.Alpha1: return keyboard.digit1Key;
                case KeyCode.Alpha2: return keyboard.digit2Key;
                case KeyCode.Alpha3: return keyboard.digit3Key;
                case KeyCode.Alpha4: return keyboard.digit4Key;
                case KeyCode.Alpha5: return keyboard.digit5Key;
                case KeyCode.A: return keyboard.aKey;
                case KeyCode.D: return keyboard.dKey;
                case KeyCode.LeftArrow: return keyboard.leftArrowKey;
                case KeyCode.RightArrow: return keyboard.rightArrowKey;
                default: throw new System.ArgumentOutOfRangeException(nameof(key), key, "Key is not mapped for the Input System.");
            }
        }
#endif

        private static Vector2 ReadRawMove()
        {
#if ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
            // The legacy axes also read the joystick, which GamepadReader already adds.
            float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
            float y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
            return new Vector2(x, y);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#elif ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return Vector2.zero;
            float x = Axis(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed,
                           keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
            float y = Axis(keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed,
                           keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);
            return new Vector2(x, y);
#else
            return Vector2.zero;
#endif
        }

#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
        private static float Axis(bool positive, bool negative)
        {
            return (positive ? 1f : 0f) - (negative ? 1f : 0f);
        }
#endif
    }
}
