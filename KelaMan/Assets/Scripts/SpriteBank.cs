using System.IO;
using UnityEngine;

public static class SpriteBank
{
    public const float CharacterPpu = 64f;
    public const float TilePpu = 48f;
    public const float SignPpu = 72f;

    public static Sprite PlayerIdle;
    public static Sprite PlayerRun1;
    public static Sprite PlayerRun2;
    public static Sprite PlayerRun3;
    public static Sprite PlayerRun4;
    public static Sprite PlayerJump;
    public static Sprite Ground;
    public static Sprite Stone;
    public static Sprite Spike;
    public static Sprite Cloud;
    public static Sprite Hill;
    public static Sprite HillFar;
    public static Sprite Bush;
    public static Sprite Flag;
    public static Sprite Sign;
    public static Sprite Pixel;
    public static Material Unlit;
    public static PhysicsMaterial2D Slippery;

    public static void Load()
    {
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        if (shader != null)
            Unlit = new Material(shader);

        Slippery = new PhysicsMaterial2D("Slippery")
        {
            friction = 0f,
            bounciness = 0f
        };

        // Feet sit a few pixels above the texture bottom because of the outline.
        var feet = new Vector2(0.49f, 3f / 128f);
        PlayerIdle = Load("player_idle.png", feet, CharacterPpu);
        PlayerRun1 = Load("player_run1.png", feet, CharacterPpu);
        PlayerRun2 = Load("player_run2.png", feet, CharacterPpu);
        PlayerRun3 = Load("player_run3.png", feet, CharacterPpu);
        PlayerRun4 = Load("player_run4.png", feet, CharacterPpu);
        PlayerJump = Load("player_jump.png", feet, CharacterPpu);

        var mid = new Vector2(0.5f, 0.5f);
        Ground = Load("tile_ground.png", mid, TilePpu);
        Stone = Load("tile_stone.png", mid, TilePpu);
        Spike = Load("spike.png", new Vector2(0.5f, 0f), TilePpu);
        Cloud = Load("cloud.png", mid, 64f);
        Hill = Load("hill.png", new Vector2(0.5f, 0f), 64f);
        HillFar = Load("hill_far.png", new Vector2(0.5f, 0f), 64f);
        Bush = Load("bush.png", new Vector2(0.5f, 0f), TilePpu);
        Flag = Load("flag.png", new Vector2(0.2f, 0.02f), TilePpu);
        // Post base is 8px up from the bottom of the sign texture.
        Sign = Load("sign_kela.png", new Vector2(0.5f, 8f / 200f), SignPpu);
        Pixel = MakePixel();
    }

    public static void Apply(SpriteRenderer renderer)
    {
        if (Unlit != null)
            renderer.sharedMaterial = Unlit;
    }

    static Sprite Load(string file, Vector2 pivot, float ppu)
    {
        string path = Path.Combine(Application.streamingAssetsPath, file);
        byte[] bytes = File.ReadAllBytes(path);
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!tex.LoadImage(bytes))
            throw new IOException("Could not decode " + path);

        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.name = file;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakePixel()
    {
        var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        var pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect);
    }
}
