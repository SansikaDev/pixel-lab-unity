using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ArenaSwitch : MonoBehaviour
{
    public GameSession session;
    public Renderer lamp;
    public Light glow;

    Text label;
    Transform canvasTransform;

    void Start()
    {
        canvasTransform = BuildLabel();
        PaintLamp();
    }

    void Update()
    {
        if (session == null || session.player == null)
            return;

        var playerPosition = session.player.transform.position;
        session.NearSwitch = Vector3.Distance(playerPosition, transform.position) < 2.6f;

        var keyboard = Keyboard.current;
        if (session.NearSwitch && keyboard != null && keyboard.eKey.wasPressedThisFrame)
            session.ToggleWave();

        if (label != null)
        {
            label.text = session.Running ? "STOP" : "START";
            label.color = session.Running ? new Color(1f, 0.35f, 0.3f) : new Color(0.55f, 1f, 0.45f);
        }

        PaintLamp();

        var camera = Camera.main;
        if (camera != null && canvasTransform != null)
            canvasTransform.rotation = Quaternion.LookRotation(canvasTransform.position - camera.transform.position);
    }

    void PaintLamp()
    {
        if (lamp == null)
            return;

        var running = session != null && session.Running;
        var color = running ? new Color(0.85f, 0.12f, 0.1f) : new Color(0.15f, 0.75f, 0.22f);
        if (lamp.material != null)
        {
            lamp.material.SetColor("_BaseColor", color);
            lamp.material.SetColor("_EmissionColor", color * 2.5f);
        }

        if (glow != null)
            glow.color = color;
    }

    Transform BuildLabel()
    {
        var canvasObject = new GameObject("SwitchLabel");
        canvasObject.transform.SetParent(transform, false);
        canvasObject.transform.localPosition = new Vector3(0f, 1.15f, 0f);

        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rect = canvas.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(240f, 80f);
        rect.localScale = Vector3.one * 0.007f;

        var textObject = new GameObject("Text");
        textObject.transform.SetParent(canvasObject.transform, false);
        label = textObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 56;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.rectTransform.sizeDelta = new Vector2(240f, 80f);
        label.text = "START";
        return canvasObject.transform;
    }
}
