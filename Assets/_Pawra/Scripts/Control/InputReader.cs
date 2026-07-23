using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
public class InputReader : ScriptableObject, PlayerInputActions.IPlayerActions, PlayerInputActions.IUIActions, PlayerInputActions.IInventoryActions, PlayerInputActions.IGlobalActions
{
    // --- CÁC SỰ KIỆN CHO PLAYER (GAMEPLAY) ---
    public event Action<Vector2> MoveEvent;
    public event Action UseToolsEvent;
    public event Action InteractEvent;
    public event Action<Vector2> LookEvent;
    public event Action SprintEvent;
    public event Action<int> QuickSlotEvent;
    public event Action<bool> SwitchToolEvent;
    // public event Action OpenInventoryEvent;

    // --- CÁC SỰ KIỆN CHO UI ---
    public event Action<Vector2> UINavigateEvent;
    public event Action UIRightClickEvent;
    public event Action UISubmitEvent;
    public event Action UICancelEvent;
    public event Action<Vector2> UIMovePointEvent;
    // public event Action UICloseInventoryEvent;


    // --- CÁC SỰ KIỆN GLOBAL ---
    public event Action ToggleInventoryEvent;

    //--- CÁC SỰ KIỆN INVENTORY ---
    public event Action<Vector2> InventoryUINavigateEvent;
    public event Action InventoryLeftClickEvent;
    public event Action InventoryRightClickEvent;
    public event Action InventoryDebugEvent;
    public event Action IStartDraggItemEvent;
    public event Action IEndDraggItemEvent;
    public event Action IRotateItemEvent;
    public event Action InventoryShiftEvent;
    public event Action<int> InventorySetQuickSlotEvent;
    public event Action InventoryCancel;

    private PlayerInputActions _inputActions;

    private void OnEnable()
    {
        if (_inputActions == null)
        {
            _inputActions = new PlayerInputActions();

            // Gán SO này làm nơi nhận callback của cả 2 bản đồ phím
            _inputActions.Player.SetCallbacks(this);
            _inputActions.UI.SetCallbacks(this);
            _inputActions.Inventory.SetCallbacks(this);
            _inputActions.Global.SetCallbacks(this);
        }
    }

    private void OnDisable()
    {
        ReleaseInputActions();
    }

    private void OnDestroy()
    {
        ReleaseInputActions();
    }

    // --- CÁC HÀM QUẢN LÝ TRẠNG THÁI (ĐÂY LÀ CHÌA KHÓA CỦA CÁCH 1) ---

    private void ReleaseInputActions()
    {
        if (_inputActions == null)
        {
            return;
        }

        DisableAllInput();
        _inputActions.Dispose();
        _inputActions = null;
    }

