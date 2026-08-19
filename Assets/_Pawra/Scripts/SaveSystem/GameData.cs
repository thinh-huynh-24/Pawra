using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// --- DỮ LIỆU LƯU TRỮ CHO CÁC HỆ THỐNG MỚI ---

[System.Serializable]
public struct PlayerSaveData
{
    public Vector3 position;
}

[System.Serializable]
public struct InventorySlotSaveData
{
    public string itemID;
    public int quantity;
    public Vector2Int gridPosition;
    public int rotationIndex;
}

[System.Serializable]
public struct HotbarSlotSaveData
{
    public string itemID;
}

[System.Serializable]
public struct CropPlotSaveData
{
    public Vector2Int gridPosition;
    public string structureID; 
    public int waterLevel;
    public CropPlotState currentState;

    // Dữ liệu cây trồng (nếu có)
    public bool hasPlant;
    public string cropID;
    public CropPlantsState cropState;
    public int growthProgress;
}

[System.Serializable]
public class GameData
{
    // --- KHAI BÁO CÁC BIẾN CẦN LƯU Ở ĐÂY ---
    public GameDateTime currentDateTime;

    // THÊM: Dữ liệu Mùa
    public SeasonSaveData currentSeasonData;

    // THÊM: Dữ liệu thời tiết
    public string currentWeatherKey;
    public int currentWeatherDuration;

    // THÊM: Dữ liệu thể lực
    public int playerStamina;
    public int playerMaxStamina;

    // THÊM: Dữ liệu Vị trí Player
    public PlayerSaveData playerData;

    // THÊM: Dữ liệu Inventory
    public List<InventorySlotSaveData> inventoryData;

    // THÊM: Dữ liệu HotBar
    public List<HotbarSlotSaveData> hotbarData;

    // THÊM: Dữ liệu Farming
    public List<CropPlotSaveData> farmData;

    // Hàm khởi tạo này sẽ chạy khi bạn tạo file Save MỚI (New Game)
    public GameData()
    {
        currentDateTime = new GameDateTime { Hour = 6, Minute = 0, Day = 1, Year = 1 }; // Mặc định 6:00 sáng, ngày 1, năm 1

        // THÊM: Mặc định mùa khi tạo game mới
        currentSeasonData = new SeasonSaveData();

        // THÊM: Mặc định thời tiết khi tạo game mới
        currentWeatherKey = "NormalWeather"; // Đảm bảo Key này khớp với tên thời tiết mặc định của bạn
        currentWeatherDuration = 5;          // Vài giờ nắng đầu game

        // THÊM: Mặc định thể lực
        playerMaxStamina = 100;
        playerStamina = playerMaxStamina;

        // Khởi tạo các list trống
        inventoryData = new List<InventorySlotSaveData>();
        hotbarData = new List<HotbarSlotSaveData>();
        farmData = new List<CropPlotSaveData>();

        // Mặc định vị trí Player (Có thể sửa lại thành điểm Spawn của game)
        playerData = new PlayerSaveData { position = new Vector3(0, 0, 0) };
    }
}