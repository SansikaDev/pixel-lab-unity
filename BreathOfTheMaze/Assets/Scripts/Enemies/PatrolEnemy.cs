using UnityEngine;

// Walks back and forth from its start cell along patrolDirection.
// Touching it restarts the level.
public class PatrolEnemy : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 3f;
    public Vector2 patrolDirection = Vector2.right;

    Rigidbody2D body;
    Vector2 origin;
    Vector2 endPoint;
    bool goingToEnd = true;

    void Awake()
    {
        body = gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;

        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.78f, 0.78f);
    }

    public void Configure(Vector2 direction, float distance = -1f, float moveSpeed = -1f)
    {
        if (direction.sqrMagnitude > 0.0001f)
            patrolDirection = direction.normalized;
        if (distance > 0f)
            patrolDistance = distance;
        if (moveSpeed > 0f)
            speed = moveSpeed;
    }

    void Start()
    {
        if (patrolDirection.sqrMagnitude < 0.0001f)
            patrolDirection = Vector2.right;

        patrolDirection = patrolDirection.normalized;
        origin = body.position;
        endPoint = origin + patrolDirection * patrolDistance;
    }

    void FixedUpdate()
    {
        Vector2 destination = goingToEnd ? endPoint : origin;
        Vector2 next = Vector2.MoveTowards(body.position, destination, speed * Time.fixedDeltaTime);
        body.MovePosition(next);

        if (Vector2.Distance(next, destination) <= 0.02f)
            goingToEnd = !goingToEnd;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
            return;

        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
    }
}
