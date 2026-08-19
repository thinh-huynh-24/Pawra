using UnityEngine;


using System.Collections.Generic;

public class InventoryController : MonoBehaviour, IItemContainer, ISaveable
{
    // Setting Inventory
    [Header("Settings")]
    [SerializeField] private int gridWidth = 5;
    [SerializeField] private int gridHeight = 4;
    [SerializeField] private int cellSize = 50;
    
    [Header("Database")]
    [SerializeField] private ItemDataDatabaseSO itemDatabase;

    // References
    [Header("References")]
    // UI View
    [SerializeField] private InventoryView view;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private BaseItemDataSO testItemData;
    private InventoryModel model;
    public InventoryModel Model 
    {
        get 
        {
            if (model == null) InitializeModel();
            return model;
        }
    }
    private Vector2 currentMouseGridPosition;

    [Header("Event Channels")]
    [SerializeField] private InventorySlotParameterEventChannelSO onItemAddedEventChannel;
    [SerializeField] private InventorySlotParameterEventChannelSO onItemRemovedEventChannel;
    [SerializeField] private VoidEventChannelSO onToggleInventoryEventChannel;

    private void InitializeModel()
    {
        if (model != null) return;
        model = new InventoryModel(gridWidth, gridHeight, cellSize, onItemAddedEventChannel, onItemRemovedEventChannel);
    }

    private void Awake()
    {
        InitializeModel();

        // Subscribe to DragDropManager as an IItemContainer
        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.RegisterContainer(this);

        // Subscribe to events from the InventoryModel
        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.RegisterListener(OnModelItemAdded);
        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.RegisterListener(OnModelItemRemoved);
        // Subscribe to input events
        if (inputReader != null)
        {
            inputReader.InventoryUINavigateEvent += HandleMouseMove;
            //inputReader.InventoryRightClickEvent += HandleRightClick;
            inputReader.InventoryDebugEvent += SpawnTestItem;
        }
    }

    private void OnEnable()
    {
        RefreshView();
    }

    private void RefreshView()
    {
        if (model == null || view == null) return;
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                InventorySlot slot = model.GridArray.GetValue(x, y);
                if (slot != null && slot.itemData != null && slot.GridPosition.x == x && slot.GridPosition.y == y)
                {
                    if (!view.HasVisual(slot))
                        view.CreateItemVisual(slot, model.GridArray);
                    else
                        view.UpdateItemQuantity(slot);
                }
            }
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from DragDropManager and events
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

    /// <summary>
    /// Gọi hàm này từ nút "X" (Close Button) trên giao diện túi đồ 
    /// để phát sự kiện cho UIManager đóng UI lại.
    /// </summary>
    public void ToggleInventory()
    {
        if (onToggleInventoryEventChannel != null)
            onToggleInventoryEventChannel.RaiseEvent();
    }

    // ==========================================
    // CÁC HÀM GIAO TIẾP VỚI DRAG DROP MANAGER (IItemContainer)
    // ==========================================

    // Check if the mouse is over the inventory UI
    public bool IsMouseOver(Vector2 mousePosition)
    {
        // Call the InventoryView's IsMouseOver method to determine if the mouse is over the inventory UI
        return view.IsMouseOver(mousePosition);
    }

    // Get Item information at the mouse position for pickup
    public bool TryPickupItem(Vector2 mousePosition, out BaseItemDataSO itemData, out int quantity, out int rotation, out object sourceContext)
    {

        itemData = null;
        quantity = 0;
        rotation = 0;
        sourceContext = null;

        // Check if the mouse is over the inventory UI
        // Get the grid position from the mouse position
        Vector2Int gridPos = view.GetGridPosition(mousePosition);
        if (!IsValidGridPosition(gridPos))
            return false;

        // Get the InventorySlot at the grid position
        InventorySlot slot = model.GridArray.GetValue(gridPos.x, gridPos.y);
        // If the slot is valid and contains an item, return the item information and remove it from the model
        if (slot != null && slot.itemData != null)
        {
            itemData = slot.itemData;
            quantity = slot.quantity;
            rotation = slot.rotationIndex;

            // Save the original grid position as the source context for potential revert
            sourceContext = slot.GridPosition;

            // Remove the item from the model
            model.RemoveItem(slot.GridPosition, quantity);
            return true;
        }
        return false;
    }

    // Try to drop an item at the mouse position
    public bool TryDropItem(Vector2 mousePosition, BaseItemDataSO itemData, int quantity, int rotation)
    {
        if (quantity <= 0) return false;

        // Get the grid position from the mouse position from the InventoryView
        Vector2Int gridPos = view.GetGridPosition(mousePosition);
        if (!IsValidGridPosition(gridPos))
            return false;

        // Call the InventoryModel's PlaceItem method to attempt to place the item in the inventory grid
        return model.PlaceItem(itemData, gridPos, rotation, quantity);
    }

