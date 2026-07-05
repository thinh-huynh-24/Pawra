using UnityEngine;
using System;

[CreateAssetMenu(menuName = "Events/Void Event Channel")]
public class VoidEventChannelSO : ScriptableObject
{
    // Không dùng tham số T
    private event Action OnEventRaised;

    public void RegisterListener(Action listener)
    {
        if (listener != null) OnEventRaised += listener;
    }

    public void UnregisterListener(Action listener)
    {
        if (listener != null) OnEventRaised -= listener;
    }

    public void RaiseEvent()
    {
        // Kích hoạt sự kiện không tham số
        OnEventRaised?.Invoke();
    }

    private void OnDisable()
    {
        // Tránh Memory Leak khi ScriptableObject bị reset
        OnEventRaised = null;
    }
}