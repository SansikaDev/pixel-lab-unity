using System.Collections.Generic;
using UnityEngine;

// Builds small toy-like models from Unity's built-in shapes while the game runs.
// Parts have no colliders. The object that owns a model decides how it collides.
public static class Toys
{
    static Material template;
    static readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
    static readonly Dictionary<PrimitiveType, Mesh> meshes = new Dictionary<PrimitiveType, Mesh>();

    public static readonly Color Eye = new Color(0.06f, 0.06f, 0.08f);
    public static readonly Color Cream = new Color(0.97f, 0.92f, 0.80f);
    public static readonly Color Pink = new Color(0.96f, 0.62f, 0.70f);
    public static readonly Color Gold = new Color(1f, 0.80f, 0.20f);
    public static readonly Color AppleRed = new Color(0.88f, 0.16f, 0.14f);
    public static readonly Color AcornBrown = new Color(0.72f, 0.48f, 0.24f);

    // Any URP Lit material works as the template. Each color gets its own copy.
    public static void Init(Material material)
    {
        if (material != null)
            template = material;
    }

    public static Material Mat(Color color)
    {
        if (materials.TryGetValue(color, out Material cached) && cached != null)
            return cached;

        Material material;
        if (template != null)
            material = new Material(template);
        else
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", color);
        materials[color] = material;
        return material;
    }

