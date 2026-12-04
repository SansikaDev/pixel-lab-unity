using UnityEngine;

// Disappears when touched. The object with goal turned on is the end of this area.
public class RelicPickup : MonoBehaviour
{
    public bool goal;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<ExplorerMove>() == null)
            return;

        if (goal)
            AdventureHud.ReachSummit();
        else
            AdventureHud.CollectGem();

        gameObject.SetActive(false);
    }
}
