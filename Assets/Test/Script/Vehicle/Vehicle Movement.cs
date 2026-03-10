using UnityEngine;

public class VehicleMovement : MonoBehaviour
{
    private Rigidbody rigid;
	private float currentSteerAngle;
	private bool isBraking;

	public float motorForce = 100f;
	public float brakeForce = 1000f;
	public float maxSteerAngle = 30f;

	public WheelCollider frontLeftWheelCollider;
	public WheelCollider frontRightWheelCollider;
	public WheelCollider rearLeftWheelCollider;
	public WheelCollider rearRightWheelCollider;

	private void Awake()
	{
		rigid = GetComponent<Rigidbody>();
	}

	public void Move(Vector2 moveVec)
	{
		frontLeftWheelCollider.motorTorque = moveVec.y * motorForce;
		frontRightWheelCollider.motorTorque = moveVec.y * motorForce;
		HandleSteering(moveVec);

		ApplyBraking();
	}

	private void ApplyBraking()
	{
		if (isBraking)
		{
			frontLeftWheelCollider.brakeTorque = brakeForce;
			frontRightWheelCollider.brakeTorque = brakeForce;
			rearLeftWheelCollider.brakeTorque = brakeForce;
			rearRightWheelCollider.brakeTorque = brakeForce;
		}
		else
		{
			frontLeftWheelCollider.brakeTorque = 0f;
			frontRightWheelCollider.brakeTorque = 0f;
			rearLeftWheelCollider.brakeTorque = 0f;
			rearRightWheelCollider.brakeTorque = 0f;
		}
	}

	private void HandleSteering(Vector2 moveVec)
	{
		currentSteerAngle = maxSteerAngle * moveVec.x;
		frontLeftWheelCollider.steerAngle = currentSteerAngle;
		frontRightWheelCollider.steerAngle = currentSteerAngle;
	}

	public void SetBrake(bool isPressed)
	{
		isBraking = isPressed;

		Debug.Log(isBraking);
	}
}
