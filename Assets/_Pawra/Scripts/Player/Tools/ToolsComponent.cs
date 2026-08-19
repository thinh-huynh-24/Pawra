using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class ToolsComponent : MonoBehaviour
{
    [Header("Current Tool Variable")]
    [SerializeField] private CurrentToolVariableSO currentToolVariable;

    // Tool GameObject hiện tại đang cầm, có thể là Prefab của công cụ (Pickaxe, Hoe, Watering Can,...)
    [SerializeField] private GameObject WateringCanPrefab;
    [SerializeField] private GameObject HoePrefab;
    // Lắng nghe xem người chơi đang cầm gì trên tay từ Hotbar
    [Header("Event Channels")]
    [SerializeField] private HotbarSlotParameterEventChannelSO onItemEquippedEvent;
    // Kênh sự kiện phát ra khi đã vung công cụ thành công
    [SerializeField] private ToolParameterEventChannelSO onToolUsedEvent;
    [SerializeField] private CurrentStaminaVariableSO currenStamina;
    [SerializeField] private IntParameterEventChannelSO OnRequestStaminaChange;

    // Tool hiện tại đang cầm
    private IToolItemData currentTool;
    public IToolItemData CurrentTool => currentTool;

    private PlayerController controller;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
    }

    private void OnApplicationQuit()
    {
        // Reset công cụ khi thoát game
        currentTool = null;
        currentToolVariable.currentTool = null;
    }

    private void OnEnable()
    {
        if (onItemEquippedEvent != null)
        {
            onItemEquippedEvent.RegisterListener(OnItemEquipped);
        }
    }

    private void OnDisable()
    {
        if (onItemEquippedEvent != null)
        {
            onItemEquippedEvent.UnregisterListener(OnItemEquipped);
        }
    }

    public void TurnOffCurrentTool()
    {
        // Tắt Prefab của công cụ hiện tại
        if (currentTool != null)
        {
            if (currentTool.ToolType == FarmTool.WateringCan)
            {
                WateringCanPrefab.SetActive(false);
            }
            else if (currentTool.ToolType == FarmTool.Hoe)
            {
                HoePrefab.SetActive(false);
            }
        }
    }

    public void TurnOnCurrentTool()
    {
        // Bật Prefab của công cụ hiện tại
        if (currentTool != null)
        {
            if (currentTool.ToolType == FarmTool.WateringCan)
            {
                WateringCanPrefab.SetActive(true);
            }
            else if (currentTool.ToolType == FarmTool.Hoe)
            {
                HoePrefab.SetActive(true);
            }
        }
    }

    private void OnItemEquipped(HotbarSlot slot)
    {
        // Cập nhật công cụ đang cầm nếu item trên Hotbar là Tool
        if (slot != null && slot.itemData is IToolItemData toolData)
        {
            currentTool = toolData;
            currentToolVariable.currentTool = toolData;
            if (toolData.ToolType == FarmTool.WateringCan)
            {
                WateringCanPrefab.SetActive(true);
                HoePrefab.SetActive(false);
            }
            else if (toolData.ToolType == FarmTool.Hoe)
            {
                HoePrefab.SetActive(true);
                WateringCanPrefab.SetActive(false);
            }
            else
            {
                // Nếu là công cụ khác, tắt cả hai Prefab
                WateringCanPrefab.SetActive(false);
                HoePrefab.SetActive(false);
            }
            // Debug.Log($"[ToolManager] Đã trang bị công cụ: {toolData.ToolType}");
        }
        else
        {
            // Người chơi đang cất đồ hoặc cầm đồ ăn/hạt giống (không phải Tool)
            currentTool = null;
            currentToolVariable.currentTool = null;
            WateringCanPrefab.SetActive(false);
            HoePrefab.SetActive(false);
        }
    }

    public void UseCurrentTool()
    {
        // Nếu không cầm công cụ gì trên tay thì không làm gì cả
        if (currentTool == null)
            return;

        // 1. Kiểm tra thể lực từ Component của Player
        if (currentTool != null && currenStamina.Value >= currentTool.StaminaCost)
        {
            OnRequestStaminaChange?.RaiseEvent(-currentTool.StaminaCost); // Trừ thể lực
            onToolUsedEvent?.RaiseEvent(currentTool.ToolType);
        }
        else
        {
            // Debug.Log("Không đủ thể lực để dùng công cụ này!");
        }
    }
}