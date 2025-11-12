using System;
using UnityEngine;


[Serializable]
public struct AircraftValue
{
    public float pitch;
    public float yaw; 
    public float roll;
    public float throttle;
}

[RequireComponent(typeof(Rigidbody))]
public class AircraftPhysics : MonoBehaviour
{
    [Header("Aircraft Value")]
    public AircraftData aircraftData;
    public AircraftValue nowValue;
    private Rigidbody rb;
    private AircraftInputHandler inputHandler;

    [Space]
    [Header("Event Channels")]
    public EventChannelSO uiEventChannel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputHandler = gameObject.GetComponent<AircraftInputHandler>();
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // 고정된
    private void FixedUpdate()
    {
        rb.useGravity = nowValue.throttle <= 5f;
        Move();
        Rotate();

        uiEventChannel.RaiseEvent();
    }

    void Rotate()
    {
        //var: 암시적 형식 지역 변수
        if (inputHandler.IsManipulating)
        {
            var rotateValue = new Vector3(
                aircraftData.pitchPower * inputHandler.PitchValue,
                aircraftData.yawPower * inputHandler.YawValue,
                aircraftData.rollPower * inputHandler.RollValue
                ) * Time.fixedDeltaTime;

            nowValue.pitch += rotateValue.x;
            nowValue.pitch = Mathf.Clamp(nowValue.pitch, -aircraftData.maxPitchPower, aircraftData.maxPitchPower);

            nowValue.yaw += rotateValue.y;
            nowValue.yaw = Mathf.Clamp(nowValue.yaw, -aircraftData.maxYawPower, aircraftData.maxYawPower);

            nowValue.roll += rotateValue.z;
            nowValue.roll = Mathf.Clamp(nowValue.roll, -aircraftData.maxRollPower, aircraftData.maxRollPower);
        }
        else
        {
            nowValue.pitch = Mathf.MoveTowards(nowValue.pitch, 0f, aircraftData.pitchPower * Time.fixedDeltaTime);
            nowValue.yaw = Mathf.MoveTowards(nowValue.yaw, 0f, aircraftData.yawPower * Time.fixedDeltaTime);
            nowValue.roll = Mathf.MoveTowards(nowValue.roll, 0f, aircraftData.rollPower * Time.fixedDeltaTime);
        }

        var result = Quaternion.Euler(nowValue.pitch * Time.fixedDeltaTime, nowValue.yaw * Time.fixedDeltaTime, nowValue.roll * Time.fixedDeltaTime);
        rb.MoveRotation(rb.rotation * result);
    }

    void Move()
    {
        if (Mathf.Abs(inputHandler.ThrottleValue) > 0.01f)
        {
            nowValue.throttle += inputHandler.ThrottleValue * Time.fixedDeltaTime * aircraftData.throttle;
        }
        else
        {
            nowValue.throttle = Mathf.MoveTowards(nowValue.throttle, 0f, aircraftData.throttle * Time.fixedDeltaTime);
        }
        nowValue.throttle = Mathf.Clamp(nowValue.throttle, 0f, aircraftData.maxThrottle);

        if(nowValue.throttle > 0.01f)
        {
            rb.AddForce(transform.forward * nowValue.throttle, ForceMode.Force);
        }

        if(rb.linearVelocity.magnitude > aircraftData.maxThrottle)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * aircraftData.throttle;
        }

        //rb.MovePosition(transform.position + transform.forward * nowValue.throttle * Time.fixedDeltaTime);
    }
}
