using UnityEngine;

[CreateAssetMenu(fileName = "NewSeasonConfig", menuName = "Environment/Season Config")]
public class SeasonConfigSO : ScriptableObject
{
    [Header("Thông tin cơ bản")]
    public SeasonType Season;
    public string SeasonName;
    public int DaysInSeason = 28;
    public bool isLastSeason = false;
    public WeatherProfileSO DefaultWeather;
}