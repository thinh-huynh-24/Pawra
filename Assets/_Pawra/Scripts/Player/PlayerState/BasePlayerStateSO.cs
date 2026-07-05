using System.Collections.Generic;
using UnityEngine;

public abstract class BasePlayerStateSO : ActiveEventStateSO
{

    sealed override public void EnterState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerMoveControl playerMoveControl)
        {
            EnterPlayerState(playerMoveControl);
        }
    }

    sealed override public void UpdateState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerMoveControl playerMoveControl)
        {
            UpdatePlayerState(playerMoveControl);
        }
    }

    sealed override public void FixedUpdateState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerMoveControl playerMoveControl)
        {
            FixedUpdateState(playerMoveControl);
        }
    }

    sealed override public void ExitState(BaseStateManager stateManager)
    {
        if (stateManager is PlayerMoveControl playerMoveControl)
        {
            ExitPlayerState(playerMoveControl);
        }
    }

    public abstract void EnterPlayerState(PlayerMoveControl playerMoveControl);
    public abstract void UpdatePlayerState(PlayerMoveControl playerMoveControl);
    public abstract void ExitPlayerState(PlayerMoveControl playerMoveControl);
    public abstract void FixedUpdateState(PlayerMoveControl playerMoveControl);

}