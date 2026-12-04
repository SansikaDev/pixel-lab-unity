using UnityEngine;

public enum KeyColor
{
    Red,
    Blue,
}

// Pickup. Opens every door of the same color.
public class KeyItem : MonoBehaviour
{
    public KeyColor color = KeyColor.Red;

    void Awake()
    {
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.57f, 0.57f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
            return;

        GameAudio.Key();
        Door.Unlock(color);
        Destroy(gameObject);
    }
}
