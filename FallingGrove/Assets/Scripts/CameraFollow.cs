using UnityEngine;

// Keeps the camera above and behind the player so the whole arena stays in view.
// Shake gives the camera a short jolt, for example when the player gets hit.
public class CameraFollow : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 12f, -11f);

    static float shake;
    Transform target;

    public static void Shake(float amount)
    {
        shake = Mathf.Max(shake, amount);
    }

    void Awake()
    {
        shake = 0f;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            PlayerSurvival player = FindAnyObjectByType<PlayerSurvival>();
            if (player != null)
                target = player.transform;
        }

        if (target == null)
            return;

        // Unscaled time so the shake still fades out while the game-over screen pauses time.
        shake = Mathf.MoveTowards(shake, 0f, Time.unscaledDeltaTime * 1.2f);
        Vector3 jolt = Random.insideUnitSphere * shake;

        transform.position = target.position + offset + jolt;
        transform.LookAt(target.position + Vector3.up * 0.4f + jolt * 0.5f);
    }
}
