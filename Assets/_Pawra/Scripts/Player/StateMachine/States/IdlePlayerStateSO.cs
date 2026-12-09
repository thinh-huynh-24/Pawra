using UnityEngine;

[CreateAssetMenu(fileName = "IdlePlayerState", menuName = "Player/States/Idle")]
public class IdlePlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        // Debug.Log("Enter Idle State");
        playerController.IsIdle = true; // Đặt trạng thái Idle khi vào trạng thái này
    }

    public override void UpdatePlayerState(PlayerController playerController)
    {

        if (playerController.Anim != null)
        {
            // Truyền vận tốc vào Animator với dampTime để chuyển đổi animation mượt mà
            playerController.Anim.SetFloat("Speed", playerController.MoveComponent.CurrentSpeed, 0.1f, Time.deltaTime);
        }

        // Cần gọi HandleMovement để áp dụng trọng lực ngay cả khi Idle
        playerController.MoveComponent.HandleMovement(false, false, false, true);
    }


    public override void ExitPlayerState(PlayerController playerController)
    {
        playerController.IsIdle = false; // Reset trạng thái Idle khi thoát khỏi trạng thái này
    }


    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerController playerController)
        {
            // switch (conditionKey)
            // {
            //     case "IsWalking":
            //         return playerController.MoveInput != Vector2.zero && !playerController.IsSprinting;
            //     case "IsSprinting":
            //         return playerController.IsSprinting && playerController.MoveInput != Vector2.zero;
            //     case "IsUsingTool":
            //         return playerController.IsUsingTool;
            //     default:
            //         return false;
            // }
        }
        return false;
    }
}