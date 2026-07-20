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

    // [HÀM MỚI] Kiểm tra xem chuột có nằm trên cả vùng Hotbar không?
    public bool IsMouseOver(Vector2 mousePos)
    {
        return GetSlotIndexAtPosition(mousePos) != -1;
    }

    // [HÀM MỚI] Tìm xem chuột đang trỏ vào ô số mấy
    public int GetSlotIndexAtPosition(Vector2 mousePos)
    {
        for (int i = 0; i < slotImages.Length; i++)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(slotImages[i].rectTransform, mousePos))
            {
                return i;
            }
        }
        return -1; // Không trỏ vào ô nào
    }

    private void UpdateSlotVisual(int slotIndex, HotbarSlot slotData)
    {
        if (slotIndex < 0 || slotIndex >= slotImages.Length)
            return;

        if (slotData != null && slotData.itemData != null)
        {
            slotImages[slotIndex].sprite = slotData.itemData.itemIcon;
            slotImages[slotIndex].color = Color.white;

            // Nếu bạn có Text để đếm số lượng thì bật lên (Cần gán thủ công trong Editor nếu có)
            TextMeshProUGUI textUI = slotImages[slotIndex].GetComponentInChildren<TextMeshProUGUI>(true);
            if (textUI != null)
            {
                textUI.text = slotData.quantity.ToString();
                textUI.gameObject.SetActive(slotData.quantity > 1);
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
}