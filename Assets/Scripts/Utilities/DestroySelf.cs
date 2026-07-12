using UnityEngine;
using Unity.Netcode;

public class DestroySelf : MonoBehaviour
{
    // Este método lo llamaremos desde la animación
    public void TriggerDestroy()
    {
        Destroy(gameObject);
    }
}