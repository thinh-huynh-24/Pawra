using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering;

[ExecuteAlways]
public class LightingManager : MonoBehaviour
{
    [Header("Thiết lập ánh sáng")]
    [SerializeField] public LightingSO lightingPreset;
    [SerializeField] private Light directionalLight;
    [SerializeField] private Vector3 sunTransform;

    [Header("Cấu hình ánh sáng theo thời gian")]
    [SerializeField] private bool isNightTime = false;
    private float targetAngle;
    private float angle;

    [Header("Sự kiện nhận để thay đổi thời gian")]
    [SerializeField] private bool Debug = false;
    [SerializeField] private TimeInfo DebugtimeInfo;
    [SerializeField] private TimeInfoParameterEventChannelSO onTimeChanged;

    [Header(" Scenario đã Bake")]
    // scenario đã bake từ 06-00 đến 18-00, mỗi giờ một scenario
    public LightingSO[] bakedScenarios;
    [SerializeField, Range(0, 1)] private float blendScale = 0f;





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
        // Bỏ gọi UpdateAPVScenario ở đây vì sẽ tính theo góc quay mượt của ánh sáng trong hàm UpdateLighting
    }

    private string lastActiveScenario = "";

    private void UpdateAPVScenario(float angleX)
    {
        // Tính ngược lại giờ từ góc quay của mặt trời (0 đến gần 24h)
        float normalizedAngle = (angleX + 360f) % 360f;
        float timeFromAngle = ((normalizedAngle + 90f) % 360f) / 360f * 24f;

        // Lấy giờ hiện tại và giờ tiếp theo
        int currentHour = Mathf.FloorToInt(timeFromAngle);
        int nextHour = currentHour + 1;
        // Định dạng tên Scenario hiện tại và kế tiếp
        string currentScenarioName = currentHour.ToString("D2") + "-00";
        string nextScenarioName = nextHour.ToString("D2") + "-00";

        // Tỷ lệ blend là phần lẻ của time (phần thập phân)
        float blendFactor = timeFromAngle - currentHour;
        // Tiến hành blend trong hệ thống APV
        if (ProbeReferenceVolume.instance != null)
        {
            // Cập nhật lại Base Scenario mỗi khi qua giờ mới để tránh lỗi đen màn hình
            if (lastActiveScenario != currentScenarioName)
            {
                // Thay đổi Active Scenario thành giờ hiện tại
                ProbeReferenceVolume.instance.lightingScenario = currentScenarioName;
                lastActiveScenario = currentScenarioName;
            }

            ProbeReferenceVolume.instance.BlendLightingScenario(nextScenarioName, blendFactor);
        }
    }


    public void Update()
    {
        if (Debug)
        {
            targetAngle = (DebugtimeInfo.Hour + DebugtimeInfo.Minute / 60f) / 24f * 360f - 90f;
            Quaternion targetRotation = Quaternion.Euler(targetAngle, 35, 0);

            directionalLight.transform.localRotation =
                Quaternion.Slerp(
                    directionalLight.transform.localRotation,
                    targetRotation,
                    3f * Time.deltaTime);


        }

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
        sunTransform = directionalLight.transform.rotation.eulerAngles;
        // Lấy góc x
        float angleX = directionalLight.transform.localRotation.eulerAngles.x;

        // Blend APV dựa trên góc quay mượt
        UpdateAPVScenario(angleX);

        float angle = angleX;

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


}