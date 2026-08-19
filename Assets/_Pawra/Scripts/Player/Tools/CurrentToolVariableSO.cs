using UnityEngine;

[CreateAssetMenu(fileName = "CurrentTool", menuName = "Shared Variables/Current Tool Variable")]
public class CurrentToolVariableSO : ScriptableObject
{
    [Tooltip("Key của công cụ hiện tại (VD: Pickaxe, Shovel, Axe)")]
    public IToolItemData currentTool;
}