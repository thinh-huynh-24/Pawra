using UnityEngine;

[CreateAssetMenu(fileName = "JoggingPlayerState", menuName = "Player/States/Jogging")]
public class JoggingPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        // Debug.Log("Enter Jogging State");
        playerController.IsJogging = true; // Đặt trạng thái Jogging khi vào trạng thái này
    }

    public override void UpdatePlayerState(PlayerController playerController)
    {
        if (playerController.Anim != null)
        {
            // Truyền vận tốc vào Animator với dampTime để chuyển đổi animation mượt mà
            playerController.Anim.SetFloat("Speed", playerController.MoveComponent.CurrentSpeed, 0.1f, Time.deltaTime);
        }
        playerController.MoveComponent.HandleMovement(playerController.IsSprinting, playerController.IsJogging, playerController.IsWalking);
    }



    public override void ExitPlayerState(PlayerController playerController)
    {
        playerController.IsJogging = false; // Reset trạng thái Jogging khi thoát khỏi trạng thái này
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerController playerController)
        {
            switch (conditionKey)
            {
                case "IsIdle":
                    return playerController.MoveInput == Vector2.zero;
                default:
                    return false;
            }
        }
        return false;
    }
}