using System;
using UnityEngine;

public abstract class RequestChannelSO<TRequest, TResponse>
    : ScriptableObject
{
    public Func<TRequest, TResponse> OnRequest;

    public TResponse Request(TRequest request)
    {
        if (OnRequest == null)
        {
            Debug.LogError($"{name} has no listener");
            return default;
        }

        return OnRequest.Invoke(request);
    }
}