using UnityEngine;

public class HealthPickup : Pickup
{
    [SerializeField] private int healAmount = 25;
    [SerializeField] private Vector2 textOffset = new Vector2(0, 1f);

    public override string InteractionMessage => "[E] Recoger botiquín";
    public override Vector2 TextOffset => textOffset;

    public override void Interact(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health == null)
            return;

        health.Heal(healAmount);

        DestroyPickup();
    }
}