using UnityEngine;

// Gắn script này ở GameObject con (nơi chứa Animator)
public class AnimationRelay : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    // Animation Event sẽ gọi hàm này
    public void OnToolAnimationEnded()
    {
        if (playerController != null)
        {
            //Debug.Log("[AnimationRelay] Animation Event: Tool Animation Ended. Relay to PlayerController.");
            // Truyền tiếp sự kiện lên cho PlayerController xử lý
            playerController.OnToolAnimationEnded();
        }
    }

    public void OnToolAnimationUse()
    {
        if (playerController != null)
        {
            //Debug.Log("[AnimationRelay] Animation Event: Tool Animation Use. Relay to PlayerController.");
            // Truyền tiếp sự kiện lên cho PlayerController xử lý
            playerController.OnToolAnimationUse();
        }
    }

    public void OnInteractAnimationEnded()
    {
        if (playerController != null)
        {
            //Debug.Log("[AnimationRelay] Animation Event: Interact Animation Ended. Relay to PlayerController.");
            // Truyền tiếp sự kiện lên cho PlayerController xử lý
            playerController.OnInteractAnimationEnded();
        }
    }

    public void OnInteractAnimationUse()
    {
        if (playerController != null)
        {
            //Debug.Log("[AnimationRelay] Animation Event: Interact Animation Use. Relay to PlayerController.");
            // Truyền tiếp sự kiện lên cho PlayerController xử lý
            playerController.OnInteractAnimationUse();
        }
    }
}