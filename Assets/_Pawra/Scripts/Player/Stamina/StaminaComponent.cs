using UnityEngine;
using System;

[RequireComponent(typeof(PlayerController))]
public class StaminaComponent : MonoBehaviour, ISaveable
{
    [Header("Stamina Settings")]
    [SerializeField] private CurrentStaminaVariableSO staminaData;

    [Header("Events")]
    // Event này PHÁT RA cho UI và các hệ thống khác biết thể lực vừa bị đổi
    [SerializeField] private IntParameterEventChannelSO OnStaminaChanged;

    // Event này LẮNG NGHE các hệ thống khác (như đồ ăn, bị độc) yêu cầu thay đổi thể lực
    [SerializeField] private IntParameterEventChannelSO OnRequestStaminaChange;


    // Thể lực HIỆN TẠI (Lưu bằng số nguyên Int)
    public int CurrentStamina
    {
        get => staminaData != null ? staminaData.Value : 0;
        private set
        {
            if (staminaData != null)
                staminaData.Value = value;
        }
    }

    // Các biến phục vụ cho Tick (Bộ đếm nhịp)
    private float consumeTimer = 0f;
    private float regenTimer = 0f;

    private PlayerController controller;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
    }

    private void Start()
    {
        if (staminaData != null)
        {
            OnStaminaChanged?.RaiseEvent(CurrentStamina);
        }
    }

    private void OnEnable()
    {
        OnRequestStaminaChange?.RegisterListener(OnStaminaChangedHandler);
    }

    private void OnDisable()
    {
        OnRequestStaminaChange?.UnregisterListener(OnStaminaChangedHandler);
    }

    private void OnStaminaChangedHandler(int value)
    {
        if (staminaData != null)
        {
            if (value >= 0)
            {
                AddStamina(value);
            }
            else
            {
                // Fix bug: Nếu value là số âm (-10), ta phải chuyển thành số dương (10) để hàm Consume trừ đúng
                ConsumeStamina(Mathf.Abs(value));
            }
            // Không cần gọi OnStaminaChanged?.RaiseEvent(CurrentStamina) ở đây nữa
            // vì bên trong AddStamina và ConsumeStamina đã tự động gọi rồi!
        }
    }

    public bool HasEnoughStamina(int amount)
    {
        return CurrentStamina >= amount;
    }

    // Hàm trừ ngay lập tức (Dùng khi vung rìu, nhảy...)
    public void ConsumeStamina(int amount)
    {
        CurrentStamina -= amount;
        if (CurrentStamina < 0)
            CurrentStamina = 0;

        OnStaminaChanged?.RaiseEvent(CurrentStamina);
    }

    public void AddStamina(int amount)
    {
        if (staminaData == null)
            return;

        CurrentStamina += amount;
        if (CurrentStamina > staminaData.MaxValue)
            CurrentStamina = staminaData.MaxValue;

        OnStaminaChanged?.RaiseEvent(CurrentStamina);
    }

    // --- HỆ THỐNG TICK DÀNH CHO TRỪ LIÊN TỤC (Chạy nhanh, Bị độc...) ---
    public void ConsumeStaminaTick(int amountPerTick, float tickInterval)
    {
        consumeTimer += Time.deltaTime;
        if (consumeTimer >= tickInterval)
        {
            ConsumeStamina(amountPerTick);
            consumeTimer -= tickInterval; // Reset lại bộ đếm chính xác
        }
    }

    // --- HỆ THỐNG TICK DÀNH CHO HỒI PHỤC (Nghỉ ngơi) ---
    public void RegenStaminaTick(int amountPerTick, float tickInterval)
    {
        if (staminaData == null)
            return;

        if (CurrentStamina >= staminaData.MaxValue)
        {
            regenTimer = 0f; // Đầy rồi thì reset timer
            return;
        }

        regenTimer += Time.deltaTime;
        if (regenTimer >= tickInterval)
        {
            CurrentStamina += amountPerTick;
            if (CurrentStamina > staminaData.MaxValue)
                CurrentStamina = staminaData.MaxValue;

            OnStaminaChanged?.RaiseEvent(CurrentStamina);
            regenTimer -= tickInterval;
        }
    }

    // Reset timer (Gọi khi chuyển State để tránh bị tích lũy timer)
    public void ResetTimers()
    {
        consumeTimer = 0f;
        regenTimer = 0f;
    }

    public void LoadData(GameData data)
    {
        if (staminaData != null)
        {
            CurrentStamina = data.playerStamina;
            OnStaminaChanged?.RaiseEvent(CurrentStamina);
        }
    }

    public void SaveData(ref GameData data)
    {
        if (staminaData != null)
        {
            data.playerStamina = CurrentStamina;
        }
    }
}