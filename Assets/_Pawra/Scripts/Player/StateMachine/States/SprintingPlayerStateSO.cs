using UnityEngine;

[CreateAssetMenu(fileName = "SprintingPlayerState", menuName = "Player/States/Sprint")]
public class SprintingPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        // Debug.Log("Enter Sprinting State");
        playerController.IsSprinting = true; // Đặt trạng thái Sprinting khi vào trạng thái này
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
                    playerController.Anim.SetFloat("RunVariable", 1f, 0.1f, Time.deltaTime);
                }
                else if (playerController.currentToolVariable.currentTool is IToolItemData toolData2 && toolData2.ToolType == FarmTool.Hoe)
                {
                    playerController.Anim.SetFloat("RunVariable", 2f, 0.1f, Time.deltaTime);
                }

            }
            else
            { playerController.Anim.SetFloat("RunVariable", 0f, 0.1f, Time.deltaTime); }
        }
        playerController.MoveComponent.HandleMovement(playerController.IsSprinting);
    }



    public override void ExitPlayerState(PlayerController playerController)
    {
        playerController.IsSprinting = false; // Reset trạng thái Sprinting khi thoát khỏi trạng thái này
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