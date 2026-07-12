using UnityEngine;
[CreateAssetMenu(fileName = "TestItemData", menuName = "Item/TestItemData")]
public class TestItemData : BaseItemDataSO, IStackableItemData
{
    [SerializeField] private int maxStackSize = 10;

    public int MaxStackSize => maxStackSize;
}
