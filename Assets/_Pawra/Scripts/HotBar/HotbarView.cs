using UnityEngine;
using UnityEngine.UI;
using TMPro; // Đừng quên cái này

public class HotbarView : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Kéo thả UI Image đại diện cho các ô Hotbar vào đây")]
    [SerializeField] private Image[] slotImages;

    [Tooltip("Khung viền sáng hiển thị ô đang được chọn")]
    [SerializeField] private RectTransform highlightRect;

    private HotbarModel model;

    public void Setup(HotbarModel hotbarModel)
    {
        this.model = hotbarModel;
        model.OnSlotDataChanged += UpdateSlotVisual;
        model.OnActiveSlotChanged += UpdateHighlight;
        highlightRect.gameObject.SetActive(false);

        for (int i = 0; i < slotImages.Length; i++)
        {
            slotImages[i].sprite = null;
            slotImages[i].color = Color.clear;
        }
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnSlotDataChanged -= UpdateSlotVisual;
            model.OnActiveSlotChanged -= UpdateHighlight;
        }
    }

    public bool IsMouseOver(Vector2 mousePos)
    {
        return GetSlotIndexAtPosition(mousePos) != -1;
    }

    public int GetSlotIndexAtPosition(Vector2 mousePos)
    {
        for (int i = 0; i < slotImages.Length; i++)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(slotImages[i].rectTransform, mousePos))
            {
                return i;
            }
        }
        return -1;
    }

    private void UpdateSlotVisual(int slotIndex, BaseItemDataSO itemData)
    {
        if (slotIndex < 0 || slotIndex >= slotImages.Length)
            return;

        if (itemData != null)
        {
            if (itemData is IToolItemData toolData)
            {
                slotImages[slotIndex].sprite = toolData.HotBarIcon;
            }
            else
            {
                slotImages[slotIndex].sprite = itemData.itemIcon;
            }
            
            slotImages[slotIndex].color = Color.white;

            TextMeshProUGUI textUI = slotImages[slotIndex].GetComponentInChildren<TextMeshProUGUI>(true);
            if (textUI != null)
            {
                int quantity = model.GetQuantityAtSlot(slotIndex);
                textUI.text = quantity.ToString();
                textUI.gameObject.SetActive(quantity > 1);
            }
        }
        else
        {
            slotImages[slotIndex].sprite = null;
            slotImages[slotIndex].color = Color.clear;

            TextMeshProUGUI textUI = slotImages[slotIndex].GetComponentInChildren<TextMeshProUGUI>(true);
            if (textUI != null)
                textUI.gameObject.SetActive(false);
        }
    }

    private void UpdateHighlight(int activeSlotIndex)
    {
        if (activeSlotIndex < 0 || activeSlotIndex >= slotImages.Length)
            return;
        highlightRect.gameObject.SetActive(true);
        highlightRect.position = slotImages[activeSlotIndex].rectTransform.position;
    }

    // Bổ sung hàm này để Controller gọi mỗi khi kho đồ thay đổi
    public void RefreshAllSlots()
    {
        if (model == null || model.Slots == null || slotImages == null) return;

        for (int i = 0; i < slotImages.Length; i++)
        {
            UpdateSlotVisual(i, model.Slots[i]);
        }
    }
}