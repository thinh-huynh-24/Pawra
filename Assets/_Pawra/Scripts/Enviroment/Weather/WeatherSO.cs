using UnityEngine;



[CreateAssetMenu(fileName = "WeatherSO", menuName = "Save/WeatherSO")]
public class WeatherSO : ScriptableObject
{
    [Header("Thời tiết hiện tại")]
    [SerializeField] private BaseWeatherStateSO currentWeather;
    [Header("Thời gian duration của thời tiết hiện tại")]

    [SerializeField] private int duration = 0;


    public BaseWeatherStateSO CurrentWeather { get => currentWeather; }
    public int Duration { get => duration; }
    public void SetCurrentWeather(BaseWeatherStateSO weatherState)
    {
        currentWeather = weatherState;

    }
    public void SetDuration(int newDuration)
    {
        duration = newDuration;
    }
}