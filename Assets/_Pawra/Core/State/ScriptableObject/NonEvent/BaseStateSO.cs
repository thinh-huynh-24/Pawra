using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class BaseState : BaseDataSO
{
    [SerializeField] public List<StateTransition> transitions;

    public virtual void EnterState(BaseStateManager stateManager) { }
    public virtual void ExitState(BaseStateManager stateManager) { }

    public void CheckTransitions(BaseStateManager stateManager)
    {
        foreach (var trans in transitions)
        {
            if (EvaluateCondition(stateManager, trans.conditionKey))
            {
                stateManager.SwitchState(trans.targetStateKey);
                return;
            }
        }
    }

    protected abstract bool EvaluateCondition(BaseStateManager stateManager, string conditionKey);
}