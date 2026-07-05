// using UnityEngine;

// public class GameTick : MonoBehaviour
// {
//     [Header("Tick Settings")]
//     [SerializeField] private TickLogicSO tickLogicSO;
//     private float _timer;
//     [SerializeField] private bool canTick = false;

//     private void FixedUpdate()
//     {
//         if (tickLogicSO.ShouldTick(ref _timer))
//         {
//             ToggleCanTick(true);
//         }
//     }

//     public void ToggleCanTick(bool value)
//     {
//         canTick = value;
//     }

//     public bool CanTick()
//     {
//         return canTick;
//     }

//     // public void CheckAndResetTick()
//     // {
//     //     if (canTick)
//     //     {
//     //         ToggleCanTick(false);
//     //     }
//     // }
// }