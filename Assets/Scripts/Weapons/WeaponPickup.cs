using UnityEngine;

public class WeaponPickup : Pickup
{
    [SerializeField] private int weaponId;
    [SerializeField] private Vector2 textOffset = new Vector2(0, 1f);

    public override string InteractionMessage => "[E] Recoger arma";

    public override Vector2 TextOffset => textOffset;

    public override void Interact(GameObject player)
    {
        PlayerWeapon weapon = player.GetComponent<PlayerWeapon>();

        if (weapon == null)
            return;

        weapon.ChangeWeapon(weaponId);

        DestroyPickup();
    }
}