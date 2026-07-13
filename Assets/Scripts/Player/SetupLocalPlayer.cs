using System.Collections;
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
        CameraFollow cam = null;

        while (cam == null)
        {
            cam = FindFirstObjectByType<CameraFollow>();
            yield return null;
        }

        cam.target = transform;
        cam.SnapToTarget();

        while (HUDManager.Instance == null)
            yield return null;

        HUDManager.Instance.SetTarget(transform);
    }
}