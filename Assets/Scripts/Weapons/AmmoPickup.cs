using UnityEngine;

public class AmmoPickup : Pickup
{
    [SerializeField] private int ammoAmount = 30;
    [SerializeField] private Vector2 textOffset = new Vector2(0, 1f);

    public override string InteractionMessage => "[E] Recoger botiquín";
    public override Vector2 TextOffset => textOffset;

    public override void Interact(GameObject player)
    {
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        inventory.AddAmmo(ammoAmount);

        DestroyPickup();
    }
}