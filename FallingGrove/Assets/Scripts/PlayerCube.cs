using UnityEngine;

// Attach this to the player. During Play, Update runs every frame, moves it from the keys / stick,
// and turns it to face the way it walks. Space / A changes the shirt color.
public class PlayerCube : MonoBehaviour
{
    public float speed = 4f;

    static readonly Color[] Colors =
    {
        new Color(0.20f, 0.62f, 0.95f),
        new Color(0.95f, 0.55f, 0.20f),
        new Color(0.35f, 0.80f, 0.45f),
        new Color(0.85f, 0.45f, 0.85f),
    };

    int colorIndex;

    void Update()
    {
        Vector2 moveInput = GameControls.Move();
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);
        if (move.sqrMagnitude > 1f)
            move.Normalize();

        // deltaTime is the seconds since the previous frame, so speed does not depend on the machine.
        Vector3 position = transform.position + move * (speed * Time.deltaTime);
        position.x = Mathf.Clamp(position.x, -6f, 6f);
        position.z = Mathf.Clamp(position.z, -6f, 6f);
        transform.position = position;

        if (move.sqrMagnitude > 0.0001f)
        {
            Quaternion facing = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 720f * Time.deltaTime);
        }

        if (GameControls.ActionPressed())
        {
            colorIndex = (colorIndex + 1) % Colors.Length;
            PaintColor paint = GetComponent<PaintColor>();
            if (paint != null)
                paint.Apply(Colors[colorIndex]);
            SoundFx.Play(SoundFx.Sound.Pop, 0.5f, 0.9f + colorIndex * 0.1f);
        }
    }
}
