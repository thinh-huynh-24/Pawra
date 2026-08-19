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
            // Truyền trực tiếp vận tốc vật lý hiện tại vào Animator để chuyển đổi animation mượt mà nhất
            playerController.Anim.SetFloat("Speed", playerController.MoveComponent.CurrentSpeed);
            if (playerController.currentToolVariable.currentTool != null)
            {
                if (playerController.currentToolVariable.currentTool is IToolItemData toolData && toolData.ToolType == FarmTool.WateringCan)
                {
                    playerController.Anim.SetFloat("IdleVariable", 1f, 0.1f, Time.deltaTime);
                }
                else if (playerController.currentToolVariable.currentTool is IToolItemData toolData2 && toolData2.ToolType == FarmTool.Hoe)
                {
                    playerController.Anim.SetFloat("IdleVariable", 2f, 0.1f, Time.deltaTime);
                }

            }
            else
            { playerController.Anim.SetFloat("IdleVariable", 0f, 0.1f, Time.deltaTime); }
        }

        // Cần gọi HandleMovement để áp dụng trọng lực ngay cả khi Idle
        playerController.MoveComponent.HandleMovement(false);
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