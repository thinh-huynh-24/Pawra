using UnityEngine;
using System;

[RequireComponent(typeof(PlayerController))]
public class StaminaComponent : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField] private StaminaDataSO staminaData;

    // Gửi Event cho UI cập nhật. Dùng float hay int tùy UI của bạn.
    public event Action<int, int> OnStaminaChanged;

    // Thể lực HIỆN TẠI (Lưu bằng số nguyên Int)
    public int CurrentStamina { get; private set; }

    // Các biến phục vụ cho Tick (Bộ đếm nhịp)
    private float consumeTimer = 0f;
    private float regenTimer = 0f;

    private PlayerController controller;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();

        if (staminaData != null)
            CurrentStamina = staminaData.MaxStamina;
    }

    private void Start()
    {
        OnStaminaChanged?.Invoke(CurrentStamina, staminaData.MaxStamina);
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

        OnStaminaChanged?.Invoke(CurrentStamina, staminaData.MaxStamina);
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
        if (CurrentStamina >= staminaData.MaxStamina)
        {
            regenTimer = 0f; // Đầy rồi thì reset timer
            return;
        }

        regenTimer += Time.deltaTime;
        if (regenTimer >= tickInterval)
        {
            CurrentStamina += amountPerTick;
            if (CurrentStamina > staminaData.MaxStamina)
                CurrentStamina = staminaData.MaxStamina;

            OnStaminaChanged?.Invoke(CurrentStamina, staminaData.MaxStamina);
            regenTimer -= tickInterval;
        }
    }

    // Reset timer (Gọi khi chuyển State để tránh bị tích lũy timer)
    public void ResetTimers()
    {
        consumeTimer = 0f;
        regenTimer = 0f;
    }
}