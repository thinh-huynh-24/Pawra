using UnityEngine;

[CreateAssetMenu(fileName = "New Seed Item Data", menuName = "Items/Seed Item Data")]
public class SeedItemDataSO : BaseItemDataSO, ISeedItemData, IStackableItemData
{
    [Header("Seed Info")]
    [SerializeField] private CropDataSO cropData;
    [SerializeField] private int maxStackSize = 5;
    //[SerializeField] private int growthDuration = 60; // Thời gian cần để cây trồng lớn lên (tính bằng giây)
    public CropDataSO CropData => cropData;
    public int MaxStackSize => maxStackSize;
    //public int GrowthDuration => growthDuration;
}