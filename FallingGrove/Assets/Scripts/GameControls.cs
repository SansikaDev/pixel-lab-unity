using UnityEngine;
using UnityEngine.InputSystem;

// Shared keyboard + Xbox / generic gamepad helpers for every playable scene in this project.
public static class GameControls
{
    const float StickDeadzone = 0.35f;
    const float LookStickScale = 140f;

    public static Vector2 Move()
    {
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
    }

    public static bool JumpPressed()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return true;
        Gamepad pad = Gamepad.current;
        return pad != null && pad.buttonSouth.wasPressedThisFrame;
    }

    public static bool ConfirmPressed()
    {
        if (Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
            return true;
        Gamepad pad = Gamepad.current;
        return pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);
    }

    public static bool CancelPressed()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
        Gamepad pad = Gamepad.current;
        return pad != null && (pad.buttonEast.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame);
    }

    public static bool ActionPressed()
    {
        return JumpPressed();
    }

    public static Vector2 LookDelta(float mouseSensitivity, float stickSensitivity)
    {
        Vector2 delta = Vector2.zero;
        if (Mouse.current != null)
            delta += Mouse.current.delta.ReadValue() * mouseSensitivity;

        Gamepad pad = Gamepad.current;
        if (pad != null)
            delta += pad.rightStick.ReadValue() * stickSensitivity * LookStickScale * Time.deltaTime;

        return delta;
    }

    public static bool LockLookPressed()
    {
        // Mouse click captures the cursor. Gamepad look does not need a lock.
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }
}
