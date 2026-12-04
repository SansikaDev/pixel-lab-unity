using UnityEngine;

// First-person walking. Body turns with look input. Camera looks up and down.
// Keyboard/mouse and Xbox controller (left stick move, right stick look, A jump).
public class ExplorerMove : MonoBehaviour
{
    public float speed = 5f;
    public float lookSensitivity = 0.1f;
    public float stickLookSensitivity = 1.2f;
    public float jumpSpeed = 5.5f;

    CharacterController controller;
    Camera view;
    float pitch;
    float verticalVelocity;
    bool skipLook = true;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>();
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (controller == null)
            return;

        if (GameControls.CancelPressed())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            skipLook = true;
        }

        if (GameControls.LockLookPressed())
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            skipLook = true;
        }

        // Gamepad always looks while connected; mouse looks when locked.
        Look();
        Move();
    }

    void Look()
    {
        if (view == null)
            return;

        bool mouseLook = Cursor.lockState == CursorLockMode.Locked;
        bool padLook = GamepadConnected();
        if (!mouseLook && !padLook)
            return;

        if (skipLook && mouseLook)
        {
            skipLook = false;
            if (!padLook)
                return;
        }

        float mouseScale = mouseLook ? lookSensitivity : 0f;
        float stickScale = padLook ? stickLookSensitivity : 0f;
        Vector2 delta = GameControls.LookDelta(mouseScale, stickScale);
        if (delta.sqrMagnitude < 0.0001f)
            return;

        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
        view.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector2 moveInput = GameControls.Move();
        Vector3 wish = transform.right * moveInput.x + transform.forward * moveInput.y;
        if (wish.sqrMagnitude > 1f)
            wish.Normalize();

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (GameControls.JumpPressed() && controller.isGrounded)
            verticalVelocity = jumpSpeed;

        verticalVelocity += Physics.gravity.y * Time.deltaTime;

        Vector3 velocity = wish * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    static bool GamepadConnected()
    {
        return UnityEngine.InputSystem.Gamepad.current != null;
    }
}
