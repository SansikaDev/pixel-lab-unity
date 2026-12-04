using UnityEngine;

// A ring that expands and fades out, then destroys itself.
public class FadeRipple : MonoBehaviour
{
    const float Lifetime = 0.45f;

    SpriteRenderer renderer;
    Color color;
    float age;

    public static void Spawn(Transform parent, Vector3 position, Color color)
    {
        var go = new GameObject("Ripple");
        go.transform.SetParent(parent);
        go.transform.position = position;

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteFactory.Ring();
        renderer.color = color;
        renderer.sortingOrder = 9;

        FadeRipple ripple = go.AddComponent<FadeRipple>();
        ripple.renderer = renderer;
        ripple.color = color;
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = age / Lifetime;
        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        transform.localScale = Vector3.one * Mathf.Lerp(0.35f, 1.1f, t);
        Color tint = color;
        tint.a = color.a * (1f - t);
        renderer.color = tint;
    }
}
