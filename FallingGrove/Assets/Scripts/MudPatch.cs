using UnityEngine;

// A sticky mud disc. Standing in it slows the explorer.
public class MudPatch : MonoBehaviour
{
    public float lifetime = 14f;

    PlayerSurvival occupant;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerSurvival player = other.GetComponentInParent<PlayerSurvival>();
        if (player == null)
            return;

        if (occupant == player)
            return;

        occupant = player;
        player.EnterMud();
    }

    void OnTriggerExit(Collider other)
    {
        PlayerSurvival player = other.GetComponentInParent<PlayerSurvival>();
        if (player == null || occupant != player)
            return;

        occupant = null;
        player.ExitMud();
    }

    void OnDestroy()
    {
        if (occupant != null)
        {
            occupant.ExitMud();
            occupant = null;
        }
    }
}
