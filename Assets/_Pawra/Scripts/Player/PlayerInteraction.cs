using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Cấu hình Tương tác")]
    public float interactRadius = 2f;
    // Tùy chọn: Thêm LayerMask để chỉ quét những Layer có thể tương tác (giảm lag)
    public LayerMask interactableLayer;

    [SerializeField] private InputReader inputManager;
    [SerializeField] private HotbarController hotbarController;
    public HotbarController HotbarController => hotbarController;
    //[SerializeField] private ItemParameterEventChannelSO onItemUsedEvent;

    void OnEnable()
    {
        if (inputManager != null)
        {
            inputManager.InteractEvent += TryInteract;
        }

    }

    void OnDisable()
    {
        if (inputManager != null)
        {
            inputManager.InteractEvent -= TryInteract;
        }
    }

    // Bạn hãy gọi hàm này khi người chơi bấm phím E hoặc Chuột Phải
    public void TryInteract()
    {

        // Quét tìm tất cả Collider xung quanh
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius, interactableLayer);

        IInteractable closestInteractable = null;
        float minDistance = float.MaxValue;

        foreach (var hitCollider in hits)
        {
            //Debug.Log($"[PlayerInteraction] Phát hiện Collider: {hitCollider.name} tại {hitCollider.transform.position}");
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
            else
            {
            }
        }

        // Nếu tìm thấy thì Ra lệnh!
        if (closestInteractable != null)
        {
            Debug.Log($"[PlayerInteraction] Tương tác với {closestInteractable} tại khoảng cách {minDistance}");
            closestInteractable.OnInteract(this);
        }
    }

    // Vẽ vòng tròn vàng để bạn dễ căn chỉnh bán kính trong Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}