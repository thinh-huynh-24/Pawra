using UnityEngine;
[CreateAssetMenu(fileName = "New Crop Data", menuName = "Pawra/Crop Data")]

public class CropDataSO : BaseDataSO
{
    [Header("Crop Info")]
    [SerializeField] public int growthDuration = 60; // Thời gian cần để cây trồng lớn lên (tính bằng giây)
    [SerializeField] public BaseItemDataSO harvestedItem;
    [SerializeField] public int harvestedAmount = 1;

    // Đã đổi thành List để bạn có thể chọn nhiều mùa trên Inspector
    [SerializeField] public System.Collections.Generic.List<SeasonType> seasons;

    [SerializeField] public GameObject seedPrefab;
    [SerializeField] public GameObject cropPrefab;
    [SerializeField] public GameObject harvestPrefab;
    [SerializeField] public GameObject deadPrefab;
}