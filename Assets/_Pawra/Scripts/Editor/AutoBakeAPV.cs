using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public class AutoBakeAPV : EditorWindow
{
    private LightingManager lightingManager;
    private int currentBakeHour = -1;
    private bool isBaking = false;

    [MenuItem("Pawra/Auto Bake All APV Scenarios (24 Hours)")]
    public static void ShowWindow()
    {
        GetWindow<AutoBakeAPV>("APV Auto Baker");
    }

    private void OnGUI()
    {
        GUILayout.Label("Tự động Bake 24 mốc thời gian APV", EditorStyles.boldLabel);
        
        lightingManager = (LightingManager)EditorGUILayout.ObjectField("Lighting Manager", lightingManager, typeof(LightingManager), true);
        
        if (lightingManager == null)
        {
            lightingManager = FindObjectOfType<LightingManager>();
        }

        EditorGUI.BeginDisabledGroup(lightingManager == null || isBaking);
        if (GUILayout.Button("Bắt đầu Bake toàn bộ 24 Scenarios"))
        {
            StartBakingProcess();
        }
        EditorGUI.EndDisabledGroup();

        if (isBaking)
        {
            GUILayout.Label($"Đang Bake... Mốc thời gian: {currentBakeHour.ToString("D2")}:00", EditorStyles.helpBox);
            if (GUILayout.Button("Hủy (Cancel)"))
            {
                CancelBaking();
            }
        }
    }

    private void StartBakingProcess()
    {
        if (lightingManager == null) return;
        
        // Mốc thời gian từ 1 đến 24 (tương ứng 01-00 đến 24-00)
        currentBakeHour = 1; 
        isBaking = true;
        
        // Đăng ký event update để kiểm tra khi nào bake xong 1 giờ
        EditorApplication.update += CheckBakingStatus;
        BakeHour(currentBakeHour);
    }

    private void BakeHour(int hour)
    {
        // Công thức tính góc: angle = (time / 24) * 360 - 90
        float targetAngle = (hour / 24f) * 360f - 90f;
        
        // Lấy private Directional Light từ LightingManager bằng SerializedObject
        SerializedObject so = new SerializedObject(lightingManager);
        SerializedProperty lightProp = so.FindProperty("directionalLight");
        
        if (lightProp != null && lightProp.objectReferenceValue != null)
        {
            Light dirLight = lightProp.objectReferenceValue as Light;
            if (dirLight != null)
            {
                // Cập nhật góc quay mặt trời (35 độ là góc nghiêng cố định trên trục Y trong file LightingManager)
                dirLight.transform.localRotation = Quaternion.Euler(targetAngle, 35, 0);
            }
        }

        // Định dạng tên file
        string scenarioName = hour.ToString("D2") + "-00";

        // Gán Active Scenario cho APV
        if (ProbeReferenceVolume.instance != null)
        {
            ProbeReferenceVolume.instance.lightingScenario = scenarioName;
        }

        Debug.Log($"[AutoBakeAPV] Bắt đầu Bake mốc thời gian: {scenarioName} (Góc x: {targetAngle})");
        
        // Bắt đầu quá trình Bake bất đồng bộ của Unity
        Lightmapping.BakeAsync();
    }

    private void CheckBakingStatus()
    {
        if (!isBaking) return;

        // Nếu Unity đang Bake thì tiếp tục chờ
        if (Lightmapping.isRunning) return;

        // Unity đã bake xong khung giờ hiện tại
        Debug.Log($"[AutoBakeAPV] Đã hoàn thành Bake xong mốc {currentBakeHour.ToString("D2")}:00!");

        currentBakeHour++;
        if (currentBakeHour > 24)
        {
            // Đã hoàn thành 24 mốc
            Debug.Log("[AutoBakeAPV] === HOÀN THÀNH BAKE TOÀN BỘ 24 SCENARIOS ===");
            CancelBaking();
        }
        else
        {
            // Tự động chuyển góc và tiếp tục bake giờ tiếp theo
            BakeHour(currentBakeHour);
        }
    }

    private void CancelBaking()
    {
        isBaking = false;
        EditorApplication.update -= CheckBakingStatus;
        
        if (Lightmapping.isRunning)
        {
            Lightmapping.Cancel();
        }
    }
}
