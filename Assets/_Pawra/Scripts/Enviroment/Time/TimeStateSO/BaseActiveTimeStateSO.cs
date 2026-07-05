using UnityEngine;


public abstract class BaseActiveTimeStateSO : ActiveEventStateSO
{
    // Ghi đè (override) các hàm của BaseState nhưng đóng chúng lại (sealed) 
    // và chuyển hướng sang các hàm mới có sẵn TimeManager
    public sealed override void EnterState(BaseStateManager stateManager)
    {
        if (stateManager is TimeManager timeManager)
        {
            EnterTimeState(timeManager);
        }
    }
    public sealed override void UpdateState(BaseStateManager stateManager)
    {
        if (stateManager is TimeManager timeManager)
        {
            UpdateTimeState(timeManager);
        }
    }


    public sealed override void ExitState(BaseStateManager stateManager)
    {
        if (stateManager is TimeManager timeManager)
        {
            ExitTimeState(timeManager);
        }
    }
    [Header("Thông tin trạng thái thời gian")]
    [SerializeField] private float timeScale = 0f;
    // Các hàm vòng đời mới dành riêng cho hệ thống Thời gian
    public abstract void EnterTimeState(TimeManager timeManager);
    public abstract void UpdateTimeState(TimeManager timeManager);
    public abstract void ExitTimeState(TimeManager timeManager);
    public float GetTimeScale()
    {
        return timeScale;
    }
}