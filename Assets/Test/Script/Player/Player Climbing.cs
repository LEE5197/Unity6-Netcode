using UnityEngine;
using System.Collections;

public class PlayerClimbing : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody rigid;
    private bool isJump = false;
	
	public float rayDist = 1f;
    public float distance = 2f;
	public Vector3 startPos = new Vector3(0f, 0f, 0.45f);

	private void Awake()
	{
        rigid = GetComponent<Rigidbody>();
	}

    public void Move(Vector2 moveInput)
    {
        if (isJump) return;
        Vector3 origin = transform.position + transform.up * startPos.y + transform.forward * startPos.z;

        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, rayDist, wallLayer))
        {
            Quaternion targetRotation = Quaternion.LookRotation(-hit.normal);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10 * Time.deltaTime);

            Vector3 targetPosition = hit.point + (hit.normal * distance);
            transform.position = Vector3.Lerp(transform.position, targetPosition, 5 * Time.deltaTime);

            Vector3 moveDir = transform.right * moveInput.x + transform.up * moveInput.y;
            rigid.linearVelocity = moveDir * speed;
        }
        else
        {
            rigid.linearVelocity = Vector3.zero;
        }
    }

    public void Jump()
	{
        if (isJump) return;
        StartCoroutine(JumpRoutine());
        rigid.AddForce(Vector3.up * jumpForce);
	}

    private IEnumerator JumpRoutine()
	{
        isJump = true;
        yield return new WaitForSeconds(0.5f);
        isJump = false;
	}

    public bool IsWall()
	{
        Vector3 origin = transform.position + startPos;

        return Physics.Raycast(origin, transform.forward, out RaycastHit hit, rayDist, wallLayer);
    }

}