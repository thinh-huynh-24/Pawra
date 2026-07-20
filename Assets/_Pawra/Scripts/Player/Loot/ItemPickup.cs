using UnityEngine;
// Không ép buộc loại Collider nữa, để bạn tự do setup trong Unity
public class ItemPickup : MonoBehaviour
{
    [Header("Item Data")]
    public BaseItemDataSO ItemData;
    public int Quantity = 1;
    public void DestroyPickup()
    {
        Destroy(gameObject);
    }
}