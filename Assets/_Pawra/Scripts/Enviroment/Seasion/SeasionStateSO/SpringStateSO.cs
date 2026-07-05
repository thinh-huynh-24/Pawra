using UnityEngine;

[CreateAssetMenu(fileName = "SpringStateSO", menuName = "State/Season/SpringStateSO")]
public class SpringStateSO : SeasonStateSO
{
    override protected bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is SeasonManager seasonManager)
        {
            switch (conditionKey)
            {
                case "IsSummer":
                    return seasonManager.IsNextSeasonReady;
            }
        }
        return false;
    }

}