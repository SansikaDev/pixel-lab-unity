using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Creates the playable scene from the editor menu. The scene holds only
/// GameBootstrap; the camera, grid, robot, and UI are built at runtime.
/// </summary>
public static class PrototypeSetup
{
    const string ScenePath = "Assets/Scenes/Game.unity";

    [MenuItem("Tools/Setup Coding Game Prototype")]
    public static void Setup()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        // NewScene replaces the currently open scene. Unity may ask to save it first.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject game = new GameObject("Game");
        game.AddComponent<GameBootstrap>();
        EditorSceneManager.SaveScene(scene, ScenePath);

        List<EditorBuildSettingsScene> build = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool found = false;
        for (int i = 0; i < build.Count; i++)
        {
            if (build[i].path != ScenePath)
                continue;
            build[i] = new EditorBuildSettingsScene(ScenePath, true);
            found = true;
        }

        if (!found)
            build.Insert(0, new EditorBuildSettingsScene(ScenePath, true));

        EditorBuildSettings.scenes = build.ToArray();
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Coding Game Prototype",
            "Created Assets/Scenes/Game.unity and enabled it in Build Settings.\n\nOpen that scene if it is not already open, then press Play.",
            "OK");
    }
}
