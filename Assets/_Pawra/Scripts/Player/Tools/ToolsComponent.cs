using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class ToolsComponent : MonoBehaviour
{
    [Header("Tool Database (Kéo các file SO vào đây)")]
    [SerializeField] private List<ToolDataSO> availableTools;

    // Tool hiện tại đang cầm
    private int currentToolIndex = 0;
    public ToolDataSO CurrentTool { get; private set; }

    private PlayerController controller;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        if (availableTools.Count > 0)
            CurrentTool = availableTools[0];
    }

    public void HandleSwitchTool(bool forward)
    {
        if (availableTools.Count == 0)
            return;

        // Chuyển đổi qua lại giữa các công cụ trong list
        currentToolIndex += forward ? 1 : -1;

        if (currentToolIndex >= availableTools.Count)
            currentToolIndex = 0;
        else if (currentToolIndex < 0)
            currentToolIndex = availableTools.Count - 1;

        CurrentTool = availableTools[currentToolIndex];

        Debug.Log($"[ToolManager] Đã đổi công cụ sang: {CurrentTool.ToolName}");

        // Bạn có thể phát Event cho UI thay đổi Icon tại đây
    }

    public void UseCurrentTool()
    {
        if (CurrentTool == null)
            return;

        // 1. Kiểm tra thể lực từ Hub (StaminaComponent)
        if (controller.StaminaComponent.HasEnoughStamina(CurrentTool.StaminaCost))
        {
            // 2. Trừ thể lực
            controller.StaminaComponent.ConsumeStamina(CurrentTool.StaminaCost);

            // 3. Thực hiện hành động (Phát Event cày đất, tưới nước...)
            Debug.Log($"[ToolManager] Đang dùng: {CurrentTool.ToolName}. Mất {CurrentTool.StaminaCost} sức.");
            // onToolUsedEvent?.RaiseEvent(CurrentTool.ToolType);
        }
        else
        {
            Debug.Log("Không đủ thể lực để dùng công cụ này!");
        }
    }
}