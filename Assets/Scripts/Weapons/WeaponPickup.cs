using UnityEngine;

public class WeaponPickup : Pickup
{
    [SerializeField] private int weaponId;
    [SerializeField] private Vector2 textOffset = new Vector2(0, 1f);

    protected override string DefaultInteractionMessage => "[E] Equipar arma";

    public override Vector2 TextOffset => textOffset;

    public override void Interact(GameObject player)
    {
        PlayerWeapon weapon = player.GetComponent<PlayerWeapon>();

        if (weapon == null)
            return;

        weapon.ChangeWeapon(weaponId);

        PlayPickupSound(player);
        DestroyPickup();
    }
}