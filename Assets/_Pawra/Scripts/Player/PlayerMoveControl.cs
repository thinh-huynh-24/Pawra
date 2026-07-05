using UnityEngine;

public class PlayerMoveControl : BaseStateManager
{
    [Header("Input Reader")]
    [SerializeField] private InputReader inputReader;
    [Header("Movement Settings")]
    [SerializeField] private PlayerMoveDataSO moveControlData;
    public PlayerMoveDataSO MoveControlData { get => moveControlData; set => moveControlData = value; }

    public void MovePlayer(Vector2 direction, Rigidbody rb, Transform cameraTransform)
    {
        // Chuyển hướng di chuyển từ không gian 2D sang không gian 3D dựa trên hướng của camera
        Vector3 moveDirection = cameraTransform.forward * direction.y + cameraTransform.right * direction.x;
        moveDirection.y = 0f; // Giữ nguyên độ cao Y để tránh di chuyển lên/xuống

        // Di chuyển nhân vật
        if (moveControlData.MoveControlData.IsSprinting)
        {
            rb.MovePosition(rb.position + moveDirection.normalized * moveControlData.MoveControlData.SprintSpeed * Time.fixedDeltaTime);
        }
        else
        {
            rb.MovePosition(rb.position + moveDirection.normalized * moveControlData.MoveControlData.MoveSpeed * Time.fixedDeltaTime);
        }

        // Quay nhân vật theo hướng di chuyển nếu có input
        if (direction != Vector2.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, 10f * Time.deltaTime));
        }
    }

    [Header("Player State")]
    [SerializeField] private PlayerStateDataBaseSO playerStateDatabase;
    protected override IStateDatabase GetDatabase()
    {
        return playerStateDatabase;
    }

    [Header("Movement")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Vector2 moveInput;
    [SerializeField] private bool isIdle;
    public bool IsIdle { get => isIdle; set => isIdle = value; }
    [SerializeField] private bool canSprint;
    public bool CanSprint { get => canSprint; set => canSprint = value; }
    [SerializeField] private int currentStamina;
    public int CurrentStamina { get => currentStamina; set => currentStamina = value; }

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Heard Events")]
    [SerializeField] private IntParameterEventChannelSO onStaminaChanged;
    void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        playerTransform = GetComponent<Transform>();

        playerStateDatabase.Initialize();
    }

    void Start()
    {
        // Khởi tạo trạng thái ban đầu
        if (playerStateDatabase.TryGet("Idle", out BasePlayerStateSO initialState))
        {
            SwitchState(initialState.GetKey());
        }
    }
    void OnEnable()
    {
        inputReader.MoveEvent += HandleMove;
        inputReader.SprintEvent += HandleSprint;
        onStaminaChanged.RegisterListener(ChangeStamina);
    }

    void OnDisable()
    {
        inputReader.MoveEvent -= HandleMove;
        inputReader.SprintEvent -= HandleSprint;
        onStaminaChanged.UnregisterListener(ChangeStamina);
    }


    // Input Event Handlers
    private void HandleMove(Vector2 direction)
    {
        SetMoveInput(direction);

    }
    private void HandleSprint()
    {
        if (CurrentStamina <= (GetCurrentState() as SprintingPlayerStateSO != null ? (GetCurrentState() as SprintingPlayerStateSO).GetStaminaCostPerSecond() : 0))
        {
            CanSprint = false;
            return;
        }
        else
        {
            CanSprint = !CanSprint;
        }

    }

    private void ChangeStamina(int newStamina)
    {
        CurrentStamina = newStamina;
    }

    // Get Components
    public Transform GetPlayerTransform()
    {
        return playerTransform;
    }
    public Rigidbody GetPlayerRigidbody()
    {
        return playerRigidbody;
    }
    public Transform GetCameraTransform()
    {
        return cameraTransform;
    }

    // Cập nhật hướng di chuyển của người chơi dựa trên input
    public void SetMoveInput(Vector2 direction)
    {
        moveInput = direction;
    }
    // Lấy hướng di chuyển hiện tại của người chơi
    public Vector2 GetMoveInput()
    {
        return moveInput;
    }
    // Thiết lập trạng thái chạy cho người chơi

}
