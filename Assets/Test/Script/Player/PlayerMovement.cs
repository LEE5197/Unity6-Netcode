using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerMovement : NetworkBehaviour
{
    private Rigidbody rigid;
	
	[Header("Setting")]
    public float moveSpeed;
    public float jumpForce;
	public float rotationSpeed;

	private void Awake()
	{
		rigid = GetComponent<Rigidbody>();
	}
	public void Jump()
	{
		rigid.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
	}

	
	public void Move(Transform cam, Vector2 moveInput)
	{
		if (cam == null)
		{
			//Debug.Log("cam lost");
			return;
		}
		Vector3 forward = cam.forward;
		Vector3 right = cam.right;
		forward.y = 0f;
		right.y = 0;
		
		//calculate character move direction / move vector
		Vector3 move = forward.normalized * moveSpeed * moveInput.y +
					   right.normalized * moveSpeed * moveInput.x;

		move.y = rigid.linearVelocity.y;
		rigid.linearVelocity = move;

		//character rotation
		move.y = 0f;
		if (move.normalized.sqrMagnitude > 0.01f)
		{
			Quaternion targetRotation = Quaternion.LookRotation(move.normalized);
			transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
		}
	}
}
