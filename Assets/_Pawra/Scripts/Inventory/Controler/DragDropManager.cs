using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class DragDropManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputReader inputReader;
    private Vector2 currentMousePosition;

    // Canvas và Prefab để vẽ cái hình vật phẩm bám theo chuột
    [SerializeField] private Transform dragCanvas;

    // Danh sách tất cả các Túi đồ/Rương đang mở
    private List<IItemContainer> activeContainers = new List<IItemContainer>();

    // Trạng thái kéo thả
    private bool isDragging = false;
    private BaseItemDataSO draggedItem;
    private int draggedQuantity;
    private int draggedRotation;

    // Ghi nhớ cái Container đã nhấc đồ lên
    private IItemContainer sourceContainer;
    // Ghi nhớ cái Context của Container đã nhấc đồ lên (để trả về đúng chỗ cũ nếu thả hụt)
    private object sourceContext;

    private GameObject draggedVisualObject; // Hình ảnh bám theo chuột

    private void OnEnable()
    {
        if (inputReader != null)
        {
            // Chỉ dùng duy nhất sự kiện Click Chuột Trái
            inputReader.InventoryLeftClickEvent += HandleLeftClick;

            inputReader.InventoryUINavigateEvent += HandleMouseMove;
            inputReader.IRotateItemEvent += HandleRotate;
        }
    }

    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.InventoryLeftClickEvent -= HandleLeftClick;
            inputReader.InventoryUINavigateEvent -= HandleMouseMove;
            inputReader.IRotateItemEvent -= HandleRotate;
        }
    }

    public void RegisterContainer(IItemContainer container)
    {
        if (!activeContainers.Contains(container))
            activeContainers.Add(container);
    }

    public void UnregisterContainer(IItemContainer container)
    {
        if (activeContainers.Contains(container))
            activeContainers.Remove(container);
    }

    // =====================================
    // LOGIC CLICK ĐỂ NHẤC HOẶC THẢ
    // =====================================
    private void HandleLeftClick()
    {
        if (!isDragging)
        {
            TryPickup();
        }
        else
        {
            TryDrop();
        }
    }

    private void TryPickup()
    {
        Vector2 mousePos = currentMousePosition;
        foreach (var container in activeContainers)
        {
            if (container.IsMouseOver(mousePos))
            {
                if (container.TryPickupItem(mousePos, out draggedItem, out draggedQuantity, out draggedRotation, out sourceContext))
                {
                    isDragging = true;
                    sourceContainer = container;
                    // THỰC THI TODO: Đẻ ra hình ảnh vật phẩm bám theo chuột
                    CreateDraggedVisual(draggedItem, draggedRotation, mousePos);

                    Debug.Log($"[DragManager] Đã NHẤC {draggedItem.name} lên!");
                    break;
                }
            }
        }
    }

    private void CreateDraggedVisual(BaseItemDataSO itemData, int rotationIndex, Vector2 startPosition)
    {
        // Nếu bạn chưa gán dragCanvas trong Unity, nó sẽ báo lỗi, nhớ gán nhé!
        if (dragCanvas == null)
            return;
        // 1. Tạo GameObject từ Prefab có sẵn trong data
        draggedVisualObject = Instantiate(itemData.panelPrefab, dragCanvas);

        // 2. Gán icon hình ảnh
        Image img = draggedVisualObject.GetComponentInChildren<Image>();
        if (img != null)
            img.sprite = itemData.itemIcon;
        // 3. Cập nhật con số số lượng
        TextMeshProUGUI textUI = draggedVisualObject.GetComponentInChildren<TextMeshProUGUI>(true);
        if (textUI != null)
        {
            if (draggedQuantity > 1)
            {
                textUI.text = draggedQuantity.ToString();
                textUI.gameObject.SetActive(true);
            }
            else
            {
                textUI.gameObject.SetActive(false);
            }
        }
        // 4. Xoay hình ảnh theo đúng góc lúc nhấc lên
        RectTransform rectTransform = draggedVisualObject.GetComponent<RectTransform>();
        rectTransform.localEulerAngles = new Vector3(0, 0, -90f * rotationIndex);


        // 5. Tính toán tâm (Pivot) để con chuột luôn nằm đúng góc trên cùng bên trái của món đồ
        float px = 0;
        float py = 0;
        int state = rotationIndex % 4;
        switch (state)
        {
            case 0:
                px = 0.5f / itemData.width;
                py = 0.5f / itemData.height;
                break;
            case 1:
                px = 1f - (0.5f / itemData.width);
                py = 0.5f / itemData.height;
                break;
            case 2:
                px = 1f - (0.5f / itemData.width);
                py = 1f - (0.5f / itemData.height);
                break;
            case 3:
                px = 0.5f / itemData.width;
                py = 1f - (0.5f / itemData.height);
                break;
        }
        rectTransform.pivot = new Vector2(px, py);
        // 6. Gắn tọa độ lập tức vào con chuột
        rectTransform.position = startPosition;

        // 7. Ép nó hiển thị đè lên trên cùng của tất cả UI khác
        draggedVisualObject.transform.SetAsLastSibling();

        // 8. Cập nhật vị trí và góc quay cho Text
        UpdateTextUI();
    }

    private void TryDrop()
    {
        Vector2 mousePos = currentMousePosition;
        bool droppedSuccessfully = false;
        foreach (var container in activeContainers)
        {
            if (container.IsMouseOver(mousePos))
            {
                if (container.TryDropItem(mousePos, draggedItem, draggedQuantity, draggedRotation))
                {
                    droppedSuccessfully = true;
                    Debug.Log($"[DragManager] Đã THẢ đồ thành công!");
                    break;
                }
            }
        }
        // ======================= THAY ĐỔI Ở ĐÂY =======================
        // Nếu click ra ngoài không khí (Thả hụt)
        if (!droppedSuccessfully && sourceContainer != null)
        {
            // Tìm ông LootController trong danh sách (vì ổng biết cách đẻ đồ 3D)
            LootController lootContainer = activeContainers.OfType<LootController>().FirstOrDefault();

            if (lootContainer != null)
            {
                // Cố gắng vứt đồ ra đất. Nếu vứt thất bại (do thiếu Prefab hoặc Player Radar), thì nhét lại vào túi!
                bool success = lootContainer.TryDropItem(mousePos, draggedItem, draggedQuantity, draggedRotation);
                if (success)
                {
                    Debug.Log($"[DragManager] Ném đồ ra ngoài đất!");
                }
                else
                {
                    Debug.LogWarning("[DragManager] Không thể ném đồ ra đất (có thể do chưa kéo Prefab trong LootController). Trả đồ lại vào túi!");
                    sourceContainer.RevertItem(sourceContext, draggedItem, draggedQuantity, draggedRotation);
                }
            }
            else
            {
                // Phòng hờ nếu game không có LootController thì mới cất lại vào Balo
                sourceContainer.RevertItem(sourceContext, draggedItem, draggedQuantity, draggedRotation);
            }
        }
        // ===============================================================
        ResetDrag();
    }

    // =====================================
    // CÁC HÀM PHỤ TRỢ (Di chuyển, Xoay)
    // =====================================
    private void HandleMouseMove(Vector2 mousePos)
    {
        currentMousePosition = mousePos; // <--- THÊM DÒNG NÀY ĐỂ LƯU TỌA ĐỘ
        if (isDragging && draggedVisualObject != null)
        {
            draggedVisualObject.transform.position = mousePos;
        }
    }

    private void HandleRotate()
    {
        if (isDragging)
        {
            draggedRotation = (draggedRotation + 1) % 4;
            // Cập nhật hình ảnh bám theo chuột
            // cập nhật piviot của text số lượng
            if (draggedVisualObject != null)
            {
                RectTransform rectTransform = draggedVisualObject.GetComponent<RectTransform>();
                rectTransform.localEulerAngles = new Vector3(0, 0, -90f * draggedRotation);
                // Cập nhật vị trí và góc quay cho Text
                UpdateTextUI();
                // 4. Tính toán lại pivot cho cả Item (để chuột luôn cầm ở góc chuẩn)
                Vector2 rectpivot = new Vector2(0f, 0f);
                int state = draggedRotation % 4;
                switch (state)
                {
                    case 0:
                        rectpivot.x = 0.5f / draggedItem.width;
                        rectpivot.y = 0.5f / draggedItem.height;
                        break;
                    case 1:
                        rectpivot.x = 1f - (0.5f / draggedItem.width);
                        rectpivot.y = 0.5f / draggedItem.height;
                        break;
                    case 2:
                        rectpivot.x = 1f - (0.5f / draggedItem.width);
                        rectpivot.y = 1f - (0.5f / draggedItem.height);
                        break;
                    case 3:
                        rectpivot.x = 0.5f / draggedItem.width;
                        rectpivot.y = 1f - (0.5f / draggedItem.height);
                        break;
                }
                rectTransform.pivot = rectpivot;
            }
        }

    }

    private void UpdateTextUI()
    {
        if (draggedVisualObject == null)
            return;

        TextMeshProUGUI textUI = draggedVisualObject.GetComponentInChildren<TextMeshProUGUI>(true);
        if (textUI != null)
        {
            // 1. Text xoay ngược lại (+90) để luôn đứng thẳng
            textUI.rectTransform.localEulerAngles = new Vector3(0, 0, 90f * draggedRotation);

            // 2. Set Pivot về giữa để chữ xoay tại chỗ
            textUI.rectTransform.pivot = new Vector2(0.5f, 0.5f);

            // 3. Tính toán ô góc dưới cùng bên trái (Visual Bottom-Left)
            int state = draggedRotation % 4;
            int W = draggedItem.width;
            int H = draggedItem.height;
            int cx = 0;
            int cy = 0;

            switch (state)
            {
                case 0:
                    cx = 0;
                    cy = 0;
                    break;
                case 1:
                    cx = W - 1;
                    cy = 0;
                    break;
                case 2:
                    cx = W - 1;
                    cy = H - 1;
                    break;
                case 3:
                    cx = 0;
                    cy = H - 1;
                    break;
            }

            // 4. Set Anchors neo vào đúng ô (cx, cy) có tính đến margin 0.06
            float minX = (cx + 0.06f) / W;
            float maxX = (cx + 0.94f) / W;
            float minY = (cy + 0.06f) / H;
            float maxY = (cy + 0.94f) / H;

            textUI.rectTransform.anchorMin = new Vector2(minX, minY);
            textUI.rectTransform.anchorMax = new Vector2(maxX, maxY);

            // Reset vị trí để khớp hoàn toàn với Anchors
            textUI.rectTransform.offsetMin = Vector2.zero;
            textUI.rectTransform.offsetMax = Vector2.zero;
        }
    }



    private void ResetDrag()
    {
        isDragging = false;
        draggedItem = null;
        sourceContainer = null;
        if (draggedVisualObject != null)
            Destroy(draggedVisualObject);
    }

}