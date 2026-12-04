using UnityEngine;

// Closed until its pressure plate is held down.
public class Gate : MonoBehaviour
{
    BoxCollider2D blocker;
    SpriteRenderer renderer;
    Color closedColor;
    bool open;

    void Awake()
    {
        blocker = gameObject.AddComponent<BoxCollider2D>();
        blocker.size = Vector2.one;
        renderer = GetComponent<SpriteRenderer>();
        closedColor = renderer != null ? renderer.color : Color.white;
    }

    public void SetOpen(bool value)
    {
        if (open == value)
            return;

        open = value;
        if (value)
            GameAudio.GateOpened();
        else
            GameAudio.GateClosed();

        if (blocker != null)
            blocker.enabled = !value;

        if (renderer == null)
            return;

        Color tint = closedColor;
        tint.a = value ? 0.25f : 1f;
        renderer.color = tint;
    }
}
