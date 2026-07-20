using UnityEngine;

[CreateAssetMenu(fileName = "TestUseableItemData", menuName = "Item/TestUseableItemData")]
public class TestUseableItemData : BaseItemDataSO, IUsableItemData, IStackableItemData
{
    [SerializeField] private int maxStackSize = 10;

    public int MaxStackSize => maxStackSize;
    public void Use()
    {
        Debug.Log($"Đang sử dụng item: {itemName}");
    }
}