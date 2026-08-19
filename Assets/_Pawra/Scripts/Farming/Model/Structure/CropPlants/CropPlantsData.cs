using UnityEngine;

public enum CropPlantsState
{
    Seeded,         // Đã gieo hạt
    Growing,        // Đang lớn
    ReadyToHarvest, // Có thể thu hoạch
    Dead            // Cây chết khô
}

public class CropPlantsData
{
    public CropPlotData ParentCropPlot { get; set; }
    public CropDataSO PlantedCrop { get; set; }
    public CropPlantsState CurrentState { get; set; }
    public int GrowthProgress { get; set; } // Giá trị từ 0 đến 100, đại diện cho phần trăm tiến trình phát triển của cây
    public int GrowthDuration => PlantedCrop != null ? PlantedCrop.growthDuration : 0; // Thời gian cần để cây lớn lên (giây)
    //public int WaterLevel { get; private set; } // Mức nước từ 0 đến 100

    public event System.Action<CropPlantsState> OnCropPlantsStateChanged;
    public CropPlantsData(Vector2Int position, CropDataSO cropDataSO, CropPlotData parentGridArea)
    {
        this.PlantedCrop = cropDataSO;
        this.GrowthProgress = 0;
        this.ParentCropPlot = parentGridArea;
        CropPlantsStateChanged(CropPlantsState.Seeded);
    }



    public void UpdateGrowth(int time, SeasonType currentSeason)
    {
        if (ParentCropPlot.WaterLevel <= 0)
        {
            return;
        }

        // Kiểm tra xem mùa hiện tại có phù hợp với cây không
        if (PlantedCrop != null && PlantedCrop.seasons != null && !PlantedCrop.seasons.Contains(currentSeason))
        {
            // Trái mùa -> Cây không phát triển
            return;
        }

        if (CurrentState == CropPlantsState.Seeded || CurrentState == CropPlantsState.Growing)
        {
            GrowthProgress += time;

            if (GrowthProgress >= GrowthDuration && CurrentState != CropPlantsState.ReadyToHarvest)
            {
                GrowthProgress = 100;
                CropPlantsStateChanged(CropPlantsState.ReadyToHarvest);

            }
            else if (GrowthProgress >= (GrowthDuration * 0.3f) && CurrentState == CropPlantsState.Seeded)
            {
                CropPlantsStateChanged(CropPlantsState.Growing);
            }
        }
    }

    public void CropPlantsStateChanged(CropPlantsState newState)
    {
        if (CurrentState != newState)
        {
            CurrentState = newState;
            OnCropPlantsStateChanged?.Invoke(CurrentState);
        }
    }

    public void HarvestCrop()
    {
        if (CurrentState == CropPlantsState.ReadyToHarvest)
        {
            CropPlantsStateChanged(CropPlantsState.Dead);
        }
    }

}