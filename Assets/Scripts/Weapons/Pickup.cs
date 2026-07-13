using Unity.Netcode;
using UnityEngine;

public abstract class Pickup : NetworkBehaviour, IInteractable
{
    public abstract string InteractionMessage { get; }
    public abstract Vector2 TextOffset { get; }

    public abstract void Interact(GameObject player);

    protected void DestroyPickup()
    {
        if (NetworkObject.IsSpawned)
            NetworkObject.Despawn();
    }
}