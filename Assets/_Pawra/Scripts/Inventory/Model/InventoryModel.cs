using System;
using UnityEngine;

public class InventorySlot : IGridData
{
    // Reference to the grid it belongs to
    private BaseGrid<InventorySlot> grid;
    // The item data associated with this slot
    public BaseItemDataSO itemData { get; set; }
    // The quantity of the item in this slot
    public int quantity { get; set; }
    // The position of the slot in the grid
    public Vector2Int GridPosition { get; set; }
    // The rotation index of the item in this slot (0-3)
    public int rotationIndex { get; set; }

    // Constructor to initialize the InventorySlot with its grid, position, item data, rotation, and quantity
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
    // The grid that holds the inventory slots
    public BaseGrid<InventorySlot> GridArray { get; private set; }
    // The width of the inventory grid
    public int GridWidth { get; private set; }
    public int GridHeight { get; private set; }

    // Event channels for item added and removed events
    private InventorySlotParameterEventChannelSO onItemAddedEventChannel;
    private InventorySlotParameterEventChannelSO onItemRemovedEventChannel;

    // Constructor to initialize the InventoryModel with its dimensions and event channels
    public InventoryModel(int width, int height, int cellSize,
        InventorySlotParameterEventChannelSO addedChannel,
        InventorySlotParameterEventChannelSO removedChannel)
    {
        GridWidth = width;
        GridHeight = height;
        GridArray = new BaseGrid<InventorySlot>(width, height, cellSize, Vector3.zero,
            (g, x, y) => new InventorySlot(g, new Vector2Int(x, y)));
        // Assign the event channels for item added and removed events
        this.onItemAddedEventChannel = addedChannel;
        this.onItemRemovedEventChannel = removedChannel;
    }

    // Check if a given grid position is valid within the inventory grid
    public bool CanSetItemAtPosition(BaseItemDataSO itemData, Vector2Int gridPosition, int rotationIndex, int quantity = 1)
    {
        // Determine if the item is vertical based on its rotation index
        bool isVertical = (rotationIndex % 2 != 0);
        int width = isVertical ? itemData.height : itemData.width;
        int height = isVertical ? itemData.width : itemData.height;

        // Check if the item fits within the grid boundaries
        if (gridPosition.x < 0 || gridPosition.y < 0 || gridPosition.x + width > GridWidth || gridPosition.y + height > GridHeight)
            return false;

        // Check each slot that the item would occupy to see if it's empty or can be stacked
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Get the InventorySlot at the current position
                InventorySlot slot = GridArray.GetValue(gridPosition.x + x, gridPosition.y + y);
                // If the slot is occupied, check if it can be stacked with the new item
                if (slot != null && slot.itemData != null)
                {
                    // If the item is stackable and the slot contains the same item, check if stacking exceeds max stack size
                    if (itemData is IStackableItemData stackableItem && slot.itemData == itemData)
                    {
                        // Check if the combined quantity exceeds the maximum stack size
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

    // Place an item in the inventory grid at the specified position and rotation
    public bool PlaceItem(BaseItemDataSO itemData, Vector2Int gridPosition, int rotationIndex, int initialQuantity = 1)
    {
        // Validate the item data and quantity
        int finalRotation = rotationIndex % 4;

        // Check if the item can be placed at the specified position and rotation
        if (!CanSetItemAtPosition(itemData, gridPosition, finalRotation, initialQuantity))
        {
            // If the item cannot be placed, try to find a valid rotation that allows it to fit
            bool foundFit = false;
            for (int i = 1; i <= 3; i++)
            {
                // Calculate the new rotation index by adding i to the original rotation index and taking modulo 4
                finalRotation = (rotationIndex + i) % 4;
                // Check if the item can be placed at the specified position with the new rotation
                if (CanSetItemAtPosition(itemData, gridPosition, finalRotation, initialQuantity))
                {
                    // If a valid rotation is found, update the rotation index and set foundFit to true
                    foundFit = true;
                    break;
                }
            }
            // If no valid rotation is found, return false to indicate that the item cannot be placed
            if (!foundFit)
                return false; // Thử mọi góc đều thất bại
        }

        // Determine if the item is vertical based on its final rotation index
        bool isVertical = (finalRotation % 2 != 0);
        // Calculate the width and height of the item based on its orientation
        int width = isVertical ? itemData.height : itemData.width;
        int height = isVertical ? itemData.width : itemData.height;

        // Check if there is an existing slot with the same item that can be stacked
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
                        // Found an existing slot with the same item, check if it can be stacked
                        existingSlotToStack = slot;
                        break;
                    }
                }
                if (existingSlotToStack != null)
                    break;
            }
        }

