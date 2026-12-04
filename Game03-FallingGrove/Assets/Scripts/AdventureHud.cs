using UnityEngine;

// Shows how to walk, plus the gem count and whether the summit was reached.
public class AdventureHud : MonoBehaviour
{
    public static int gems;
    public static bool reachedSummit;

    GUIStyle style;

    void Awake()
    {
        gems = 0;
        reachedSummit = false;
    }

    public static void CollectGem()
    {
        gems++;
    }

    public static void ReachSummit()
    {
        reachedSummit = true;
    }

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

        string text = reachedSummit
            ? "You reached the top.\n\nYou touched the glowing relic. This ruin ends here.\nGems " + gems + " / 2"
            : "Climb the ruin\n"
              + "Gems " + gems + " / 2\n\n"
              + "Controls\n"
              + "Keyboard:  WASD / Arrows = Walk\n"
              + "           Mouse = Look    Space = Jump\n"
              + "           Esc = Release mouse\n"
              + "Xbox:      Left Stick = Walk    Right Stick = Look\n"
              + "           A = Jump    B / View = Release look\n\n"
              + "Climb to the glowing relic at the end of the path";

        float height = reachedSummit ? 140f : 230f;
        GUI.Box(new Rect(16, 16, 480, height), GUIContent.none);
        GUI.Label(new Rect(28, 24, 456, height - 20f), text, style);
    }
}