    public static Transform Part(Transform parent, string name, PrimitiveType type, Color color,
        Vector3 position, Vector3 scale, Vector3 euler = default)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = Quaternion.Euler(euler);
        part.transform.localScale = scale;
        part.AddComponent<MeshFilter>().sharedMesh = MeshFor(type);
        part.AddComponent<MeshRenderer>().sharedMaterial = Mat(color);
        return part.transform;
    }

    public static Transform Group(Transform parent, string name, Vector3 position, float scale)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        group.transform.localPosition = position;
        group.transform.localScale = Vector3.one * scale;
        return group.transform;
    }

    // A grumpy mushroom about 0.95 tall with its feet at local y = 0.
    public static Transform Mushroom(Transform model, Color cap)
    {
        Part(model, "Left Foot", PrimitiveType.Sphere, Cream, new Vector3(-0.1f, 0.04f, 0.06f), new Vector3(0.16f, 0.1f, 0.2f));
        Part(model, "Right Foot", PrimitiveType.Sphere, Cream, new Vector3(0.1f, 0.04f, 0.06f), new Vector3(0.16f, 0.1f, 0.2f));
        Part(model, "Stem", PrimitiveType.Cylinder, Cream, new Vector3(0f, 0.32f, 0f), new Vector3(0.42f, 0.3f, 0.42f));
        Part(model, "Cap", PrimitiveType.Sphere, cap, new Vector3(0f, 0.68f, 0f), new Vector3(0.95f, 0.5f, 0.95f));
        Part(model, "Spot 1", PrimitiveType.Sphere, Cream, new Vector3(0.2f, 0.89f, 0.15f), new Vector3(0.16f, 0.08f, 0.16f));
        Part(model, "Spot 2", PrimitiveType.Sphere, Cream, new Vector3(-0.22f, 0.895f, -0.1f), new Vector3(0.14f, 0.07f, 0.14f));
        Part(model, "Spot 3", PrimitiveType.Sphere, Cream, new Vector3(0.02f, 0.89f, -0.25f), new Vector3(0.15f, 0.07f, 0.15f));
        Part(model, "Left Eye", PrimitiveType.Sphere, Eye, new Vector3(-0.08f, 0.38f, 0.2f), new Vector3(0.07f, 0.09f, 0.05f));
        Part(model, "Right Eye", PrimitiveType.Sphere, Eye, new Vector3(0.08f, 0.38f, 0.2f), new Vector3(0.07f, 0.09f, 0.05f));
        // Tilted brows make it look grumpy.
        Part(model, "Left Brow", PrimitiveType.Capsule, Eye, new Vector3(-0.08f, 0.46f, 0.205f), new Vector3(0.025f, 0.05f, 0.02f), new Vector3(0f, 0f, 65f));
        Part(model, "Right Brow", PrimitiveType.Capsule, Eye, new Vector3(0.08f, 0.46f, 0.205f), new Vector3(0.025f, 0.05f, 0.02f), new Vector3(0f, 0f, -65f));
        return model;
    }

    // Apples and acorns fit inside a sphere of radius 0.5 around local zero.
    public static void Apple(Transform root)
    {
        Part(root, "Apple", PrimitiveType.Sphere, AppleRed, Vector3.zero, new Vector3(1f, 0.92f, 1f));
        Part(root, "Stem", PrimitiveType.Cylinder, new Color(0.36f, 0.22f, 0.10f), new Vector3(0f, 0.5f, 0f), new Vector3(0.07f, 0.1f, 0.07f));
        Part(root, "Leaf", PrimitiveType.Sphere, new Color(0.30f, 0.65f, 0.22f), new Vector3(0.13f, 0.52f, 0f), new Vector3(0.28f, 0.05f, 0.14f), new Vector3(0f, 0f, -25f));
    }

    public static void Acorn(Transform root)
    {
        Part(root, "Nut", PrimitiveType.Sphere, AcornBrown, new Vector3(0f, -0.08f, 0f), new Vector3(0.78f, 0.84f, 0.78f));
        Part(root, "Cap", PrimitiveType.Sphere, new Color(0.40f, 0.25f, 0.12f), new Vector3(0f, 0.2f, 0f), new Vector3(0.9f, 0.45f, 0.9f));
        Part(root, "Stalk", PrimitiveType.Cylinder, new Color(0.30f, 0.19f, 0.09f), new Vector3(0f, 0.44f, 0f), new Vector3(0.08f, 0.08f, 0.08f));
    }

    // A gold coin standing on its edge, about 1 wide.
    public static void Coin(Transform root)
    {
        Part(root, "Coin", PrimitiveType.Cylinder, Gold, Vector3.zero, new Vector3(1f, 0.06f, 1f), new Vector3(90f, 0f, 0f));
        Part(root, "Shine", PrimitiveType.Cylinder, new Color(1f, 0.92f, 0.55f), Vector3.zero, new Vector3(0.6f, 0.075f, 0.6f), new Vector3(90f, 0f, 0f));
    }

    // A tiny angry bee. Body faces +Z.
    public static void Bee(Transform model)
    {
        Color yellow = new Color(0.98f, 0.82f, 0.12f);
        Color stripe = new Color(0.08f, 0.07f, 0.05f);
        Color wing = new Color(0.85f, 0.92f, 1f, 1f);
        Part(model, "Body", PrimitiveType.Sphere, yellow, new Vector3(0f, 0f, 0f), new Vector3(0.35f, 0.28f, 0.5f));
        Part(model, "Stripe", PrimitiveType.Sphere, stripe, new Vector3(0f, 0.02f, -0.02f), new Vector3(0.36f, 0.2f, 0.18f));
        Part(model, "Head", PrimitiveType.Sphere, stripe, new Vector3(0f, 0.02f, 0.28f), new Vector3(0.22f, 0.2f, 0.22f));
        Part(model, "Left Eye", PrimitiveType.Sphere, Eye, new Vector3(-0.06f, 0.05f, 0.36f), new Vector3(0.05f, 0.05f, 0.04f));
        Part(model, "Right Eye", PrimitiveType.Sphere, Eye, new Vector3(0.06f, 0.05f, 0.36f), new Vector3(0.05f, 0.05f, 0.04f));
        Part(model, "Left Wing", PrimitiveType.Sphere, wing, new Vector3(-0.22f, 0.12f, 0f), new Vector3(0.28f, 0.04f, 0.18f), new Vector3(0f, 0f, 25f));
        Part(model, "Right Wing", PrimitiveType.Sphere, wing, new Vector3(0.22f, 0.12f, 0f), new Vector3(0.28f, 0.04f, 0.18f), new Vector3(0f, 0f, -25f));
        Part(model, "Stinger", PrimitiveType.Sphere, stripe, new Vector3(0f, 0f, -0.32f), new Vector3(0.08f, 0.08f, 0.16f));
    }

    // A burst of small colored balls, for pickups and hits.
    public static void Burst(Vector3 position, Color[] colors, int count, float power)
    {
        for (int i = 0; i < count; i++)
        {
            Color color = colors[i % colors.Length];
            Transform piece = Part(null, "Confetti", PrimitiveType.Sphere, color, position, Vector3.one * Random.Range(0.1f, 0.18f));
            Vector3 direction = Random.onUnitSphere;
            direction.y = Mathf.Abs(direction.y) + 0.4f;
            piece.gameObject.AddComponent<Confetti>().Launch(direction.normalized * power * Random.Range(0.6f, 1.1f), Random.Range(0.5f, 0.8f));
        }
    }

    static Mesh MeshFor(PrimitiveType type)
    {
        if (meshes.TryGetValue(type, out Mesh mesh) && mesh != null)
            return mesh;

        // Borrow the mesh from a primitive. The temporary object is turned off at once,
        // so its collider never touches anything.
        GameObject temporary = GameObject.CreatePrimitive(type);
        temporary.SetActive(false);
        mesh = temporary.GetComponent<MeshFilter>().sharedMesh;
        Object.Destroy(temporary);
        meshes[type] = mesh;
        return mesh;
    }
}
