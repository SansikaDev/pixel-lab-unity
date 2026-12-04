using System.IO;
using UnityEditor;

[InitializeOnLoad]
public static class PlaytestBoot
{
    const string Request = "Temp/playtest.request";
    const string Done = "Temp/playtest-done.txt";
    static bool exiting;

    static PlaytestBoot()
    {
        EditorApplication.delayCall += MaybeEnter;
        EditorApplication.update += MaybeExit;
    }

    static void MaybeEnter()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Request))
            return;

        File.Delete(Request);
        exiting = false;
        EditorApplication.EnterPlaymode();
    }

    static void MaybeExit()
    {
        if (exiting || !EditorApplication.isPlaying || !File.Exists(Done))
            return;

        exiting = true;
        EditorApplication.ExitPlaymode();
    }
}
