using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class BaseEventStateSO : BaseState
{
    [SerializeField] public List<VoidEventTransition> voidEventTransitions;
    private List<Action> _voidActions = new List<Action>();
    public override void EnterState(BaseStateManager stateManager)
    {
        base.EnterState(stateManager);
        foreach (var trans in voidEventTransitions)
        {
            if (trans.eventChannel == null) continue;
            Action callback = () => stateManager.SwitchState(trans.targetStateKey);
            trans.eventChannel.RegisterListener(callback);
            _voidActions.Add(callback);
        }
    }

    public override void ExitState(BaseStateManager stateManager)
    {
        base.ExitState(stateManager);
        for (int i = 0; i < voidEventTransitions.Count; i++)
        {
            if (voidEventTransitions[i].eventChannel != null)
                voidEventTransitions[i].eventChannel.UnregisterListener(_voidActions[i]);
        }
        _voidActions.Clear();
    }
}