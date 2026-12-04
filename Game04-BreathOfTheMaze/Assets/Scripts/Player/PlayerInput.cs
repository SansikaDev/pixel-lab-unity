using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Keyboard and Xbox / generic gamepad reads for both Input System and legacy Input Manager.
public static class PlayerInput
{
    const float StickDeadzone = 0.35f;

    public static Vector2 Move()
    {
#if ENABLE_INPUT_SYSTEM
        float x = 0f;
        float y = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null)
        {
            Vector2 stick = pad.leftStick.ReadValue();
            if (stick.magnitude >= StickDeadzone)
            {
                x = stick.x;
                y = stick.y;
            }

            if (pad.dpad.left.isPressed) x = -1f;
            if (pad.dpad.right.isPressed) x = 1f;
            if (pad.dpad.up.isPressed) y = 1f;
            if (pad.dpad.down.isPressed) y = -1f;
        }

        Vector2 move = new Vector2(x, y);
        if (move.sqrMagnitude > 1f)
            move.Normalize();
        return move;
#else
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 move = new Vector2(x, y);
        if (move.sqrMagnitude > 1f)
            move.Normalize();
        return move;
#endif
    }

    public static bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            return true;
        Gamepad pad = Gamepad.current;
        // Xbox View (select) or B
        return pad != null && (pad.selectButton.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.R) || Input.GetButtonDown("Cancel");
#endif
    }

    public static bool NextPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return true;
        Gamepad pad = Gamepad.current;
        // Xbox A or Start
        return pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Submit");
#endif
    }

    public static bool HelpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.hKey.wasPressedThisFrame || Keyboard.current.tabKey.wasPressedThisFrame))
            return true;
        Gamepad pad = Gamepad.current;
        // Xbox Y
        return pad != null && pad.buttonNorth.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Tab);
#endif
    }
}
