using UnityEngine;

// Các struct này được dùng để định nghĩa các điều kiện chuyển trạng thái và sự kiện chuyển trạng thái
[System.Serializable]
public struct StateTransition
{
    public string conditionKey;
    public string targetStateKey;
}

[System.Serializable]
public struct SingleEventTransition<T>
{
    public BaseSingleParameterEventChannelSO<T> eventChannel;
    public string targetStateKey;
}

[System.Serializable]
public struct VoidEventTransition
{
    public VoidEventChannelSO eventChannel;
    public string targetStateKey;
}
