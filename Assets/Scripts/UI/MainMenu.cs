using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Image backgroundImage;

    public Sprite[] backgroundSprites;

    private void Awake()
    {
        int index = Random.Range(0, backgroundSprites.Length);
        backgroundImage.sprite = backgroundSprites[index];
    }

    public void HostGame()
    {
        NetworkManager.Singleton.StartHost();
            NetworkManager.Singleton.SceneManager.LoadScene("GameScene", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    public void JoinGame()
    {
        NetworkManager.Singleton.StartClient();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
