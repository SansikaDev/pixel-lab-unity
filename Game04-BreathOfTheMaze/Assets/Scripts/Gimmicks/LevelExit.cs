using UnityEngine;

// Reaching this cell clears the level.
public class LevelExit : MonoBehaviour
{
    void Awake()
    {
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.58f, 0.58f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
            return;

        if (GameManager.Instance != null)
            GameManager.Instance.CompleteLevel();
    }
}
