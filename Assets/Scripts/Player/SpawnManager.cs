using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;

    private int nextSpawnIndex = 0;

    private void Start()
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        SpawnPlayers();
    }

    private void SpawnPlayers()
    {
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            NetworkObject player = client.PlayerObject;

            if (player == null)
                continue;

            player.transform.position = GetSpawnPosition();
        }
    }

    private Vector3 GetSpawnPosition()
    {
        Vector3 position = spawnPoints[nextSpawnIndex].position;

        nextSpawnIndex++;

        if (nextSpawnIndex >= spawnPoints.Length)
            nextSpawnIndex = 0;

        return position;
    }
}