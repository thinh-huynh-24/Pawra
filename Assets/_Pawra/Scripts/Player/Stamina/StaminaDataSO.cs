using System;
using UnityEngine;

[CreateAssetMenu(fileName = "StaminaData", menuName = "Player/Stamina")]
public class StaminaDataSO : ScriptableObject
{
    [SerializeField] private int maxStamina;
    //[SerializeField] private int currentStamina;
    // [SerializeField] private int staminaDecreaseRate;
    // [SerializeField] private int staminaIncreaseRate;

    public int MaxStamina { get => maxStamina; set => maxStamina = value; }

}
