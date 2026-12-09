using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : BaseStateManager, ISaveable
{
    [Header("--- CORE COMPONENTS ---")]
    [Tooltip("Tự động lấy qua GetComponent")]
    public CharacterController CC { get; private set; }

    [Tooltip("Tự động lấy trong children")]
    public Animator Anim { get; private set; }
    public Transform CameraTransform;
    MeshFilter filter;

    [Header("--- SUB-SYSTEMS ---")]
    [Tooltip("Các module chức năng, sẽ tự động lấy từ GameObject hoặc gán tay")]
    public MoveComponent MoveComponent;
    [SerializeField] public CurrentStaminaVariableSO staminaData;
    public StaminaComponent StaminaComponent;
    public InteractComponent Interaction;
    public ToolsComponent ToolComponent;
    public LootComponent LootComponent;

    [Header("--- INPUT READING ---")]
    [SerializeField] private InputReader inputReader;

    [Header("--- PLAYER STATE VARIABLES ---")]
    [SerializeField] public CurrentToolVariableSO currentToolVariable; // Biến ScriptableObject để lưu công cụ hiện tại, có thể được các module khác đọc

    // Các Module khác sẽ đọc dữ liệu từ các biến này
    public Vector2 MoveInput { get; set; }
    public bool IsIdle { get; set; }
    public bool IsSprinting { get; set; }
    public bool IsWalking { get; set; }
    public bool IsInteracting { get; set; }
    public bool IsUsingTool { get; set; }
    public bool IsJogging { get; set; }

    [Header("--- STATE MACHINE ---")]
    [SerializeField] private PlayerStateDataBaseSO playerStateDatabase;

    protected override IStateDatabase GetDatabase()
    {
        return playerStateDatabase;
    }

    private void Awake()
    {
        // Khởi tạo các Core Components một cách tự động
        CC = GetComponent<CharacterController>();
        Anim = GetComponentInChildren<Animator>();
        filter = GetComponent<MeshFilter>();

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
            inputReader.WalkEvent += OnWalkInput;
            inputReader.InteractEvent += OnInteractInput;
            inputReader.UseToolsEvent += HandleUseTool;
        }
    }

    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.MoveEvent -= OnMoveInput;
            inputReader.SprintEvent -= OnSprintInput;
            inputReader.WalkEvent -= OnWalkInput;
            inputReader.InteractEvent -= OnInteractInput;
            // inputReader.SwitchToolEvent -= HandleSwitchTool;
            inputReader.UseToolsEvent -= HandleUseTool;
        }
    }

    // --- LẮNG NGHE INPUT VÀ LƯU TRỮ VÀO HUB ---
    private void OnMoveInput(Vector2 direction)
    {
        MoveInput = direction;

        if (IsUsingTool || IsInteracting)
            return;

        if (direction == Vector2.zero)
        {
            SwitchState("Idle");
        }
        else
        {

            if (IsSprinting)
            {
                SwitchState("Sprinting");
            }
            else if (IsWalking)
            {
                SwitchState("Walking");
            }
            else if (IsJogging)
            {
                SwitchState("Jogging");
            }
            else
            {
                SwitchState("Jogging");
            }
        }
    }

    private void OnSprintInput()
    {
        if (staminaData.Value <= 0)
        {
            return;
        }

        if (IsUsingTool || IsInteracting)
            return;

        if (IsSprinting)
        {
            SwitchState("Jogging");
            return;
        }

        SwitchState("Sprinting");
    }

    private void OnWalkInput()
    {
        if (IsUsingTool || IsInteracting)
            return;

        if (IsWalking)
        {
            SwitchState("Jogging");
            return;
        }

        SwitchState("Walking");
    }

    private void OnInteractInput()
    {
        if (IsUsingTool || IsInteracting)
            return;
        if (Interaction != null && Interaction.CanInteract())
        {
            ToolComponent?.TurnOffCurrentTool();
            SwitchState("Interact");
        }
    }

    // private void HandleSwitchTool(bool forward)
    // {
    //     if (ToolComponent != null)
    //     {
    //         ToolComponent.HandleSwitchTool(forward);
    //     }
    // }

    private void HandleUseTool()
    {
        if (IsUsingTool || IsInteracting)
            return;
        if (ToolComponent != null && ToolComponent.CurrentTool != null)
        {
            SwitchState("UseTool");
        }
    }

    public void OnToolAnimationEnded()
    {
        if (IsUsingTool)
        {
            if (MoveInput == Vector2.zero)
            {
                SwitchState("Idle");
            }
            else if (IsSprinting)
            {
                SwitchState("Sprinting");
            }
            else if (IsWalking)
            {
                SwitchState("Walking");
            }
            else if (IsJogging)
            {
                SwitchState("Jogging");
            }
            else
            {
                SwitchState("Jogging");
            }
        }

    }

    public void OnInteractAnimationEnded()
    {
        ToolComponent?.TurnOnCurrentTool();
        if (MoveInput == Vector2.zero)
        {
            SwitchState("Idle");
        }
        else if (IsSprinting)
        {
            SwitchState("Sprinting");
        }
        else if (IsWalking)
        {
            SwitchState("Walking");
        }
        else if (IsJogging)
        {
            SwitchState("Jogging");
        }
        else
        {
            SwitchState("Jogging");
        }
    }

    public void OnToolAnimationUse()
    {
        (GetCurrentPlayerState() as UseToolPlayerStateSO)?.OnToolAnimationUse(this);
    }

    public void OnInteractAnimationUse()
    {
        (GetCurrentPlayerState() as InteractPlayerStateSO)?.OnInteractAnimationEnded(this);
    }

    // --- CẬP NHẬT TRỌNG SỐ BLEND TREE LIÊN TỤC ---
    protected override void Update()
    {
        base.Update();

        if (Anim == null || currentToolVariable == null)
            return;

        // Xác định trọng số mục tiêu cho từng món đồ
        float targetEmpty = 1f;
        float targetWateringCan = 0f;
        float targetHoe = 0f;

        if (currentToolVariable.currentTool is IToolItemData toolData)
        {
            if (toolData.ToolType == FarmTool.WateringCan)
            {
                targetEmpty = 0f;
                targetWateringCan = 1f;
            }
            else if (toolData.ToolType == FarmTool.Hoe)
            {
                targetEmpty = 0f;
                targetHoe = 1f;
            }
        }

        // Lerp mượt mà các thông số trong Animator
        float speed = 10f * Time.deltaTime;
        Anim.SetFloat("Weight_Empty", Mathf.Lerp(Anim.GetFloat("Weight_Empty"), targetEmpty, speed));
        Anim.SetFloat("Weight_WateringCan", Mathf.Lerp(Anim.GetFloat("Weight_WateringCan"), targetWateringCan, speed));
        Anim.SetFloat("Weight_Hoe", Mathf.Lerp(Anim.GetFloat("Weight_Hoe"), targetHoe, speed));
    }

    // Tiện ích: Lấy state hiện tại một cách an toàn cho các module khác kiểm tra
    public BasePlayerStateSO GetCurrentPlayerState()
    {
        return GetCurrentState() as BasePlayerStateSO;
    }

    // ==========================================
    // TÍNH NĂNG SAVE/LOAD GAME (ISaveable)
    // ==========================================
    public void LoadData(GameData data)
    {
        // Khi Load Game, dịch chuyển Player tới vị trí đã lưu
        // Lưu ý: Nếu có CharacterController hoặc Rigidbody can thiệp vào vị trí, 
        // có thể cần disable chúng tạm thời trước khi gán transform.position.
        this.transform.position = data.playerData.position;

        // Cập nhật lại Rigidbody để tránh lỗi vật lý
        if (CC != null)
        {
            CC.enabled = false;
            this.transform.position = data.playerData.position;
            CC.enabled = true;
        }
    }

    public void SaveData(ref GameData data)
    {
        // Khi Save Game, ghi vị trí hiện tại của Player vào file Save
        data.playerData.position = this.transform.position;
    }
}