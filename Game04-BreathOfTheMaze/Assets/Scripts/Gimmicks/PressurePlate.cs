using UnityEngine;

// Opens the linked gate while the player or a block stands on it.
public class PressurePlate : MonoBehaviour
{
    public float pressedBrightness = 1.4f;

    Gate gate;
    SpriteRenderer renderer;
    Color idleColor;
    int occupants;

    void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
        idleColor = renderer != null ? renderer.color : Color.white;

        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;
    }

    public void Link(Gate linkedGate)
    {
        gate = linkedGate;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsWeight(other))
            return;

        occupants++;
        if (occupants == 1)
            GameAudio.PlatePressed();
        Refresh();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!IsWeight(other))
            return;

        occupants = Mathf.Max(0, occupants - 1);
        Refresh();
    }

    static bool IsWeight(Collider2D other)
    {
        return other.GetComponent<PlayerController>() != null || other.GetComponent<PushableBlock>() != null;
    }

    void Refresh()
    {
        if (gate != null)
            gate.SetOpen(occupants > 0);

        if (renderer == null)
            return;

        Color pressed = idleColor * pressedBrightness;
        pressed.a = idleColor.a;
        renderer.color = occupants > 0 ? pressed : idleColor;
    }
}
