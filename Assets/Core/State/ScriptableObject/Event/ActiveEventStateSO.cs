using UnityEngine;
public abstract class ActiveEventStateSO : StaticEventStateSO
{
    public abstract void UpdateState(BaseStateManager stateManager);
    public virtual void FixedUpdateState(BaseStateManager stateManager)
    {
        // Implementation for fixed update logic
    }
}