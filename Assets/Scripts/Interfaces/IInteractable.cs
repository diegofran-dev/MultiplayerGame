using UnityEngine;

public interface IInteractable
{
    string InteractionMessage { get; }
    Vector2 TextOffset { get; }
    void Interact(GameObject player);
}
