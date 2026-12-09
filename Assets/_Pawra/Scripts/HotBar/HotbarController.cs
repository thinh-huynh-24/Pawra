using UnityEngine;

using System.Collections.Generic;

public class HotbarController : MonoBehaviour, IItemContainer, ISaveable
{
    // References to the HotbarView and InputReader components, as well as event channels for broadcasting item equipped and used events
    [Header("References")]
    [SerializeField] private HotbarView view;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private ItemDataDatabaseSO itemDatabase;

    // Event channels for broadcasting item equipped and used events, as well as inventory sync events
    [Header("Broadcasting Events")]
    [SerializeField] private HotbarSlotParameterEventChannelSO onItemEquippedEvent;
    [SerializeField] private IntParameterEventChannelSO onItemUsedEvent;

    // Event channels for broadcasting inventory sync events, allowing the hotbar to respond to changes in the inventory
    [Header("Inventory Sync Events")]
    [SerializeField] private InventorySlotParameterEventChannelSO onInventoryAddedEvent;
    [SerializeField] private InventorySlotParameterEventChannelSO onInventoryRemovedEvent;

    private HotbarModel model;
    public HotbarModel Model => model;

    private PlayerController playerController;
    private PlayerController GetPlayer()
    {
        if (playerController == null)
            playerController = FindObjectOfType<PlayerController>();
        return playerController;
    }

    private void EnsureModelInitialized()
    {
        if (model != null)
            return;

        InventoryController inventory = FindObjectOfType<InventoryController>(true);
        if (inventory != null && inventory.Model != null)
        {
            model = new HotbarModel(inventory.Model, 4);
            model.OnSlotDataChanged -= HandleSlotDataChanged; // Tránh đăng ký nhiều lần
            model.OnSlotDataChanged += HandleSlotDataChanged;
            
            if (view != null)
                view.Setup(model);
        }
    }

    private void Start()
    {
        EnsureModelInitialized();
        if (model == null)
        {
            Debug.LogError("Hotbar: Không tìm thấy InventoryController (hoặc Inventory chưa chạy Awake)! Hệ thống sẽ tự thử kết nối lại sau.");
        }
        else
        {
            // Mặc định chọn slot đầu tiên (Slot 1) khi mới vào game
            HandleHotkeyChanged(true);
            HandleHotkeyChanged(false);
        }

        // Register this hotbar controller with the DragDropManager to enable drag-and-drop functionality
        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.RegisterContainer(this);
    }

    private void OnEnable()
    {
        if (inputReader != null)
            inputReader.SwitchSlotEvent += HandleHotkeyChanged;
        // inputReader.SlotPressedEvent += HandleHotkeyPressed;

        if (onItemUsedEvent != null)
            onItemUsedEvent.RegisterListener(OnUseItem);

        if (onInventoryAddedEvent != null)
            onInventoryAddedEvent.RegisterListener(OnInventoryChanged);

        if (onInventoryRemovedEvent != null)
            onInventoryRemovedEvent.RegisterListener(OnInventoryChanged);
    }

    private void OnDisable()
    {
        if (inputReader != null)
            inputReader.SwitchSlotEvent -= HandleHotkeyChanged;

        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.UnregisterContainer(this);

        if (onItemUsedEvent != null)
            onItemUsedEvent.UnregisterListener(OnUseItem);

        if (onInventoryAddedEvent != null)
            onInventoryAddedEvent.UnregisterListener(OnInventoryChanged);

        if (onInventoryRemovedEvent != null)
            onInventoryRemovedEvent.UnregisterListener(OnInventoryChanged);
    }

    private void OnInventoryChanged(InventorySlot slot)
    {
        if (SaveLoadManager.IsLoading) return; // Không đồng bộ lúc đang load game

        EnsureModelInitialized();
        if (model != null)
        {
            // [ĐÃ SỬA LỖI]: Bỏ tính năng tự động xóa shortcut khi số lượng = 0.
            // Nhờ vậy, khi bạn nhấc món đồ lên (quantity tạm thời = 0), shortcut vẫn nằm chờ trên Hotbar (Ghost item).
            // Khi bạn đặt món đồ xuống lại kho, số lượng sẽ tự động cập nhật lại đúng như cũ!
            // Nếu người chơi muốn xóa shortcut, họ có thể tự kéo nó ra khỏi Hotbar.
            /*
            for (int i = 0; i < model.MaxSlots; i++)
            {
                if (model.Slots[i] != null && model.GetQuantityAtSlot(i) <= 0)
                {
                    model.AssignItemToSlot(i, null);
                }
            }
            */

            // Đồng bộ luôn số lượng của vật phẩm đang cầm trên tay (nếu có nhặt thêm/vứt bớt)
            HandleSlotDataChanged(model.ActiveSlotIndex, model.GetActiveItem());
        }

        if (view != null)
            view.RefreshAllSlots();
    }

