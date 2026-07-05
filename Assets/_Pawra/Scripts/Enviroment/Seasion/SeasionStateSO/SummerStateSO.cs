using UnityEngine;
[CreateAssetMenu(fileName = "SummerStateSO", menuName = "State/Season/SummerStateSO")]
public class SummerStateSO : SeasonStateSO
{
    override protected bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is SeasonManager seasonManager)
        {
            switch (conditionKey)
            {
                case "IsAutumn":
                    return seasonManager.IsNextSeasonReady;
            }
        }
        return false;
    }

}