using UnityEngine;

[CreateAssetMenu(fileName = "WeatherStateDatabase", menuName = "Database/WeatherStateDatabase")]
public class WeatherStateDatabase : BaseDatabaseSO<BaseWeatherStateSO, string>, IStateDatabase
{
    public bool TryGet(string key, out BaseState state)
    {
        if (base.TryGet(key, out BaseWeatherStateSO weatherState))
        {
            state = weatherState;
            return true;
        }
        state = null;
        return false;
    }
}