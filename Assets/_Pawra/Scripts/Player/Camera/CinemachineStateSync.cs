using UnityEngine;
using Unity.Cinemachine; // Thư viện của Cinemachine 3

public class CinemachineStateSync : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    private CinemachineInputAxisController axisController;

    private void Awake()
    {
        // Lấy component Cinemachine Input Axis Controller có sẵn trên Camera
        axisController = GetComponent<CinemachineInputAxisController>();
    }

    private void Update()
    {
        if (inputReader == null || axisController == null)
            return;

        // Nếu chế độ điều khiển Player đang được bật -> Bật Camera Controller
        // Nếu bị tắt (ví dụ: đang mở túi đồ, menu...) -> Tắt Camera Controller (Camera sẽ đứng yên)
        axisController.enabled = inputReader.IsPlayerInputActive;
    }
}