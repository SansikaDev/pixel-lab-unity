using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float eyeHeight = 1.55f;
    public float pitchSensitivity = 0.1f;

    float pitch;

    void LateUpdate()
    {
        if (target == null)
            return;

        var mouse = Mouse.current;
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
        {
            pitch -= mouse.delta.ReadValue().y * pitchSensitivity;
            pitch = Mathf.Clamp(pitch, -75f, 75f);
        }

        transform.position = target.position + Vector3.up * eyeHeight;
        transform.rotation = Quaternion.Euler(pitch, target.eulerAngles.y, 0f);
    }
}
