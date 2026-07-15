using UnityEngine;

public class HealthPickup : Pickup
{
    [SerializeField] private int healAmount = 25;
    [SerializeField] private Vector2 textOffset = new Vector2(0, 1f);

    protected override string DefaultInteractionMessage => "[E] Curarse";

    public override Vector2 TextOffset => textOffset;

    public override void Interact(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health == null)
            return;

        health.Heal(healAmount);

        PlayPickupSound(player);
        DestroyPickup();
    }
}