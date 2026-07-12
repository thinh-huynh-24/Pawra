using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIManger : MonoBehaviour
{
    [Header("Input Reader")]
    [SerializeField] private InputReader inputReader;
    [SerializeField] private bool isUIInputEnabled = false;
    [SerializeField] private bool isInventoryInputEnabled = false;
    [SerializeField] private bool isPlayerInputEnabled = true;

    [Header("Inventory")]
    [SerializeField] private GameObject InventoryPanel;
    [SerializeField] private bool isInventoryOpen = false;

    void OnEnable()
    {
        inputReader.ToggleInventoryEvent += HandleToggleInventory;
    }

    void OnDisable()
    {
        inputReader.ToggleInventoryEvent -= HandleToggleInventory;
    }

    private void HandleToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        InventoryPanel.SetActive(isInventoryOpen);

        if (isInventoryOpen)
        {
            inputReader.EnableInventoryInput();

        }
        else
        {
            inputReader.EnablePlayerInput();

        }
    }


}