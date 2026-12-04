using UnityEngine;

/// <summary>Slides a UI element sideways across its parent and wraps around (menu clouds).</summary>
public sealed class UiDrift : MonoBehaviour
{
    public float speed = 16f;

    RectTransform rect;
    RectTransform parent;

    void Awake()
    {
        rect = (RectTransform)transform;
        parent = rect.parent as RectTransform;
    }

    void Update()
    {
        if (parent == null)
            return;
        float half = parent.rect.width * 0.5f + rect.rect.width * 0.5f;
        Vector2 position = rect.anchoredPosition;
        position.x += speed * Time.unscaledDeltaTime;
        if (position.x > half)
            position.x = -half;
        rect.anchoredPosition = position;
    }
}

/// <summary>Floats a UI element up and down (menu explorer).</summary>
public sealed class UiBob : MonoBehaviour
{
    public float amplitude = 8f;
    public float speed = 2.2f;

    RectTransform rect;
    Vector2 origin;

    void Start()
    {
        rect = (RectTransform)transform;
        origin = rect.anchoredPosition;
    }

    void Update()
    {
        rect.anchoredPosition = origin + Vector2.up * (Mathf.Abs(Mathf.Sin(Time.unscaledTime * speed)) * amplitude);
    }
}
