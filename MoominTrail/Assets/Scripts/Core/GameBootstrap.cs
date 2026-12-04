using UnityEngine;

/// <summary>
/// Builds the camera, valley backdrop, grid, explorer, sound, and UI when play starts.
/// The scene itself only contains this component.
/// </summary>
public sealed class GameBootstrap : MonoBehaviour
{
    void Awake()
    {
        Camera cam = CreateCamera();
        CreateChild<SoundFx>("Sound");
        GridWorld world = CreateChild<GridWorld>("World");
        RobotView robot = CreateChild<RobotView>("Explorer");
        GameUi ui = new GameObject("Game UI").AddComponent<GameUi>();
        GameManager manager = CreateChild<GameManager>("Game Manager");
        manager.Initialize(world, robot, ui, cam);
    }

    T CreateChild<T>(string name) where T : Component
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(transform, false);
        return child.AddComponent<T>();
    }

    static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = GameConfig.SkyTop;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 50f;
        // The camera fills the screen so the valley shows behind the program card;
        // GridWorld.Frame keeps the grid in the left part.
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<Backdrop>();
        return cam;
    }
}
