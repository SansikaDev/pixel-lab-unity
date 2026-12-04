using UnityEngine;

// Wanders around its starting spot: walks to a random point, rests, then picks another.
// When the player comes close, it squeaks, stops, and turns to look at them.
public class Wanderer : MonoBehaviour
{
    public float radius = 2.2f;
    public float speed = 1.6f;
    public float pauseMin = 0.6f;
    public float pauseMax = 2f;
    public float turnSpeed = 360f;
    public float curiousDistance = 2.2f;
    public float squeakPitch = 1f;

    Vector3 home;
    Vector3 goal;
    float wait;
    Transform player;
    bool curious;

    void Start()
    {
        home = transform.position;
        PickGoal();
        wait = Random.Range(0f, pauseMax);
        PlayerCube cube = FindAnyObjectByType<PlayerCube>();
        if (cube != null)
            player = cube.transform;
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.magnitude < curiousDistance && toPlayer.sqrMagnitude > 0.0001f)
            {
                if (!curious)
                    SoundFx.Play(SoundFx.Sound.Squeak, 0.35f, squeakPitch);
                curious = true;
                Face(toPlayer);
                return;
            }
        }
        curious = false;

        if (wait > 0f)
        {
            wait -= Time.deltaTime;
            return;
        }

        Vector3 to = goal - transform.position;
        to.y = 0f;
        float distance = to.magnitude;
        if (distance < 0.05f)
        {
            wait = Random.Range(pauseMin, pauseMax);
            PickGoal();
            return;
        }

        Face(to);
        transform.position += to / distance * Mathf.Min(speed * Time.deltaTime, distance);
    }

    void Face(Vector3 direction)
    {
        Quaternion look = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    void PickGoal()
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        goal = home + new Vector3(offset.x, 0f, offset.y);
    }
}
