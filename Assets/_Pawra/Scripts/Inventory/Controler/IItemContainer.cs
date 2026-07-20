using UnityEngine;

public interface IItemContainer
{
    // Hàm gọi khi Nhấc đồ lên (Trả về true nếu nhấc thành công)
    bool TryPickupItem(Vector2 mousePosition, out BaseItemDataSO itemData, out int quantity, out int rotation, out object sourceContext);

    // Hàm gọi khi Thả đồ xuống
    bool TryDropItem(Vector2 mousePosition, BaseItemDataSO itemData, int quantity, int rotation);

    // Hàm gọi khi thả đồ rớt ra ngoài, trả đồ về đúng cái ô cũ của Container này
    void RevertItem(object sourceContext, BaseItemDataSO itemData, int quantity, int rotation);

    // Xác định xem con chuột có đang nằm trên UI của Container này không
    bool IsMouseOver(Vector2 mousePosition);
}