using UnityEngine;

[CreateAssetMenu(fileName = "SprintingPlayerState", menuName = "Player/States/Sprint")]
public class SprintingPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        Debug.Log("[SprintingPlayerStateSO] Enter Sprinting State");
    }

    public override void UpdatePlayerState(PlayerController playerController)
    {

        playerController.StaminaComponent.ConsumeStaminaTick(1, 0.2f);
    }

    public override void FixedUpdateState(PlayerController playerController)
    {
        playerController.MoveComponent.HandleMovement(playerController.IsSprinting);
    }

    public override void ExitPlayerState(PlayerController playerController) { }
    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerController playerController)
        {
            switch (conditionKey)
            {
                case "IsIdle":
                    return playerController.MoveInput == Vector2.zero;
                case "IsWalking":
                    return playerController.MoveInput != Vector2.zero && !playerController.IsSprinting;
                default:
                    return false;
            }
        }
        return false;
    }
}