using UnityEngine;
using UnityEngine.InputSystem;


public class AircraftInputHandler: MonoBehaviour
{
    // Y축 회전
    public float YawValue { get; private set; }
    // X축 회전
    public float PitchValue { get; private set; }

    // Z축 회전
    public float RollValue {  get; private set; }

    public float ThrottleValue { get; private set; }

    public bool IsManipulating {
        get
        {

            return YawValue != 0 || PitchValue != 0 || RollValue != 0;
        }
    }

    public bool IsBrake { get; private set; }

    void OnYaw(InputValue value)
    {
        YawValue = value.Get<float>();
    }

    void OnPitch(InputValue value)
    {
        PitchValue = value.Get<float>();
    }

    void OnRoll(InputValue value)
    {
        RollValue = value.Get<float>();
    }

    void OnThrottle(InputValue value)
    {
        ThrottleValue = value.Get<float>();
    }

    void OnBrake(InputValue value)
    {
        IsBrake = value.Get<bool>();
    }
}
