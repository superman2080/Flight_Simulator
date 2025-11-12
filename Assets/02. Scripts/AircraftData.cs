using UnityEngine;

[CreateAssetMenu(fileName = "AircraftData", menuName = "Scriptable Objects/AircraftData")]
public class AircraftData : ScriptableObject
{
    // 초당 피치 변화값
    
    [Tooltip("초당 피치 변화값")] [Min(0)] public float pitchPower = 25f;
    [Tooltip("최대 피치 값")] [Min(0)] public float maxPitchPower = 50f;
    [Min(0)] public float rollPower = 25f;
    [Min(0)] public float maxRollPower = 50f;
    [Min(0)] public float yawPower = 12.5f;
    [Min(0)] public float maxYawPower = 12.5f;
    [Min(0)] public float throttle = 10f;
    [Min(0)] public float maxThrottle = 100f;
    [Min(0)] public float brakeSensitivity = 25f;
}
