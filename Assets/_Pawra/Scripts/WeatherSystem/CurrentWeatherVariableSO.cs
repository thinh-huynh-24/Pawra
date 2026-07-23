using UnityEngine;

[CreateAssetMenu(fileName = "CurrentWeatherData", menuName = "Shared Variables/Current Weather Variable")]
public class CurrentWeatherVariableSO : ScriptableObject
{
    [Tooltip("Key của thời tiết hiện tại (VD: Sunny, Rain, Snow)")]
    public string Value;
}