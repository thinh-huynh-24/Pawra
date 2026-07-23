using UnityEngine;

public abstract class BasePlayerStateSO : ActiveEventStateSO
{
    sealed override public void EnterState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerController player)
            EnterPlayerState(player);
    }

    sealed override public void UpdateState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerController player)
            UpdatePlayerState(player);
    }

    sealed override public void FixedUpdateState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerController player)
            FixedUpdateState(player);
    }

    sealed override public void ExitState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerController player)
            ExitPlayerState(player);
    }

    // Hàm ảo cho phép các SO State tự quyết định có dùng Tool/Interact không
    public virtual void OnInteractInput(PlayerController player) { }

    public abstract void EnterPlayerState(PlayerController player);
    public abstract void UpdatePlayerState(PlayerController player);
    public abstract void ExitPlayerState(PlayerController player);
    public abstract void FixedUpdateState(PlayerController player);
}