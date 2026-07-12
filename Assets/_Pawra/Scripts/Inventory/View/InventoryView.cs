using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class InventoryView : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform gridPanel;
    public int cellSize = 50;

    private Dictionary<InventorySlot, GameObject> slotToVisualMap = new Dictionary<InventorySlot, GameObject>();
    private GameObject draggedVisual;

    public Vector2Int GetGridPosition(Vector2 mousePosition)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(gridPanel, mousePosition, null, out localPoint);

        int x = Mathf.FloorToInt(localPoint.x / cellSize);
        int y = Mathf.FloorToInt(localPoint.y / cellSize);
        return new Vector2Int(x, y);
    }

    public bool HasVisual(InventorySlot slot)
    {
        return slotToVisualMap.ContainsKey(slot);
    }

    public void UpdateItemQuantity(InventorySlot slot)
    {
        if (slotToVisualMap.TryGetValue(slot, out GameObject visual))
        {
            TextMeshProUGUI textUI = visual.GetComponentInChildren<TextMeshProUGUI>(true);
            if (textUI != null)
            {
                if (slot.quantity > 1)
                {
                    textUI.text = slot.quantity.ToString();
                    textUI.gameObject.SetActive(true);
                }
                else
                {
                    textUI.gameObject.SetActive(false);
                }
            }
        }
    }

    public void CreateItemVisual(InventorySlot slot, BaseGrid<InventorySlot> gridArray)
    {
        GameObject newObject = Instantiate(slot.itemData.panelPrefab, gridPanel);
        newObject.GetComponentInChildren<Image>().sprite = slot.itemData.itemIcon;

        SetupVisualPivot(newObject, slot.itemData, slot.rotationIndex);
        newObject.GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, -90f * slot.rotationIndex);

        UpdateQuantityTextRotation(newObject, slot.rotationIndex);
        SetVisualPosition(newObject, slot.GridPosition, gridArray);

        slotToVisualMap[slot] = newObject;
        UpdateItemQuantity(slot);
    }

    public void RemoveItemVisual(InventorySlot slot)
    {
        if (slotToVisualMap.TryGetValue(slot, out GameObject visual))
        {
            Destroy(visual);
            slotToVisualMap.Remove(slot);
        }
    }

    public void StartDraggingVisual(InventorySlot slot)
    {
        if (slotToVisualMap.TryGetValue(slot, out draggedVisual))
        {
            slotToVisualMap.Remove(slot);
            draggedVisual.transform.SetAsLastSibling();
        }
    }

    public void UpdateDraggingVisualPosition(Vector2 mousePosition)
    {
        if (draggedVisual != null)
            draggedVisual.transform.position = mousePosition;
    }

    public void UpdateDraggingVisualRotation(int rotationIndex, BaseItemDataSO itemData)
    {
        if (draggedVisual != null)
        {
            SetupVisualPivot(draggedVisual, itemData, rotationIndex);
            draggedVisual.GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, -90f * rotationIndex);
            UpdateQuantityTextRotation(draggedVisual, rotationIndex);
        }
    }

    public void EndDraggingVisual(InventorySlot newSlot, BaseGrid<InventorySlot> gridArray)
    {
        if (draggedVisual != null)
        {
            SetupVisualPivot(draggedVisual, newSlot.itemData, newSlot.rotationIndex);
            draggedVisual.GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, -90f * newSlot.rotationIndex);

            UpdateQuantityTextRotation(draggedVisual, newSlot.rotationIndex);
            SetVisualPosition(draggedVisual, newSlot.GridPosition, gridArray);

            slotToVisualMap[newSlot] = draggedVisual;
            draggedVisual = null;
            UpdateItemQuantity(newSlot);
        }
    }

    public void DestroyDraggedVisual()
    {
        if (draggedVisual != null)
        {
            Destroy(draggedVisual);
            draggedVisual = null;
        }
    }

    public void UpdateDraggedItemQuantity(int quantity)
    {
        if (draggedVisual != null)
        {
            TextMeshProUGUI textUI = draggedVisual.GetComponentInChildren<TextMeshProUGUI>(true);
            if (textUI != null)
            {
                if (quantity > 1)
                {
                    textUI.text = quantity.ToString();
                    textUI.gameObject.SetActive(true);
                }
                else
                {
                    textUI.gameObject.SetActive(false);
                }
            }
        }
    }

    // Toán học không gian: Chống chữ đảo lộn
    private void UpdateQuantityTextRotation(GameObject visual, int rotationIndex)
    {
        TextMeshProUGUI textUI = visual.GetComponentInChildren<TextMeshProUGUI>(true);
        if (textUI != null)
        {
            RectTransform textRect = textUI.GetComponent<RectTransform>();
            int state = rotationIndex % 4;

            // Xoay ngược Text lại để đứng thẳng
            textRect.localEulerAngles = new Vector3(0, 0, state * 90f);
            textRect.pivot = new Vector2(0, 0);
            float offset = 5f;

            switch (state)
            {
                case 0:
                    textRect.anchorMin = new Vector2(0, 0);
                    textRect.anchorMax = new Vector2(0, 0);
                    textRect.anchoredPosition = new Vector2(offset, offset);
                    break;
                case 1:
                    textRect.anchorMin = new Vector2(1, 0);
                    textRect.anchorMax = new Vector2(1, 0);
                    textRect.anchoredPosition = new Vector2(-offset, offset);
                    break;
                case 2:
                    textRect.anchorMin = new Vector2(1, 1);
                    textRect.anchorMax = new Vector2(1, 1);
                    textRect.anchoredPosition = new Vector2(-offset, -offset);
                    break;
                case 3:
                    textRect.anchorMin = new Vector2(0, 1);
                    textRect.anchorMax = new Vector2(0, 1);
                    textRect.anchoredPosition = new Vector2(offset, -offset);
                    break;
            }
        }
    }

    // Pivot chạy theo góc xoay để ô đầu tiên luôn dính vào chuột
    private void SetupVisualPivot(GameObject visual, BaseItemDataSO itemData, int rotationIndex)
    {
        if (visual == null || itemData == null)
            return;
        RectTransform rectTransform = visual.GetComponent<RectTransform>();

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
    }

    private void SetVisualPosition(GameObject visual, Vector2Int gridPosition, BaseGrid<InventorySlot> gridArray)
    {
        if (visual != null)
        {
            Vector3 worldPosition = gridArray.GetWorldPosition(gridPosition.x, gridPosition.y);
            worldPosition.x += cellSize / 2f;
            worldPosition.y += cellSize / 2f;
            visual.GetComponent<RectTransform>().anchoredPosition = worldPosition;
        }
    }
}