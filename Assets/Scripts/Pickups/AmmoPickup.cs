using UnityEngine;

public class AmmoPickup : Pickup
{
    [SerializeField] private int ammoAmount = 30;
    [SerializeField] private Vector2 textOffset = new Vector2(0, 1f);

    protected override string DefaultInteractionMessage => "[E] Recoger munición";

    public override Vector2 TextOffset => textOffset;

    public override void Interact(GameObject player)
    {
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        inventory.AddAmmo(ammoAmount);

        PlayPickupSound(player);
        DestroyPickup();
    }
}