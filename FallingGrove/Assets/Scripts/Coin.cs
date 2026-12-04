using UnityEngine;

// A gold coin that spins and floats. Picking it up adds 1 to the score with a burst of sparkles.
public class Coin : MonoBehaviour
{
    public static int Alive;

    float baseY;
    float bobOffset;

    void OnEnable()
    {
        Alive++;
    }

    void OnDisable()
    {
        Alive--;
    }

    void Start()
    {
        baseY = transform.position.y;
        bobOffset = Random.value * 6f;
    }

    void Update()
    {
        transform.Rotate(0f, 150f * Time.deltaTime, 0f, Space.World);
        Vector3 position = transform.position;
        position.y = baseY + Mathf.Sin(Time.time * 3f + bobOffset) * 0.15f;
        transform.position = position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerSurvival>() == null)
            return;

        if (GameDirector.Instance != null)
            GameDirector.Instance.AddScore(1);

        Toys.Burst(transform.position, new[] { Toys.Gold, Color.white, Toys.Pink }, 12, 4.5f);
        SoundFx.Play(SoundFx.Sound.Coin, 0.5f, Random.Range(0.97f, 1.08f));
        Destroy(gameObject);
    }
}
