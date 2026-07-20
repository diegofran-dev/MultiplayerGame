using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class SetupLocalPlayer : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
            StartCoroutine(SetupLocalComponents());
    }

    private IEnumerator SetupLocalComponents()
    {
        // Setear la camara
        CameraFollow cam = null;

        while (cam == null)
        {
            cam = FindFirstObjectByType<CameraFollow>();
            yield return null;
        }

        cam.target = transform;
        cam.SnapToTarget();


        // Setear el HUD
        while (HUDManager.Instance == null)
            yield return null;

        HUDManager.Instance.SetTarget(transform);


        // Setear el texto de interacción
        TextMeshMarker uiTextPrompt = null;

        while (uiTextPrompt == null)
        {
            uiTextPrompt = FindFirstObjectByType<TextMeshMarker>();
            yield return null;
        }

        GetComponent<PlayerInteraction>().UITextPrompt =
            uiTextPrompt.GetComponent<TextMeshProUGUI>();


        // Setear controles móviles
        MobileInput mobileInput = null;

        while (mobileInput == null)
        {
            mobileInput = FindFirstObjectByType<MobileInput>();
            yield return null;
        }

        mobileInput.SetPlayer(GetComponent<PlayerMovement>());
    }
}