using UnityEngine;

// Ép buộc Unity phải có script FarmGridArea thì mới cho gắn script này vào
[RequireComponent(typeof(FarmGridArea))]
public class FarmGridView : MonoBehaviour
{
    private FarmGridArea gridArea;
    //private StructureData[] _structureDatas;

    private void Awake()
    {
        gridArea = GetComponent<FarmGridArea>();
    }

    private void OnEnable()
    {
        // Đăng ký nghe sự kiện
        gridArea.OnStructurePlaced += HandleStructurePlaced;
        gridArea.OnStructureRemoved += HandleStructureRemoved;
    }

    private void OnDisable()
    {
        // Hủy đăng ký
        gridArea.OnStructurePlaced -= HandleStructurePlaced;
        gridArea.OnStructureRemoved -= HandleStructureRemoved;
    }

    // Hàm này tự động chạy khi GridArea phát loa thông báo!
    private void HandleStructurePlaced(StructureData structure, Vector2Int gridPos)
    {
        if (structure.StructureDataSO != null && structure.StructureDataSO.structurePrefab != null)
        {
            // Hỏi ngược lại GridArea xem tọa độ 3D của ô gridPos là bao nhiêu
            Vector3 spawnPos = gridArea.GetWorldPosition(gridPos);

            // Đẻ Prefab ra Scene!
            GameObject go = Instantiate(structure.StructureDataSO.structurePrefab, spawnPos, Quaternion.identity, transform);

            // Giao Dữ liệu (structure) cho Hình ảnh (StructureView)
            StructureView view = go.GetComponent<StructureView>();
            if (view != null)
            {
                view.Initialize(structure);
            }
        }
    }

    private void HandleStructureRemoved(Vector2Int gridPos)
    {
        // Khi có công trình bị xóa, thì tìm tất cả StructureView con của GridArea
        StructureView[] views = GetComponentsInChildren<StructureView>();
        foreach (var view in views)
        {
            // Nếu StructureView nào có Data trùng với ô gridPos bị xóa, thì hủy nó đi!
            if (view.Data != null && view.Data.GridPosition == gridPos)
            {
                Destroy(view.gameObject);
                break; // Thoát vòng lặp vì chỉ có 1 công trình trên 1 ô đất thôi!
            }
        }
    }



}