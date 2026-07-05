using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStamina", menuName = "Player/Stamina")]
public class PlayerStaminaSO : ScriptableObject
{
    [SerializeField] private int maxStamina;
    [SerializeField] private int currentStamina;
    // [SerializeField] private int staminaDecreaseRate;
    // [SerializeField] private int staminaIncreaseRate;

    public int MaxStamina { get => maxStamina; set => maxStamina = value; }
    public int CurrentStamina { get => currentStamina; set => currentStamina = Clamp(value, 0, maxStamina); }

    private int Clamp(int value, int min, int max)
    {
        return Math.Max(min, Math.Min(value, max));
    }

    // public int StaminaDecreaseRate { get => staminaDecreaseRate; set => staminaDecreaseRate = value; }
    // public int StaminaIncreaseRate { get => staminaIncreaseRate; set => staminaIncreaseRate = value; }
    public void DecreaseStamina(int amount)
    {
        Debug.Log($"Decreasing stamina by {amount}. Current stamina: {currentStamina}");
        CurrentStamina -= amount;
    }
    public void IncreaseStamina(int amount)
    {
        CurrentStamina += amount;
    }
    public bool CheckStamina(int amount)
    {
        return CurrentStamina >= amount;
    }

}
