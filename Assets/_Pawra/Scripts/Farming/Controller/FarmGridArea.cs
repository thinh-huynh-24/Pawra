using UnityEngine;
using System;

public class FarmGridArea : MonoBehaviour, ISaveable
{
    [Header("Cấu hình Lưới")]
    public int width = 10;
    public int height = 10;
    public float cellSize = 2f;

    [Header("Databases for Save/Load")]
    public StructureDataDataBase structureDatabase;
    public CropDataDatabaseSO cropDatabase;

    // SỬ DỤNG GRID3D CORE CỦA BẠN! Lưới này sẽ chứa các StructureData.
    private Grid3D<StructureData> grid;

    public event Action<StructureData, Vector2Int> OnStructurePlaced;
    public event Action<Vector2Int> OnStructureRemoved;


    private void Awake()
    {
        // Khởi tạo Grid3D. Hàm Func truyền vào sẽ trả về 'null' vì lúc đầu đất trống trơn.
        grid = new Grid3D<StructureData>(width, height, cellSize, transform.position,
            (BaseGrid<StructureData> g, int x, int y) => null);
    }

    // ==========================================
    // 1. CÁC HÀM TÍNH TOÁN TỌA ĐỘ (Ủy quyền cho Grid3D)
    // ==========================================

    public Vector2Int GetGridPosition(Vector3 worldPosition)
    {
        // Gọi hàm GetXY của Grid3D
        grid.GetXY(worldPosition, out int x, out int y);
        return new Vector2Int(x, y);
    }

    public Vector3 GetWorldPosition(Vector2Int gridPosition)
    {
        // Gọi GetWorldPosition của Grid3D (trả về góc dưới bên trái).
        // Ta cộng thêm cellSize/2 để đẻ công trình ra ngay TRUNG TÂM của ô đất.
        Vector3 cornerPos = grid.GetWorldPosition(gridPosition.x, gridPosition.y);
        return cornerPos + new Vector3(cellSize / 2f, 0, cellSize / 2f);
    }

    // ==========================================
    // 2. CÁC HÀM XỬ LÝ DỮ LIỆU CÔNG TRÌNH
    // ==========================================

    public StructureData GetStructureAt(Vector2Int gridPosition)
    {
        // Hàm GetValue của BaseGrid đã bao gồm sẵn đoạn check (x,y) có bị ra ngoài viền không! Rất tiện!
        return grid.GetValue(gridPosition.x, gridPosition.y);
    }

    public bool PlaceStructure(Vector2Int startPosition, StructureData structure, int structWidth = 1, int structHeight = 1)
    {
        // 1. Kiểm tra kẹt đất
        for (int x = 0; x < structWidth; x++)
        {
            for (int y = 0; y < structHeight; y++)
            {
                if (grid.GetValue(startPosition.x + x, startPosition.y + y) != null)
                    return false;
            }
        }
        // 2. Chấp nhận đặt công trình
        for (int x = 0; x < structWidth; x++)
        {
            for (int y = 0; y < structHeight; y++)
            {
                grid.SetValue(startPosition.x + x, startPosition.y + y, structure);
            }
        }
        // ========================== THAY ĐỔI Ở ĐÂY ==========================
        // 3. Phát loa thông báo: "Ê, tao vừa ghi Data xong ở ô này nè!"
        // Không tự đẻ 3D ở đây nữa. Trả lại sự trong sạch cho Lớp Data!
        OnStructurePlaced?.Invoke(structure, startPosition);
        // ====================================================================
        return true;


    }

    public bool RemoveStructure(Vector2Int startPosition, int structWidth = 1, int structHeight = 1)
    {
        // 1. Kiểm tra có công trình ở đó không
        for (int x = 0; x < structWidth; x++)
        {
            for (int y = 0; y < structHeight; y++)
            {
                if (grid.GetValue(startPosition.x + x, startPosition.y + y) == null)
                    return false;
            }
        }
        // 2. Chấp nhận xoá công trình
        for (int x = 0; x < structWidth; x++)
        {
            for (int y = 0; y < structHeight; y++)
            {
                grid.SetValue(startPosition.x + x, startPosition.y + y, null);
            }
        }
        // ========================== THAY ĐỔI Ở ĐÂY ==========================
        // 3. Phát loa thông báo: "Ê, tao vừa xóa Data xong ở ô này nè!"
        OnStructureRemoved?.Invoke(startPosition);
        // ====================================================================
        return true;
    }

