using UnityEngine;

[CreateAssetMenu(fileName = "WalkingPlayerState", menuName = "Player/States/Walking")]
public class WalkingPlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.MoveControlData.SetWalking(true);
    }

    public override void UpdatePlayerState(PlayerMoveControl playerMoveControl)
    {

    }

    public override void FixedUpdateState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.MovePlayer(playerMoveControl.GetMoveInput(), playerMoveControl.GetPlayerRigidbody(), playerMoveControl.GetCameraTransform());
    }


    public override void ExitPlayerState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.MoveControlData.SetWalking(false);
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerMoveControl playerMoveControl)
        {
            switch (conditionKey)
            {
                case "IsIdle":
                    return playerMoveControl.GetMoveInput() == Vector2.zero;
                case "IsWalking":
                    return false; // Always return false for IsWalking condition in IdlePlayerStateSO
                case "IsSprinting":
                    return playerMoveControl.CanSprint && playerMoveControl.GetMoveInput() != Vector2.zero && playerMoveControl.CurrentStamina >= (playerMoveControl.GetCurrentState() as SprintingPlayerStateSO != null ? (playerMoveControl.GetCurrentState() as SprintingPlayerStateSO).GetStaminaCostPerSecond() : 0);
                default:
                    Debug.LogWarning($"Condition '{conditionKey}' not found in BasePlayerStateSO.");
                    return false;
            }
        }
        return false;
    }
}