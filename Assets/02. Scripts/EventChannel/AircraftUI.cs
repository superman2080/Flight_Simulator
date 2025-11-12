using UnityEngine;
using UnityEngine.UI;

public class AircraftUI : EventListener
{
    [SerializeField] private Slider pitchValue;
    [SerializeField] private Slider yawValue;
    [SerializeField] private Slider rollValue;
    [SerializeField] private Slider throttleValue;

    private AircraftPhysics aircraft;

    private void Start()
    {
        aircraft ??= FindAnyObjectByType<AircraftPhysics>();

        InitSliders();
    }

    void InitSliders()
    {
        if (aircraft == null)
            return;

        var data = aircraft.aircraftData;
        pitchValue.minValue = -data.maxPitchPower;
        pitchValue.maxValue = data.maxPitchPower;

        yawValue.minValue = -data.maxYawPower;
        yawValue.maxValue = data.maxYawPower;

        rollValue.minValue = -data.maxRollPower;
        rollValue.maxValue = data.maxRollPower;

        throttleValue.maxValue = data.maxThrottle;
    }

    public void OnValueChanged()
    {
        var data = aircraft.aircraftData;

        pitchValue.value = Mathf.Clamp(aircraft.nowValue.pitch, -data.maxPitchPower, data.maxPitchPower);
        yawValue.value = Mathf.Clamp(aircraft.nowValue.yaw, -data.maxYawPower, data.maxYawPower);
        rollValue.value = Mathf.Clamp(aircraft.nowValue.roll, -data.maxRollPower, data.maxRollPower);

        throttleValue.value = Mathf.Clamp(aircraft.nowValue.throttle, 0, data.maxThrottle);
    }
}
