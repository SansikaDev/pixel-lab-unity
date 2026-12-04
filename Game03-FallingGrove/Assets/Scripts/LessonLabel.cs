using UnityEngine;

// Draws the control guide in the top-left of the Game view.
public class LessonLabel : MonoBehaviour
{
    const string Message =
        "A small clearing in a forest\n" +
        "\n" +
        "Press the Play button above, then try the controls. Press it again to stop.\n" +
        "\n" +
        "Controls\n" +
        "Keyboard:  WASD / Arrows = Walk the explorer\n" +
        "           Space = Change the shirt color\n" +
        "Xbox:      Left Stick / D-pad = Walk\n" +
        "           A = Change the shirt color\n" +
        "\n" +
        "The bunny and the mushroom wander around. Walk up close and they stop to look at you.\n" +
        "\n" +
        "Hierarchy is the list of objects. Inspector shows the parts of the selected object.\n" +
        "The motion is C# in Assets/Scripts. Each frame, Update changes the position.";

    GUIStyle style;

    void OnGUI()
    {
        if (style == null)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            style = new GUIStyle(GUI.skin.label)
            {
                font = font,
                fontSize = 16,
                wordWrap = true,
            };
            style.normal.textColor = Color.white;
        }

        GUI.Box(new Rect(16, 16, 640, 320), GUIContent.none);
        GUI.Label(new Rect(28, 24, 616, 296), Message, style);
    }
}
