using UnityEngine;

// Play-mode entry point. The scene itself only contains this component.
public class GameBootstrap : MonoBehaviour
{
    void Awake()
    {
        Camera camera = CreateCamera();
        GameHud hud = GameHud.Create();

        var systems = new GameObject("GameManager");
        systems.transform.SetParent(transform, false);

        LevelLoader loader = systems.AddComponent<LevelLoader>();
        loader.gameplayCamera = camera;

        GameManager manager = systems.AddComponent<GameManager>();
        manager.Initialize(loader, hud);
        manager.LoadLevel(0);
    }

    Camera CreateCamera()
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(transform, false);
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.04f, 0.04f, 0.1f);
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<Backdrop>();
        GameAudio.Initialize(cameraObject);
        return camera;
    }
}
