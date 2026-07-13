using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Ammo")]
    [SerializeField] private int maxAmmo = 200;
    [SerializeField] private int currentAmmo = 60;

    public int MaxAmmo => maxAmmo;
    public int CurrentAmmo => currentAmmo;

    public int RemoveAmmo(int amount)
    {
        int ammoTaken = Mathf.Min(amount, currentAmmo);
        currentAmmo -= ammoTaken;
        return ammoTaken;
    }

    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Clamp(currentAmmo + amount, 0, maxAmmo);
    }
}
