using UnityEngine;
using Unity.Netcode;

public class PlayerInventory : NetworkBehaviour
{
    [Header("Ammo")]
    [SerializeField] private int maxAmmo = 200;
    private NetworkVariable<int> currentAmmo = new NetworkVariable<int>(
        30, 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Server
    );

    public int MaxAmmo => maxAmmo;
    public int CurrentAmmo => currentAmmo.Value;

    public int RemoveAmmo(int amount)
    {
        if (!IsServer)
            return 0;

        int ammoTaken = Mathf.Min(amount, currentAmmo.Value);
        currentAmmo.Value  -= ammoTaken;

        return ammoTaken;
    }

    public void AddAmmo(int amount)
    {
        if (!IsServer)
            return;

        currentAmmo.Value = Mathf.Clamp(currentAmmo.Value  + amount, 0, maxAmmo);
    }
}
