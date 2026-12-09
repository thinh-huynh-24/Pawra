using UnityEngine;

[CreateAssetMenu(fileName = "UseTool", menuName = "Player/States/UseTool")]
public class UseToolPlayerStateSO : BasePlayerStateSO
{
    private float stateStartTime = 0f;

    public override void EnterPlayerState(PlayerController playerController)
    {
        playerController.IsUsingTool = true;
        playerController.Anim.SetBool("OnUseTools", true);
        stateStartTime = Time.time;
    }

    public override void UpdatePlayerState(PlayerController playerController)
    {
        if (playerController.currentToolVariable?.currentTool is IToolItemData toolData)
        {
            if (playerController.currentToolVariable?.currentTool.ToolType == FarmTool.WateringCan)
            {
                Debug.Log("[UseToolPlayerStateSO] Current tool is Watering Can. Setting ToolVariable to 1.");
                playerController.Anim.SetFloat("UseToolsVariable", 0f);
            }
            else if (playerController.currentToolVariable?.currentTool.ToolType == FarmTool.Hoe)
            {
                Debug.Log("[UseToolPlayerStateSO] Current tool is Hoe. Setting ToolVariable to 2.");
                playerController.Anim.SetFloat("UseToolsVariable", 1f);
            }
        }

        // Bỏ đoạn tắt OnUseTools sớm đi vì nó sẽ kích hoạt transition về Idle sớm hơn dự kiến.
        // Chỉ để lại Fallback thời gian dài để chống kẹt.

        // Cần gọi HandleMovement để áp dụng trọng lực. Truyền true để KHÓA di chuyển ngang và đứng khựng lại
        playerController.MoveComponent.HandleMovement(false, false, false, true);

        // Fallback: Nếu kẹt trong state này quá 2 giây mà Animation Event bị bỏ qua, tự động thoát (chống đứng hình)
        if (Time.time - stateStartTime > 2.0f)
        {
            // Debug.Log("[UseToolPlayerStateSO] Animation Event bị skip, tự động kích hoạt lối thoát!");
            playerController.OnToolAnimationEnded();
        }
    }


    public override void ExitPlayerState(PlayerController playerController)
    {
        playerController.IsUsingTool = false;
        playerController.Anim.SetBool("OnUseTools", false);
    }

    public void OnToolAnimationUse(PlayerController playerController)
    {
        playerController.ToolComponent?.UseCurrentTool();
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerController playerController)
        {
            // Tạm thời vô hiệu hóa chuyển trạng thái tự động dựa trên MoveInput
            // để tránh việc vừa vào state UseTool đã bị thoát ngay lập tức.
            // Việc thoát state UseTool sẽ do Animation Event (OnToolAnimationEnded) đảm nhiệm.

            // switch (conditionKey)
            // {
            //     case "IsIdle":
            //         return playerController.MoveInput == Vector2.zero;
            //     case "IsWalking":
            //         return playerController.MoveInput != Vector2.zero && !playerController.IsSprinting;
            //     case "IsSprinting":
            //         return playerController.MoveInput != Vector2.zero && playerController.IsSprinting;
            //     default:
            //         return false;
            // }
        }
        return false;
    }
}