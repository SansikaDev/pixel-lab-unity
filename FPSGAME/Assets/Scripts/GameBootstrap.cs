using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameBootstrap
{
    const float ArenaHalf = 11f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BuildIfNeeded()
    {
        if (Object.FindAnyObjectByType<PlayerController>() != null)
            return;

        var game = new GameObject("Game");
        var session = game.AddComponent<GameSession>();
        game.AddComponent<IntenseMusic>();

        BuildArena();
        BuildSwitch(session);
        var player = BuildPlayer();
        session.player = player;

        var camera = Camera.main;
        if (camera != null)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.93f, 0.76f, 0.5f);
            camera.gameObject.AddComponent<FollowCamera>().target = player.transform;
            var gun = new GameObject("AK47");
            gun.transform.SetParent(camera.transform, false);
            gun.transform.localPosition = new Vector3(0.26f, -0.28f, 0.42f);
            gun.AddComponent<Ak47>();

            var knife = new GameObject("Knife");
            knife.transform.SetParent(camera.transform, false);
            knife.transform.localPosition = new Vector3(0.28f, -0.26f, 0.38f);
            knife.AddComponent<CsKnife>();

            var loadout = camera.gameObject.AddComponent<WeaponLoadout>();
            loadout.rifle = gun;
            loadout.knife = knife;
        }
    }

    static void BuildArena()
    {
        var sand = new Color(0.8f, 0.65f, 0.4f);
        var sandDark = new Color(0.7f, 0.52f, 0.3f);
        var adobe = new Color(0.8f, 0.6f, 0.38f);
        var adobeDark = new Color(0.58f, 0.38f, 0.22f);
        var wood = new Color(0.5f, 0.32f, 0.15f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.028f;
        RenderSettings.fogColor = new Color(0.9f, 0.74f, 0.48f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.68f, 0.54f, 0.38f);

        var sun = Object.FindAnyObjectByType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = new Color(1f, 0.84f, 0.62f);
            sun.intensity = 1.45f;
            sun.transform.rotation = Quaternion.Euler(52f, -40f, 0f);
        }

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Sand";
        floor.transform.position = new Vector3(0f, -0.25f, 0f);
        floor.transform.localScale = new Vector3(ArenaHalf * 2f, 0.5f, ArenaHalf * 2f);
        Paint(floor, sand);

        var site = GameObject.CreatePrimitive(PrimitiveType.Cube);
        site.name = "Bombsite";
        site.transform.position = new Vector3(0f, 0.02f, 3.5f);
        site.transform.localScale = new Vector3(7f, 0.06f, 7f);
        Paint(site, sandDark);
        Object.Destroy(site.GetComponent<Collider>());

        BuildWall("WallNorthL", new Vector3(-7f, 1.6f, ArenaHalf), new Vector3(8f, 3.2f, 0.55f), adobe);
        BuildWall("WallNorthR", new Vector3(7f, 1.6f, ArenaHalf), new Vector3(8f, 3.2f, 0.55f), adobe);
        BuildWall("DoorL", new Vector3(-1.15f, 1.35f, ArenaHalf), new Vector3(0.18f, 2.7f, 0.7f), wood);
        BuildWall("DoorR", new Vector3(1.15f, 1.35f, ArenaHalf), new Vector3(0.18f, 2.7f, 0.7f), wood);
        BuildWall("DoorTop", new Vector3(0f, 2.8f, ArenaHalf), new Vector3(2.5f, 0.28f, 0.7f), adobeDark);
        BuildWall("WallSouth", new Vector3(0f, 1.6f, -ArenaHalf), new Vector3(ArenaHalf * 2f, 3.2f, 0.55f), adobe);
        BuildWall("WallEast", new Vector3(ArenaHalf, 1.6f, 0f), new Vector3(0.55f, 3.2f, ArenaHalf * 2f), adobe);
        BuildWall("WallWest", new Vector3(-ArenaHalf, 1.6f, 0f), new Vector3(0.55f, 3.2f, ArenaHalf * 2f), adobeDark);

        BuildWall("CoverA", new Vector3(-3.2f, 0.7f, 1.2f), new Vector3(3.2f, 1.4f, 0.45f), adobe);
        BuildWall("CoverB", new Vector3(3.6f, 0.55f, -1.5f), new Vector3(0.45f, 1.1f, 2.8f), adobeDark);

        BuildCrate(new Vector3(6.2f, 0.4f, 5.6f), new Vector3(0.9f, 0.8f, 0.9f), wood);
        BuildCrate(new Vector3(7.1f, 0.35f, 6.4f), new Vector3(0.8f, 0.7f, 0.8f), wood);
        BuildCrate(new Vector3(6.5f, 1.15f, 6f), new Vector3(0.75f, 0.7f, 0.75f), new Color(0.58f, 0.38f, 0.18f));
        BuildCrate(new Vector3(-6.4f, 0.45f, -5.2f), new Vector3(1.1f, 0.9f, 1.1f), wood);
        BuildCrate(new Vector3(-5.4f, 0.3f, -6.1f), new Vector3(0.7f, 0.6f, 0.7f), new Color(0.46f, 0.3f, 0.14f));
    }

    static void BuildCrate(Vector3 position, Vector3 scale, Color color)
    {
        var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crate.name = "Crate";
        crate.transform.position = position;
        crate.transform.localScale = scale;
        Paint(crate, color);
    }

    static void BuildWall(string name, Vector3 position, Vector3 scale, Color color)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        Paint(wall, color);
    }

    static PlayerController BuildPlayer()
    {
        var player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 0f, -4f);

        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(player.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        Object.Destroy(body.GetComponent<Collider>());
        body.GetComponent<MeshRenderer>().enabled = false;

        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        return player.AddComponent<PlayerController>();
    }

    static void BuildSwitch(GameSession session)
    {
        var root = new GameObject("StartStop");
        root.transform.position = new Vector3(0f, 0f, 2.2f);

        var pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pedestal.name = "Pedestal";
        pedestal.transform.SetParent(root.transform, false);
        pedestal.transform.localPosition = new Vector3(0f, 0.35f, 0f);
        pedestal.transform.localScale = new Vector3(1.3f, 0.35f, 1.3f);
        Paint(pedestal, new Color(0.18f, 0.18f, 0.2f));

        var lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lamp.name = "Lamp";
        lamp.transform.SetParent(root.transform, false);
        lamp.transform.localPosition = new Vector3(0f, 0.95f, 0f);
        lamp.transform.localScale = new Vector3(0.85f, 0.28f, 0.85f);
        Paint(lamp, new Color(0.15f, 0.75f, 0.22f), 2.2f);

        var glowObject = new GameObject("Glow");
        glowObject.transform.SetParent(root.transform, false);
        glowObject.transform.localPosition = new Vector3(0f, 1.2f, 0f);
        var glow = glowObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.range = 5f;
        glow.intensity = 3f;
        glow.color = new Color(0.3f, 1f, 0.4f);

        var arenaSwitch = root.AddComponent<ArenaSwitch>();
        arenaSwitch.session = session;
        arenaSwitch.lamp = lamp.GetComponent<Renderer>();
        arenaSwitch.glow = glow;
    }

    public static void SpawnOrb()
    {
        var terrorist = new GameObject("Terrorist");
        var angle = Random.Range(0f, Mathf.PI * 2f);
        var radius = Random.Range(4.2f, 9.2f);
        terrorist.transform.position = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);

        var capsule = terrorist.AddComponent<CapsuleCollider>();
        capsule.height = 1.75f;
        capsule.radius = 0.32f;
        capsule.center = new Vector3(0f, 0.9f, 0f);

        terrorist.AddComponent<OrbPickup>();
        terrorist.AddComponent<TerroristModule>();
    }

    public static void Paint(GameObject target, Color color, float emission = 0f)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            return;

        var material = new Material(shader);
        material.SetColor("_BaseColor", color);
        if (emission > 0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * emission);
        }

        var renderer = target.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;
    }

    public static void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
