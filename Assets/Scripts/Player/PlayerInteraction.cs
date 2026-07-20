using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerInteraction : NetworkBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 1f;
    [SerializeField] private LayerMask interactableLayer;
    private TextMeshProUGUI uiTextPrompt;

    public TextMeshProUGUI UITextPrompt 
    { 
        get => uiTextPrompt;
        set => uiTextPrompt = value; 
    }

    private IInteractable currentInteractable;

    private void Update()
    {
        FindClosestInteractable();
    }

    // Escanea el entorno para determinar cuál objeto interactuable está a menor distancia
    private void FindClosestInteractable()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            interactionRange,
            interactableLayer
        );

        float closestDistance = float.MaxValue;
        IInteractable bestInteractable = null;

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent(out IInteractable interactable))
                continue;

            float distance = (transform.position - hit.transform.position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestInteractable = interactable;
            }
        }

        currentInteractable = bestInteractable;

        if(uiTextPrompt == null) return;

        if(currentInteractable != null)
        {
            uiTextPrompt.gameObject.SetActive(true);
            uiTextPrompt.text = currentInteractable.InteractionMessage;

            Vector3 offset = new Vector3(currentInteractable.TextOffset.x, currentInteractable.TextOffset.y, 0f);

            MonoBehaviour interactableObject = currentInteractable as MonoBehaviour;
            if(interactableObject != null)
            {
                Vector3 interactablePosition = interactableObject.transform.position + offset;
                uiTextPrompt.transform.position = interactablePosition;
            }
        } else uiTextPrompt.gameObject.SetActive(false);
    }

    // Dispara el evento de interacción si el sistema de inputs lo valida
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!IsOwner)
            return;

        if (!context.performed || currentInteractable == null)
            return;

        MonoBehaviour interactable = currentInteractable as MonoBehaviour;

        if (interactable == null)
            return;

        NetworkObject networkObject = interactable.GetComponent<NetworkObject>();

        if (networkObject == null)
            return;

        InteractServerRpc(networkObject.NetworkObjectId);
    }

    public void MobileInteract()
    {
        if (!IsOwner)
            return;

        if (currentInteractable == null)
            return;

        MonoBehaviour interactable = currentInteractable as MonoBehaviour;

        if (interactable == null)
            return;

        NetworkObject networkObject = interactable.GetComponent<NetworkObject>();

        if (networkObject == null)
            return;

        InteractServerRpc(networkObject.NetworkObjectId);
    }

    [ServerRpc]
    private void InteractServerRpc(ulong pickupId, ServerRpcParams rpcParams = default)
    {
        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(pickupId, out NetworkObject pickup))
            return;

        if (!pickup.TryGetComponent(out IInteractable interactable))
            return;

        GameObject player = NetworkManager.Singleton.ConnectedClients[rpcParams.Receive.SenderClientId].PlayerObject.gameObject;

        interactable.Interact(player);
    }
}
