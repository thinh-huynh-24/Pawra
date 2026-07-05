using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
public class InputReader : ScriptableObject, PlayerInputActions.IPlayerActions, PlayerInputActions.IUIActions
{
    // --- CÁC SỰ KIỆN CHO PLAYER (GAMEPLAY) ---
    public event Action<Vector2> MoveEvent;
    public event Action JumpEvent;
    public event Action<Vector2> LookEvent;
    public event Action SprintEvent;

    // --- CÁC SỰ KIỆN CHO UI ---
    public event Action<Vector2> UINavigateEvent;
    public event Action UISubmitEvent;
    public event Action UICancelEvent;

    private PlayerInputActions _inputActions;

    private void OnEnable()
    {
        if (_inputActions == null)
        {
            _inputActions = new PlayerInputActions();

            // Gán SO này làm nơi nhận callback của cả 2 bản đồ phím
            _inputActions.Player.SetCallbacks(this);
            _inputActions.UI.SetCallbacks(this);
        }

        // Trạng thái mặc định ban đầu khi vào game: Bật điều khiển nhân vật
        EnablePlayerInput();
    }

    private void OnDisable()
    {
        DisableAllInput();
    }

    // --- CÁC HÀM QUẢN LÝ TRẠNG THÁI (ĐÂY LÀ CHÌA KHÓA CỦA CÁCH 1) ---

    public void EnablePlayerInput()
    {
        _inputActions.UI.Disable();     // Tắt hoàn toàn bộ phím UI
        _inputActions.Player.Enable(); // Bật bộ phím điều khiển nhân vật
        //Debug.Log("Đã chuyển sang chế độ: ĐIỀU KHIỂN NHÂN VẬT");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    public void EnableUIInput()
    {
        _inputActions.Player.Disable(); // Tắt bộ phím nhân vật (Nhân vật tự đứng yên)
        _inputActions.UI.Enable();     // Bật bộ phím điều khiển UI
        //Debug.Log("Đã chuyển sang chế độ: ĐIỀU KHIỂN UI");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void DisableAllInput()
    {
        _inputActions.Player.Disable();
        _inputActions.UI.Disable();


    }

    // --- THỰC THI INTERFACE CHO MAP: PLAYER ---
    public void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed) JumpEvent?.Invoke();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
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
        if (context.performed) SprintEvent?.Invoke();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookEvent?.Invoke(context.ReadValue<Vector2>());
    }

    // --- THỰC THI INTERFACE CHO MAP: UI ---
    public void OnNavigate(InputAction.CallbackContext context)
    {
        UINavigateEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.performed) UISubmitEvent?.Invoke();
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.performed) UICancelEvent?.Invoke();
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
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


}