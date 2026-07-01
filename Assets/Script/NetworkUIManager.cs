using TMPro;
using Unity.Netcode;
using UnityEngine;

public class NetworkUIManager : MonoBehaviour
{
    public TMP_Text statusText;

    public void StartHost()
    {
        bool success = NetworkManager.Singleton.StartHost();

        Debug.Log("Start Host: " + success);

        statusText.text = "HOST STARTED";
    }

    public void StartClient()
    {
        bool success = NetworkManager.Singleton.StartClient();

        Debug.Log("Start Client: " + success);

        statusText.text = "CLIENT CONNECTING...";
    }

    public void Shutdown()
    {
        NetworkManager.Singleton.Shutdown();

        statusText.text = "DISCONNECTED";
    }
}