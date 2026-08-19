using UnityEngine;

public class FarmController : MonoBehaviour
{
    [Header("Thiết lập Tương tác")]
    public Transform playerTransform; // Kéo thả nhân vật của bạn vào đây
    public LayerMask farmGridLayer;   // Layer của các mặt phẳng FarmLand
    // public float interactRadius = 2f; // Bán kính tương tác với công trình (máy móc, rương)

    public StructureDataDataBase structureDataDatabase; // Kéo thả Database của các công trình vào đây
    // public InputReader inputManager;    // Kéo thả InputReader vào đây

    public ToolParameterEventChannelSO onToolUsedEvent; // Kênh sự kiện để nhận thông tin công cụ hiện đang cầm

    void OnEnable()
    {
        onToolUsedEvent.RegisterListener(HandleToolUsed);
    }

    void OnDisable()
    {
        onToolUsedEvent.UnregisterListener(HandleToolUsed);
    }

    public void HandleToolUsed(FarmTool currentTool)
    {
        if (currentTool == FarmTool.None)
        {
            Debug.Log("[Farm] Không có công cụ nào được cầm trên tay!");
            return;
        }

        // 1. Bắn ra một Ray từ vị trí nhân vật xuống mặt đất
        Ray ray = new Ray(playerTransform.position + Vector3.up * 1.5f, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 10f, farmGridLayer))
        {
            // 2. Nếu trúng một ô đất (FarmGridArea), thì lấy ra thông tin công trình ở đó
            FarmGridArea farmGrid = hitInfo.collider.GetComponent<FarmGridArea>();
            if (farmGrid != null)
            {
                Vector2Int gridPos = farmGrid.GetGridPosition(hitInfo.point);
                StructureData structure = farmGrid.GetStructureAt(gridPos);

                // 3. Nếu có công trình ở đó, truyền sự kiện OnToolHit
                if (structure != null)
                {
                    if (structure is IFarmToolTarget target)
                    {
                        target.OnToolHit(currentTool);
                    }
                }
                else
                {
                    // Nếu chưa có công trình và đang dùng Cuốc, thì tạo ô đất mới
                    if (currentTool == FarmTool.Hoe)
                    {
                        Debug.Log("[Farm] Đang dùng Cuốc, tạo ô đất mới tại " + gridPos);
                        CropPlotData cropPlot = new CropPlotData(gridPos, structureDataDatabase.TryGet("CropPlot", out StructureDataSO cropPlotSO) ? cropPlotSO : null, farmGrid);
                        farmGrid.PlaceStructure(gridPos, cropPlot);
                    }
                }
            }
        }

    }
}