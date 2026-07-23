using UnityEngine;

public class ItemSpawner : BaseSingleton<ItemSpawner>
{
    [Header("Settings")]
    [Tooltip("Kéo Prefab cục đồ 3D rớt dưới đất vào đây")]
    [SerializeField] private GameObject genericDropPrefab;

    /// <summary>
    /// Đẻ 1 cục đồ rớt ra đất tại vị trí chỉ định. Dùng: ItemSpawner.Instance.SpawnItem(...)
    /// </summary>
    public void SpawnItem(Vector3 worldPosition, BaseItemDataSO itemData, int quantity = 1)
    {
        if (genericDropPrefab == null || itemData == null)
        {
            Debug.LogWarning("[ItemSpawner] Chưa gắn Generic Drop Prefab hoặc thiếu ItemData!");
            return;
        }

        // Đẻ đồ cao hơn mặt đất một chút để tránh kẹt
        GameObject droppedGO = Instantiate(genericDropPrefab, worldPosition + new Vector3(0, 1f, 0), Quaternion.identity);

        // CHỐNG ĐẨY NGƯỜI CHƠI: Bỏ qua va chạm vật lý giữa đồ vật và cơ thể Player
        Collider itemCollider = droppedGO.GetComponent<Collider>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && itemCollider != null)
        {
            // Tìm CharacterController hoặc CapsuleCollider của Player (tránh lấy nhầm SphereCollider của Radar)
            Collider playerBody = player.GetComponent<CharacterController>();
            if (playerBody == null) playerBody = player.GetComponent<CapsuleCollider>();

            if (playerBody != null)
            {
                Physics.IgnoreCollision(itemCollider, playerBody);
            }
        }

        if (droppedGO.TryGetComponent(out ItemPickup pickupInfo))
        {
            pickupInfo.ItemData = itemData;
            pickupInfo.Quantity = quantity;

            // Văng đồ ngẫu nhiên bằng Rigidbody
            if (droppedGO.TryGetComponent(out Rigidbody rb))
            {
                rb.AddForce(new Vector3(Random.Range(-2f, 2f), 3f, Random.Range(-2f, 2f)), ForceMode.Impulse);
            }
        }
    }
}
