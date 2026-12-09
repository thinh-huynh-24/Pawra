using UnityEngine;

[CreateAssetMenu(fileName = "MovementData", menuName = "Player/MovementData")]
public class MovementDataSO : ScriptableObject
{
    [Header("Movement Settings")]
    public float MoveSpeed;
    public float SprintSpeed;
    public int SprintStaminaCost;
    public float JogSpeed; // Tốc độ chạy chậm hơn sprint, nhưng nhanh hơn walk
}