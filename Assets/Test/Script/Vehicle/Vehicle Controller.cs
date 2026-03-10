using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode.Components;

public class VehicleController : NetworkBehaviour
{
	private VehicleMovement move;
	private NetworkObject networkObject;
	private PlayerInputAction inputAction;

	public NetworkVariable<long> driver = new NetworkVariable<long>(-1L,
	NetworkVariableReadPermission.Everyone,
	NetworkVariableWritePermission.Server);
	private Vector2 moveVec = new Vector2(0, 0);

	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();

		move = GetComponent<VehicleMovement>();
		networkObject = GetComponent<NetworkObject>();
		inputAction = new PlayerInputAction();
		inputAction.Player.Jump.started += Jump;
		inputAction.Player.Jump.canceled += Jump;
		inputAction.Enable();
	}

	public override void OnNetworkDespawn()
	{
		base.OnNetworkDespawn();
		inputAction.Player.Jump.started -= Jump;
		inputAction.Player.Jump.canceled -= Jump;
		inputAction.Player.Disable();
	}

	private void GetInput()
	{
		if (!(driver.Value != -1 && IsOwner)) return;

		moveVec = inputAction.Player.Move.ReadValue<Vector2>();
	}

	private void SetInput(Vector2 moveVec)
	{
		if (!(driver.Value != -1 && IsOwner)) return;

		Debug.Log(moveVec);
		move.Move(moveVec);
		
	}

	private void Jump(InputAction.CallbackContext context)
	{
		if (context.started) move.SetBrake(true);
		else if (context.canceled) move.SetBrake(false);
	}

	public void InteractVehicle(GameObject player)
	{
		if (driver.Value == -1)
		{
			EnterVehicle(player);
			return;
		}
		else if (driver.Value==(long)NetworkManager.Singleton.LocalClientId)
		{
			ExitVehicle(player);
			return;
		}

	}

	private void EnterVehicle(GameObject player)
	{
		NetworkObject playerNO = player.GetComponent<NetworkObject>();
		RequestOwnershipServerRpc(NetworkManager.Singleton.LocalClientId, playerNO);
		player.GetComponent<PlayerMovement>().enabled = false;
		player.GetComponent<Rigidbody>().isKinematic = true;
		player.GetComponent<CapsuleCollider>().enabled = false;

	}

	[ClientRpc]
	private void ClientTeleportClientRpc(NetworkObjectReference playerRef)
	{
		if (playerRef.TryGet(out NetworkObject playerNO))
		{
			if (!playerNO.IsOwner) return;
			var nt = playerNO.GetComponent<NetworkTransform>();
			nt.Teleport((new Vector3(0f, 1.5f, 0f)), transform.rotation,
						playerNO.transform.localScale);
		}
	}

	[ServerRpc(RequireOwnership = false)]
	private void RequestOwnershipServerRpc(ulong clientId, NetworkObjectReference playerRef)
	{

		networkObject.ChangeOwnership(clientId);
		driver.Value = (long)clientId;

		Debug.Log($"서버: {clientId}번 클라이언트에게 차량 소유권을 넘기고 탑승 처리함.");

		if (playerRef.TryGet(out NetworkObject playerNO))
		{
			var nt = playerNO.GetComponent<NetworkTransform>();
			nt.enabled = false;
			playerNO.TrySetParent(gameObject, false);
			ClientTeleportClientRpc(playerRef);
		}
	}

	private void ExitVehicle(GameObject player)
	{

		NetworkObject playerNO = player.GetComponent<NetworkObject>();
		RemoveOwnershipServerRpc(playerNO);

		player.GetComponent<PlayerMovement>().enabled = true;
		player.GetComponent<Rigidbody>().isKinematic = false;
		player.GetComponent<CapsuleCollider>().enabled = true;

		player.GetComponent<NetworkTransform>().enabled = true;
	}

	[ServerRpc(RequireOwnership = false)]
	private void RemoveOwnershipServerRpc(NetworkObjectReference playerRef)
	{
		driver.Value = -1;
		networkObject.RemoveOwnership();

		if (playerRef.TryGet(out NetworkObject playerNO))
		{
			playerNO.TryRemoveParent();
		}
	}

	private void Update()
	{
		GetInput();
	}

	private void FixedUpdate()
	{
		SetInput(moveVec);
	}
}
