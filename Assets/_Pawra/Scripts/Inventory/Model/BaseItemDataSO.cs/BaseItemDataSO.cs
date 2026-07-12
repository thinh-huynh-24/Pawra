using UnityEngine;

public interface IUsableItemData
{
    void Use();
}

public interface IStackableItemData
{
    int MaxStackSize { get; }
}

public interface IConsumeItemData
{
    void Consume();
}
public interface IEquipableItemData
{
    void Equip();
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



