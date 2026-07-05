using UnityEngine;
using UnityEngine.InputSystem;


[CreateAssetMenu(fileName = "NormalTimeState", menuName = "State/Time/NormalState")]
public class NormalTimeState : BaseActiveTimeStateSO
{

    public override void EnterTimeState(TimeManager timeManager)
    {

    }
    public override void UpdateTimeState(TimeManager timeManager)
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            timeManager.SetIsFastForward(true);

            if (timeManager.TimeAndDate.Hour + 5 >= 24)
            {
                timeManager.TargetTimeFastForward = (timeManager.TimeAndDate.Hour + 5) % 24;
            }
            else
            {
                timeManager.TargetTimeFastForward = timeManager.TimeAndDate.Hour + 5;
            }
        }

    }
    public override void ExitTimeState(TimeManager timeManager)
    {

    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        // Ép kiểu để truy cập các biến đặc thù của TimeManager
        if (stateManager is TimeManager timeManager)
        {
            switch (conditionKey)
            {
                case "IsNight":
                    return timeManager.TimeAndDate.Hour >= 22 || timeManager.TimeAndDate.Hour < 6;
                case "IsFastForward":
                    return timeManager.IsFastForward;
            }
        }

        return false;
    }
}