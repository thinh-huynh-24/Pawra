using UnityEngine;

[CreateAssetMenu(fileName = "New Structure Data", menuName = "Pawra/Structure Data")]
public class StructureDataSO : BaseDataSO // (Bạn có thể đổi thành BaseDataSO nếu đang kế thừa từ class riêng của bạn)
{
    [Header("Basic Info")]
    public string structureName;
    [TextArea] public string structureDescription;
    [Header("Visuals")]
    public GameObject structurePrefab;

    [Header("Grid Info")]
    public int width = 1;  // Chiếm bao nhiêu ô bề ngang
    public int height = 1; // Chiếm bao nhiêu ô bề dọc
}
