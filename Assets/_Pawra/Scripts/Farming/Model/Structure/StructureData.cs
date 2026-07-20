using UnityEngine;

[System.Serializable]
// 1. Kế thừa từ BaseGridData của Core
public abstract class StructureData : BaseGridData
{
    public string InstanceId { get; protected set; }
    public FarmGridArea ParentGridArea { get; set; } // Tham chiếu đến GridArea chứa ô đất này
    public string StructureDataKey { get; protected set; }

    [System.NonSerialized]
    public StructureDataSO StructureDataSO;

    public StructureData(Vector2Int position, StructureDataSO structureDataSO, FarmGridArea parentGridArea)
        : base()
    {
        this.InstanceId = structureDataSO.DataKey + "_" + position.x + "_" + position.y + "_" + Random.Range(1000, 9999);
        this.ParentGridArea = parentGridArea;

        // 2. Gán giá trị vào biến GridPosition (Biến này bạn đã khai báo sẵn bên trong BaseGridData)
        this.GridPosition = position;

        this.StructureDataSO = structureDataSO;
        this.StructureDataKey = structureDataSO.DataKey;
    }
}