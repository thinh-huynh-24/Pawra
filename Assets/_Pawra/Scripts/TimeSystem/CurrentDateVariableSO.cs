using UnityEngine;

[CreateAssetMenu(fileName = "CurrentDateData", menuName = "Shared Variables/Current Date Variable")]
public class CurrentDateVariableSO : ScriptableObject
{
    [Tooltip("Ngày và Năm hiện tại trong game")]
    public DateInfo Value;
}