using UnityEngine;
[CreateAssetMenu(fileName = "New Crop Data", menuName = "Pawra/Crop Data")]

public class CropDataSO : BaseDataSO
{
    [Header("Crop Info")]
    [SerializeField] public int growthDuration = 60; // Thời gian cần để cây trồng lớn lên (tính bằng giây)
    [SerializeField] public BaseItemDataSO harvestedItem;
    [SerializeField] public GameObject seedPrefab;
    [SerializeField] public GameObject cropPrefab;
    [SerializeField] public GameObject harvestPrefab;
    [SerializeField] public GameObject deadPrefab;
}