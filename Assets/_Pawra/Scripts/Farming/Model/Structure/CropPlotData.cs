using UnityEngine;

public enum CropPlotState
{
    Dried,          // Đất cỏ chưa xới
    Wet,        // Đất đã được tưới nước
}

[System.Serializable]
public class CropPlotData : StructureData, IFarmToolTarget, IFarmItemReceiver
{
    [Header("Dữ liệu Cây trồng")]
    public CropPlotState CurrentState { get; set; }
    public int WaterLevel { get; set; } = 0;
    public int DriedTimeCont { get; set; } = 0;

    public CropPlantsData PlantedCrop { get; set; }

    public event System.Action<BaseItemDataSO, int> OnLootDropped;

    public event System.Action<CropPlotState> OnCropPlotStateChanged;
    public void CropPlotStateChanged(CropPlotState state)
    {
        CurrentState = state;
        OnCropPlotStateChanged?.Invoke(CurrentState);
    }
    public event System.Action<int> OnWaterLevelChanged;
    public void WaterLevelChanged(int amount)
    {
        WaterLevel = Mathf.Clamp(WaterLevel + amount, 0, 100);
        OnWaterLevelChanged?.Invoke(WaterLevel);
    }


    public CropPlotData(Vector2Int position, StructureDataSO structureDataSO, FarmGridArea parentGridArea)
        : base(position, structureDataSO, parentGridArea)
    {
        CropPlotStateChanged(CropPlotState.Dried);
        WaterLevelChanged(0);
        CropTimeManager.Instance.RegisterCrop(this);
    }

    public event System.Action OnNewPlantCrop;
    public event System.Action OnCropRemoved;
    public bool NewPlantCrop(CropDataSO cropDataSO)
    {
        if (PlantedCrop == null && (CurrentState == CropPlotState.Wet || CurrentState == CropPlotState.Dried))
        {
            PlantedCrop = new CropPlantsData(GridPosition, cropDataSO, this);
            DriedTimeCont = 0;
            OnNewPlantCrop?.Invoke();
            return true; // Trồng thành công
        }
        return false; // Không thể trồng cây
    }

    // 1. KHI BỊ CÔNG CỤ TÁC ĐỘNG
    public bool OnToolHit(FarmTool tool)
    {
        bool success = false;
        if (tool == FarmTool.Hoe)
        {
            CropTimeManager.Instance.UnregisterCrop(this);
            ParentGridArea.RemoveStructure(GridPosition);
            success = true; // Xóa công trình thành công
        }
        else if (tool == FarmTool.WateringCan && (CurrentState == CropPlotState.Dried || CurrentState == CropPlotState.Wet))
        {
            // Kiểm tra mùa đông: Nếu là mùa đông thì không thể tưới nước
            if (CropTimeManager.Instance != null && CropTimeManager.Instance.CurrentSeason == SeasonType.Winter)
            {
                Debug.Log("[CropPlotData] Mùa đông nước bị đóng băng, không thể tưới!");
                return false;
            }

            Debug.Log($"[CropPlotData] Tưới nước cho ô đất tại {GridPosition}. Mức nước trước: {WaterLevel}");
            WaterLevelChanged(20); // Tăng mức nước lên 20 đơn vị
            success = true; // Tưới nước thành công
        }
        return success;
    }

    // 2. KHI NHẬN HẠT GIỐNG TỪ TAY NGƯỜI CHƠI
    public bool TryReceiveItem(BaseItemDataSO itemData)
    {
        if ((CurrentState == CropPlotState.Wet || CurrentState == CropPlotState.Dried) && itemData is SeedItemDataSO seedData)
        {
            return NewPlantCrop(seedData.CropData); // Gieo hạt giống vào ô đất (trả về true nếu thành công)
        }
        return false;
    }

    // 3. KHI TƯƠNG TÁC (Ấn phím E / Chuột phải)
    public void OnInteract(InteractComponent interactComponent)
    {
        //Debug.Log($"[CropPlotData] Player tương tác với ô đất tại {GridPosition}, trạng thái hiện tại: {CurrentState}");

        HotbarSlot currentSlot = interactComponent.CurrentEquippedItem;
        BaseItemDataSO itemData = currentSlot?.itemData;
        int quantity = currentSlot?.quantity ?? 0;

        if (PlantedCrop != null && PlantedCrop.CurrentState == CropPlantsState.Dead)
        {
            //Debug.Log($"Nhổ cây chết {PlantedCrop.PlantedCrop.name}!");
            PlantedCrop = null;
            DriedTimeCont = 0;
            OnCropRemoved?.Invoke();
            return;
        }

        if (PlantedCrop != null && PlantedCrop.CurrentState == CropPlantsState.ReadyToHarvest)
        {
            //Debug.Log($"Thu hoạch thành công {PlantedCrop.PlantedCrop.name}!");

            // Nếu bạn có hệ thống rớt đồ ra ngoài không gian thì dùng cái này:
            ItemSpawner.Instance.SpawnItem(interactComponent.transform.position, PlantedCrop.PlantedCrop.harvestedItem, PlantedCrop.PlantedCrop.harvestedAmount);

            // Xóa cây, trở về đất đã xới
            PlantedCrop.HarvestCrop();
            PlantedCrop = null;
            DriedTimeCont = 0;
            OnCropRemoved?.Invoke();
        }

        // Nếu đất trống, đang cầm hạt giống và bấm tương tác
        if ((CurrentState == CropPlotState.Dried || CurrentState == CropPlotState.Wet) && PlantedCrop == null && itemData != null && quantity > 0)
        {
            if (itemData is SeedItemDataSO)
            {
                if (TryReceiveItem(itemData))
                {
                    interactComponent.OnUseItem(1); // Trừ 1 hạt giống khỏi Balo
                }
            }
        }
    }

}