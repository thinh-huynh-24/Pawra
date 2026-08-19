using UnityEngine;
[CreateAssetMenu(fileName = "NewToolItem", menuName = "Item/Tool Item")]
public class ToolsItemsData : BaseItemDataSO, IToolItemData
{
    [Header("Tool Specific Settings")]
    [SerializeField] private FarmTool toolType = FarmTool.None;
    [SerializeField] private int staminaCost = 5;
    public FarmTool ToolType => toolType;
    public int StaminaCost => staminaCost;

    [SerializeField] private Sprite hotBarIcon;
    public Sprite HotBarIcon => hotBarIcon;
}