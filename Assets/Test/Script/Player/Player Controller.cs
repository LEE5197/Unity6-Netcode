using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerController : NetworkBehaviour
{
	private Rigidbody rigid;
	private Vector2 moveInput;
	public Transform cam { get; private set; }
	private PlayerInputAction inputAction;
	private PlayerDetectObject detect;
	private PlayerMovement move;
	private PlayerPackage package;
	private PlayerClimbing climb;

	private bool isClimb = false;
	private bool isRiding = false;
	public override void OnNetworkSpawn()
	{
		rigid = GetComponent<Rigidbody>();
		detect = GetComponent<PlayerDetectObject>();
		move = GetComponent<PlayerMovement>();
		package = GetComponent<PlayerPackage>();
		climb = GetComponent<PlayerClimbing>();

		climb.enabled = false;

		//Debug.Log($"[Spawn] ClientID: {OwnerClientId}, IsOwner: {IsOwner}");

		if (!IsOwner)
		{
			//rigid.isKinematic = true;
			return;
		}

		inputAction = new PlayerInputAction();
		inputAction.Player.Enable();
		inputAction.Player.Jump.started += Jump; 
		inputAction.Player.Jump.canceled += Jump;

		inputAction.Player.Interact.performed += Interact;

		inputAction.Player.Climbing.started += Climb;
		inputAction.Player.Climbing.performed += Climb;
		inputAction.Player.Climbing.canceled += Climb;

		cam = Camera.main.transform;

		var vcam = GameObject.FindAnyObjectByType<CinemachineCamera>();
		if (vcam != null)
		{
			vcam.Follow = transform;
			vcam.LookAt = transform;

			//virtual camera allocate
			vcam.Priority = 100;
			//Debug.Log($"ClientID {OwnerClientId}가 카메라를 차지했습니다!");
		}
	}

	public override void OnNetworkDespawn()
	{
		if (IsOwner && inputAction != null)
		{
			inputAction.Player.Jump.started -= Jump;
			inputAction.Player.Jump.canceled -= Jump;
			
			inputAction.Player.Interact.performed -= Interact;

			inputAction.Player.Climbing.started -= Climb;
			inputAction.Player.Climbing.performed -= Climb;
			inputAction.Player.Climbing.canceled -= Climb;

			inputAction.Player.Disable();
		}
	}

	private void Update()
	{
		if (!IsOwner) return;

		if (inputAction == null)
		{
			//Debug.LogWarning("IsOwner : true\n" + "No InputAction");
			return;
		}

		GetInput();

		if (isClimb && climb.IsWall())
		{
			climb.enabled = true;
			rigid.useGravity = false;
		}
		else
		{
			climb.enabled = false;
			rigid.useGravity = true;
		}
	}
	private void FixedUpdate()
	{
		if (!IsOwner || inputAction == null) return;

		if (climb.enabled)
		{
			climb.Move(moveInput);
		}
		else if (move.enabled)
		{
			move.Move(cam, moveInput);
		}

		detect.UpdateTarget();
		detect.HighlightTarget(cam);
	}

	private void GetInput()
	{
		moveInput = inputAction.Player.Move.ReadValue<Vector2>();
	}

	private void Jump(InputAction.CallbackContext context)
	{
		//바닥 판정 삽입 후 점프 로직 수정 필요
		if (context.started && climb.enabled) climb.Jump();
		else if (context.started && move.enabled) move.Jump();
	}

	private void Interact(InputAction.CallbackContext context)
	{
		if (!IsOwner) return;
		//detect.CheckObjectToInteract();
		if (detect.detectOB==PlayerDetectObject.detectedObject.package)
		{
			Debug.Log("package");
			package.GetPackage(detect.currentTarget);
		}
		else if (detect.detectOB == PlayerDetectObject.detectedObject.trunk)
		{
			Debug.Log("trunk");
			package.SetPackage(detect.currentTarget);
		}
		else if (detect.detectOB == PlayerDetectObject.detectedObject.vehicle)
		{
			Debug.Log("vehicle");
			detect.currentTarget.GetComponent<VehicleController>().InteractVehicle(gameObject);
		}
		else
		{
			//Debug.Log("no interact object");
		}
	}

	private void Climb(InputAction.CallbackContext context)
	{
		if (context.started) isClimb = true;
		if (context.canceled) isClimb = false;
	}
}

