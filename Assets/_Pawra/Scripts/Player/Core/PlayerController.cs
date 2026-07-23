using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : BaseStateManager
{
    [Header("--- CORE COMPONENTS ---")]
    [Tooltip("Tự động lấy qua GetComponent")]
    public Rigidbody RB { get; private set; }

    [Tooltip("Tự động lấy trong children")]
    public Animator Anim { get; private set; }

    public Transform CameraTransform;

    [Header("--- SUB-SYSTEMS ---")]
    [Tooltip("Các module chức năng, sẽ tự động lấy từ GameObject hoặc gán tay")]
    public MoveComponent MoveComponent;
    public StaminaComponent StaminaComponent;
    public InteractComponent Interaction;
    public ToolsComponent ToolComponent;
    public LootComponent LootComponent;

    [Header("--- INPUT READING ---")]
    [SerializeField] private InputReader inputReader;

    // Các Module khác sẽ đọc dữ liệu từ các biến này
    public Vector2 MoveInput { get; private set; }
    public bool IsSprinting { get; private set; }
    // Có thể thêm IsInteracting, IsJumping,... sau này

    [Header("--- STATE MACHINE ---")]
    [SerializeField] private PlayerStateDataBaseSO playerStateDatabase;

    protected override IStateDatabase GetDatabase()
    {
        return playerStateDatabase;
    }

    private void Awake()
    {
        // Khởi tạo các Core Components một cách tự động
        RB = GetComponent<Rigidbody>();
        Anim = GetComponentInChildren<Animator>();

        // Nếu bạn muốn tự động lấy các sub-system, có thể dùng GetComponent ở đây
        // MoveControl = GetComponent<PlayerMoveControl>();
        // StaminaControl = GetComponent<PlayerStaminaController>();
        // LootControl = GetComponent<LootComponent>();

        if (playerStateDatabase != null)
        {
            playerStateDatabase.Initialize();
        }

        if (LootController.Instance != null && LootComponent != null)
        {
            LootController.Instance.RegisterPlayerRadar(LootComponent);
        }
    }

    private void Start()
    {
        SwitchState("Idle");
    }

    private void OnEnable()
    {
        if (inputReader != null)
        {
            inputReader.MoveEvent += OnMoveInput;
            inputReader.SprintEvent += OnSprintInput;
            inputReader.InteractEvent += OnInteractInput;
            inputReader.SwitchToolEvent += HandleSwitchTool;
            inputReader.UseToolsEvent += HandleUseTool;
        }
    }

    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.MoveEvent -= OnMoveInput;
            inputReader.SprintEvent -= OnSprintInput;
            inputReader.InteractEvent -= OnInteractInput;
            inputReader.SwitchToolEvent -= HandleSwitchTool;
            inputReader.UseToolsEvent -= HandleUseTool;
        }
    }

    // --- LẮNG NGHE INPUT VÀ LƯU TRỮ VÀO HUB ---
    private void OnMoveInput(Vector2 direction)
    {
        MoveInput = direction;
    }

    private void OnSprintInput()
    {
        IsSprinting = !IsSprinting; // Toggle hoặc Hold tùy logic của bạn
    }

    private void OnInteractInput()
    {
        // Giao việc xử lý Interact cho Module Interaction thay vì xử lý ngay trong Controller.
        // Module Interaction sẽ kiểm tra xem State hiện tại có cho phép Interact không.
        if (Interaction != null)
        {
            // Gửi bản thân (Hub) sang để Module Interaction biết ai đang tương tác
            Interaction.TryInteract();
        }
    }

    private void HandleSwitchTool(bool forward)
    {
        if (ToolComponent != null)
        {
            ToolComponent.HandleSwitchTool(forward);
        }
    }

    private void HandleUseTool()
    {
        if (ToolComponent != null)
        {
            ToolComponent.UseCurrentTool();
        }
    }

    // --- TIỆN ÍCH CHO CÁC MODULE ---
    // Ví dụ: Lấy state hiện tại một cách an toàn cho các module khác kiểm tra
    public BasePlayerStateSO GetCurrentPlayerState()
    {
        return GetCurrentState() as BasePlayerStateSO;
    }
}