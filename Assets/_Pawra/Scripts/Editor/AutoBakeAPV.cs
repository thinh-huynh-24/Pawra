using UnityEngine;
using UnityEditor;

public class AutoBakeAPV : EditorWindow
{
    private LightingManager lightingManager;
    private int currentBakeHour = -1;
    private bool isBaking = false;
    
    // Đợi 1 vài frame để Unity render lại bầu trời trước khi ấn nút Bake ngầm
    private bool isWaitingToBake = false;
    private int waitFrames = 0;

    // Khoảng thời gian muốn Bake
    private int startHour = 0;
    private int endHour = 23;

    [MenuItem("Pawra/Auto Bake All APV Scenarios")]
    public static void ShowWindow()
    {
        GetWindow<AutoBakeAPV>("APV Auto Baker");
    }

    private void OnGUI()
    {
        GUILayout.Label("Cấu hình thời gian Auto Bake APV", EditorStyles.boldLabel);
        
        lightingManager = (LightingManager)EditorGUILayout.ObjectField("Lighting Manager", lightingManager, typeof(LightingManager), true);
        
        if (lightingManager == null)
        {
            lightingManager = FindObjectOfType<LightingManager>();
        }

        EditorGUI.BeginDisabledGroup(isBaking);
        
        startHour = EditorGUILayout.IntSlider("Từ giờ (Start Hour)", startHour, 0, 23);
        endHour = EditorGUILayout.IntSlider("Đến giờ (End Hour)", endHour, 0, 23);

        if (endHour < startHour)
        {
            EditorGUILayout.HelpBox("End Hour phải lớn hơn hoặc bằng Start Hour!", MessageType.Warning);
        }

        EditorGUI.BeginDisabledGroup(lightingManager == null || endHour < startHour);
        if (GUILayout.Button("Bắt đầu Bake"))
        {
            StartBakingProcess();
        }
        EditorGUI.EndDisabledGroup();
        
        EditorGUI.EndDisabledGroup(); // End disabled isBaking

        if (isBaking)
        {
            GUILayout.Space(10);
            GUILayout.Label($"Đang tiến hành Bake... Mốc thời gian hiện tại: {currentBakeHour.ToString("D2")}:00", EditorStyles.helpBox);
            
            // Thanh tiến trình
            float progress = (float)(currentBakeHour - startHour) / (Mathf.Max(1, endHour - startHour + 1));
            EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), progress, $"{currentBakeHour}:00 / {endHour}:00");

            GUILayout.Space(10);
            if (GUILayout.Button("Hủy quá trình Bake (Cancel)"))
            {
                CancelBaking();
            }
        }
    }

    private void StartBakingProcess()
    {
        if (lightingManager == null) return;
        if (endHour < startHour) return;
        
        // KHÓA LightingManager lại không cho update đè thời gian
        lightingManager.isBakingMode = true;

        currentBakeHour = startHour; 
        isBaking = true;
        
        EditorApplication.update += CheckBakingStatus;
        PrepareBakeHour(currentBakeHour);
    }

    private void PrepareBakeHour(int hour)
    {
        float timeNormalized = hour / 24f;
        
        // Gọi UpdateLighting
        lightingManager.UpdateLighting(timeNormalized, true);
        
        string scenarioName = hour.ToString("D2") + "-00";
        if (UnityEngine.Rendering.ProbeReferenceVolume.instance != null)
        {
            UnityEngine.Rendering.ProbeReferenceVolume.instance.lightingScenario = scenarioName;
        }

        // Đánh dấu Scene đã bị thay đổi để Lightmapper bắt buộc lấy dữ liệu mới
        EditorUtility.SetDirty(lightingManager);
        DynamicGI.UpdateEnvironment(); // Cập nhật Skybox / Ambient GI

        Debug.Log($"[AutoBakeAPV] Chuẩn bị cảnh cho mốc: {scenarioName}...");
        
        // Chuyển sang trạng thái đợi 10 frame của Editor trước khi gọi BakeAsync
        isWaitingToBake = true;
        waitFrames = 10;
    }

    private void CheckBakingStatus()
    {
        if (!isBaking) return;

        // Xử lý cơ chế chờ vài khung hình để Scene View render cập nhật màu sắc
        if (isWaitingToBake)
        {
            waitFrames--;
            if (waitFrames <= 0)
            {
                isWaitingToBake = false;
                Debug.Log($"[AutoBakeAPV] Bắt đầu Bake Async mốc: {currentBakeHour.ToString("D2")}-00");
                Lightmapping.BakeAsync();
            }
            return;
        }

        // Nếu Unity đang Bake thì tiếp tục chờ
        if (Lightmapping.isRunning) return;

        // Unity đã bake xong khung giờ hiện tại
        Debug.Log($"[AutoBakeAPV] Hoàn thành Bake mốc {currentBakeHour.ToString("D2")}:00!");

        currentBakeHour++;
        if (currentBakeHour > endHour)
        {
            Debug.Log("[AutoBakeAPV] === HOÀN THÀNH BAKE TOÀN BỘ CÁC SCENARIOS ĐÃ CHỌN ===");
            CancelBaking();
        }
        else
        {
            PrepareBakeHour(currentBakeHour);
        }
    }

    private void CancelBaking()
    {
        isBaking = false;
        isWaitingToBake = false;

        if (lightingManager != null)
        {
            lightingManager.isBakingMode = false; // Mở khóa lại cho LightingManager
        }

        EditorApplication.update -= CheckBakingStatus;
        
        if (Lightmapping.isRunning)
        {
            Lightmapping.Cancel();
        }
    }
}