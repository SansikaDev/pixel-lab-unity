using UnityEngine;

public class Hazard : MonoBehaviour
{
}

public class GoalZone : MonoBehaviour
{
    Vector3 origin;

    void Start()
    {
        origin = transform.position;
    }

    void Update()
    {
        transform.position = origin + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * 0.05f);
    }
}

public class Checkpoint : MonoBehaviour
{
    public Vector2 spawnPoint;
    public bool claimed;
    public SpriteRenderer flagRenderer;
}

[DefaultExecutionOrder(100)]
public class Parallax : MonoBehaviour
{
    public float anchorX;
    public float height;
    public float follow;
    public float bob;

    void LateUpdate()
    {
        PlatformerGame game = PlatformerGame.I;
        if (game == null)
            return;

        float drift = (game.CameraX - game.OriginCameraX) * follow;
        float sway = bob == 0f ? 0f : Mathf.Sin(Time.time * 0.35f + anchorX) * bob;
        transform.position = new Vector3(anchorX + drift, height + sway, 0f);
    }
}
