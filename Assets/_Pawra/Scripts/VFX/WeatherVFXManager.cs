using System.Collections.Generic;
using UnityEngine;

public class WeatherVFXManager : MonoBehaviour
{
    [SerializeField] private StringParameterEventChannelSO onWeatherChangedEvent; // Kênh nhận Event đổi thời tiết
    private Dictionary<string, GameObject> vfxPoolDictionary = new Dictionary<string, GameObject>();

    private void Awake()
    {
        // Tự động quét và nạp toàn bộ Object con vào Dictionary dựa trên Tên hiển thị
        foreach (Transform child in transform)
        {
            if (!vfxPoolDictionary.ContainsKey(child.name))
            {
                vfxPoolDictionary.Add(child.name, child.gameObject);
                child.gameObject.SetActive(false); // Mặc định tắt hết khi vào game
            }
        }
    }

    private void OnEnable()
    {
        if (onWeatherChangedEvent != null) onWeatherChangedEvent.RegisterListener(HandleWeatherChange);
    }

    private void OnDisable()
    {
        if (onWeatherChangedEvent != null) onWeatherChangedEvent.UnregisterListener(HandleWeatherChange);
    }

    private void HandleWeatherChange(string targetWeatherKey)
    {
        foreach (var kvp in vfxPoolDictionary)
        {
            if (kvp.Key == targetWeatherKey)
            {
                kvp.Value.SetActive(true); // Bật VFX tương ứng với thời tiết
            }
            else
            {
                kvp.Value.SetActive(false); // Tắt các VFX khác
            }
        }
    }
}