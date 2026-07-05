using UnityEngine;

[CreateAssetMenu(fileName = "FastForwardTimeState", menuName = "State/Time/FastForwardState")]
public class FastForwardTimeStateSO : BaseActiveTimeStateSO
{
    public override void EnterTimeState(TimeManager timeManager)
    {

    }
    public override void UpdateTimeState(TimeManager timeManager)
    {

    }

    public override void ExitTimeState(TimeManager timeManager)
    {
        timeManager.SetIsFastForward(false);
        timeManager.TargetTimeFastForward = 0;
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is TimeManager timeManager)
        {
            switch (conditionKey)
            {
                case "IsNormal":
                    return timeManager.TimeAndDate.Hour == timeManager.TargetTimeFastForward;
            }
        }
        return false;
    }
}