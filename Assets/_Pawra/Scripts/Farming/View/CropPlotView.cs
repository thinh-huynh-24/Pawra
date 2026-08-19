using UnityEngine;

public class CropPlotView : StructureView, IInteractable
{
    [Header("Hình ảnh Đất")]
    public Material dirtMaterial;
    [Header("Điểm neo cây trồng")]
    public Transform cropAnchor; // Một GameObject rỗng đặt làm điểm mọc cây

    private GameObject currentCropPlant; // Mô hình cây trồng hiện tại

    public override void Initialize(StructureData data)
    {
        base.Initialize(data);
        dirtMaterial = GetComponent<Renderer>().material;
        if (Data is CropPlotData cropData)
        {
            cropData.OnWaterLevelChanged += HandleWaterLevelUpdated;
            // Đồng bộ visual mặt đất ngay khi khởi tạo
            HandleWaterLevelUpdated(cropData.WaterLevel);

            // Đồng bộ visual cây trồng ngay khi khởi tạo (Load Game)
            if (cropData.PlantedCrop != null)
            {
                cropData.PlantedCrop.OnCropPlantsStateChanged += HandleCropPlantsUpdated;
                HandleCropPlantsUpdated(cropData.PlantedCrop.CurrentState);
            }

            cropData.OnNewPlantCrop += () =>
            {
                if (cropData.PlantedCrop != null)
                {
                    cropData.PlantedCrop.OnCropPlantsStateChanged += HandleCropPlantsUpdated;
                    HandleCropPlantsUpdated(cropData.PlantedCrop.CurrentState);
                }
            };
            cropData.OnCropRemoved += HandleCropRemoved;
        }
    }

    void OnDestroy()
    {
        if (Data is CropPlotData cropData)
        {
            // cropData.OnCropPlotStateChanged -= HandleCropPlotUpdated;
            cropData.OnWaterLevelChanged -= HandleWaterLevelUpdated;
            cropData.OnCropRemoved -= HandleCropRemoved;
        }
    }

    // private void HandleCropPlotUpdated(CropPlotState state)
    // {
    //     if (Data is CropPlotData cropData)
    //     {
    //         // Cập nhật hình ảnh đất dựa trên trạng thái của CropPlot
    //         if (state == CropPlotState.Dried)
    //         {
    //             dirtMaterial.SetFloat("_Smoothness", 0.1f); // Ví dụ: Thay đổi giá trị shader để hiển thị đất khô
    //         }
    //         else if (state == CropPlotState.Wet)
    //         {
    //             // Thay đổi hình ảnh đất sang đã tưới nước
    //             dirtMaterial.SetFloat("_Smoothness", 0.4f); // Ví dụ: Thay đổi giá trị shader để hiển thị đất ẩm
    //         }
    //     }
    // }

    private void HandleWaterLevelUpdated(int waterLevel)
    {
        // Cập nhật hình ảnh đất dựa trên mức nước
        if (waterLevel <= 0)
        {
            dirtMaterial.SetFloat("_Smoothness", 0.1f); // Đất khô
        }
        else if (waterLevel > 0 && waterLevel < 60)
        {
            dirtMaterial.SetFloat("_Smoothness", 0.2f); // Đất ẩm
        }
        else if (waterLevel >= 60 && waterLevel < 100)
        {
            dirtMaterial.SetFloat("_Smoothness", 0.6f); // Đất rất ẩm
        }
    }

    private void HandleCropPlantsUpdated(CropPlantsState newState)
    {
        Debug.Log($"[CropPlotView] Cập nhật hình ảnh cây trồng tại {Data.GridPosition} sang trạng thái: {newState}");
        if (Data is CropPlotData cropData)
        {
            // Xóa mô hình cây cũ nếu có
            if (currentCropPlant != null)
            {
                Destroy(currentCropPlant);
                currentCropPlant = null;
            }

            // Tạo mô hình cây mới dựa trên trạng thái của cây trồng
            if (cropData.PlantedCrop != null)
            {
                if (newState == CropPlantsState.Seeded)
                {
                    // Tạo mô hình cây dựa trên dữ liệu cây trồng
                    GameObject cropPrefab = cropData.PlantedCrop.PlantedCrop.seedPrefab;
                    if (cropPrefab != null)
                    {
                        currentCropPlant = Instantiate(cropPrefab, cropAnchor.position, Quaternion.identity, cropAnchor);
                    }
                }
                else if (newState == CropPlantsState.Growing)
                {
                    GameObject cropPrefab = cropData.PlantedCrop.PlantedCrop.cropPrefab;
                    if (cropPrefab != null)
                    {
                        currentCropPlant = Instantiate(cropPrefab, cropAnchor.position, Quaternion.identity, cropAnchor);
                    }
                }
                else if (newState == CropPlantsState.ReadyToHarvest)
                {
                    GameObject cropPrefab = cropData.PlantedCrop.PlantedCrop.harvestPrefab;
                    if (cropPrefab != null)
                    {
                        currentCropPlant = Instantiate(cropPrefab, cropAnchor.position, Quaternion.identity, cropAnchor);
                    }
                }
                else if (newState == CropPlantsState.Dead)
                {
                    GameObject cropPrefab = cropData.PlantedCrop.PlantedCrop.deadPrefab;
                    if (cropPrefab != null)
                    {
                        currentCropPlant = Instantiate(cropPrefab, cropAnchor.position, Quaternion.identity, cropAnchor);
                    }
                }
            }
        }
    }

    public void OnInteract(InteractComponent InteractComponent)
    {
        if (Data is CropPlotData cropData)
        {
            cropData.OnInteract(InteractComponent);
        }
    }

    private void HandleCropRemoved()
    {
        if (currentCropPlant != null)
        {
            Destroy(currentCropPlant);
            currentCropPlant = null;
        }
    }
}