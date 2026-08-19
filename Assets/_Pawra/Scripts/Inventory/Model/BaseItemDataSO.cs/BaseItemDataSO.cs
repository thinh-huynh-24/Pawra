using UnityEngine;


public enum FarmTool
{
    None,       // Tay không (Mặc định)
    Hoe,        // Cuốc
    WateringCan,// Xô nước

    // Shovel,    // Xẻng
    //FishingRod  // Cần câu
}


public interface IUsableItemData
{
    void Use();
}

public interface IStackableItemData
{
    int MaxStackSize { get; }
}

public interface ISeedItemData
{
    CropDataSO CropData { get; }
    //int GrowthDuration { get; }
}

public interface IToolItemData
{
    FarmTool ToolType { get; }
    int StaminaCost { get; }
    Sprite HotBarIcon { get; }
}

public class BaseItemDataSO : BaseDataSO
{
    [SerializeField] public string itemName;
    [SerializeField] public string itemDescription;
    [SerializeField] public GameObject panelPrefab;
    [SerializeField] public Sprite itemIcon;
    [SerializeField] public int width;
    [SerializeField] public int height;


}



