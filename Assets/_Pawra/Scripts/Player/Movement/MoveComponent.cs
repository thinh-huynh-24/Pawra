using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class MoveComponent : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private MovementDataSO moveControlData;
    [SerializeField] private float currentWalkSpeed;
    [SerializeField] private float currentSprintSpeed;
    [SerializeField] private float currentJogSpeed;
    [SerializeField] private float rotationSpeed = 20f;
    [Header("Physics (CharacterController)")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float pushForce = 2.0f;
    [SerializeField] private float smoothMoveTime = 0.1f; // Thời gian gia tốc

    private float verticalVelocity;
    private float currentSpeed;
    private float speedVelocity;

    // Biến lưu vận tốc hiện tại (có thể dùng để truyền vào Animator cho mượt)
    public float CurrentSpeed { get => currentSpeed; }

    public MovementDataSO MoveControlData { get => moveControlData; }
    // Biến lưu trữ Hub
    private PlayerController controller;
    private void Awake()
    {
        // Tự động kết nối với Hub khi game bắt đầu
        currentWalkSpeed = moveControlData.MoveSpeed;
        currentSprintSpeed = moveControlData.SprintSpeed;
        currentJogSpeed = moveControlData.JogSpeed;
        controller = GetComponent<PlayerController>();
    }
    // Hàm này sẽ được gọi từ trong Update() hoặc FixedUpdate() của các State (WalkState, SprintState)
    public void HandleMovement(bool isSprinting, bool isJogging, bool isWalking, bool blockInput = false)
    {
        // 1. Lấy dữ liệu Input từ Hub. Nếu blockInput = true, ép input về 0 (không cho điều khiển)
        Vector2 inputDir = blockInput ? Vector2.zero : controller.MoveInput;

        // Nếu bị khóa di chuyển, xóa luôn quán tính để nhân vật đứng khựng lại ngay lập tức (không bị trượt)
        if (blockInput)
        {
            currentSpeed = 0f;
            speedVelocity = 0f;
        }

        // Lấy CC từ Hub
        CharacterController cc = controller.CC;

        // Xử lý trọng lực luôn chạy dù không có input
        if (cc.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f; // Giữ nhân vật dính đất
        }
        verticalVelocity += gravity * Time.deltaTime;

        // 2. Tính toán tốc độ (Gia tốc/Giảm tốc mượt mà)
        float targetSpeed = 0f;
        if (inputDir != Vector2.zero)
        {
            targetSpeed = isSprinting ? currentSprintSpeed : isJogging ? currentJogSpeed : isWalking ? currentWalkSpeed : 0f;
        }
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, smoothMoveTime);

        // 3. Tính toán Hướng Đích (Điểm X, Y) và Xoay mượt mà (Tạo vòng cung)
        if (inputDir != Vector2.zero)
        {
            Transform cam = controller.CameraTransform;
            Vector3 targetDirection = cam.forward * inputDir.y + cam.right * inputDir.x;
            targetDirection.y = 0f;
            targetDirection.Normalize();

            if (targetDirection != Vector3.zero)
            {
                // Xoay nhân vật về hướng đích. 
                // Do nhân vật luôn tiến về phía trước (transform.forward), việc xoay từ từ sẽ bẻ lái nhân vật tạo thành một vòng cung (Arc) trên mặt đất!
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        // 4. Áp dụng di chuyển (Nhân vật CHỈ di chuyển theo hướng nó đang nhìn)
        // Nếu không có input mà currentSpeed vẫn còn (do quán tính), nó vẫn trượt theo vòng cung!
        if (currentSpeed < 0.01f && inputDir == Vector2.zero)
        {
            currentSpeed = 0f;
            cc.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
            return;
        }

        Vector3 moveVelocity = transform.forward * currentSpeed;
        moveVelocity.y = verticalVelocity;

        cc.Move(moveVelocity * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        // Nếu đụng phải đồ vật có Rigidbody và nó không bị cố định (isKinematic)
        if (rb != null && !rb.isKinematic)
        {
            // Tính toán hướng đẩy và truyền lực vào nó
            Vector3 pushDirection = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
            rb.linearVelocity = pushDirection * pushForce;
        }
    }
}