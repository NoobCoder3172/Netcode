using TMPro;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class PlayerHealth : NetworkBehaviour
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
            Health.Value -= 10;
        }
    }

    public override void OnNetworkDespawn()
    {
        Health.OnValueChanged -= OnHealthChanged;
    }

}

