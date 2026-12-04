using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class FightSceneSetup
{
    const string ScenePath = "Assets/FightingGame/Scenes/FightArena.unity";

    static FightSceneSetup()
    {
        EditorApplication.delayCall += Ensure;
    }

    [MenuItem("Fighting Game/Open Arena")]
    public static void OpenArena()
    {
        if (!File.Exists(ScenePath))
            CreateArenaScene();
        EnsureBuildSettings();
        if (File.Exists(ScenePath))
            EditorSceneManager.OpenScene(ScenePath);
    }

    static void Ensure()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += Ensure;
            return;
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (!File.Exists(ScenePath))
            CreateArenaScene();

        EnsureBuildSettings();

        var active = EditorSceneManager.GetActiveScene();
        if (active.path != ScenePath && !active.isDirty && !SessionState.GetBool("FightArenaOpened", false))
        {
            SessionState.SetBool("FightArenaOpened", true);
            EditorSceneManager.OpenScene(ScenePath);
        }
    }

    static void CreateArenaScene()
    {
        string directory = Path.GetDirectoryName(ScenePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var match = new GameObject("Fight Match");
        match.AddComponent<FightMatch>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    static void EnsureBuildSettings()
    {
        if (!File.Exists(ScenePath))
            return;

        var scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.path != ScenePath)
                scenes.Add(scene);
        }

        bool changed = EditorBuildSettings.scenes.Length != scenes.Count;
        if (!changed && EditorBuildSettings.scenes.Length > 0 && EditorBuildSettings.scenes[0].path != ScenePath)
            changed = true;
        if (!changed)
        {
            for (int i = 0; i < scenes.Count; i++)
            {
                if (EditorBuildSettings.scenes[i].path != scenes[i].path)
                {
                    changed = true;
                    break;
                }
            }
        }
        if (changed)
            EditorBuildSettings.scenes = scenes.ToArray();
    }
}
