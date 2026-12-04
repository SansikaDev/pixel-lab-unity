using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public class PlaytestCapture : MonoBehaviour
{
    readonly StringBuilder log = new StringBuilder();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        string marker = Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/playtest-capture.txt"));
        if (!File.Exists(marker))
            return;

        var go = new GameObject("PlaytestCapture");
        go.AddComponent<PlaytestCapture>();
    }

    void OnEnable()
    {
        Application.logMessageReceived += OnLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= OnLog;
    }

    void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            log.AppendLine(type + ": " + condition + "\n" + stackTrace);
    }

    IEnumerator Start()
    {
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp"));
        yield return new WaitForSeconds(0.6f);

        PlayerController player = FindAnyObjectByType<PlayerController>();
        PlatformerGame game = PlatformerGame.I;
        Vector3 pos = player != null ? player.transform.position : Vector3.zero;
        log.Insert(0, "time=" + (game != null ? game.timeLeft.ToString("0.00") : "null")
            + " playing=" + (game != null && game.playing)
            + " player=" + (player != null)
            + " pos=" + pos + "\n");

        Camera cam = Camera.main;
        if (cam != null)
        {
            var rt = new RenderTexture(1280, 720, 24);
            RenderTexture previous = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            cam.targetTexture = previous;
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(dir, "playtest.png"), tex.EncodeToPNG());
            Destroy(tex);
            rt.Release();
        }

        File.Delete(Path.Combine(dir, "playtest-capture.txt"));
        File.WriteAllText(Path.Combine(dir, "playtest-log.txt"), log.ToString());
        File.WriteAllText(Path.Combine(dir, "playtest-done.txt"), "ok");
    }
}
