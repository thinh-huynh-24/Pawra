using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class MoveComponent : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private MovementDataSO moveControlData;
    [SerializeField] private float currentWalkSpeed;
    [SerializeField] private float currentSprintSpeed;
    public MovementDataSO MoveControlData { get => moveControlData; }
    // Biến lưu trữ Hub
    private PlayerController controller;
    private void Awake()
    {
        // Tự động kết nối với Hub khi game bắt đầu
        currentWalkSpeed = moveControlData.MoveSpeed;
        currentSprintSpeed = moveControlData.SprintSpeed;
        controller = GetComponent<PlayerController>();
    }
    // Hàm này sẽ được gọi từ trong Update() hoặc FixedUpdate() của các State (WalkState, SprintState)
    // Lưu ý: Đã đổi tên và bỏ bớt tham số đi vì nó sẽ tự lấy từ Hub
    public void HandleMovement(bool isSprinting)
    {
        // 1. Lấy dữ liệu Input từ Hub
        Vector2 inputDir = controller.MoveInput;
        // Nếu không bấm nút gì thì dừng lại
        if (inputDir == Vector2.zero)
            return;
        // 2. Tính toán hướng di chuyển dựa trên Camera
        Transform cam = controller.CameraTransform;
        Vector3 moveDirection = cam.forward * inputDir.y + cam.right * inputDir.x;
        moveDirection.y = 0f;
        // 3. Tính toán tốc độ
        float speed = isSprinting ? currentSprintSpeed : currentWalkSpeed;
        // 4. Áp dụng vật lý lên Rigidbody (cũng lấy từ Hub)
        Rigidbody rb = controller.RB;

        rb.MovePosition(rb.position + moveDirection.normalized * speed * Time.fixedDeltaTime);
        // 5. Xoay mặt nhân vật theo hướng di chuyển
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, 10f * Time.deltaTime));
    }
}