using UnityEngine;
[CreateAssetMenu(fileName = "AutumnStateSO", menuName = "State/Season/AutumnStateSO")]
public class AutumnStateSO : SeasonStateSO
{
    override protected bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is SeasonManager seasonManager)
        {
            switch (conditionKey)
            {
                case "IsWinter":
                    return seasonManager.IsNextSeasonReady;
            }
        }
        return false;
    }

}