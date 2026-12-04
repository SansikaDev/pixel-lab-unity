using System.Collections.Generic;
using UnityEngine;

// Builds one ASCII map. A new level is just another entry in LevelData.
public class LevelLoader : MonoBehaviour
{
    public Camera gameplayCamera;

    Transform levelRoot;

    public void Build(int index)
    {
        if (levelRoot != null)
            DestroyImmediate(levelRoot.gameObject);

        var rootObject = new GameObject("Level");
        rootObject.transform.SetParent(transform);
        levelRoot = rootObject.transform;

        string[] rows = LevelData.Levels[index];
        int height = rows.Length;
        int width = rows[0].Length;
        var plates = new List<PressurePlate>();
        var gates = new List<Gate>();
        Transform wallRoot = CreateWallRoot();

        for (int row = 0; row < height; row++)
        {
            string line = rows[row];
            int cells = line.Length < width ? line.Length : width;
            for (int col = 0; col < cells; col++)
            {
                Vector2 pos = new Vector2(col, height - 1 - row);
                char tile = line[col];
                if (tile != '#')
                    CreateSprite("Floor", pos, SpriteFactory.Floor(), Color.white, Vector2.one, 0);

                switch (tile)
                {
                    case '#':
                        CreateSprite("Wall", pos, SpriteFactory.Wall(), Color.white, Vector2.one, 5, wallRoot).AddComponent<Wall>();
                        break;
                    case 'P':
                        GameObject player = CreateSprite("Player", pos, SpriteFactory.Slayer(), Color.white, new Vector2(0.95f, 0.95f), 10);
                        player.AddComponent<PlayerController>();
                        player.AddComponent<BreathTrail>();
                        break;
                    case 'E':
                        CreateSprite("Exit", pos, SpriteFactory.Torii(), Color.white, new Vector2(0.95f, 0.95f), 2).AddComponent<LevelExit>();
                        break;
                    case 'k':
                        SpawnKey(pos, KeyColor.Red, new Color(0.9f, 0.22f, 0.25f));
                        break;
                    case 'K':
                        SpawnKey(pos, KeyColor.Blue, new Color(0.25f, 0.55f, 0.95f));
                        break;
                    case 'd':
                        SpawnDoor(pos, KeyColor.Red, new Color(0.72f, 0.2f, 0.24f));
                        break;
                    case 'D':
                        SpawnDoor(pos, KeyColor.Blue, new Color(0.22f, 0.36f, 0.82f));
                        break;
                    case 'B':
                        CreateSprite("Block", pos, SpriteFactory.Crate(), Color.white, new Vector2(0.75f, 0.75f), 6).AddComponent<PushableBlock>();
                        break;
                    case '_':
                        plates.Add(CreateSprite("Plate", pos, SpriteFactory.Seal(), new Color(0.7f, 0.7f, 0.7f), new Vector2(0.9f, 0.9f), 1).AddComponent<PressurePlate>());
                        break;
                    case 'G':
                        gates.Add(CreateSprite("Gate", pos, SpriteFactory.Wisteria(), Color.white, Vector2.one, 5).AddComponent<Gate>());
                        break;
                    case '^':
                        CreateSprite("Spikes", pos, SpriteFactory.Thorns(), Color.white, new Vector2(0.8f, 0.8f), 4).AddComponent<Hazard>();
                        break;
                    case 'X':
                        SpawnEnemy(pos, Vector2.right);
                        break;
                    case 'x':
                        SpawnEnemy(pos, Vector2.left);
                        break;
                    case 'Y':
                        SpawnEnemy(pos, Vector2.up);
                        break;
                    case 'y':
                        SpawnEnemy(pos, Vector2.down);
                        break;
                }
            }
        }

        // First plate in reading order drives the first gate, then the next pair, and so on.
        int links = plates.Count < gates.Count ? plates.Count : gates.Count;
        for (int i = 0; i < links; i++)
            plates[i].Link(gates[i]);

        FrameCamera(width, height);
    }

    void SpawnEnemy(Vector2 pos, Vector2 direction)
    {
        PatrolEnemy enemy = CreateSprite("Enemy", pos, SpriteFactory.Oni(), Color.white, new Vector2(0.9f, 0.9f), 8).AddComponent<PatrolEnemy>();
        enemy.Configure(direction);
    }

    void SpawnKey(Vector2 pos, KeyColor color, Color tint)
    {
        KeyItem key = CreateSprite("Key", pos, SpriteFactory.Charm(tint), Color.white, new Vector2(0.7f, 0.7f), 3).AddComponent<KeyItem>();
        key.color = color;
    }

    void SpawnDoor(Vector2 pos, KeyColor color, Color tint)
    {
        Door door = CreateSprite("Door", pos, SpriteFactory.Shoji(tint), Color.white, Vector2.one, 5).AddComponent<Door>();
        door.color = color;
    }

    // Wall cells merge into one collider so movers don't snag on the seams between tiles.
    Transform CreateWallRoot()
    {
        var wallObject = new GameObject("Walls");
        wallObject.transform.SetParent(levelRoot);

        Rigidbody2D body = wallObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Static;

        CompositeCollider2D composite = wallObject.AddComponent<CompositeCollider2D>();
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
        return wallObject.transform;
    }

    GameObject CreateSprite(string objectName, Vector2 pos, Sprite sprite, Color tint, Vector2 scale, int sortingOrder, Transform parent = null)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(parent != null ? parent : levelRoot);
        go.transform.position = pos;
        go.transform.localScale = scale;

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = sortingOrder;
        return go;
    }

    void FrameCamera(int width, int height)
    {
        if (gameplayCamera == null)
            return;

        float centerX = (width - 1) * 0.5f;
        float centerY = (height - 1) * 0.5f;
        gameplayCamera.transform.position = new Vector3(centerX, centerY, -10f);

        float aspect = gameplayCamera.aspect > 0.01f ? gameplayCamera.aspect : (16f / 9f);
        float vertical = height * 0.5f;
        float horizontal = (width * 0.5f) / aspect;
        gameplayCamera.orthographicSize = Mathf.Max(vertical, horizontal) + 0.8f;
    }
}
