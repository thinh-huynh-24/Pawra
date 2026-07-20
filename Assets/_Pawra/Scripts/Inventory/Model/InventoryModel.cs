using System;
using UnityEngine;

public class InventorySlot : IGridData
{
    private BaseGrid<InventorySlot> grid;
    public BaseItemDataSO itemData { get; set; }
    public int quantity { get; set; }
    public Vector2Int GridPosition { get; set; }

    // Đã nâng cấp lên int: 0=0độ, 1=-90độ, 2=-180độ, 3=-270độ
    public int rotationIndex { get; set; }

    public InventorySlot(BaseGrid<InventorySlot> grid, Vector2Int position, BaseItemDataSO itemData = null, int rotationIndex = 0, int quantity = 1)
    {
        this.grid = grid;
        this.itemData = itemData;
        this.GridPosition = position;
        this.rotationIndex = rotationIndex;
        this.quantity = quantity;
    }
}

public class InventoryModel
{
    public BaseGrid<InventorySlot> GridArray { get; private set; }
    public int GridWidth { get; private set; }
    public int GridHeight { get; private set; }

    private InventorySlotParameterEventChannelSO onItemAddedEventChannel;
    private InventorySlotParameterEventChannelSO onItemRemovedEventChannel;

    public InventoryModel(int width, int height, int cellSize,
        InventorySlotParameterEventChannelSO addedChannel,
        InventorySlotParameterEventChannelSO removedChannel)
    {
        GridWidth = width;
        GridHeight = height;
        GridArray = new BaseGrid<InventorySlot>(width, height, cellSize, Vector3.zero,
            (g, x, y) => new InventorySlot(g, new Vector2Int(x, y)));

        this.onItemAddedEventChannel = addedChannel;
        this.onItemRemovedEventChannel = removedChannel;
    }

    public bool CanSetItemAtPosition(BaseItemDataSO itemData, Vector2Int gridPosition, int rotationIndex, int quantity = 1)
    {
        // Tính kích thước dựa vào góc (số lẻ là xoay dọc)
        bool isVertical = (rotationIndex % 2 != 0);
        int width = isVertical ? itemData.height : itemData.width;
        int height = isVertical ? itemData.width : itemData.height;

        // Kẹt tường
        if (gridPosition.x < 0 || gridPosition.y < 0 || gridPosition.x + width > GridWidth || gridPosition.y + height > GridHeight)
            return false;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                InventorySlot slot = GridArray.GetValue(gridPosition.x + x, gridPosition.y + y);

                if (slot != null && slot.itemData != null)
                {
                    // Nếu đập phải item cùng loại -> Kiểm tra Max Stack
                    if (itemData is IStackableItemData stackableItem && slot.itemData == itemData)
                    {
                        if (slot.quantity + quantity > stackableItem.MaxStackSize)
                            return false;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    public bool PlaceItem(BaseItemDataSO itemData, Vector2Int gridPosition, int rotationIndex, int initialQuantity = 1)
    {
        int finalRotation = rotationIndex % 4;

        // 1. Kiểm tra góc hiện tại
        if (!CanSetItemAtPosition(itemData, gridPosition, finalRotation, initialQuantity))
        {
            // AUTO-FIT TETRIS: Tự động xoay qua các góc còn lại để cố nhét vào!
            bool foundFit = false;
            for (int i = 1; i <= 3; i++)
            {
                finalRotation = (rotationIndex + i) % 4;
                if (CanSetItemAtPosition(itemData, gridPosition, finalRotation, initialQuantity))
                {
                    foundFit = true;
                    break;
                }
            }
            if (!foundFit)
                return false; // Thử mọi góc đều thất bại
        }

        bool isVertical = (finalRotation % 2 != 0);
        int width = isVertical ? itemData.height : itemData.width;
        int height = isVertical ? itemData.width : itemData.height;

        // 2. Quét xem có chỗ nào để gộp (Stack) không
        InventorySlot existingSlotToStack = null;
        if (itemData is IStackableItemData)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    InventorySlot slot = GridArray.GetValue(gridPosition.x + x, gridPosition.y + y);
                    if (slot != null && slot.itemData == itemData)
                    {
                        existingSlotToStack = slot;
                        break;
                    }
                }
                if (existingSlotToStack != null)
                    break;
            }
        }

        // 3. Có thì gộp và gửi sự kiện
        if (existingSlotToStack != null)
        {
            existingSlotToStack.quantity += initialQuantity;
            onItemAddedEventChannel?.RaiseEvent(existingSlotToStack);
            return true;
        }

        // 4. Không có để gộp thì đổ khuôn mới vào lưới
        InventorySlot newSlot = new InventorySlot(GridArray, gridPosition, itemData, finalRotation, initialQuantity);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridArray.SetValue(gridPosition.x + x, gridPosition.y + y, newSlot);
            }
        }

        onItemAddedEventChannel?.RaiseEvent(newSlot);
        return true;
    }

    public InventorySlot RemoveItem(Vector2Int gridPosition, int quantity = 1)
    {
        InventorySlot slot = GridArray.GetValue(gridPosition.x, gridPosition.y);

        if (slot != null && slot.itemData != null)
        {
            slot.quantity -= quantity;
            if (slot.quantity <= 0)
            {
                bool isVertical = (slot.rotationIndex % 2 != 0);
                int width = isVertical ? slot.itemData.height : slot.itemData.width;
                int height = isVertical ? slot.itemData.width : slot.itemData.height;

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        GridArray.SetValue(slot.GridPosition.x + x, slot.GridPosition.y + y, null);
                    }
                }
            }
            onItemRemovedEventChannel?.RaiseEvent(slot);
            return slot;
        }
        return null;
    }

    public bool HasItem(BaseItemDataSO itemDataToCheck)
    {
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                InventorySlot slot = GridArray.GetValue(x, y);
                if (slot != null && slot.itemData == itemDataToCheck && slot.quantity > 0)
                {
                    return true; // Vẫn còn ít nhất 1 cái trong Balo!
                }
            }
        }
        return false; // Đã hết sạch nhẵn!
    }
}