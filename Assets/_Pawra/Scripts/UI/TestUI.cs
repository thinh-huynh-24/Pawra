using UnityEngine;
using TMPro;

public class TestUI : MonoBehaviour
{
    [SerializeField] private TimeInfoParameterEventChannelSO onTimeChangeEvent;

    [SerializeField] private TextMeshProUGUI timeText;

    void OnEnable()
    {
        onTimeChangeEvent.RegisterListener(HandleTimeChange);
    }

    void OnDisable()
    {
        onTimeChangeEvent.UnregisterListener(HandleTimeChange);
    }


    private void HandleTimeChange(TimeInfo timeInfo)
    {
        timeText.text = $"{timeInfo.Hour:D2}:{timeInfo.Minute:D2}";
    }
}
