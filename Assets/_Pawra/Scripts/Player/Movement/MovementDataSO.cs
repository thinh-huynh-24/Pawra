using UnityEngine;

[CreateAssetMenu(fileName = "MovementData", menuName = "Player/MovementData")]
public class MovementDataSO : ScriptableObject
{
    [Header("Movement Settings")]
    public float MoveSpeed;
    public float SprintSpeed;
    public int SprintStaminaCost;
}