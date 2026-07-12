using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int gridWidth = 5;
    [SerializeField] private int gridHeight = 4;
    [SerializeField] private int cellSize = 50;

    [Header("References")]
    [SerializeField] private InventoryView view;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private BaseItemDataSO testItemData;

    [Header("Event Channels")]
    [SerializeField] private InventorySlotParameterEventChannelSO onItemAddedEventChannel;
    [SerializeField] private InventorySlotParameterEventChannelSO onItemRemovedEventChannel;

    private InventoryModel model;
    private Vector2 currentMousePosition;

    // Các trạng thái khi Drag
    private bool isDragging = false;
    private bool isPartialDrop = false; // Flag rải đồ
    private BaseItemDataSO draggedItemData;
    private Vector2Int originalPosition;
    private int originalRotation; // Đã đổi thành int
    private int currentRotation;  // Đã đổi thành int
    private int originalQuantity;

    private void Awake()
    {
        model = new InventoryModel(gridWidth, gridHeight, cellSize, onItemAddedEventChannel, onItemRemovedEventChannel);

        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.RegisterListener(OnModelItemAdded);

        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.RegisterListener(OnModelItemRemoved);

        if (inputReader != null)
        {
            inputReader.InventoryUINavigateEvent += HandleMouseMove;
            inputReader.InventoryLeftClickEvent += HandleLeftClick;
            inputReader.InventoryRightClickEvent += HandleRightClick;
            inputReader.IStartDraggItemEvent += HandleStartDrag;
            inputReader.IEndDraggItemEvent += HandleEndDrag;
            inputReader.IRotateItemEvent += HandleRotate;
            inputReader.InventoryDebugEvent += SpawnTestItem;
            inputReader.InventoryShiftEvent += HandleShift;
        }
    }

    private void OnDestroy()
    {
        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.UnregisterListener(OnModelItemAdded);

        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.UnregisterListener(OnModelItemRemoved);

        if (inputReader != null)
        {
            inputReader.InventoryUINavigateEvent -= HandleMouseMove;
            inputReader.InventoryLeftClickEvent -= HandleLeftClick;
            inputReader.InventoryRightClickEvent -= HandleRightClick;
            inputReader.IStartDraggItemEvent -= HandleStartDrag;
            inputReader.IEndDraggItemEvent -= HandleEndDrag;
            inputReader.IRotateItemEvent -= HandleRotate;
            inputReader.InventoryDebugEvent -= SpawnTestItem;
            inputReader.InventoryShiftEvent -= HandleShift;
        }
    }

    // ==========================================
    // NHẬN SỰ KIỆN TỪ MODEL
    // ==========================================
    private void OnModelItemAdded(InventorySlot newSlot)
    {
        // Chú ý flag isPartialDrop
        if (isDragging && !isPartialDrop)
        {
            if (view.HasVisual(newSlot))
            {
                view.DestroyDraggedVisual();
                view.UpdateItemQuantity(newSlot);
            }
            else
            {
                view.EndDraggingVisual(newSlot, model.GridArray);
            }
            ResetDragState();
        }
        else
        {
            // Sinh từ code HOẶC là rải 1 đồ bằng Shift
            if (view.HasVisual(newSlot))
                view.UpdateItemQuantity(newSlot);
            else
                view.CreateItemVisual(newSlot, model.GridArray);
        }
    }

    private void OnModelItemRemoved(InventorySlot removedSlot)
    {
        if (isDragging && draggedItemData == removedSlot.itemData)
        {
            view.StartDraggingVisual(removedSlot);
        }
        else
        {
            if (removedSlot.quantity <= 0)
                view.RemoveItemVisual(removedSlot);
            else
                view.UpdateItemQuantity(removedSlot);
        }
    }

    // ==========================================
    // XỬ LÝ INPUT
    // ==========================================
    private void HandleMouseMove(Vector2 mousePos)
    {
        currentMousePosition = mousePos;
        if (isDragging)
            view.UpdateDraggingVisualPosition(currentMousePosition);
    }

    private void HandleStartDrag()
    {
        Vector2Int gridPosition = view.GetGridPosition(currentMousePosition);
        if (!IsValidGridPosition(gridPosition))
            return;

        InventorySlot slot = model.GridArray.GetValue(gridPosition.x, gridPosition.y);
        if (slot != null && slot.itemData != null)
        {
            isDragging = true;
            draggedItemData = slot.itemData;
            originalPosition = slot.GridPosition;
            originalRotation = slot.rotationIndex;
            currentRotation = originalRotation;
            originalQuantity = slot.quantity;

            model.RemoveItem(originalPosition, originalQuantity);
        }
    }

    private void HandleShift()
    {
        if (isDragging && draggedItemData != null)
        {
            Vector2Int targetGridPosition = view.GetGridPosition(currentMousePosition);

            isPartialDrop = true;
            bool isPlaced = model.PlaceItem(draggedItemData, targetGridPosition, currentRotation, 1);
            isPartialDrop = false;

            if (isPlaced)
            {
                originalQuantity -= 1;

                if (originalQuantity <= 0)
                {
                    ResetDragState();
                    view.DestroyDraggedVisual();
                }
                else
                {
                    view.UpdateDraggedItemQuantity(originalQuantity);
                }
            }
        }
    }

    private void HandleEndDrag()
    {
        if (!isDragging || draggedItemData == null)
            return;
        Vector2Int targetGridPosition = view.GetGridPosition(currentMousePosition);

        if (!IsValidGridPosition(targetGridPosition))
        {
            ResetDragState();
            view.DestroyDraggedVisual();
            return;
        }
        else
        {
            // Ra lệnh đặt xuống (Model sẽ tự động thử xoay mọi chiều)
            bool isPlaced = model.PlaceItem(draggedItemData, targetGridPosition, currentRotation, originalQuantity);

            if (!isPlaced)
            {
                // Trả về chỗ cũ hoàn hảo
                model.PlaceItem(draggedItemData, originalPosition, originalRotation, originalQuantity);
            }
        }


    }

    private void HandleRotate()
    {
        if (isDragging && draggedItemData != null)
        {
            // Cộng dồn góc lật theo vòng tròn: 0 -> 1 -> 2 -> 3 -> 0
            currentRotation = (currentRotation + 1) % 4;
            view.UpdateDraggingVisualRotation(currentRotation, draggedItemData);
        }
    }

    private void HandleLeftClick()
    {
        Vector2Int gridPosition = view.GetGridPosition(currentMousePosition);
        if (!IsValidGridPosition(gridPosition))
            return;

        InventorySlot slot = model.GridArray.GetValue(gridPosition.x, gridPosition.y);
        if (slot != null && slot.itemData != null)
            Debug.Log($"Clicked: {slot.itemData.name}, Quantity: {slot.quantity}");
    }

    private void HandleRightClick()
    {
        Vector2Int gridPosition = view.GetGridPosition(currentMousePosition);
        if (!IsValidGridPosition(gridPosition))
            return;

        InventorySlot slot = model.GridArray.GetValue(gridPosition.x, gridPosition.y);
        if (slot != null && slot.itemData != null)
        {
            Debug.Log($"Right-clicked: {slot.itemData.name}, Quantity: {slot.quantity}");

            if (slot.itemData is IUsableItemData usableItem)
            {
                usableItem.Use();
                model.RemoveItem(gridPosition, 1);
            }
        }
    }

    private void SpawnTestItem()
    {
        Vector2Int gridPosition = view.GetGridPosition(currentMousePosition);
        if (IsValidGridPosition(gridPosition))
        {
            model.PlaceItem(testItemData, gridPosition, 0, 1);
        }
    }

    private bool IsValidGridPosition(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < gridWidth && pos.y >= 0 && pos.y < gridHeight;
    }

    private void ResetDragState()
    {
        isDragging = false;
        draggedItemData = null;
        originalQuantity = 0;
    }
}