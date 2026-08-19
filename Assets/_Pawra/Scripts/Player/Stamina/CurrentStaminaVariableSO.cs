using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CurrentStamina", menuName = "Shared Variables/Current Stamina Variable")]
public class CurrentStaminaVariableSO : ScriptableObject
{
    [SerializeField] private int currentValue;
    [SerializeField] private int maxValue;

    public int Value 
    { 
        get => currentValue; 
        set => currentValue = value; 
    }

    public int MaxValue 
    { 
        get => maxValue; 
        set => maxValue = value; 
    }
}
