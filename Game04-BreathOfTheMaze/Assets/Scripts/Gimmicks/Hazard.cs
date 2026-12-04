using UnityEngine;

// Spikes. Touching them restarts the current level.
public class Hazard : MonoBehaviour
{
    void Awake()
    {
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.69f, 0.69f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
            return;

        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
    }
}
