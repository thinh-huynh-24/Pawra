using UnityEngine;

// Danh sách tất cả các loại màn hình có trong game
public enum ViewType
{
    None,
    Inventory,
    Shop,
    Pause,
    Settings,
    Chest // Rương chứa đồ
}

// Bất kỳ Panel nào muốn UIManager quản lý đều phải gắn script này
public class UIView : MonoBehaviour
{
    [Tooltip("Loại màn hình này là gì?")]
    public ViewType viewType;

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }
}
