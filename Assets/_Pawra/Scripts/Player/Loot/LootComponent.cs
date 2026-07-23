using System.Collections.Generic;
using UnityEngine;
using System;

[RequireComponent(typeof(SphereCollider))]
public class LootComponent : MonoBehaviour
{
    [Header("Loot Radar Settings")]
    [Tooltip("Bán kính phát hiện đồ vật xung quanh Player")]
    [SerializeField] private float detectionRadius = 3f;

    // Danh sách tất cả các món đồ 3D đang nằm dưới chân
    public List<ItemPickup> NearbyItems { get; private set; } = new List<ItemPickup>();

    // Sự kiện báo cho UI biết mỗi khi có đồ rớt vào/ra khỏi bán kính
    public event Action OnLootListChanged;

    private void Awake()
    {
        // Cấu hình vùng radar cho Player
        SphereCollider radar = GetComponent<SphereCollider>();
        if (radar != null)
        {
            radar.isTrigger = true;
            radar.radius = detectionRadius;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ItemPickup pickup = other.GetComponent<ItemPickup>();
        if (pickup != null && !NearbyItems.Contains(pickup))
        {
            NearbyItems.Add(pickup);
            OnLootListChanged?.Invoke();
            Debug.Log($"[LootRadar] Phát hiện món đồ mới dưới chân: {pickup.ItemData.name}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ItemPickup pickup = other.GetComponent<ItemPickup>();
        if (pickup != null && NearbyItems.Contains(pickup))
        {
            NearbyItems.Remove(pickup);
            OnLootListChanged?.Invoke();
            Debug.Log($"[LootRadar] Đi xa khỏi món đồ: {pickup.ItemData.name}");
        }
    }

    // Cập nhật lại danh sách (đề phòng trường hợp đồ bị Destroy khi đang đứng gần)
    public void CleanUpDestroyedItems()
    {
        bool hasChanged = false;
        for (int i = NearbyItems.Count - 1; i >= 0; i--)
        {
            if (NearbyItems[i] == null)
            {
                NearbyItems.RemoveAt(i);
                hasChanged = true;
            }
        }
        if (hasChanged)
            OnLootListChanged?.Invoke();
    }
}