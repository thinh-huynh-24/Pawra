using UnityEngine;
using DG.Tweening;

[ExecuteAlways]
public class LightingManager : MonoBehaviour
{
    [Header("Thiết lập ánh sáng")]
    [SerializeField] public LightingSO lightingPreset;
    [SerializeField] private Light directionalLight;
    [Header("Cấu hình ánh sáng theo thời gian")]
    [SerializeField] private bool isNightTime = false;
    private float targetAngle;
    private float angle;

    [Header("Sự kiện nhận để thay đổi thời gian")]
    [SerializeField] private TimeInfoParameterEventChannelSO onTimeChanged;


    void OnEnable()
    {
        onTimeChanged.RegisterListener(HandleTimeChanged);

    }

    void OnDisable()
    {
        onTimeChanged.UnregisterListener(HandleTimeChanged);

    }


    // private void HandleTimeChanged(TimeInfo timeInfo)
    // {
    //     UpdateSunRotation(timeInfo);
    // }

    private void HandleTimeChanged(TimeInfo timeInfo)
    {
        targetAngle = (timeInfo.Hour + timeInfo.Minute / 60f) / 24f * 360f - 90f;
    }


    public void Update()
    {
        if (Application.isPlaying)
        {
            Quaternion targetRotation = Quaternion.Euler(targetAngle, 35, 0);

            directionalLight.transform.localRotation =
                Quaternion.Slerp(
                    directionalLight.transform.localRotation,
                    targetRotation,
                    3f * Time.deltaTime);
        }


        UpdateLighting();
    }


    public void UpdateLighting()
    {

        // Lấy góc x (giả sử 0 là hoàng hôn, 90 là trưa, 180 là bình minh)
        float angle = directionalLight.transform.localRotation.eulerAngles.x;

        // Chuyển đổi góc về dạng [0, 1] theo kiểu lên đỉnh rồi xuống
        // Sin(angle * Mathf.Deg2Rad) sẽ cho giá trị 0 tại 0 độ, 1 tại 90 độ, 0 tại 180 độ
        float t = Mathf.Sin(angle * Mathf.Deg2Rad);

        // Đảm bảo t nằm trong khoảng [0, 1]
        t = Mathf.Clamp01(t);

        // Áp dụng vào các hàm Evaluate
        // ... các thành phần khác tương tự

        RenderSettings.ambientLight = lightingPreset.LightingData.AmbientColor.Evaluate(t);
        RenderSettings.fogColor = lightingPreset.FogData.FogColor.Evaluate(t);
        RenderSettings.fogDensity = lightingPreset.FogData.FogDensity.Evaluate(t);
        if (directionalLight != null)
        {
            directionalLight.color = lightingPreset.LightingData.DirectionalColor.Evaluate(t);
            directionalLight.intensity = lightingPreset.LightingData.DirectionalIntensity.Evaluate(t);
        }
    }

    // public void UpdateSunRotation(TimeInfo timeInfo)
    // {
    //     float sunAngle = (timeInfo.Hour + timeInfo.Minute / 60f) / 24f * 360f - 90f; // -90 để bắt đầu từ hoàng hôn
    //     directionalLight.transform.localRotation = Quaternion.Euler(sunAngle, 0, 0);

    //     UpdateLighting(); // Cập nhật ánh sáng sau khi thay đổi góc mặt trời
    // }

}