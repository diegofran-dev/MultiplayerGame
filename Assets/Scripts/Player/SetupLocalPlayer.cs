using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class SetupLocalPlayer : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
            StartCoroutine(SetupCamera());
    }

    private IEnumerator SetupCamera()
    {
        CameraFollow cam = null;

        while (cam == null)
        {
            cam = FindFirstObjectByType<CameraFollow>();
            yield return null;
        }

        cam.target = transform;
        cam.SnapToTarget();
    }
}