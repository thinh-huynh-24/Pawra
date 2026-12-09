using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering;

[ExecuteAlways]
public class LightingManager : MonoBehaviour
{
    [Header("Thiết lập ánh sáng")]
    [SerializeField] public LightingSO lightingPreset;
    [SerializeField] private Light directionalLight;
    [SerializeField] private Light moonLight; // Mặt trăng quay song song
    [SerializeField] private Vector3 sunTransform; // Hiển thị góc xoay để debug
    [HideInInspector] public bool isBakingMode = false;

    [Header("Reflection Probe")]
    [Tooltip("Reflection Probe chạy realtime, sẽ cập nhật 1 lần mỗi giờ trong game")]
    [SerializeField] private ReflectionProbe mainReflectionProbe;
    private int lastHourForReflection = -1;

    [Header("Cấu hình Debug")]
    [Tooltip("Khi bật, bạn có thể xoay Directional Light trong Editor và thời gian/màu sắc sẽ update theo")]
    [SerializeField] private bool debugBySunRotation = false;

    [Tooltip("Khi bật, kéo thanh trượt từ 0 đến 1 để thay đổi thời gian")]
    [SerializeField] private bool debugByFloat = false;
    [Range(0f, 1f)]
    [SerializeField] private float DebugByTime = 0f;

    [Tooltip("Nhập giờ phút tay để test")]
    [SerializeField] private bool Debug = false;
    [SerializeField] private GameDateTime DebugtimeInfo;

    [Header("Sự kiện nhận để thay đổi thời gian")]
    [SerializeField] private GameDateTimeParameterEventChannelSO onTimeChanged;

    [Header("Scenario đã Bake")]
    public LightingSO[] bakedScenarios;
    [SerializeField, Range(0, 1)] private float blendScale = 0f;

    // Thời gian chuẩn hóa từ 0 đến 1 (0 = 00:00, 0.5 = 12:00, 1 = 24:00)
    private float targetTimeNormalized;
    private float currentTimeNormalized;
    private string lastActiveScenario = "";

    private void OnEnable()
    {
        if (onTimeChanged != null)
            onTimeChanged.RegisterListener(HandleTimeChanged);
    }

    private void OnDisable()
    {
        if (onTimeChanged != null)
            onTimeChanged.UnregisterListener(HandleTimeChanged);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Xử lý tự động tăng/giảm giờ khi phút vượt quá [0, 59] trong Inspector
        while (DebugtimeInfo.Minute < 0)
        {
            DebugtimeInfo.Minute += 60;
            DebugtimeInfo.Hour--;
        }
        while (DebugtimeInfo.Minute >= 60)
        {
            DebugtimeInfo.Minute -= 60;
            DebugtimeInfo.Hour++;
        }

        // Wrap giờ về [0, 23]
        while (DebugtimeInfo.Hour < 0)
        {
            DebugtimeInfo.Hour += 24;
        }
        while (DebugtimeInfo.Hour >= 24)
        {
            DebugtimeInfo.Hour -= 24;
        }
    }
#endif

    private void HandleTimeChanged(GameDateTime timeInfo)
    {
        // Chuyển đổi giờ phút sang chuẩn [0, 1]
        targetTimeNormalized = (timeInfo.Hour + timeInfo.Minute / 60f) / 24f;
    }

    private void Update()
    {
        if (isBakingMode) return; // Không can thiệp thời gian khi đang Auto Bake ngầm

        if (debugBySunRotation && directionalLight != null)
        {
            // --- DEBUG THEO GÓC QUAY MẶT TRỜI ---
            // Lấy góc x hiện tại của mặt trời
            float angleX = directionalLight.transform.localRotation.eulerAngles.x;

            // Xoay góc về khoảng chuẩn [0, 360], bù trừ -90 độ ban đầu
            float normalizedAngle = (angleX + 90f) % 360f;
            if (normalizedAngle < 0)
                normalizedAngle += 360f;

            // Tính ngược lại ra thời gian
            currentTimeNormalized = normalizedAngle / 360f;
            targetTimeNormalized = currentTimeNormalized;

            // Cập nhật thanh trượt để dễ theo dõi
            DebugByTime = currentTimeNormalized;

            // Update ánh sáng nhưng KHÔNG xoay mặt trời lại (để bạn tự do xoay bằng tay)
            UpdateLighting(currentTimeNormalized, false);
        }
        else if (debugByFloat)
        {
            // --- DEBUG BẰNG THANH TRƯỢT FLOAT (0 -> 1) ---
            targetTimeNormalized = DebugByTime;
            // Update ngay lập tức (không cần Lerp để thao tác kéo thả mượt hơn)
            currentTimeNormalized = targetTimeNormalized;
            UpdateLighting(currentTimeNormalized, true);
        }
        else if (Debug)
        {
            // --- DEBUG BẰNG CHỈNH GIỜ TAY ---
            targetTimeNormalized = (DebugtimeInfo.Hour + DebugtimeInfo.Minute / 60f) / 24f;
            
            if (targetTimeNormalized < currentTimeNormalized - 0.5f)
                currentTimeNormalized -= 1f; // Xử lý khi qua ngày mới (23:59 -> 00:00)
            else if (targetTimeNormalized > currentTimeNormalized + 0.5f)
                currentTimeNormalized += 1f; // Xử lý lùi ngày
                
            currentTimeNormalized = Mathf.Lerp(currentTimeNormalized, targetTimeNormalized, Time.deltaTime * 3f);

            // Cập nhật thanh trượt để dễ theo dõi
            DebugByTime = currentTimeNormalized;

            UpdateLighting(currentTimeNormalized, true);
        }
        else
        {
            // --- CHẾ ĐỘ PLAY BÌNH THƯỜNG ---
            if (Application.isPlaying)
            {
                if (targetTimeNormalized < currentTimeNormalized - 0.5f)
                    currentTimeNormalized -= 1f; // Qua ngày mới 24h -> 0h
                    
                currentTimeNormalized = Mathf.Lerp(currentTimeNormalized, targetTimeNormalized, Time.deltaTime * 3f);
            }
            else
            {
                currentTimeNormalized = targetTimeNormalized;
            }

            // Cập nhật thanh trượt để theo dõi tiến trình trong game
            DebugByTime = currentTimeNormalized;

            UpdateLighting(currentTimeNormalized, true);
        }
    }

