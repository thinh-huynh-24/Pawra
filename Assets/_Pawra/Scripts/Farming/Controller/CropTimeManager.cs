using System.Collections.Generic;
using UnityEngine;
using System;

public class CropTimeManager : MonoBehaviour
{
    public static CropTimeManager Instance { get; private set; }

    // Danh sách toàn bộ các ô đất đang có Hạt giống hoặc Cây trồng
    private List<CropPlotData> activeCrops = new List<CropPlotData>();

    [SerializeField] private int DriedTimeLimit = 60;

    // Sự kiện bắn ra khi có bất kỳ cây nào thay đổi trạng thái (Để View cập nhật hình ảnh)

    public TimeInfoParameterEventChannelSO onTimeTickEventChannel;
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
    public void ProcessTimeTick(TimeInfo time)
    {
        // Quét ngược từ cuối danh sách lên (chuẩn tối ưu hóa)
        for (int i = activeCrops.Count - 1; i >= 0; i--)
        {
            CropPlotData crop = activeCrops[i];
            crop.PlantedCrop?.UpdateGrowth(1); // Cập nhật tiến trình phát triển của cây trồng
            crop.WaterLevelChanged(-1); // Giảm mức nước đi 1 đơn vị mỗi lần tick
            if (crop.WaterLevel <= 0)
            {
                crop.CropPlotStateChanged(CropPlotState.Dried); // Thay đổi trạng thái ô đất sang Dried
                crop.DriedTimeCont++;
                if (crop.DriedTimeCont >= DriedTimeLimit)
                {
                    // Cây chết khô
                    Debug.Log($"[CropManager] Cây tại {crop.GridPosition} đã chết khô!");
                    crop.PlantedCrop.CropPlantsStateChanged(CropPlantsState.Dead);
                    crop.DriedTimeCont = 0; // Reset bộ đếm thời gian khô
                    UnregisterCrop(crop); // Hủy đăng ký cây trồng này khỏi CropTimeManager
                }
            }
            else
            {
                crop.DriedTimeCont = 0; // Reset bộ đếm nếu có nước
            }
        }

        //Debug.Log($"[CropManager] Đã xử lý thời gian cho {activeCrops.Count} cây trồng!");
    }
}