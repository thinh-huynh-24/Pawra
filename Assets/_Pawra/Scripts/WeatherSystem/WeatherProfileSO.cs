using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WeatherWeight
{
    public BaseWeatherStateSO weatherState;
    [Range(0, 100)] public float weightChance;
}

[CreateAssetMenu(fileName = "WeatherProfile", menuName = "Environment/Weather Profile")]
public class WeatherProfileSO : ScriptableObject
{
    [Header("Cấu hình tỉ lệ thời tiết")]
    public List<WeatherWeight> weatherWeights;

    // Hàm tiện ích: Tự động quay random ra 1 thời tiết dựa trên trọng số (weight)
    public BaseWeatherStateSO GetRandomWeather()
    {
        float totalWeight = 0;
        foreach (var w in weatherWeights)
        {
            totalWeight += w.weightChance;
        }

        // Nếu tổng tỉ lệ bằng 0 hoặc list trống, trả về null để báo lỗi/dùng mặc định
        if (totalWeight <= 0 || weatherWeights.Count == 0) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var w in weatherWeights)
        {
            cumulative += w.weightChance;
            if (roll <= cumulative)
            {
                return w.weatherState;
            }
        }
        return null;
    }
}