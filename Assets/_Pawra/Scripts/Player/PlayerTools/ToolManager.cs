using System;
using UnityEngine;

public class ToolManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputReader inputReader;

    [Header("Broadcasting Events")]
    //[SerializeField] private ToolParameterEventChannelSO onToolEquippedEvent; // Báo hiệu đã cầm Tool
    //[SerializeField] private ItemParameterEventChannelSO onItemEquippedEvent; // Đề phòng cất Item
    [SerializeField] private ToolParameterEventChannelSO onToolUsedEvent; // Đề phòng cất Item

    public FarmTool CurrentTool { get; private set; } = FarmTool.None;

    private void Awake()
    {
        if (inputReader != null)
            inputReader.SwitchToolEvent += HandleSwitchTool;
        inputReader.UseToolsEvent += HandleUseTool;
    }

    private void OnDestroy()
    {
        if (inputReader != null)
            inputReader.SwitchToolEvent -= HandleSwitchTool;
        inputReader.UseToolsEvent -= HandleUseTool;
    }

    private void HandleSwitchTool(bool forward)
    {
        int toolCount = Enum.GetNames(typeof(FarmTool)).Length;
        int nextToolIndex = ((int)CurrentTool + (forward ? 1 : -1 + toolCount)) % toolCount;
        CurrentTool = (FarmTool)nextToolIndex;

        // 1. Phát sóng "TÔI ĐANG CẦM CÔNG CỤ NÀY!"
        //onToolEquippedEvent?.RaiseEvent(CurrentTool);

        // 2. Ép nhân vật cất Hạt giống/Vật phẩm đang cầm trên tay (Truyền null)
        //onItemEquippedEvent?.RaiseEvent(null);

        Debug.Log($"[ToolManager] Đã đổi công cụ sang: {CurrentTool}");
    }

    private void HandleUseTool()
    {
        // 1. Phát sóng "TÔI ĐANG DÙNG CÔNG CỤ NÀY!"
        onToolUsedEvent?.RaiseEvent(CurrentTool);

        Debug.Log($"[ToolManager] Đang dùng công cụ: {CurrentTool}");
    }
}