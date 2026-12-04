using UnityEngine;

// Solid cell. Blocks the player and pushable blocks.
public class Wall : MonoBehaviour
{
    void Awake()
    {
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
        collider.compositeOperation = Collider2D.CompositeOperation.Merge;
    }
}
