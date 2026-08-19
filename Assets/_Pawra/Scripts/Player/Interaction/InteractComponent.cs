using UnityEngine;

public class InteractComponent : MonoBehaviour
{
    [Header("Cấu hình Tương tác")]
    public float interactRadius = 2f;
    // Tùy chọn: Thêm LayerMask để chỉ quét những Layer có thể tương tác (giảm lag)
    public LayerMask interactableLayer;

    private HotbarSlot currentEquippedItem;
    public HotbarSlot CurrentEquippedItem => currentEquippedItem;

    [SerializeField] private HotbarSlotParameterEventChannelSO onItemEquippedEvent;

    [SerializeField] private IntParameterEventChannelSO onItemUsedEvent;

    void OnEnable()
    {
        if (onItemEquippedEvent != null)
            onItemEquippedEvent.RegisterListener(OnItemEquipped);
    }

    void OnDisable()
    {
        if (onItemEquippedEvent != null)
            onItemEquippedEvent.UnregisterListener(OnItemEquipped);
    }

    // Bạn hãy gọi hàm này khi người chơi bấm phím E hoặc Chuột Phải
    public void Interact()
    {

        // Quét tìm tất cả Collider xung quanh
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius, interactableLayer);

        IInteractable closestInteractable = null;
        float minDistance = float.MaxValue;

        foreach (var hitCollider in hits)
        {
            Debug.Log($"[InteractComponent] Phát hiện Collider: {hitCollider.name} tại {hitCollider.transform.position}");
            // Dùng GetComponentInParent phòng trường hợp Collider nằm ở cục con
            IInteractable interactable = hitCollider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                // Tìm kẻ đứng gần mình nhất
                float dist = Vector3.Distance(transform.position, hitCollider.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestInteractable = interactable;
                }
            }
        }

        // Nếu tìm thấy thì Ra lệnh!
        if (closestInteractable != null)
        {
            Debug.Log($"[InteractComponent] Tương tác với: {closestInteractable} tại khoảng cách {minDistance}");
            closestInteractable.OnInteract(this);
        }
    }

    public bool CanInteract()
    {
        // Quét tìm tất cả Collider xung quanh
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius, interactableLayer);

        foreach (var hitCollider in hits)
        {
            IInteractable interactable = hitCollider.GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                return true; // Có ít nhất một đối tượng có thể tương tác
            }
        }
        return false; // Không có đối tượng nào có thể tương tác
    }

    private void OnItemEquipped(HotbarSlot hotbarSlot)
    {
        currentEquippedItem = hotbarSlot;
    }

    public void OnUseItem(int quantity)
    {
        if (currentEquippedItem != null && currentEquippedItem.itemData != null)
        {
            BaseItemDataSO itemData = currentEquippedItem.itemData;
            onItemUsedEvent?.RaiseEvent(quantity);
            Debug.Log($"[InteractComponent] Đang dùng item: {itemData.name} với số lượng {quantity}");
        }
    }

    // Vẽ vòng tròn vàng để bạn dễ căn chỉnh bán kính trong Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}