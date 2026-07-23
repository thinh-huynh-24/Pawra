using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    // --- KHAI BÁO CÁC BIẾN CẦN LƯU Ở ĐÂY ---
    public TimeInfo currentTime;
    public DateInfo currentDay;

    // THÊM: Dữ liệu Mùa
    public SeasonSaveData currentSeasonData;

    // THÊM: Dữ liệu thời tiết
    public string currentWeatherKey;
    public int currentWeatherDuration;

    // Hàm khởi tạo này sẽ chạy khi bạn tạo file Save MỚI (New Game)
    public GameData()
    {
        currentTime = new TimeInfo { Hour = 6, Minute = 0 }; // Mặc định 6:00 sáng
        currentDay = new DateInfo { Day = 1, Year = 1 };     // Mặc định ngày 1, năm 1

        // THÊM: Mặc định mùa khi tạo game mới
        currentSeasonData = new SeasonSaveData();

        // THÊM: Mặc định thời tiết khi tạo game mới
        currentWeatherKey = "NormalWeather"; // Đảm bảo Key này khớp với tên thời tiết mặc định của bạn
        currentWeatherDuration = 5;          // Vài giờ nắng đầu game
    }
}