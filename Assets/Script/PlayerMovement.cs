using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour
{
    public float speed = 5;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        Debug.Log("==================================");
        Debug.Log($"Player Name     : {name}");
        Debug.Log($"Local Client ID : {NetworkManager.Singleton.LocalClientId}");
        Debug.Log($"Owner Client ID : {OwnerClientId}");
        Debug.Log($"IsServer        : {IsServer}");
        Debug.Log($"IsClient        : {IsClient}");
        Debug.Log($"IsOwner         : {IsOwner}");
        Debug.Log("==================================");

        if (!IsOwner)
        {
            enabled = false;
        }
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;

        Vector3 move = new Vector3(input.x, 0, input.y);

        controller.Move(move.normalized * speed * Time.deltaTime);
    }
}