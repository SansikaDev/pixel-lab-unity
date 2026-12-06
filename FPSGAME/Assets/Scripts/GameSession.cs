using UnityEngine;

public class GameSession : MonoBehaviour
{
    public PlayerController player;

    const int MaxAlive = 18;
    const float SpawnInterval = 0.4f;

    int collected;
    int alive;
    float nextSpawn;
    bool showResult;

    public bool Running { get; private set; }
    public bool NearSwitch { get; set; }
    public bool Playing => true;

    void Update()
    {
        if (!Running)
            return;

        if (Time.time < nextSpawn || alive >= MaxAlive)
            return;

        GameBootstrap.SpawnOrb();
        alive++;
        nextSpawn = Time.time + SpawnInterval;
    }

    public void ToggleWave()
    {
        if (Running)
            StopWave();
        else
            StartWave();
    }

    public void StartWave()
    {
        Running = true;
        showResult = false;
        collected = 0;
        alive = 0;
        nextSpawn = 0f;

        for (var i = 0; i < 8; i++)
        {
            GameBootstrap.SpawnOrb();
            alive++;
        }
    }

    public void StopWave()
    {
        Running = false;
        showResult = true;
        foreach (var orb in FindObjectsByType<OrbPickup>(FindObjectsSortMode.None))
            Destroy(orb.gameObject);
        alive = 0;
    }

    public void Collect()
    {
        if (!Running)
            return;

        collected++;
        alive = Mathf.Max(0, alive - 1);
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };

        var state = Running ? "KAYNNISSA" : "PYSAYTYNYT";
        GUI.Label(new Rect(24f, 18f, 640f, 32f), "Terroristit " + collected, style);
        GUI.Label(new Rect(24f, 48f, 640f, 32f), "Peli " + state, style);
        GUI.Label(new Rect(24f, 78f, 760f, 32f), "1 AK-47, 3 puukko. R lataa lippaan.", style);

        if (NearSwitch)
            GUI.Label(new Rect(24f, 112f, 760f, 32f), Running ? "E = STOP" : "E = START", style);

        if (!showResult || Running)
            return;

        var big = new GUIStyle(style) { fontSize = 36, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0f, Screen.height * 0.36f, Screen.width, 50f), "STOP", big);
        GUI.Label(new Rect(0f, Screen.height * 0.36f + 52f, Screen.width, 40f), "Terroristit " + collected + ". E aloittaa uudestaan.", style);
    }
}
