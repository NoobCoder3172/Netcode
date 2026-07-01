using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class RpcPlayerHealth : NetworkBehaviour
{
    public NetworkVariable<int> Health = new NetworkVariable<int>(100);
    public TMP_Text hpText;
    public override void OnNetworkSpawn()
    {
        hpText = GetComponentInChildren<TMP_Text>();

        hpText.text = Health.Value.ToString();

        Health.OnValueChanged += OnHealthChanged;
    }

    private void OnHealthChanged(int oldValue, int newValue)
    {
        hpText.text = newValue.ToString();
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            DamagePlayerRpc();
        }
    }

    [Rpc(SendTo.Server)]
    private void DamagePlayerRpc()
    {
        Debug.Log("Server nhận yêu cầu giảm HP");
        Health.Value -= 10;
    }

    public override void OnNetworkDespawn()
    {
        Health.OnValueChanged -= OnHealthChanged;
    }

}

