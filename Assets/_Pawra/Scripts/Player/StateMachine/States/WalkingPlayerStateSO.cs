using UnityEngine;

[CreateAssetMenu(fileName = "WalkingPlayerState", menuName = "Player/States/Walk")]
public class WalkingPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        // Debug.Log("Enter Walking State");
        playerController.IsWalking = true; // Đặt trạng thái Walking khi vào trạng thái này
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
                    playerController.Anim.SetFloat("WalkVariable", 2f, 0.1f, Time.deltaTime);
                }
                else if (playerController.currentToolVariable.currentTool is IToolItemData toolData2 && toolData2.ToolType == FarmTool.Hoe)
                {
                    playerController.Anim.SetFloat("WalkVariable", 3f, 0.1f, Time.deltaTime);
                }

            }
            else
            { playerController.Anim.SetFloat("WalkVariable", 1f, 0.1f, Time.deltaTime); }
        }
        playerController.MoveComponent.HandleMovement(playerController.IsSprinting);
    }



    public override void ExitPlayerState(PlayerController playerController)
    {
        playerController.IsWalking = false; // Reset trạng thái Walking khi thoát khỏi trạng thái này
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