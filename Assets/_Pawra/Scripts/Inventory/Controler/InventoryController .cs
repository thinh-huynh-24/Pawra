using UnityEngine;

// Thêm IItemContainer vào đây!
public class InventoryController : MonoBehaviour, IItemContainer
{
    [Header("Settings")]
    [SerializeField] private int gridWidth = 5;
    [SerializeField] private int gridHeight = 4;
    [SerializeField] private int cellSize = 50;

    [Header("References")]
    [SerializeField] private InventoryView view;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private BaseItemDataSO testItemData; // Để test đẻ đồ

    [Header("Event Channels")]
    [SerializeField] private InventorySlotParameterEventChannelSO onItemAddedEventChannel;
    [SerializeField] private InventorySlotParameterEventChannelSO onItemRemovedEventChannel;

    private InventoryModel model;
    private Vector2 currentMouseGridPosition;

    private void Awake()
    {
        model = new InventoryModel(gridWidth, gridHeight, cellSize, onItemAddedEventChannel, onItemRemovedEventChannel);

        // Đăng ký mình là một túi đồ có thể kéo thả
        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.RegisterContainer(this);

        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.RegisterListener(OnModelItemAdded);
        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.RegisterListener(OnModelItemRemoved);
        if (inputReader != null)
        {
            inputReader.InventoryUINavigateEvent += HandleMouseMove;
            //inputReader.InventoryRightClickEvent += HandleRightClick;
            inputReader.InventoryDebugEvent += SpawnTestItem;
        }
    }

    private void OnDestroy()
    {
        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.UnregisterContainer(this);

        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.UnregisterListener(OnModelItemAdded);
        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.UnregisterListener(OnModelItemRemoved);
        if (inputReader != null)
        {
            inputReader.InventoryUINavigateEvent -= HandleMouseMove;
            //inputReader.InventoryRightClickEvent -= HandleRightClick;
            inputReader.InventoryDebugEvent -= SpawnTestItem;
        }
    }

    // ==========================================
    // CÁC HÀM GIAO TIẾP VỚI DRAG DROP MANAGER (IItemContainer)
    // ==========================================

    public bool IsMouseOver(Vector2 mousePosition)
    {
        return view.IsMouseOver(mousePosition);
    }

    public bool TryPickupItem(Vector2 mousePosition, out BaseItemDataSO itemData, out int quantity, out int rotation, out object sourceContext)
    {
        itemData = null;
        quantity = 0;
        rotation = 0;
        sourceContext = null;

        Vector2Int gridPos = view.GetGridPosition(mousePosition);
        if (!IsValidGridPosition(gridPos))
            return false;

        InventorySlot slot = model.GridArray.GetValue(gridPos.x, gridPos.y);
        if (slot != null && slot.itemData != null)
        {
            itemData = slot.itemData;
            quantity = slot.quantity;
            rotation = slot.rotationIndex;

            // Lưu tọa độ lưới gốc để lỡ rớt đồ thì trả về đúng chỗ này
            sourceContext = slot.GridPosition;

            // Nhấc lên = Xóa khỏi Model
            model.RemoveItem(slot.GridPosition, quantity);
            return true;
        }
        return false;
    }

    public bool TryDropItem(Vector2 mousePosition, BaseItemDataSO itemData, int quantity, int rotation)
    {
        Vector2Int gridPos = view.GetGridPosition(mousePosition);
        if (!IsValidGridPosition(gridPos))
            return false;

        // Thử đặt xuống, Model sẽ tự quét chỗ trống và chống đè đồ
        return model.PlaceItem(itemData, gridPos, rotation, quantity);
    }

    public void RevertItem(object sourceContext, BaseItemDataSO itemData, int quantity, int rotation)
    {
        // Manager báo rằng thả hụt, trả lại đồ về đúng chỗ cũ
        if (sourceContext is Vector2Int originalGridPos)
        {
            model.PlaceItem(itemData, originalGridPos, rotation, quantity);
        }
    }

    // ==========================================
    // NHẬN SỰ KIỆN TỪ MODEL ĐỂ BÁO CHO VIEW
    // ==========================================
    private void OnModelItemAdded(InventorySlot newSlot)
    {
        if (view.HasVisual(newSlot))
            view.UpdateItemQuantity(newSlot);
        else
            view.CreateItemVisual(newSlot, model.GridArray);
    }

    private void OnModelItemRemoved(InventorySlot removedSlot)
    {
        if (removedSlot.quantity <= 0)
            view.RemoveItemVisual(removedSlot);
        else
            view.UpdateItemQuantity(removedSlot);
    }

    // ==========================================
    // XỬ LÝ INPUT (Click dùng đồ)
    // ==========================================
    // private void HandleRightClick(Vector2 mousePosition)
    // {
    //     Vector2Int gridPos = view.GetGridPosition(mousePosition);
    //     if (!IsValidGridPosition(gridPos))
    //         return;

    //     InventorySlot slot = model.GridArray.GetValue(gridPos.x, gridPos.y);
    //     if (slot != null && slot.itemData != null)
    //     {
    //         // lấy một nữa số lượng 
    //         int useQuantity = Mathf.Max(1, slot.quantity / 2);
    //         model.RemoveItem(slot.GridPosition, useQuantity);
    //     }
    // }

    private void HandleMouseMove(Vector2 mousePosition)
    {
        currentMouseGridPosition = mousePosition;
        //Debug.Log($"[InventoryController] Chuột di chuyển đến {mousePosition}");
        //Debug.Log($"[InventoryController] Kiểm tra tọa độ {view.GetGridPosition(currentMouseGridPosition)} trong lưới {gridWidth}x{gridHeight}");
    }

    private void SpawnTestItem()
    {
        Vector2Int gridPos = view.GetGridPosition(currentMouseGridPosition);
        //Debug.Log($"[InventoryController] Kiểm tra tọa độ {gridPos} trong lưới {gridWidth}x{gridHeight}");
        if (IsValidGridPosition(gridPos))
        {
            model.PlaceItem(testItemData, gridPos, 0, 1);
            //Debug.Log($"[InventoryController] Spawn đồ test {testItemData.name} tại {gridPos}");
        }

    }

    private bool IsValidGridPosition(Vector2Int pos)
    {

        return pos.x >= 0 && pos.x < gridWidth && pos.y >= 0 && pos.y < gridHeight;
    }
}