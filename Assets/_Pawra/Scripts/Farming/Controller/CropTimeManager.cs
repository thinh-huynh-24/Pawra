using System.Collections.Generic;
using UnityEngine;
using System;

public class CropTimeManager : MonoBehaviour
{
    public static CropTimeManager Instance { get; private set; }

    // Danh sách toàn bộ các ô đất đang có Hạt giống hoặc Cây trồng
    private List<CropPlotData> activeCrops = new List<CropPlotData>();

    [SerializeField] private int DriedTimeLimit = 60;

    [Header("Environment")]
    [SerializeField] private CurrentSeasonVariableSO currentSeason;
    [SerializeField] private CurrentWeatherVariableSO currentWeather;

    public SeasonType CurrentSeason => currentSeason != null ? currentSeason.Value : SeasonType.Spring;
    public string CurrentWeather => currentWeather != null ? currentWeather.Value : "";

    public GameDateTimeParameterEventChannelSO onTimeTickEventChannel;
    //public event Action<CropPlotData> OnCropUpdated;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        if (onTimeTickEventChannel != null)
        {
            onTimeTickEventChannel.RegisterListener(ProcessTimeTick);
        }
    }

    private void OnDisable()
    {
        if (onTimeTickEventChannel != null)
        {
            onTimeTickEventChannel.UnregisterListener(ProcessTimeTick);
        }
    }

    public void RegisterCrop(CropPlotData crop)
    {
        if (!activeCrops.Contains(crop))
            activeCrops.Add(crop);
    }

    public void UnregisterCrop(CropPlotData crop)
    {
        if (activeCrops.Contains(crop))
            activeCrops.Remove(crop);
    }

    // ===============================================
    // HÀM NÀY SẼ ĐƯỢC GỌI BỞI HỆ THỐNG THỜI GIAN CỦA BẠN 
    // (Ví dụ: Chuyển ngày mới, hoặc mỗi 1 giờ in-game)
    // ===============================================
    public void ProcessTimeTick(GameDateTime time)
    {

        if (activeCrops.Count == 0)
            return; // Không có cây trồng nào để xử lý

        bool isRaining = CurrentWeather == "Rain" || CurrentWeather == "Storm";

        // Quét ngược từ cuối danh sách lên (chuẩn tối ưu hóa)
        for (int i = activeCrops.Count - 1; i >= 0; i--)
        {
            CropPlotData crop = activeCrops[i];

            if (isRaining)
            {
                // Nếu trời mưa, đất luôn tự động được tưới
                crop.WaterLevelChanged(1);
            }
            else
            {
                // Không mưa thì giảm mức nước
                crop.WaterLevelChanged(-1);
            }

            // Truyền Mùa hiện tại vào để cập nhật tiến trình phát triển của cây trồng
            crop.PlantedCrop?.UpdateGrowth(1, CurrentSeason);

            if (crop.WaterLevel <= 0)
            {
                crop.CropPlotStateChanged(CropPlotState.Dried); // Thay đổi trạng thái ô đất sang Dried

                if (crop.PlantedCrop != null)
                {
                    crop.DriedTimeCont++;
                    if (crop.DriedTimeCont >= DriedTimeLimit)
                    {
                        if (crop.PlantedCrop.CurrentState != CropPlantsState.Dead)
                        {
                            crop.PlantedCrop.CropPlantsStateChanged(CropPlantsState.Dead);
                        }
                    }
                }
            }
        }
    }
}