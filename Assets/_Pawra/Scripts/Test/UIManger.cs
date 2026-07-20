using UnityEngine;
using TMPro;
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
    //[SerializeField] private GameObject lootPanel;

    [Header("Time")]
    [SerializeField] private TextMeshProUGUI timeTextAsset;
    [SerializeField] private TimeInfoParameterEventChannelSO timeInfoEventChannel;

    void OnEnable()
    {
        inputReader.ToggleInventoryEvent += HandleToggleInventory;
        timeInfoEventChannel.RegisterListener(UpdateTimeText);
    }

    void OnDisable()
    {
        inputReader.ToggleInventoryEvent -= HandleToggleInventory;
        timeInfoEventChannel.UnregisterListener(UpdateTimeText);
    }

    private void HandleToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        InventoryPanel.SetActive(isInventoryOpen);
        //lootPanel.SetActive(isInventoryOpen);

        if (isInventoryOpen)
        {
            inputReader.EnableInventoryInput();

        }
        else
        {
            inputReader.EnablePlayerInput();

        }
    }

    private void UpdateTimeText(TimeInfo timeInfo)
    {
        string formattedTime = $"{timeInfo.Hour:D2}:{timeInfo.Minute:D2}";
        timeTextAsset.text = formattedTime;
    }


}