using UnityEngine;

[CreateAssetMenu(fileName = "IdlePlayerState", menuName = "Player/States/Idle")]
public class IdlePlayerStateSO : BasePlayerStateSO
{
    public override void EnterPlayerState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.IsIdle = true;
    }

    public override void UpdatePlayerState(PlayerMoveControl playerMoveControl)
    {

    }

    public override void FixedUpdateState(PlayerMoveControl playerMoveControl)
    {

    }

    public override void ExitPlayerState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.IsIdle = false;
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is PlayerMoveControl playerMoveControl)
        {
            switch (conditionKey)
            {
                case "IsIdle":
                    return false; // Always return false for IsIdle condition in IdlePlayerStateSO
                case "IsWalking":
                    return playerMoveControl.GetMoveInput() != Vector2.zero;
                case "IsSprinting":
                    return false; // Always return false for IsSprinting condition in IdlePlayerStateSO
                default:
                    Debug.LogWarning($"Condition '{conditionKey}' not found in BasePlayerStateSO.");
                    return false;
            }
        }
        return false;
    }
}