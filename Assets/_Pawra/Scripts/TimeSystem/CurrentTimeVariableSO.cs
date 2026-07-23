using UnityEngine;
[CreateAssetMenu(fileName = "CurrentTimeData", menuName = "Shared Variables/Current Time Variable")]
public class CurrentTimeVariableSO : ScriptableObject
{
    [Tooltip("Giờ và phút hiện tại trong game")]
    public TimeInfo Value;
}