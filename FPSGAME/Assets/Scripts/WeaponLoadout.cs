using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponLoadout : MonoBehaviour
{
    public GameObject rifle;
    public GameObject knife;

    void Awake()
    {
        EquipRifle();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
            EquipRifle();
        if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
            EquipKnife();
    }

    void EquipRifle()
    {
        if (rifle != null)
            rifle.SetActive(true);
        if (knife != null)
            knife.SetActive(false);
    }

    void EquipKnife()
    {
        if (rifle != null)
            rifle.SetActive(false);
        if (knife != null)
            knife.SetActive(true);
    }
}
