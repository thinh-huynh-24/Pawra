using System;

// Class representing a single slot in the hotbar, containing an item and its quantity
public class HotbarSlot
{
    public BaseItemDataSO itemData;
    public int quantity;
    public HotbarSlot(BaseItemDataSO data, int qty)
    {
        itemData = data;
        quantity = qty;
    }
}
public class HotbarModel
{
    // Properties representing the maximum number of slots, the array of slots, and the index of the currently active slot
    public int MaxSlots { get; private set; }
    // Mảng này giờ chỉ lưu Shortcut
    public BaseItemDataSO[] Slots { get; private set; }
    public int ActiveSlotIndex { get; private set; } = 0;

    // Events to notify when slot data changes or the active slot changes
    public event Action<int, BaseItemDataSO> OnSlotDataChanged;
    public event Action<int> OnActiveSlotChanged;

    // Constructor for the HotbarModel, initializing the maximum number of slots and the slots array
    private InventoryModel inventoryModel;

    // Constructor for the HotbarModel, initializing the maximum number of slots and the slots array
    public HotbarModel(InventoryModel inventory, int maxSlots = 4)
    {
        this.inventoryModel = inventory;
        MaxSlots = maxSlots;
        Slots = new BaseItemDataSO[MaxSlots];
        OnActiveSlotChanged?.Invoke(ActiveSlotIndex);
    }

    // Assigns an item to a specific slot in the hotbar and raises the OnSlotDataChanged event
    public void AssignItemToSlot(int slotIndex, BaseItemDataSO itemData)
    {
        if (slotIndex < 0 || slotIndex >= MaxSlots)
            return;

        // Kiểm tra điều kiện: Chỉ cho phép gán nếu là item 1x1 hoặc là công cụ (Tool)
        if (itemData != null)
        {
            if (!(itemData.width == 1 && itemData.height == 1) && !(itemData is IToolItemData))
            {
                return; // Từ chối gán vào Hotbar nếu item quá khổ và không phải dụng cụ
            }

            // Đảm bảo 1 item chỉ nằm ở 1 ô duy nhất trên Hotbar
            for (int i = 0; i < MaxSlots; i++)
            {
                if (i != slotIndex && Slots[i] == itemData)
                {
                    Slots[i] = null;
                    OnSlotDataChanged?.Invoke(i, null);
                }
            }
        }

        Slots[slotIndex] = itemData;
        OnSlotDataChanged?.Invoke(slotIndex, Slots[slotIndex]);
    }

    // Sets the active slot index and raises the OnActiveSlotChanged event
    public void SetActiveSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSlots)
            return;
        ActiveSlotIndex = slotIndex;
        OnActiveSlotChanged?.Invoke(ActiveSlotIndex);
    }

    // Retrieves the currently active item in the hotbar
    public BaseItemDataSO GetActiveItem()
    {
        if (ActiveSlotIndex >= 0 && ActiveSlotIndex < MaxSlots)
            return Slots[ActiveSlotIndex];
        return null;
    }

    // Retrieves the quantity of the currently active item in the hotbar by checking the inventory model
    public int GetCurrentQuantity()
    {
        BaseItemDataSO activeItem = GetActiveItem();
        if (activeItem != null && inventoryModel != null)
        {
            return inventoryModel.GetTotalItemCount(activeItem);
        }
        return 0;
    }

    // Retrieves the quantity of an item at a specific slot index in the hotbar by checking the inventory model
    public int GetQuantityAtSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < MaxSlots && Slots[slotIndex] != null && inventoryModel != null)
        {
            return inventoryModel.GetTotalItemCount(Slots[slotIndex]);
        }
        return 0;
    }
}