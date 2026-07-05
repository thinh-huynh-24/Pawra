using UnityEngine;
[System.Serializable]
public struct PlayerMoveControlData
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private bool isSprinting;
    [SerializeField] private bool isWalking;

    public float MoveSpeed { get => moveSpeed; }
    public float SprintSpeed { get => sprintSpeed; }
    public bool IsSprinting { get => isSprinting; set => isSprinting = value; }
    public bool IsWalking { get => isWalking; set => isWalking = value; }
}
[CreateAssetMenu(fileName = "PlayerMoveData", menuName = "Player/Move Data")]
public class PlayerMoveDataSO : ScriptableObject
{
    [SerializeField] private PlayerMoveControlData moveControlData;
    public PlayerMoveControlData MoveControlData { get => moveControlData; set => moveControlData = value; }
    public void SetSprinting(bool value)
    {
        moveControlData.IsSprinting = value;
    }
    public void SetWalking(bool value)
    {
        moveControlData.IsWalking = value;
    }
}