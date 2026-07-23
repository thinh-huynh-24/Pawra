using UnityEngine;

[System.Serializable]
public class SeasonSaveData
{
    [Tooltip("Mùa hiện tại")]
    public SeasonType CurrentSeason;

    [Tooltip("Ngày hiện tại trong mùa (1-31)")]
    public int CurrentDayInSeason;

    // Khởi tạo mặc định khi New Game
    public SeasonSaveData()
    {
        CurrentSeason = SeasonType.Spring;
        CurrentDayInSeason = 1;
    }
}