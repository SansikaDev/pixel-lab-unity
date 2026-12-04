using System.Collections.Generic;
using UnityEngine;

// Drops hazards (aimed over time), coins, mud patches, and spaced-out grumpy mushrooms.
public class SurvivalSpawner : MonoBehaviour
{
    public Material hazardMaterial;
    public Material coinMaterial;
    public Material enemyMaterial;
    public Transform player;
    public float halfArena = 7.2f;

    static readonly Color[] CapColors =
    {
        new Color(0.86f, 0.20f, 0.18f),
        new Color(0.58f, 0.30f, 0.82f),
        new Color(0.96f, 0.55f, 0.15f),
        new Color(0.20f, 0.55f, 0.35f),
        new Color(0.15f, 0.35f, 0.75f),
    };

    static readonly Color MudColor = new Color(0.28f, 0.22f, 0.12f, 1f);

    const int BeeScoreThreshold = 70;

    float hazardTimer = 1.2f;
    float coinTimer = 1.4f;
    float mudTimer = 8f;
    float beeTimer = 1f;
    float elapsed;
    int enemiesAlive;
    readonly List<Chaser> mushrooms = new List<Chaser>();
    readonly List<BeeChaser> bees = new List<BeeChaser>();
    readonly List<MudPatch> mudPatches = new List<MudPatch>();

    void Awake()
    {
        Toys.Init(hazardMaterial != null ? hazardMaterial : coinMaterial);
    }

    void Update()
    {
        if (!GameDirector.IsPlaying)
            return;

        elapsed += Time.deltaTime;
        CleanupLists();

        hazardTimer -= Time.deltaTime;
        if (hazardTimer <= 0f)
        {
            SpawnHazard();
            float interval = Mathf.Lerp(1.15f, 0.4f, Mathf.Clamp01(elapsed / 45f));
            hazardTimer = interval;
        }

        coinTimer -= Time.deltaTime;
        if (coinTimer <= 0f)
        {
            coinTimer = 2.2f;
            if (Coin.Alive < 4)
                SpawnCoin();
        }

        // Mud only appears after the player has scored at least 20.
        if (GameDirector.Instance != null && GameDirector.Instance.score >= 20)
        {
            mudTimer -= Time.deltaTime;
            if (mudTimer <= 0f)
            {
                mudTimer = Mathf.Lerp(9f, 5.5f, Mathf.Clamp01(elapsed / 50f));
                if (mudPatches.Count < 3)
                    SpawnMud();
            }
        }

        int wanted = WantedEnemies();
        if (enemiesAlive < wanted)
            SpawnEnemy();

        if (GameDirector.Instance != null && GameDirector.Instance.score > BeeScoreThreshold)
        {
            beeTimer -= Time.deltaTime;
            if (beeTimer <= 0f)
            {
                int wantedBees = WantedBees(GameDirector.Instance.score);
                if (bees.Count < wantedBees)
                    SpawnBee();
                beeTimer = Mathf.Lerp(2.2f, 1.1f, Mathf.Clamp01((GameDirector.Instance.score - BeeScoreThreshold) / 40f));
            }
        }
    }

    int WantedBees(int score)
    {
        if (score > 110) return 4;
        if (score > 90) return 3;
        return 2;
    }

    int WantedEnemies()
    {
        if (elapsed > 55f) return 5;
        if (elapsed > 40f) return 4;
        if (elapsed > 25f) return 3;
        if (elapsed > 12f) return 2;
        return 1;
    }

    void CleanupLists()
    {
        mushrooms.RemoveAll(m => m == null);
        bees.RemoveAll(b => b == null);
        mudPatches.RemoveAll(m => m == null);
        enemiesAlive = mushrooms.Count;
    }

    void SpawnHazard()
    {
        float aimChance = Mathf.Clamp01(elapsed / 30f);
        bool aimAtPlayer = player != null && Random.value < Mathf.Lerp(0.15f, 0.85f, aimChance);
        bool bombAcorn = Random.value < Mathf.Lerp(0.25f, 0.7f, Mathf.Clamp01(elapsed / 40f));
        bool apple = !bombAcorn && Random.value < 0.45f;

        Vector3 ground = AimPoint(aimAtPlayer);
        GameObject obj = new GameObject(apple ? "Apple" : (bombAcorn ? "Bomb Acorn" : "Acorn"));
        obj.transform.position = new Vector3(ground.x, 10f, ground.z);
        obj.transform.rotation = Random.rotation;
        obj.transform.localScale = Vector3.one * Random.Range(0.65f, 1.15f);

        if (apple)
            Toys.Apple(obj.transform);
        else
            Toys.Acorn(obj.transform);

        SphereCollider collider = obj.AddComponent<SphereCollider>();
        collider.radius = 0.5f;

        Rigidbody body = obj.AddComponent<Rigidbody>();
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.angularVelocity = Random.insideUnitSphere * 4f;

        FallingHazard hazard = obj.AddComponent<FallingHazard>();
        hazard.burstColor = apple ? Toys.AppleRed : Toys.AcornBrown;
        hazard.explodes = bombAcorn;
        Destroy(obj, bombAcorn ? 12f : 8f);
    }

    Vector3 AimPoint(bool nearPlayer)
    {
        if (!nearPlayer || player == null)
        {
            return new Vector3(
                Random.Range(-halfArena, halfArena),
                0f,
                Random.Range(-halfArena, halfArena));
        }

        float radius = Random.Range(1.5f, 3f);
        Vector2 offset = Random.insideUnitCircle.normalized * radius;
        Vector3 point = player.position + new Vector3(offset.x, 0f, offset.y);
        point.x = Mathf.Clamp(point.x, -halfArena, halfArena);
        point.z = Mathf.Clamp(point.z, -halfArena, halfArena);
        point.y = 0f;
        return point;
    }