    public void EnablePlayerInput()
    {
        if (_inputActions == null)
        {
            return;
        }

        _inputActions.UI.Disable();     // Tắt hoàn toàn bộ phím UI
        _inputActions.Player.Enable();
        _inputActions.Inventory.Disable(); // Tắt bộ phím điều khiển Inventory
        //Debug.Log("Đã chuyển sang chế độ: ĐIỀU KHIỂN NHÂN VẬT");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    public void EnableUIInput()
    {
        if (_inputActions == null)
        {
            return;
        }

        _inputActions.Player.Disable(); // Tắt bộ phím nhân vật (Nhân vật tự đứng yên)
        _inputActions.UI.Enable();     // Bật bộ phím điều khiển UI
        _inputActions.Inventory.Disable(); // Tắt bộ phím điều khiển Inventory
        //Debug.Log("Đã chuyển sang chế độ: ĐIỀU KHIỂN UI");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void EnableInventoryInput()
    {
        if (_inputActions == null)
        {
            return;
        }

        _inputActions.Player.Disable(); // Tắt bộ phím nhân vật (Nhân vật tự đứng yên)
        _inputActions.UI.Disable();     // Tắt bộ phím điều khiển UI
        _inputActions.Inventory.Enable(); // Bật bộ phím điều khiển Inventory
        //Debug.Log("Đã chuyển sang chế độ: ĐIỀU KHIỂN INVENTORY");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void EnableGlobalInput()
    {
        if (_inputActions == null)
        {
            return;
        }

        _inputActions.Global.Enable(); // Bật bộ phím điều khiển Global
        //Debug.Log("Đã chuyển sang chế độ: ĐIỀU KHIỂN GLOBAL");
    }

    public void DisableAllInput()
    {
        if (_inputActions == null)
        {
            return;
        }

        _inputActions.Player.Disable();
        _inputActions.UI.Disable();
        _inputActions.Inventory.Disable();


    }

    // --- THỰC THI INTERFACE CHO MAP: PLAYER ---
    public void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnUseTools(InputAction.CallbackContext context)
    {
        if (context.performed)
            UseToolsEvent?.Invoke();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            InteractEvent?.Invoke();
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
            SprintEvent?.Invoke();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnQuickSlot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // 1. Lấy tên của phím vừa bấm (ví dụ: "1", "2", "digit3"...)
            string keyName = context.control.name;

            // 2. Bóc lấy ký tự cuối cùng (luôn là số)
            char lastChar = keyName[keyName.Length - 1];

            // 3. Chuyển thành số nguyên thực sự
            if (int.TryParse(lastChar.ToString(), out int slotNumber))
            {
                // 4. Bắn Event đi kèm với số slot vừa bấm
                QuickSlotEvent?.Invoke(slotNumber);
            }
        }
    }

    public void OnSwitchTool(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Đọc giá trị Vector2 của chuột
            Vector2 scrollValue = context.ReadValue<Vector2>();

            // scrollValue.y sẽ dương khi cuộn lên, âm khi cuộn xuống
            if (scrollValue.y > 0f)
            {
                // Người chơi cuộn lên -> Tăng slot
                SwitchToolEvent?.Invoke(true);
            }
            else if (scrollValue.y < 0f)
            {
                // Người chơi cuộn xuống -> Giảm slot
                SwitchToolEvent?.Invoke(false);
            }
        }
    }

    // --- THỰC THI INTERFACE CHO MAP: UI ---
    public void OnNavigate(InputAction.CallbackContext context)
    {
        UINavigateEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.performed)
            UISubmitEvent?.Invoke();
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.performed)
            UICancelEvent?.Invoke();
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        UIMovePointEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.performed)
            UIRightClickEvent?.Invoke();
    }

    public void OnMiddleClick(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnScrollWheel(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnTrackedDevicePosition(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    // --- THỰC THI INTERFACE CHO MAP: GLOBAL ---
    public void OnToggleInventory(InputAction.CallbackContext context)
    {
        if (context.performed)
            ToggleInventoryEvent?.Invoke();
    }

    // --- THỰC THI INTERFACE CHO MAP: INVENTORY ---
    public void OnInventoryPoint(InputAction.CallbackContext context)
    {
        if (context.performed)
            InventoryUINavigateEvent?.Invoke(context.ReadValue<Vector2>());
    }
    public void OnInventoryLeftClick(InputAction.CallbackContext context)
    {
        if (context.performed)
            InventoryLeftClickEvent?.Invoke();
    }
    public void OnInventoryRightClick(InputAction.CallbackContext context)
    {
        if (context.performed)
            InventoryRightClickEvent?.Invoke();
    }
    public void OnDebug(InputAction.CallbackContext context)
    {
        if (context.performed)
            InventoryDebugEvent?.Invoke();
    }
    public void OnInventoryDraggItem(InputAction.CallbackContext context)
    {
        if (context.performed)
            IStartDraggItemEvent?.Invoke();

        if (context.canceled)
            IEndDraggItemEvent?.Invoke();
    }
    public void OnInventoryRotateItem(InputAction.CallbackContext context)
    {
        if (context.performed)
            IRotateItemEvent?.Invoke();
    }

    public void OnInventoryShift(InputAction.CallbackContext context)
    {
        if (context.performed)
            InventoryShiftEvent?.Invoke();
    }
    public void OnInventorySetQuickSlot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // 1. Lấy tên của phím vừa bấm (ví dụ: "1", "2", "digit3"...)
            string keyName = context.control.name;

            // 2. Bóc lấy ký tự cuối cùng (luôn là số)
            char lastChar = keyName[keyName.Length - 1];

            // 3. Chuyển thành số nguyên thực sự
            if (int.TryParse(lastChar.ToString(), out int slotNumber))
            {
                // 4. Bắn Event đi kèm với số slot vừa bấm
                InventorySetQuickSlotEvent?.Invoke(slotNumber);
            }
        }
    }

    public void OnInventoryCancel(InputAction.CallbackContext context)
    {
        if (context.performed)
            InventoryCancel?.Invoke();
    }

}