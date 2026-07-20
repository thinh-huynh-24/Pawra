using UnityEngine;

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

public class BaseItemDataSO : BaseDataSO
{
    [SerializeField] public string itemName;
    [SerializeField] public string itemDescription;
    [SerializeField] public GameObject panelPrefab;
    [SerializeField] public Sprite itemIcon;
    [SerializeField] public int width;
    [SerializeField] public int height;


}