    public void UpdateLighting(float timeNormalized, bool updateSunRotation)
    {
        if (updateSunRotation)
        {
            // 0h: -90 độ, 12h: 90 độ, 24h: 270 độ
            float sunAngle = timeNormalized * 360f - 90f;
            
            if (directionalLight != null)
                directionalLight.transform.localRotation = Quaternion.Euler(sunAngle, 35f, 0f);
                
            if (moonLight != null)
            {
                // Mặt trăng luôn đối diện mặt trời (cách 180 độ)
                float moonAngle = sunAngle + 180f;
                moonLight.transform.localRotation = Quaternion.Euler(moonAngle, 35f, 0f);
            }
            
            // Unity Skybox mặc định chỉ vẽ 1 "Mặt trời". Để thấy mặt trăng, ta phải tráo đổi Sun Source.
            // Ban ngày (6h - 18h) dùng mặt trời, ban đêm dùng mặt trăng.
            if (directionalLight != null && moonLight != null)
            {
                if (timeNormalized >= 0.25f && timeNormalized <= 0.75f)
                    RenderSettings.sun = directionalLight;
                else
                    RenderSettings.sun = moonLight;
            }
        }
        
        if (directionalLight != null)
            sunTransform = directionalLight.transform.rotation.eulerAngles;

        if (lightingPreset != null)
        {
            RenderSettings.ambientLight = lightingPreset.LightingData.AmbientColor.Evaluate(timeNormalized);
            RenderSettings.fogColor = lightingPreset.FogData.FogColor.Evaluate(timeNormalized);
            RenderSettings.fogDensity = lightingPreset.FogData.FogDensity.Evaluate(timeNormalized);

            if (directionalLight != null)
            {
                directionalLight.color = lightingPreset.LightingData.DirectionalColor.Evaluate(timeNormalized);
                directionalLight.intensity = lightingPreset.LightingData.DirectionalIntensity.Evaluate(timeNormalized);
            }

            if (moonLight != null)
            {
                moonLight.intensity = lightingPreset.LightingData.MoonIntensity.Evaluate(timeNormalized);
            }
        }

        // --- CẬP NHẬT REFLECTION PROBE KHI SANG GIỜ MỚI ---
        if (mainReflectionProbe != null)
        {
            int currentHour = Mathf.FloorToInt(timeNormalized * 24f) % 24;
            if (currentHour != lastHourForReflection)
            {
                lastHourForReflection = currentHour;
                // Nếu game đang chạy, ra lệnh cho probe vẽ lại cảnh vật
                if (Application.isPlaying)
                {
                    mainReflectionProbe.RenderProbe();
                }
            }
        }

        UpdateAPVScenario(timeNormalized);
    }

    private void UpdateAPVScenario(float timeNormalized)
    {
        if (ProbeReferenceVolume.instance == null)
            return;

        // Quy đổi ngược lại thành giờ để tính APV
        float currentHourFloat = timeNormalized * 24f;
        int currentHour = Mathf.FloorToInt(currentHourFloat) % 24;
        int nextHour = (currentHour + 1) % 24;

        string currentScenarioName = currentHour.ToString("D2") + "-00";
        string nextScenarioName = nextHour.ToString("D2") + "-00";

        float blendFactor = currentHourFloat - Mathf.Floor(currentHourFloat);

        if (lastActiveScenario != currentScenarioName)
        {
            ProbeReferenceVolume.instance.lightingScenario = currentScenarioName;
            lastActiveScenario = currentScenarioName;
        }

        ProbeReferenceVolume.instance.BlendLightingScenario(nextScenarioName, blendFactor);
    }
}