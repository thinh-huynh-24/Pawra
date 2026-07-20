using UnityEngine;

public enum CropPlotState
{
    Dried,          // Đất cỏ chưa xới
    Wet,        // Đất đã được tưới nước
}

[System.Serializable]
public class CropPlotData : StructureData, IFarmToolTarget, IFarmItemReceiver, IInteractable
{
    [Header("Dữ liệu Cây trồng")]
    public CropPlotState CurrentState { get; set; }
    public int WaterLevel { get; set; } = 0;
    public int DriedTimeCont { get; set; } = 0;

    public CropPlantsData PlantedCrop { get; private set; }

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
    public bool NewPlantCrop(CropDataSO cropDataSO)
    {
        if (PlantedCrop == null && (CurrentState == CropPlotState.Wet || CurrentState == CropPlotState.Dried))
        {
            PlantedCrop = new CropPlantsData(GridPosition, cropDataSO, this);
            OnNewPlantCrop?.Invoke();
            return true; // Trồng thành công
        }
        return false; // Không thể trồng cây
    }

    // 1. KHI BỊ CÔNG CỤ TÁC ĐỘNG
    public bool OnToolHit(FarmTool tool)
    {
        bool success = false;
        if (tool == FarmTool.Shovel)
        {
            CropTimeManager.Instance.UnregisterCrop(this);
            ParentGridArea.RemoveStructure(GridPosition);
            success = true; // Xóa công trình thành công
        }
        else if (tool == FarmTool.WateringCan && (CurrentState == CropPlotState.Dried || CurrentState == CropPlotState.Wet))
        {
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
            NewPlantCrop(seedData.CropData); // Gieo hạt giống vào ô đất
            return true; // Trồng thành công (Balo sẽ bị trừ 1 hạt giống)
        }
        return false;
    }

    // 3. KHI TƯƠNG TÁC
    public void OnInteract(PlayerInteraction playerInteraction)
    {
        //Debug.Log($"[CropPlotData] Player tương tác với ô đất tại {GridPosition}, trạng thái hiện tại: {CurrentState}");
        BaseItemDataSO itemData = playerInteraction.HotbarController.GetCurrentItem();
        int quantity = playerInteraction.HotbarController.GetCurrentQuantity();

        if (PlantedCrop != null && PlantedCrop.CurrentState == CropPlantsState.ReadyToHarvest)
        {
            Debug.Log($"Thu hoạch thành công {PlantedCrop.PlantedCrop.name}!");
            // OnLootDropped?.Invoke(PlantedCrop.PlantedCrop.harvestedItem, 1); // Giả sử mỗi lần thu hoạch được 1 sản phẩm
            LootController.Instance.DropItemAtPosition(playerInteraction.transform.position, PlantedCrop.PlantedCrop.harvestedItem, 1);

            // Xóa cây, trở về đất đã xới
            PlantedCrop.HarvestCrop();
            //PlantedCrop = null;
        }

        if ((CurrentState == CropPlotState.Dried || CurrentState == CropPlotState.Wet) && PlantedCrop == null && itemData != null && quantity > 0)
        {
            if (itemData is SeedItemDataSO)
            {
                //Debug.Log($"Đang gieo hạt giống {itemData.name} tại ô đất {GridPosition}");
                if (TryReceiveItem(itemData))
                {
                    playerInteraction.HotbarController.RemoveActiveItem(1); // Trừ 1 hạt giống khỏi Balo
                }
            }

        }


    }

    // public void UpdateWaterLevel(int amount)
    // {
    //     WaterLevel = Mathf.Clamp(WaterLevel + amount, 0, 100);
    // }


}