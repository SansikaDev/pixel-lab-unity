using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Creates the playable scene. Gameplay objects are spawned later by GameBootstrap.
public static class PrototypeSetup
{
    const string ScenePath = "Assets/Scenes/Game.unity";

    [MenuItem("Tools/Setup Puzzle Prototype")]
    public static void Setup()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Game");
        root.AddComponent<GameBootstrap>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Puzzle Prototype", "Created " + ScenePath + ".\nOpen it and press Play.", "OK");
    }

    static void AddSceneToBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        for (int i = 0; i < scenes.Count; i++)
        {
            if (scenes[i].path != ScenePath)
                continue;
            scenes[i] = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = scenes.ToArray();
            return;
        }

        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
