using UnityEngine;

public abstract class BaseWeatherStateSO : StaticEventStateSO
{
    public sealed override void EnterState(BaseStateManager stateManager)
    {
        if (stateManager is WeatherManager weatherManager)
        {
            EnterWeatherState(weatherManager);
        }
    }


    public sealed override void ExitState(BaseStateManager stateManager)
    {
        if (stateManager is WeatherManager weatherManager)
        {
            ExitWeatherState(weatherManager);
        }
    }
    // [Header("Transition Settings")]
    // [SerializeField] private float transitionDuration;

    // public float TransitionDuration { get => transitionDuration; }
    public void EnterWeatherState(WeatherManager weatherManager)
    {
        weatherManager.OnWeatherChanged();
    }
    public void ExitWeatherState(WeatherManager weatherManager)
    {
        weatherManager.IsSwitchState = false;
    }
    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        // Ép kiểu để truy cập các biến đặc thù của WeatherManager
        if (stateManager is WeatherManager weatherManager)
        {
            switch (conditionKey)
            {
                case "IsNextNormalWeather":
                    return weatherManager.IsSwitchState && weatherManager.currentWeather.CurrentWeather.GetKey() == "NormalWeather";
                case "IsNextHotWeather":
                    return weatherManager.IsSwitchState && weatherManager.currentWeather.CurrentWeather.GetKey() == "HotWeather";
                case "IsNextStormyWeather":
                    return weatherManager.IsSwitchState && weatherManager.currentWeather.CurrentWeather.GetKey() == "StormyWeather";
                case "IsNextRainyWeather":
                    return weatherManager.IsSwitchState && weatherManager.currentWeather.CurrentWeather.GetKey() == "RainyWeather";
                case "IsNextSnowyWeather":
                    return weatherManager.IsSwitchState && weatherManager.currentWeather.CurrentWeather.GetKey() == "SnowyWeather";

            }
        }

        return false;
    }
}