using System.Collections.Generic;
using UnityEngine;

public class LootController : MonoBehaviour, IItemContainer
{
    public static LootController Instance { get; private set; }
    [Header("Settings")]
    [SerializeField] private int gridWidth = 5;
    [SerializeField] private int gridHeight = 4;
    [SerializeField] private int cellSize = 50;

    [Header("References")]
    [SerializeField] private InventoryView view;
    [SerializeField] private LootComponent playerRadar;

    [Header("Event Channels")]
    [SerializeField] private InventorySlotParameterEventChannelSO onItemAddedEventChannel;
    [SerializeField] private InventorySlotParameterEventChannelSO onItemRemovedEventChannel;

    [Header("UI Toggle")]
    [Tooltip("Kéo phần khung nền (Background/Panel) của Loot Window vào đây để tự ẩn/hiện")]
    [SerializeField] private GameObject uiPanelRoot;
    private InventoryModel model;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        model = new InventoryModel(gridWidth, gridHeight, cellSize, onItemAddedEventChannel, onItemRemovedEventChannel);

        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.RegisterContainer(this);
    }

    private void OnEnable()
    {
        // 1. ĐĂNG KÝ NGHE SỰ KIỆN TRƯỚC!
        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.RegisterListener(OnModelItemAdded);
        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.RegisterListener(OnModelItemRemoved);
        // 2. SAU ĐÓ MỚI QUÉT ĐỒ VÀ XẾP VÀO LƯỚI
        if (playerRadar != null)
        {
            playerRadar.OnLootListChanged += RefreshLootGrid;
            RefreshLootGrid(); // Render đồ ngay khi mở UI
        }
    }
    private void OnDisable()
    {
        if (playerRadar != null)
            playerRadar.OnLootListChanged -= RefreshLootGrid;

        if (onItemAddedEventChannel != null)
            onItemAddedEventChannel.UnregisterListener(OnModelItemAdded);
        if (onItemRemovedEventChannel != null)
            onItemRemovedEventChannel.UnregisterListener(OnModelItemRemoved);
    }

    private void OnDestroy()
    {
        DragDropManager dragManager = FindObjectOfType<DragDropManager>();
        if (dragManager != null)
            dragManager.UnregisterContainer(this);
    }

    public void RegisterPlayerRadar(LootComponent radar)
    {
        playerRadar = radar;
        playerRadar.OnLootListChanged += RefreshLootGrid;
        RefreshLootGrid(); // Render đồ ngay khi đăng ký
    }

    // ==========================================
    // ĐỒNG BỘ ĐỒ 3D DƯỚI ĐẤT LÊN LƯỚI UI
    // ==========================================
    private void RefreshLootGrid()
    {
        // 1. Dọn sạch lưới UI cũ
        ClearAllItems();
        bool hasAnyLoot = false;
        // 2. Lấy danh sách đồ dưới đất
        foreach (ItemPickup pickup in playerRadar.NearbyItems)
        {
            if (pickup == null || pickup.ItemData == null)
                continue;

            hasAnyLoot = true; // Xác nhận là CÓ ĐỒ
            AutoPlaceItemIntoGrid(pickup.ItemData, pickup.Quantity);
        }
        // 3. Tự động Ẩn/Hiện phần Giao diện
        if (uiPanelRoot != null)
        {
            uiPanelRoot.SetActive(hasAnyLoot);
        }
    }

    private void ClearAllItems()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                InventorySlot slot = model.GridArray.GetValue(x, y);
                if (slot != null && slot.itemData != null)
                {
                    model.RemoveItem(new Vector2Int(x, y), slot.quantity);
                }
            }
        }
    }

    private void AutoPlaceItemIntoGrid(BaseItemDataSO itemData, int quantity)
    {
        // Quét từng ô từ trên xuống dưới, trái qua phải để tìm chỗ trống nhét đồ vào
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (model.PlaceItem(itemData, new Vector2Int(x, y), 0, quantity))
                {
                    return; // Nhét thành công (vào chỗ trống hoặc gộp stack) thì dừng
                }
            }
        }
        Debug.LogWarning("[LootController] Kho đồ ảo đã đầy, không thể hiển thị hết đồ dưới đất!");
    }

    public void DropItemAtPosition(Vector3 worldPosition, BaseItemDataSO itemData, int quantity = 1)
    {
        ItemSpawner.Instance.SpawnItem(worldPosition, itemData, quantity);
    }


    // ==========================================
    // CÁC HÀM GIAO TIẾP VỚI DRAG DROP MANAGER
    // ==========================================

    public bool IsMouseOver(Vector2 mousePosition)
    {
        return view.IsMouseOver(mousePosition);
    }

    // NHẶT ĐỒ: Lấy từ UI -> Xóa cục 3D dưới đất
    public bool TryPickupItem(Vector2 mousePosition, out BaseItemDataSO itemData, out int quantity, out int rotation, out object sourceContext)
    {
        itemData = null;
        quantity = 0;
        rotation = 0;
        sourceContext = null;

        Vector2Int gridPos = view.GetGridPosition(mousePosition);
        InventorySlot slot = model.GridArray.GetValue(gridPos.x, gridPos.y);

        if (slot != null && slot.itemData != null)
        {
            itemData = slot.itemData;
            quantity = slot.quantity;
            rotation = slot.rotationIndex;
            sourceContext = slot.GridPosition;

            // Xóa khỏi lưới UI
            model.RemoveItem(slot.GridPosition, quantity);

            // TÌM VÀ XÓA CỤC ĐỒ 3D DƯỚI ĐẤT 
            int quantityToRemove = quantity;
            for (int i = playerRadar.NearbyItems.Count - 1; i >= 0; i--)
            {
                ItemPickup pickup = playerRadar.NearbyItems[i];
                if (pickup != null && pickup.ItemData == itemData)
                {
                    if (pickup.Quantity <= quantityToRemove)
                    {
                        quantityToRemove -= pickup.Quantity;
                        pickup.DestroyPickup();

                        // THÊM DÒNG NÀY ĐỂ RÚT CỤC ĐỒ KHỎI RADAR NGAY LẬP TỨC:
                        playerRadar.NearbyItems.RemoveAt(i);
                    }
                    else
                    {
                        pickup.Quantity -= quantityToRemove;
                        quantityToRemove = 0;
                    }

                    if (quantityToRemove <= 0)
                        break;
                }
            }
            playerRadar.CleanUpDestroyedItems();
            return true;
        }
        return false;
    }

    // VỨT ĐỒ: Kéo từ tay vào vùng Loot -> Đẻ ra cục 3D dưới đất
    public bool TryDropItem(Vector2 mousePosition, BaseItemDataSO itemData, int quantity, int rotation)
    {
        if (quantity <= 0) return false;

        if (playerRadar != null)
        {
            // Tìm vị trí dưới chân Player để đẻ đồ
            Vector3 spawnPos = playerRadar.transform.position;

            // Gọi ItemSpawner để vứt đồ
            ItemSpawner.Instance.SpawnItem(spawnPos, itemData, quantity);
            
            return true;
        }
        return false;
    }

    public void RevertItem(object sourceContext, BaseItemDataSO itemData, int quantity, int rotation)
    {
        // Khi kéo hụt, trả lại đồ văng ra đất luôn (Hoặc đưa lại vào lưới tùy bạn)
        TryDropItem(Input.mousePosition, itemData, quantity, rotation);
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
}