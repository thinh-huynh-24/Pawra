using UnityEngine;

public class PlayerControlManager : MonoBehaviour
{
    [Header("Player Move Control")]
    [SerializeField] private PlayerMoveControl playerMoveControl;

    [Header("Player Stamina Controller")]
    [SerializeField] private PlayerStaminaController playerStaminaController;

    public PlayerMoveControl GetPlayerMoveControl()
    {
        return playerMoveControl;
    }

    public PlayerStaminaController GetPlayerStaminaController()
    {
        return playerStaminaController;
    }



}
