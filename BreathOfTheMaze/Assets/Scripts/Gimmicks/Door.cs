using UnityEngine;

// Stays shut until a key of the same color is collected.
public class Door : MonoBehaviour
{
    public KeyColor color = KeyColor.Red;

    BoxCollider2D blocker;
    SpriteRenderer renderer;

    void Awake()
    {
        blocker = gameObject.AddComponent<BoxCollider2D>();
        blocker.size = Vector2.one;
        renderer = GetComponent<SpriteRenderer>();
    }

    public static void Unlock(KeyColor keyColor)
    {
        Door[] doors = FindObjectsByType<Door>(FindObjectsSortMode.None);
        bool opened = false;
        for (int i = 0; i < doors.Length; i++)
        {
            if (doors[i].color != keyColor)
                continue;

            doors[i].Open();
            opened = true;
        }

        if (opened)
            GameAudio.DoorOpen();
    }

    public void Open()
    {
        if (blocker != null)
            blocker.enabled = false;

        if (renderer == null)
            return;

        Color tint = renderer.color;
        tint.a = 0.25f;
        renderer.color = tint;
    }
}
