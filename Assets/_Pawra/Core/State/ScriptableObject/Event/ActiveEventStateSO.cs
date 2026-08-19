using UnityEngine;
public abstract class ActiveEventStateSO : StaticEventStateSO
{
    public abstract void UpdateState(BaseStateManager stateManager);
}