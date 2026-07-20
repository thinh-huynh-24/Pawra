using System;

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
    public int MaxSlots { get; private set; }
    public HotbarSlot[] Slots { get; private set; }
    public int ActiveSlotIndex { get; private set; } = -1;

    public event Action<int, HotbarSlot> OnSlotDataChanged;
    public event Action<int> OnActiveSlotChanged;

    public HotbarModel(int maxSlots = 4)
    {
        MaxSlots = maxSlots;
        Slots = new HotbarSlot[MaxSlots];
    }

    public void AssignItemToSlot(int slotIndex, BaseItemDataSO itemData, int quantity = 1)
    {
        if (slotIndex < 0 || slotIndex >= MaxSlots)
            return;


        if (itemData == null)
            Slots[slotIndex] = null;
        else
            Slots[slotIndex] = new HotbarSlot(itemData, quantity);

        OnSlotDataChanged?.Invoke(slotIndex, Slots[slotIndex]);
    }

    public void SetActiveSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSlots)
            return;
        ActiveSlotIndex = slotIndex;
        OnActiveSlotChanged?.Invoke(ActiveSlotIndex);
    }


    public BaseItemDataSO GetActiveItem()
    {
        if (ActiveSlotIndex >= 0 && ActiveSlotIndex < MaxSlots && Slots[ActiveSlotIndex] != null)
            return Slots[ActiveSlotIndex].itemData;
        return null;
    }

    public int GetCurrentQuantity()
    {
        if (ActiveSlotIndex >= 0 && ActiveSlotIndex < MaxSlots && Slots[ActiveSlotIndex] != null)
            return Slots[ActiveSlotIndex].quantity;
        return 0;
    }
}