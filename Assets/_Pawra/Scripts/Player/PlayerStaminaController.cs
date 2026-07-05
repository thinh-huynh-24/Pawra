using UnityEngine;

[System.Serializable]
public struct ContinuousStaminaChange
{
    [SerializeField] private int staminaChangeAmount;
    [SerializeField] private float duration;

    public ContinuousStaminaChange(int staminaChangeAmount, float duration)
    {
        this.staminaChangeAmount = staminaChangeAmount;
        this.duration = duration;
    }
    public int StaminaChangeAmount { get => staminaChangeAmount; set => staminaChangeAmount = value; }
    public float Duration { get => duration; set => duration = value; }
}

public class PlayerStaminaController : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField] private PlayerStaminaSO playerStaminaSO;
    [Header("Stamina Change Settings")]
    [SerializeField] private ContinuousStaminaChange continuousStaminaChange = new ContinuousStaminaChange { StaminaChangeAmount = 0, Duration = 0f };

    [Header("Tick Settings")]
    [SerializeField] private float tickInterval = 0.2f;
    [SerializeField] private TickLogicSO tickLogic;
    [SerializeField] private float timer = 0;

    [Header("Events when Stamina Changes")]
    [SerializeField] private IntParameterEventChannelSO onStaminaChanged;


    [Header("Hear Events to Stamina Changes")]
    [SerializeField] private IntParameterEventChannelSO onStaminaBeenChanged;
    [SerializeField] private ContinuousStaminaChangeParameterEventChannelSO onContinuousStaminaChange;

    void Start()
    {
        onStaminaChanged.RaiseEvent(playerStaminaSO.CurrentStamina);
    }

    void OnEnable()
    {
        onStaminaBeenChanged.RegisterListener(ChangeStamina);
        onContinuousStaminaChange.RegisterListener(ChangeContinuousStamina);
    }

    void OnDisable()
    {
        onStaminaBeenChanged.UnregisterListener(ChangeStamina);
        onContinuousStaminaChange.UnregisterListener(ChangeContinuousStamina);
    }

    public void ChangeStamina(int amount)
    {
        Debug.Log($"Changing stamina by {amount}. Current stamina: {playerStaminaSO.CurrentStamina}");
        if (amount < 0)
        {
            playerStaminaSO.DecreaseStamina(Mathf.Abs(amount));
        }
        else if (amount > 0)
        {
            playerStaminaSO.IncreaseStamina(amount);
        }
        onStaminaChanged.RaiseEvent(playerStaminaSO.CurrentStamina);
    }
    public void ChangeContinuousStamina(ContinuousStaminaChange staminaChange)
    {
        continuousStaminaChange = staminaChange;
    }
    public bool CheckStamina(int amount)
    {
        return playerStaminaSO.CheckStamina(amount);
    }
    public int GetCurrentStamina()
    {
        return playerStaminaSO.CurrentStamina;
    }
    public int GetMaxStamina()
    {
        return playerStaminaSO.MaxStamina;
    }

    void Update()
    {
        if (continuousStaminaChange.Duration > 0f)
        {
            timer += Time.deltaTime;
            if (tickLogic.ShouldTick(ref timer, tickInterval))
            {
                ChangeStamina(continuousStaminaChange.StaminaChangeAmount);
                continuousStaminaChange.Duration -= tickInterval;
                onStaminaChanged.RaiseEvent(playerStaminaSO.CurrentStamina);
            }
        }

    }

}