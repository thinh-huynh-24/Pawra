using UnityEngine;

[CreateAssetMenu(fileName = "Interact", menuName = "Player/States/Interact")]
public class InteractPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        playerController.IsInteracting = true;
        playerController.Anim.SetBool("OnInteract", true);
    }

    public override void UpdatePlayerState(PlayerController playerController)
    {
        // Cần gọi HandleMovement để áp dụng trọng lực. Truyền true để KHÓA di chuyển ngang và đứng khựng lại
        playerController.MoveComponent.HandleMovement(false, false, false, true);
    }

    public override void ExitPlayerState(PlayerController playerController)
    {
        playerController.IsInteracting = false;
        playerController.Anim.SetBool("OnInteract", false);
    }

    public void OnInteractAnimationEnded(PlayerController playerController)
    {
        playerController.Interaction?.Interact();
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