    public bool AutoPlaceItem(BaseItemDataSO itemData, int quantity)
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (model.PlaceItem(itemData, new Vector2Int(x, y), 0, quantity))
                {
                    return true;
                }
            }
        }
        return false;
    }

    // Revert an item back to its original position in the inventory
    public void RevertItem(object sourceContext, BaseItemDataSO itemData, int quantity, int rotation)
    {
        // Check if the sourceContext is a valid Vector2Int representing the original grid position
        if (sourceContext is Vector2Int originalGridPos)
        {
            model.PlaceItem(itemData, originalGridPos, rotation, quantity);
        }
    }

    // ==========================================
    // NHẬN SỰ KIỆN TỪ MODEL ĐỂ BÁO CHO VIEW
    // ==========================================
    // Handle the event when an item is added to the model
    private void OnModelItemAdded(InventorySlot newSlot)
    {
        // If the slot already has a visual representation, update the quantity text; otherwise, create a new visual representation for the item
        //else, create a new visual representation for the item
        if (view.HasVisual(newSlot))
            view.UpdateItemQuantity(newSlot);
        else
            view.CreateItemVisual(newSlot, model.GridArray);
    }

    // Handle the event when an item is removed from the model
    private void OnModelItemRemoved(InventorySlot removedSlot)
    {
        // If the slot's quantity is zero or less, remove the visual representation; otherwise, update the quantity text
        if (removedSlot.quantity <= 0)
            view.RemoveItemVisual(removedSlot);
        else
            view.UpdateItemQuantity(removedSlot);
    }

    // ==========================================
    // XỬ LÝ INPUT (Click dùng đồ)
    // ==========================================
    private void HandleRightClick(Vector2 mousePosition)
    {
        Vector2Int gridPos = view.GetGridPosition(mousePosition);
        if (!IsValidGridPosition(gridPos))
            return;

        InventorySlot slot = model.GridArray.GetValue(gridPos.x, gridPos.y);
        if (slot != null && slot.itemData != null)
        {
            // lấy một nữa số lượng 
            int useQuantity = Mathf.Max(1, slot.quantity / 2);
            model.RemoveItem(slot.GridPosition, useQuantity);
        }
    }

    // Handle mouse movement to update the current mouse grid position
    private void HandleMouseMove(Vector2 mousePosition)
    {
        currentMouseGridPosition = mousePosition;
        //Debug.Log($"[InventoryController] Chuột di chuyển đến {mousePosition}");
        //Debug.Log($"[InventoryController] Kiểm tra tọa độ {view.GetGridPosition(currentMouseGridPosition)} trong lưới {gridWidth}x{gridHeight}");
    }

    // Test function to spawn a test item at the current mouse grid position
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

    // ItemContainer interface method to check if a grid position is valid within the inventory grid
    private bool IsValidGridPosition(Vector2Int pos)
    {

        return pos.x >= 0 && pos.x < gridWidth && pos.y >= 0 && pos.y < gridHeight;
    }

    // ==========================================
    // TÍNH NĂNG SAVE/LOAD GAME (ISaveable)
    // ==========================================
    public void LoadData(GameData data)
    {
        if (itemDatabase == null)
        {
            Debug.LogWarning("[InventoryController] Thiếu ItemDatabase, không thể Load dữ liệu túi đồ!");
            return;
        }
        itemDatabase.Initialize();

        // 1. Dọn dẹp túi đồ hiện tại trước khi Load
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                InventorySlot slot = Model.GridArray.GetValue(x, y);
                if (slot != null && slot.itemData != null && slot.GridPosition.x == x && slot.GridPosition.y == y)
                {
                    Model.RemoveItem(new Vector2Int(x, y), slot.quantity);
                }
            }
        }

        // 2. Load các item từ file Save vào
        if (data.inventoryData != null)
        {
            foreach (var slotData in data.inventoryData)
            {
                if (itemDatabase.TryGet(slotData.itemID, out BaseItemDataSO item))
                {
                    Model.PlaceItem(item, slotData.gridPosition, slotData.rotationIndex, slotData.quantity);
                }
            }
        }
    }

    public void SaveData(ref GameData data)
    {
        data.inventoryData.Clear();

        // Duyệt qua lưới, chỉ lưu các gốc của món đồ (tránh lưu trùng các phần của đồ to)
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                InventorySlot slot = Model.GridArray.GetValue(x, y);
                if (slot != null && slot.itemData != null && slot.GridPosition.x == x && slot.GridPosition.y == y)
                {
                    InventorySlotSaveData saveSlot = new InventorySlotSaveData
                    {
                        itemID = slot.itemData.GetKey(),
                        quantity = slot.quantity,
                        gridPosition = slot.GridPosition,
                        rotationIndex = slot.rotationIndex
                    };
                    data.inventoryData.Add(saveSlot);
                }
            }
        }
    }
}