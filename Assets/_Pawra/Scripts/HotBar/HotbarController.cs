using UnityEngine;

public class HotbarController : MonoBehaviour, IItemContainer
{
    [Header("References")]
    [SerializeField] private HotbarView view;
    [SerializeField] private InputReader inputReader;

    [Header("Broadcasting Events")]
    [SerializeField] private HotbarSlotParameterEventChannelSO onToolEquippedEvent;

    [SerializeField] private IntParameterEventChannelSO onItemUsedEvent;

    private HotbarModel model;
    public HotbarModel Model => model;

    private void Awake()
    {
        model = new HotbarModel(4);
        if (view != null)
            view.Setup(model);

        // Đăng ký mình là một túi đồ có thể kéo thả
        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.RegisterContainer(this);


    }

    private void OnEnable()
    {
        if (inputReader != null)
            inputReader.QuickSlotEvent += HandleHotkeyPressed;

        if (onItemUsedEvent != null)
            onItemUsedEvent.RegisterListener(OnUseItem);
    }

    private void OnDisable()
    {
        if (inputReader != null)
            inputReader.QuickSlotEvent -= HandleHotkeyPressed;

        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.UnregisterContainer(this);

        if (onItemUsedEvent != null)
            onItemUsedEvent.UnregisterListener(OnUseItem);
    }

    private void HandleHotkeyPressed(int slotIndex)
    {
        model.SetActiveSlot(slotIndex - 1);
        BaseItemDataSO currentItem = model.GetActiveItem();

        //onItemUsedEvent?.RaiseEvent(currentItem);
        onToolEquippedEvent?.RaiseEvent(new HotbarSlot(currentItem, model.GetCurrentQuantity()));
    }

    private void OnUseItem(int quantity)
    {
        RemoveActiveItem(quantity);
    }

    // ==========================================
    // CÁC HÀM GIAO TIẾP VỚI DRAG DROP MANAGER (IItemContainer)
    // ==========================================

    public bool IsMouseOver(Vector2 mousePosition)
    {
        return view.IsMouseOver(mousePosition);
    }

    public BaseItemDataSO GetCurrentItem()
    {
        return model.GetActiveItem();
    }
    public int GetCurrentQuantity()
    {
        return model.GetCurrentQuantity();
    }

    public bool TryPickupItem(Vector2 mousePosition, out BaseItemDataSO itemData, out int quantity, out int rotation, out object sourceContext)
    {
        itemData = null;
        quantity = 0;
        rotation = 0;
        sourceContext = null;

        int slotIndex = view.GetSlotIndexAtPosition(mousePosition);
        if (slotIndex == -1)
            return false;

        HotbarSlot slot = model.Slots[slotIndex];
        if (slot != null && slot.itemData != null)
        {
            itemData = slot.itemData;
            quantity = slot.quantity;
            rotation = 0; // Hotbar không có tính năng xoay đồ
            sourceContext = slotIndex; // Lưu lại Số thứ tự ô

            // Nhấc lên = Xóa khỏi Hotbar
            model.AssignItemToSlot(slotIndex, null);

            return true;
        }
        return false;
    }

    public bool TryDropItem(Vector2 mousePosition, BaseItemDataSO itemData, int quantity, int rotation)
    {
        int slotIndex = view.GetSlotIndexAtPosition(mousePosition);
        if (slotIndex == -1)
            return false;

        // Nếu ô đó đang có đồ khác thì khoan cho thả (Trong tương lai bạn có thể code tráo đồ ở đây)
        if (model.Slots[slotIndex] != null)
            return false;

        if (itemData.width > 1 || itemData.height > 1)
        {
            // Hotbar chỉ nhận đồ 1x1, không nhận đồ lớn hơn
            return false;
        }

        // Gán đồ vào ô
        model.AssignItemToSlot(slotIndex, itemData, quantity);
        return true;
    }

    public void RevertItem(object sourceContext, BaseItemDataSO itemData, int quantity, int rotation)
    {
        if (sourceContext is int originalSlotIndex)
        {
            model.AssignItemToSlot(originalSlotIndex, itemData, quantity);
        }
    }

    public void RemoveActiveItem(int quantity)
    {
        if (model.ActiveSlotIndex >= 0 && model.ActiveSlotIndex < model.MaxSlots)
        {
            HotbarSlot activeSlot = model.Slots[model.ActiveSlotIndex];
            if (activeSlot != null)
            {
                activeSlot.quantity -= quantity;
                if (activeSlot.quantity <= 0)
                {
                    // Xóa ô nếu số lượng <= 0
                    model.AssignItemToSlot(model.ActiveSlotIndex, null);
                }
                else
                {
                    // Cập nhật lại số lượng
                    model.AssignItemToSlot(model.ActiveSlotIndex, activeSlot.itemData, activeSlot.quantity);
                }
            }
        }
    }

}