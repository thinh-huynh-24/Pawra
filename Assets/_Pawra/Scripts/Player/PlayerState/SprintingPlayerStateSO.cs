using UnityEngine;

[CreateAssetMenu(fileName = "SprintingPlayerState", menuName = "Player/States/Sprint")]
public class SprintingPlayerStateSO : BasePlayerStateSO
{
    [Header("Stamina Settings")]
    [SerializeField] private int staminaCostPerSecond = 1;
    [Header("Stamina Controller")]
    [SerializeField] private TickLogicSO staminaTickLogicSO;
    [SerializeField] private float staminaTickInterval = 1f;
    [SerializeField] private float staminaTime = 0f;
    [Header("Events when Stamina Changes")]
    [SerializeField] private IntParameterEventChannelSO onDecreaseStamina;

    public override void EnterPlayerState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.MoveControlData.SetSprinting(true);
        staminaTime = 0f;
    }

    public override void UpdatePlayerState(PlayerMoveControl playerMoveControl)
    {
        if (staminaTickLogicSO.ShouldTick(ref staminaTime, staminaTickInterval))
        {
            onDecreaseStamina.RaiseEvent(-staminaCostPerSecond);
        }
    }

    public override void FixedUpdateState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.MovePlayer(playerMoveControl.GetMoveInput(), playerMoveControl.GetPlayerRigidbody(), playerMoveControl.GetCameraTransform());
    }


    public override void ExitPlayerState(PlayerMoveControl playerMoveControl)
    {
        playerMoveControl.MoveControlData.SetSprinting(false);
        staminaTime = 0f;
    }

    public int GetStaminaCostPerSecond()
    {
        return staminaCostPerSecond;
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
                    return !playerMoveControl.CanSprint && playerMoveControl.GetMoveInput() != Vector2.zero || playerMoveControl.CurrentStamina < GetStaminaCostPerSecond();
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