        // If an existing slot is found for stacking, increase its quantity and raise the item added event
        if (existingSlotToStack != null)
        {
            existingSlotToStack.quantity += initialQuantity;
            onItemAddedEventChannel?.RaiseEvent(existingSlotToStack);
            return true;
        }

        // If no existing slot is found for stacking, create a new slot and place it in the grid
        InventorySlot newSlot = new InventorySlot(GridArray, gridPosition, itemData, finalRotation, initialQuantity);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Set the new slot in the grid for each cell it occupies
                GridArray.SetValue(gridPosition.x + x, gridPosition.y + y, newSlot);
            }
        }
        // Raise the item added event to notify listeners that a new item has been placed in the inventory
        onItemAddedEventChannel?.RaiseEvent(newSlot);
        return true;
    }

    // Remove an item from the inventory grid at the specified position and quantity
    public InventorySlot RemoveItem(Vector2Int gridPosition, int quantity = 1)
    {
        // Get the InventorySlot at the specified grid position
        InventorySlot slot = GridArray.GetValue(gridPosition.x, gridPosition.y);
        // If the slot is valid and contains an item, decrease its quantity or remove it entirely if the quantity reaches zero
        if (slot != null && slot.itemData != null)
        {
            slot.quantity -= quantity;
            // If the quantity reaches zero or below, clear the slot and raise the item removed event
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
            // Raise the item removed event to notify listeners that an item has been removed from the inventory
            onItemRemovedEventChannel?.RaiseEvent(slot);
            return slot;
        }
        return null;
    }

    // Check if the inventory contains at least one instance of the specified item data
    public bool HasItem(BaseItemDataSO itemDataToCheck)
    {
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                InventorySlot slot = GridArray.GetValue(x, y);
                if (slot != null && slot.itemData == itemDataToCheck && slot.quantity > 0)
                {
                    return true;
                }
            }
        }
        return false;
    }

    // Lấy tổng số lượng của 1 món đồ trong kho
    public int GetTotalItemCount(BaseItemDataSO itemDataToCount)
    {
        int total = 0;
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                InventorySlot slot = GridArray.GetValue(x, y);
                // Đảm bảo chỉ đếm ở ô gốc (tránh đếm trùng đồ to)
                if (slot != null && slot.itemData == itemDataToCount && slot.GridPosition.x == x && slot.GridPosition.y == y)
                {
                    total += slot.quantity;
                }
            }
        }
        return total;
    }

    // Trừ số lượng của 1 món đồ bất chấp nó nằm ở slot nào
    public void ConsumeItemAnywhere(BaseItemDataSO itemDataToConsume, int amount)
    {
        int remainingAmount = amount;
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                if (remainingAmount <= 0) return;

                InventorySlot slot = GridArray.GetValue(x, y);
                // Chỉ trừ ở ô gốc
                if (slot != null && slot.itemData == itemDataToConsume && slot.GridPosition.x == x && slot.GridPosition.y == y)
                {
                    int quantityToDeduct = Mathf.Min(slot.quantity, remainingAmount);
                    remainingAmount -= quantityToDeduct;
                    
                    // Tái sử dụng hàm RemoveItem có sẵn để nó tự lo vụ dọn dẹp Grid và gọi Event
                    RemoveItem(new Vector2Int(x, y), quantityToDeduct);
                }
            }
        }
    }
}