using UnityEngine;

public abstract class SeasonStateSO : StaticEventStateSO
{
    // Ghi đè (override) các hàm của BaseState nhưng đóng chúng lại (sealed) 
    // và chuyển hướng sang các hàm mới có sẵn SeasonManager
    public sealed override void EnterState(BaseStateManager stateManager)
    {
        if (stateManager is SeasonManager seasonManager)
        {
            EnterSeasonState(seasonManager);
        }
    }

    public sealed override void ExitState(BaseStateManager stateManager)
    {
        if (stateManager is SeasonManager seasonManager)
        {
            ExitSeasonState(seasonManager);
        }
    }

    [Header("Season State")]
    [SerializeField] private SeasonPresetSO seasonPreset;
    // [SerializeField] private string nextSeasonStateKey;
    public void EnterSeasonState(SeasonManager seasonManager)
    {
        seasonManager.OnSeasonChanged(seasonPreset.Data);
        seasonManager.OnSeasonWeatherChanged(seasonPreset.Weather);
    }

    public void ExitSeasonState(SeasonManager seasonManager)
    {
        seasonManager.SetNextSeasonReady(false);
    }
    // override protected bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    // {
    //     if (stateManager is SeasonManager seasonManager)
    //     {
    //         switch (conditionKey)
    //         {
    //             case "IsSpring":
    //                 return seasonManager.CurrentSeason.CurrentSeason.Info.SeasonType == SeasonType.Spring;
    //             case "IsSummer":
    //                 return seasonManager.CurrentSeason.CurrentSeason.Info.SeasonType == SeasonType.Summer;
    //             case "IsAutumn":
    //                 return seasonManager.CurrentSeason.CurrentSeason.Info.SeasonType == SeasonType.Autumn;
    //             case "IsWinter":
    //                 return seasonManager.CurrentSeason.CurrentSeason.Info.SeasonType == SeasonType.Winter;
    //         }
    //     }
    //     return false;
    // }

    public SeasonPresetSO SeasonPreset { get => seasonPreset; }
}