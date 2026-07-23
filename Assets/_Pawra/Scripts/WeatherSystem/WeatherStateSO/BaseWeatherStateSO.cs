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

    public void EnterWeatherState(WeatherManager weatherManager)
    {
        // Khi enter, phát event 
        // (Nếu bạn đã gọi OnWeatherChanged ở Manager, có thể bỏ gọi ở đây)
    }

    public void ExitWeatherState(WeatherManager weatherManager)
    {
        weatherManager.IsSwitchState = false;
    }

    protected override bool EvaluateCondition(BaseStateManager stateManager, string conditionKey)
    {
        if (stateManager is WeatherManager weatherManager)
        {
            // Thay vì hardcode từng loại, ta chỉ cần kiểm tra xem thời tiết tiếp theo 
            // có KEY trùng với condition yêu cầu không

            // Ví dụ conditionKey bạn truyền vào Node Editor là "NormalWeather"
            if (weatherManager.IsSwitchState && weatherManager.activeWeather != null)
            {
                return weatherManager.activeWeather.GetKey() == conditionKey;
            }
        }
        return false;
    }
}