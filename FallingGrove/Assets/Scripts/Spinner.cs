using UnityEngine;

// Spins the object it is attached to for the whole Play session. It does not read input.
public class Spinner : MonoBehaviour
{
    public float degreesPerSecond = 40f;

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
