using UnityEngine;

[CreateAssetMenu(fileName = "WalkingPlayerState", menuName = "Player/States/Walk")]
public class WalkingPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        Debug.Log("[WalkingPlayerStateSO] Enter Walking State");
    }

    public override void UpdatePlayerState(PlayerController playerController)
    {

    }

    public override void FixedUpdateState(PlayerController playerController)
    {
        playerController.MoveComponent.HandleMovement(playerController.IsSprinting);
    }

    public override void ExitPlayerState(PlayerController playerController) { }

    public override void OnInteractInput(PlayerController playerController)
    {
        if (playerController.Interaction != null)
            playerController.Interaction.TryInteract();
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerController playerController)
        {
            switch (conditionKey)
            {
                case "IsIdle":
                    return playerController.MoveInput == Vector2.zero; // Chỉ cần thế này là đủ
                case "IsSprinting":
                    return playerController.IsSprinting && playerController.MoveInput != Vector2.zero;
                default:
                    return false;
            }
        }
        return false;
    }
}