    // Handles hotkey changes for switching the active hotbar slot, updating the model and broadcasting the equipped item event
    private void HandleHotkeyChanged(bool isNext)
    {
        PlayerController player = GetPlayer();
        if (player != null && (player.IsUsingTool || player.IsInteracting))
            return; // Khóa việc đổi đồ khi đang dùng tool hoặc đang tương tác

        EnsureModelInitialized();
        if (model == null)
            return;

        int newIndex = model.ActiveSlotIndex + (isNext ? 1 : -1);
        if (newIndex < 0)
            newIndex = model.MaxSlots - 1;
        if (newIndex >= model.MaxSlots)
            newIndex = 0;

        model.SetActiveSlot(newIndex);
        BaseItemDataSO currentItem = model.GetActiveItem();

        if (currentItem != null)
            onItemEquippedEvent?.RaiseEvent(new HotbarSlot(currentItem, model.GetCurrentQuantity()));
        else
            onItemEquippedEvent?.RaiseEvent(null);
    }
    private void HandleHotkeyPressed(int slotIndex)
    {
        PlayerController player = GetPlayer();
        if (player != null && (player.IsUsingTool || player.IsInteracting))
            return; // Khóa việc đổi đồ khi đang dùng tool hoặc đang tương tác

        EnsureModelInitialized();
        if (model == null)
            return;

        model.SetActiveSlot(slotIndex - 1);
        BaseItemDataSO currentItem = model.GetActiveItem();

        if (currentItem != null)
            onItemEquippedEvent?.RaiseEvent(new HotbarSlot(currentItem, model.GetCurrentQuantity()));
        else
            onItemEquippedEvent?.RaiseEvent(null);
    }

    private void HandleSlotDataChanged(int slotIndex, BaseItemDataSO itemData)
    {
        if (model != null && slotIndex == model.ActiveSlotIndex)
        {
            if (itemData != null)
                onItemEquippedEvent?.RaiseEvent(new HotbarSlot(itemData, model.GetCurrentQuantity()));
            else
                onItemEquippedEvent?.RaiseEvent(null);
        }
    }

    private void OnUseItem(int quantity)
    {
        EnsureModelInitialized();
        if (model == null)
            return;

        BaseItemDataSO activeItem = model.GetActiveItem();
        if (activeItem != null)
        {
            InventoryController inventory = FindObjectOfType<InventoryController>(true);
            if (inventory != null && inventory.Model != null)
            {
                // Consume the item from the inventory and update the hotbar model if the quantity reaches zero
                inventory.Model.ConsumeItemAnywhere(activeItem, quantity);

                // [ĐÃ SỬA LỖI]: Bỏ tự động xóa để giữ lại Ghost Item trên Hotbar
                /*
                if (model.GetCurrentQuantity() <= 0)
                {
                    model.AssignItemToSlot(model.ActiveSlotIndex, null);
                }
                */
            }
        }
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
        EnsureModelInitialized();
        return model?.GetActiveItem();
    }
    public int GetCurrentQuantity()
    {
        EnsureModelInitialized();
        return model != null ? model.GetCurrentQuantity() : 0;
    }

    public bool TryPickupItem(Vector2 mousePosition, out BaseItemDataSO itemData, out int quantity, out int rotation, out object sourceContext)
    {
        EnsureModelInitialized();
        itemData = null;
        quantity = 0;
        rotation = 0;
        sourceContext = null;

        if (model == null)
            return false;

        int slotIndex = view.GetSlotIndexAtPosition(mousePosition);
        if (slotIndex != -1 && model.Slots[slotIndex] != null)
        {
            // Lấy dữ liệu item để tạo icon kéo thả
            itemData = model.Slots[slotIndex];

            // Đặt quantity = 0 để hệ thống hiểu đây chỉ là Shortcut (Ghost Item), không phải đồ thật.
            // Nếu người chơi thả ra ngoài, đồ sẽ không bị vứt thật ra đất.
            quantity = 0;

            sourceContext = slotIndex;

            // Xóa ngay lập tức khỏi Hotbar khi bắt đầu nhấc lên
            model.AssignItemToSlot(slotIndex, null);
            return true;
        }

        return false;
    }

    public bool TryDropItem(Vector2 mousePosition, BaseItemDataSO itemData, int quantity, int rotation)
    {
        EnsureModelInitialized();
        if (model == null)
            return false;

        int slotIndex = view.GetSlotIndexAtPosition(mousePosition);
        if (slotIndex == -1)
            return false;

        model.AssignItemToSlot(slotIndex, itemData);

        return false; // Trả về false để DragDropManager không trừ số lượng đồ trên tay (vì đây chỉ là gán Shortcut)
    }

    public void RevertItem(object sourceContext, BaseItemDataSO itemData, int quantity, int rotation)
    {
        // Not needed for hotbar shortcuts
        // Chủ ý bỏ trống: Khi kéo hụt hoặc vứt ra ngoài, Shortcut sẽ tự mất (Gỡ gán)
    }

    // ==========================================
    // TÍNH NĂNG SAVE/LOAD GAME (ISaveable)
    // ==========================================
    public void LoadData(GameData data)
    {
        EnsureModelInitialized();
        if (model == null || itemDatabase == null) return;

        itemDatabase.Initialize();

        // Xóa hotbar cũ
        for (int i = 0; i < model.MaxSlots; i++)
        {
            model.AssignItemToSlot(i, null);
        }

        if (data.hotbarData != null)
        {
            for (int i = 0; i < data.hotbarData.Count && i < model.MaxSlots; i++)
            {
                string itemID = data.hotbarData[i].itemID;
                if (!string.IsNullOrEmpty(itemID) && itemDatabase.TryGet(itemID, out BaseItemDataSO item))
                {
                    model.AssignItemToSlot(i, item);
                }
            }
        }
        if (view != null) view.RefreshAllSlots();
    }

    public void SaveData(ref GameData data)
    {
        EnsureModelInitialized();
        if (model == null) return;

        data.hotbarData.Clear();
        for (int i = 0; i < model.MaxSlots; i++)
        {
            BaseItemDataSO item = model.Slots[i];
            data.hotbarData.Add(new HotbarSlotSaveData 
            { 
                itemID = item != null ? item.GetKey() : "" 
            });
        }
    }
}