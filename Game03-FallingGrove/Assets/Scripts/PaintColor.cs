using UnityEngine;

// The object's color. Change Color in the Inspector, then press Play to see it.
// Set Target to tint one part of a character, such as its shirt.
public class PaintColor : MonoBehaviour
{
    public Color color = Color.white;
    public Renderer target;

    void Awake()
    {
        Apply(color);
    }

    public void Apply(Color next)
    {
        color = next;
        Renderer paint = target != null ? target : GetComponent<Renderer>();
        if (paint == null)
            return;

        // Tints this object only, and leaves the shared material unchanged.
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        paint.GetPropertyBlock(block);
        block.SetColor("_BaseColor", color);
        paint.SetPropertyBlock(block);
    }
}
