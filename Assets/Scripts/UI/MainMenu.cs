using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using System.Net;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite[] backgroundSprites;

    [SerializeField] private TMP_InputField ipInput;

    private UnityTransport transport;

    private void Awake()
    {
        transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        int index = Random.Range(0, backgroundSprites.Length);
        backgroundImage.sprite = backgroundSprites[index];
    }

    public void HostGame()
    {
        transport.SetConnectionData("0.0.0.0", 7777);

        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    public void JoinGame()
    {
        string ip = ipInput.text.Trim();

        if (string.IsNullOrEmpty(ip) || !IPAddress.TryParse(ip, out _))
            ip = "127.0.0.1";

        transport.SetConnectionData(ip, 7777);
        NetworkManager.Singleton.StartClient();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
