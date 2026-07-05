using UnityEngine;


[System.Serializable]
public struct SeasonData
{
    // Giữ private với bên ngoài để bảo vệ dữ liệu, chỉ hiển thị trên Inspector
    [SerializeField] private string seasonName;
    [SerializeField] private int dayToChangeSeason;
    //[SerializeField] private SeasonStateSO nextSeason;
    [SerializeField] private bool isLastSeason;

    // Cung cấp cổng ĐỌC (Get) và GHI (Set) có kiểm soát thông qua Property
    public string SeasonName { get => seasonName; set => seasonName = value; }

    public int DayToChangeSeason
    {
        get => dayToChangeSeason;
        // Đảm bảo tính bao đóng: Chặn không cho set số ngày âm
        set => dayToChangeSeason = Mathf.Max(1, value);
    }

    //public SeasonStateSO NextSeason { get => nextSeason; set => nextSeason = value; }
    public bool IsLastSeason { get => isLastSeason; }
    public bool IsLastDayOfSeason(int currentDay)
    {
        return currentDay >= dayToChangeSeason;
    }
}

[System.Serializable]
public struct WeatherChanceData
{
    [Range(0, 1)][SerializeField] private float normalChance;
    [Range(0, 1)][SerializeField] private float rainyChance;
    [Range(0, 1)][SerializeField] private float snowyChance;
    [Range(0, 1)][SerializeField] private float stormyChance;
    [Range(0, 1)][SerializeField] private float hotChance;

    // Các Property giúp scale hệ thống dễ dàng
    public float NormalChance { get => normalChance; set => normalChance = Mathf.Clamp01(value); }
    public float RainyChance { get => rainyChance; set => rainyChance = Mathf.Clamp01(value); }
    public float SnowyChance { get => snowyChance; set => snowyChance = Mathf.Clamp01(value); }
    public float StormyChance { get => stormyChance; set => stormyChance = Mathf.Clamp01(value); }
    public float HotChance { get => hotChance; set => hotChance = Mathf.Clamp01(value); }
}



// =================================================================
// CLASS SCRIPTABLE OBJECT CHÍNH
// =================================================================

[CreateAssetMenu(fileName = "SeasonPresetSO", menuName = "Season/SeasonPresetSO")]
public class SeasonPresetSO : ScriptableObject
{
    [Header("=== CẤU HÌNH THEO NHÓM ===")]
    [SerializeField] private SeasonData seasonData;
    [SerializeField] private WeatherChanceData weatherChance;

    // --- CÁC CỔNG GIAO TIẾP TRỌN GÓI (C# PROPERTIES) ---
    // Thay vì dùng hàm Get/Set dài dòng, dùng Property giúp code clear hơn rất nhiều

    public SeasonData Data { get => seasonData; }
    public WeatherChanceData Weather { get => weatherChance; }

}