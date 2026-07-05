using UnityEngine;
using System;

public abstract class BaseSingleParameterEventChannelSO<T> : ScriptableObject
{
    // Thêm từ khóa 'event' để đảm bảo an toàn, chỉ class này mới có quyền Invoke
    private event Action<T> OnEventRaised;

    public void RegisterListener(Action<T> listener)
    {
        if (listener != null) OnEventRaised += listener;
    }

    public void UnregisterListener(Action<T> listener)
    {
        if (listener != null) OnEventRaised -= listener;
    }

    public void RaiseEvent(T value)
    {
        // Sử dụng ?.Invoke() - cú pháp hiện đại và an toàn hơn
        OnEventRaised?.Invoke(value);
    }

    // Tự động xóa sạch các listener khi SO bị reset (tránh lỗi stale reference)
    private void OnDisable()
    {
        OnEventRaised = null;
    }
}