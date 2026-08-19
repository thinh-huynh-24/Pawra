using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaminaView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private TextMeshProUGUI staminaText;

    [SerializeField] private CurrentStaminaVariableSO staminaData;
    [Header("Event Listening")]
    [SerializeField] private IntParameterEventChannelSO OnStaminaChanged;

    private void OnEnable()
    {
        if (OnStaminaChanged != null)
        {
            OnStaminaChanged.RegisterListener(UpdateStaminaUI);
        }
        if (staminaData != null)
        {
            UpdateStaminaUI(staminaData.Value);
        }
    }

    private void OnDisable()
    {
        if (OnStaminaChanged != null)
        {
            OnStaminaChanged.UnregisterListener(UpdateStaminaUI);
        }
    }

    private void UpdateStaminaUI(int currentStamina)
    {

        float staminaPercent = (float)currentStamina / 100f;

        if (staminaSlider != null)
        {
            staminaSlider.value = staminaPercent;
            // Debug.Log($"Stamina Slider Updated: {staminaPercent}%");
        }
        if (staminaText != null)
        {
            staminaText.text = $"{currentStamina}";
        }
    }
}
