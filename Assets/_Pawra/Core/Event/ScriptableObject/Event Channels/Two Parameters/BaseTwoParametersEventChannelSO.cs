using UnityEngine;
using System;

public abstract class BaseTwoParametersEventChannelSO<T1, T2> : ScriptableObject
{
    private Action<T1, T2> OnEventRaised;

    public void RegisterListener(Action<T1, T2> listener) => OnEventRaised += listener;

    public void UnregisterListener(Action<T1, T2> listener) => OnEventRaised -= listener;

    public void RaiseEvent(T1 value1, T2 value2)
    {
        if (OnEventRaised != null)
        {
            OnEventRaised.Invoke(value1, value2);
        }
    }
}