    // Note: Bỏ luôn hàm OnDrawGizmos vì lớp Core/Grid của bạn có thể vẽ được nếu bạn viết thêm hàm DrawDebug cho nó sau này!
    [ExecuteInEditMode]
    void OnDrawGizmos()
    {
        if (grid != null)
        {
            grid.OnDrawGizmos();
        }
    }

    // ==========================================
    // TÍNH NĂNG SAVE/LOAD GAME (ISaveable)
    // ==========================================
    public void LoadData(GameData data)
    {
        if (structureDatabase == null || cropDatabase == null)
        {
            Debug.LogWarning("[FarmGridArea] Thiếu StructureDatabase hoặc CropDatabase, không thể Load Farming!");
            return;
        }

        structureDatabase.Initialize();
        cropDatabase.Initialize();

        // 1. Dọn dẹp nông trại cũ
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid.GetValue(x, y) != null)
                {
                    RemoveStructure(new Vector2Int(x, y));
                }
            }
        }

        // 2. Tái tạo lại từ file Save
        if (data.farmData != null)
        {
            foreach (var savedPlot in data.farmData)
            {
                if (structureDatabase.TryGet(savedPlot.structureID, out StructureDataSO structureSO))
                {
                    CropPlotData cropPlot = new CropPlotData(savedPlot.gridPosition, structureSO, this);
                    cropPlot.CurrentState = savedPlot.currentState;
                    cropPlot.WaterLevel = savedPlot.waterLevel;

                    // Nếu có trồng cây, tái tạo lại cây trồng
                    if (savedPlot.hasPlant && cropDatabase.TryGet(savedPlot.cropID, out CropDataSO cropSO))
                    {
                        cropPlot.NewPlantCrop(cropSO);
                        if (cropPlot.PlantedCrop != null)
                        {
                            cropPlot.PlantedCrop.CurrentState = savedPlot.cropState;
                            cropPlot.PlantedCrop.GrowthProgress = savedPlot.growthProgress;
                        }
                    }

                    PlaceStructure(savedPlot.gridPosition, cropPlot);
                }
            }
        }
    }

    public void SaveData(ref GameData data)
    {
        data.farmData.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                StructureData structure = grid.GetValue(x, y);
                if (structure != null && structure.GridPosition.x == x && structure.GridPosition.y == y)
                {
                    if (structure is CropPlotData cropPlot)
                    {
                        CropPlotSaveData saveData = new CropPlotSaveData
                        {
                            gridPosition = cropPlot.GridPosition,
                            structureID = cropPlot.StructureDataKey,
                            waterLevel = cropPlot.WaterLevel,
                            currentState = cropPlot.CurrentState,
                            hasPlant = cropPlot.PlantedCrop != null
                        };

                        if (cropPlot.PlantedCrop != null)
                        {
                            saveData.cropID = cropPlot.PlantedCrop.PlantedCrop.GetKey(); // Lấy ID của SeedDataSO nếu PlantedCrop chứa nó, hoặc ID của CropDataSO?
                            // CropDataSO chứa thông tin cây trồng, nhưng SeedItemDataSO chứa ID.
                            // Vì CropPlantsData nhận đầu vào là CropDataSO. Ta cần lưu Key của CropDataSO.
                            saveData.cropID = cropPlot.PlantedCrop.PlantedCrop.GetKey(); // CropDataSO cần có GetKey()
                            saveData.cropState = cropPlot.PlantedCrop.CurrentState;
                            saveData.growthProgress = cropPlot.PlantedCrop.GrowthProgress;
                        }

                        data.farmData.Add(saveData);
                    }
                }
            }
        }
    }
}