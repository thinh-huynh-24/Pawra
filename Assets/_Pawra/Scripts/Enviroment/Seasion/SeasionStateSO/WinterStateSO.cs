using UnityEngine;
[CreateAssetMenu(fileName = "WinterStateSO", menuName = "State/Season/WinterStateSO")]
public class WinterStateSO : SeasonStateSO
{
    override protected bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is SeasonManager seasonManager)
        {
            switch (conditionKey)
            {
                case "IsSpring":
                    return seasonManager.IsNextSeasonReady;
            }
        }
        return false;
    }
}