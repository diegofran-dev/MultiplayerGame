using Unity.Netcode;
using UnityEngine;

public abstract class Pickup : NetworkBehaviour, IInteractable
{
    [Header("Interaction")]
    [SerializeField] private string customInteractionMessage = "";

    [Header("Audio")]
    [SerializeField] protected AudioClip pickupSound;

    protected virtual string DefaultInteractionMessage => "Interactuar";

    public string InteractionMessage =>
        string.IsNullOrWhiteSpace(customInteractionMessage)
            ? DefaultInteractionMessage
            : customInteractionMessage;

    public abstract Vector2 TextOffset { get; }

    public abstract void Interact(GameObject player);

    protected void PlayPickupSound(GameObject player)
    {
        if (pickupSound == null)
            return;

        AudioSource source = player.GetComponent<AudioSource>();

        if (source != null)
            source.PlayOneShot(pickupSound);
    }

    protected void DestroyPickup()
    {
        if (NetworkObject.IsSpawned)
            NetworkObject.Despawn();
    }
}