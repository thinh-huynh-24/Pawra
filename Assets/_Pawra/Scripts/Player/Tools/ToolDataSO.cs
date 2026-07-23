using UnityEngine;

[CreateAssetMenu(fileName = "NewTool", menuName = "Player/Tool Data")]
public class ToolDataSO : ScriptableObject
{
    [Header("Basic Info")]
    public string ToolName;
    public FarmTool ToolType; // Enum để nhận diện
    public Sprite ToolIcon;   // Hình ảnh hiển thị lên UI

    [Header("Stats")]
    public int StaminaCost = 2; // Tốn bao nhiêu sức 1 lần vung
    //public float Range = 1.5f;  // Tầm xa (nếu cần)

    [Header("Visuals")]
    public GameObject ToolPrefab; // Model 3D để gắn vào tay nhân vật
}