    void SpawnCoin()
    {
        Vector3 pos = new Vector3(
            Random.Range(-halfArena, halfArena),
            0.75f,
            Random.Range(-halfArena, halfArena));

        if (player != null)
        {
            Vector3 flat = player.position;
            flat.y = pos.y;
            if ((flat - pos).sqrMagnitude < 2.25f)
                return;
        }

        GameObject obj = new GameObject("Coin");
        obj.transform.position = pos;
        obj.transform.localScale = Vector3.one * 0.55f;
        Toys.Coin(obj.transform);

        SphereCollider collider = obj.AddComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 0.85f;

        Rigidbody body = obj.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        obj.AddComponent<Coin>();
    }

    void SpawnMud()
    {
        Vector3 pos = Vector3.zero;
        bool found = false;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            pos = new Vector3(
                Random.Range(-halfArena + 1f, halfArena - 1f),
                0.03f,
                Random.Range(-halfArena + 1f, halfArena - 1f));

            if (player != null)
            {
                Vector3 flat = player.position;
                flat.y = pos.y;
                if ((flat - pos).sqrMagnitude < 4f)
                    continue;
            }

            found = true;
            break;
        }

        if (!found)
            return;

        GameObject obj = new GameObject("Mud");
        obj.transform.position = pos;
        obj.transform.localScale = new Vector3(2.4f, 0.05f, 2.4f);
        Toys.Part(obj.transform, "Disc", PrimitiveType.Cylinder, MudColor, Vector3.zero, Vector3.one);

        CapsuleCollider trigger = obj.AddComponent<CapsuleCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.5f;
        trigger.height = 2f;
        trigger.direction = 1;

        MudPatch mud = obj.AddComponent<MudPatch>();
        mud.lifetime = 14f;
        mudPatches.Add(mud);
    }

    void SpawnEnemy()
    {
        Vector3 spawn;
        if (!TryFindEnemySpawn(out spawn))
            return;

        GameObject obj = new GameObject("Grumpy Mushroom");
        obj.transform.position = spawn;

        SphereCollider collider = obj.AddComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 0.45f;

        Rigidbody body = obj.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        Transform model = Toys.Group(obj.transform, "Model", new Vector3(0f, -0.45f, 0f), 1.1f);
        Toys.Mushroom(model, CapColors[enemiesAlive % CapColors.Length]);
        Bouncy bouncy = model.gameObject.AddComponent<Bouncy>();
        bouncy.hopHeight = 0.22f;
        bouncy.hopsPerSecond = 3.2f + enemiesAlive * 0.15f;
        bouncy.squash = 0.18f;

        Chaser chaser = obj.AddComponent<Chaser>();
        chaser.target = player;
        chaser.speed = 2.5f + enemiesAlive * 0.28f + Random.Range(-0.15f, 0.25f);
        chaser.limit = halfArena;
        mushrooms.Add(chaser);
        enemiesAlive = mushrooms.Count;
        SoundFx.Play(SoundFx.Sound.Squeak, 0.4f, 0.8f);
    }

    bool TryFindEnemySpawn(out Vector3 spawn)
    {
        for (int attempt = 0; attempt < 16; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float edge = halfArena * Random.Range(0.88f, 0.98f);
            spawn = new Vector3(Mathf.Cos(angle) * edge, 0.45f, Mathf.Sin(angle) * edge);

            if (player != null)
            {
                Vector3 flat = player.position;
                flat.y = spawn.y;
                if ((flat - spawn).sqrMagnitude < 16f)
                    continue;
            }

            bool clear = true;
            for (int i = 0; i < mushrooms.Count; i++)
            {
                if (mushrooms[i] == null)
                    continue;
                Vector3 other = mushrooms[i].transform.position;
                other.y = spawn.y;
                if ((other - spawn).sqrMagnitude < 4f)
                {
                    clear = false;
                    break;
                }
            }

            if (clear)
                return true;
        }

        spawn = Vector3.zero;
        return false;
    }

    void SpawnBee()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float edge = halfArena * Random.Range(0.9f, 1.05f);
        Vector3 spawn = new Vector3(Mathf.Cos(angle) * edge, 1.2f, Mathf.Sin(angle) * edge);

        if (player != null)
        {
            Vector3 flat = player.position;
            flat.y = spawn.y;
            if ((flat - spawn).sqrMagnitude < 9f)
                spawn = player.position + (spawn - flat).normalized * 5f;
            spawn.y = 1.2f;
            spawn.x = Mathf.Clamp(spawn.x, -halfArena, halfArena);
            spawn.z = Mathf.Clamp(spawn.z, -halfArena, halfArena);
        }

        GameObject obj = new GameObject("Angry Bee");
        obj.transform.position = spawn;

        SphereCollider collider = obj.AddComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 0.28f;

        Rigidbody body = obj.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        Transform model = Toys.Group(obj.transform, "Model", Vector3.zero, 1f);
        Toys.Bee(model);

        BeeChaser bee = obj.AddComponent<BeeChaser>();
        bee.target = player;
        bee.speed = 5.6f + bees.Count * 0.35f + Random.Range(0f, 0.4f);
        bee.limit = halfArena;
        bee.flyHeight = Random.Range(1.0f, 1.35f);
        bees.Add(bee);
        SoundFx.Play(SoundFx.Sound.Squeak, 0.35f, 1.6f);
    }
}
