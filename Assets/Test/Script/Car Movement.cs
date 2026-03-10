using UnityEngine;

public class CarMovement : MonoBehaviour
{
    public float motorForce = 1500f;
    public float brakeForce = 2000f; // 브레이크 힘 증가
    public float maxSteerAngle = 30f;
    public WheelCollider[] driveWheels;

    public void Move(float vertical, float horizontal)
    {
        float motor = vertical * motorForce;
        float steer = horizontal * maxSteerAngle;

        for (int i = 0; i < driveWheels.Length; i++)
        {
            // 입력이 없으면 브레이크를 걸고, 있으면 풉니다.
            if (vertical == 0 && horizontal == 0)
            {
                driveWheels[i].brakeTorque = brakeForce;
                driveWheels[i].motorTorque = 0;
            }
            else
            {
                driveWheels[i].brakeTorque = 0;
                driveWheels[i].motorTorque = motor;
            }
        }

        // 조향 설정 (앞바퀴 2개가 0, 1번이라고 가정)
        if (driveWheels.Length >= 2)
        {
            driveWheels[0].steerAngle = steer;
            driveWheels[1].steerAngle = steer;
        }
    }
}