using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
[System.Serializable]
public struct InventoryLevelUI
{
    public int level;
    public GameObject levelPanel; // Panel tương ứng với cấp này
}

public class InventoryView : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform gridPanel;
    public int cellSize = 50;

    [Header("Upgrade System")]
    public List<InventoryLevelUI> levelUIs;

    // Mapping from InventorySlot to its visual representation (GameObject)
    private Dictionary<InventorySlot, GameObject> slotToVisualMap = new Dictionary<InventorySlot, GameObject>();

    // Cập nhật giao diện Balo (Controller gọi)
    public void SetBackpackVisualLevel(int currentLevel)
    {
        foreach (var ui in levelUIs)
        {
            if (ui.levelPanel != null)
            {
                ui.levelPanel.SetActive(ui.level == currentLevel);
            }
        }
    }

    // Check if the mouse is over the inventory grid panel
    public bool IsMouseOver(Vector2 mousePosition)
    {
        Canvas canvas = gridPanel.GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas?.worldCamera;
        return RectTransformUtility.RectangleContainsScreenPoint(gridPanel, mousePosition, cam);
    }

    //Get the grid position based on the mouse position
    public Vector2Int GetGridPosition(Vector2 mousePosition)
    {
        Vector2 localPoint;
        Canvas canvas = gridPanel.GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas?.worldCamera;
        
        RectTransformUtility.ScreenPointToLocalPointInRectangle(gridPanel, mousePosition, cam, out localPoint);
        
        // Điều chỉnh tọa độ local dựa trên Pivot của Panel (để gốc luôn là góc dưới cùng bên trái)
        float adjustedX = localPoint.x + (gridPanel.rect.width * gridPanel.pivot.x);
        float adjustedY = localPoint.y + (gridPanel.rect.height * gridPanel.pivot.y);

        int x = Mathf.FloorToInt(adjustedX / cellSize);
        int y = Mathf.FloorToInt(adjustedY / cellSize);
        return new Vector2Int(x, y);
    }

    // Check if a visual representation exists for a given InventorySlot
    public bool HasVisual(InventorySlot slot)
    {
        return slotToVisualMap.ContainsKey(slot);
    }

    // Update the quantity text for a given InventorySlot's visual representation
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
                    textUI.gameObject.SetActive(false);
            }
        }
    }

    // Create a visual representation for a given InventorySlot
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

    // Remove the visual representation for a given InventorySlot
    public void RemoveItemVisual(InventorySlot slot)
    {
        if (slotToVisualMap.TryGetValue(slot, out GameObject visual))
        {
            Destroy(visual);
            slotToVisualMap.Remove(slot);
        }
    }

    // Update the rotation and position of the quantity text based on the item's rotation
    private void UpdateQuantityTextRotation(GameObject visual, int rotationIndex)
    {
        TextMeshProUGUI textUI = visual.GetComponentInChildren<TextMeshProUGUI>(true);
        if (textUI != null)
        {
            RectTransform textRect = textUI.GetComponent<RectTransform>();
            int state = rotationIndex % 4;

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

    // Set up the pivot point of the visual representation based on the item's rotation and size
    private void SetupVisualPivot(GameObject visual, BaseItemDataSO itemData, int rotationIndex)
    {
        if (visual == null || itemData == null)
            return;
        RectTransform rectTransform = visual.GetComponent<RectTransform>();
        float px = 0, py = 0;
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

    // Set the position of the visual representation based on the grid position and cell size
    private void SetVisualPosition(GameObject visual, Vector2Int gridPosition, BaseGrid<InventorySlot> gridArray)
    {
        if (visual != null)
        {
            Vector3 worldPosition = gridArray.GetWorldPosition(gridPosition.x, gridPosition.y);
            worldPosition.x += cellSize / 2f;
            worldPosition.y += cellSize / 2f;
            
            // Điều chỉnh vị trí hiển thị dựa theo Pivot của Grid Panel (đảm bảo luôn khớp lưới)
            worldPosition.x -= gridPanel.rect.width * gridPanel.pivot.x;
            worldPosition.y -= gridPanel.rect.height * gridPanel.pivot.y;

            visual.GetComponent<RectTransform>().anchoredPosition = worldPosition;
        }
    }
}