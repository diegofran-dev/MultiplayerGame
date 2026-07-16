using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;

    private int nextSpawnIndex;

    public static SpawnManager Instance {get; private set;}

    private void Awake()
    {
        if(Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    } 

    private void Start()
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            SpawnPlayer(client.ClientId);
        }

        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayer;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnPlayer;
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        NetworkObject player = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;

        if (player == null)
            return;

        player.GetComponent<PlayerMovement>().SpawnTeleportClientRpc(spawnPoints[nextSpawnIndex].position);
        nextSpawnIndex = (nextSpawnIndex + 1) % spawnPoints.Length;
    }

    public Vector3 GetRandomRespawnPoint()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        return spawnPoints[randomIndex].position;
    }
}