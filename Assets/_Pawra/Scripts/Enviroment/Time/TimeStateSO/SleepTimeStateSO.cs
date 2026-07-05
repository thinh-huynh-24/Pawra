using UnityEngine;

[CreateAssetMenu(fileName = "SleepTimeState", menuName = "State/Time/SleepState")]
public class SleepTimeStateSO : BaseActiveTimeStateSO
{
    public override void EnterTimeState(TimeManager timeManager)
    {

    }
    public override void UpdateTimeState(TimeManager timeManager)
    {

    }

    public override void ExitTimeState(TimeManager timeManager)
    {

    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is TimeManager timeManager)
        {
            switch (conditionKey)
            {
                case "IsMorning":
                    return timeManager.TimeAndDate.Hour >= 6 && timeManager.TimeAndDate.Hour < 12;
            }
        }
        return false;
    }
}