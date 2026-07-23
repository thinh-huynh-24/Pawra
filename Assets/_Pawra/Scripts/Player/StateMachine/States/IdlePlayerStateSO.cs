using UnityEngine;

[CreateAssetMenu(fileName = "IdlePlayerState", menuName = "Player/States/Idle")]
public class IdlePlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerController playerController)
    {
        Debug.Log("[IdlePlayerStateSO] Enter Idle State");
    }

    public override void UpdatePlayerState(PlayerController playerController) { }

    public override void FixedUpdateState(PlayerController playerController) { }

    public override void ExitPlayerState(PlayerController playerController) { }

    // Khi đang Idle thì được phép Tương tác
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
                case "IsWalking":
                    return playerController.MoveInput != Vector2.zero && !playerController.IsSprinting;
                case "IsSprinting":
                    return playerController.IsSprinting && playerController.MoveInput != Vector2.zero;
                default:
                    return false;
            }
        }
        return false;
    }
}