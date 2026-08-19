using UnityEngine;

[RequireComponent(typeof(Animator))]
public class FootIK : MonoBehaviour
{
    [Header("IK Settings")]
    [SerializeField] private bool enableFeetIK = true;
    [SerializeField] private bool adjustPelvisHeight = true; // Bật tính năng tự hạ hông để chân không bị dãn thẳng
    [Range(0, 1)] [SerializeField] private float rightFootIKWeight = 1f;
    [Range(0, 1)] [SerializeField] private float leftFootIKWeight = 1f;
    
    [Header("Raycast Settings")]
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField] private float raycastDistance = 1.5f;
    [SerializeField] private float raycastStartYOffset = 0.5f;
    
    [Header("Offsets")]
    [SerializeField] private float footYOffset = 0.12f;
    
    [Header("Smoothness")]
    [SerializeField] private float smoothWeightSpeed = 10f; 
    [SerializeField] private float pelvisSmoothSpeed = 10f;

    private Animator animator;
    private float lastLeftFootWeight;
    private float lastRightFootWeight;
    private float lastPelvisOffsetY;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (animator == null || !enableFeetIK)
        {
            animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 0);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 0);
            animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, 0);
            animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, 0);
            return;
        }

        // 1. Tính toán Weight
        lastLeftFootWeight = Mathf.Lerp(lastLeftFootWeight, leftFootIKWeight, Time.deltaTime * smoothWeightSpeed);
        lastRightFootWeight = Mathf.Lerp(lastRightFootWeight, rightFootIKWeight, Time.deltaTime * smoothWeightSpeed);

        // 2. Lấy vị trí gốc
        Vector3 origLeftPos = animator.GetIKPosition(AvatarIKGoal.LeftFoot);
        Vector3 origRightPos = animator.GetIKPosition(AvatarIKGoal.RightFoot);
        Quaternion origLeftRot = animator.GetIKRotation(AvatarIKGoal.LeftFoot);
        Quaternion origRightRot = animator.GetIKRotation(AvatarIKGoal.RightFoot);

        // 3. Tính toán vị trí đích (IK Target)
        CalculateIKTarget(origLeftPos, origLeftRot, out Vector3 targetLeftPos, out Quaternion targetLeftRot);
        CalculateIKTarget(origRightPos, origRightRot, out Vector3 targetRightPos, out Quaternion targetRightRot);

        // 4. ĐIỀU CHỈNH XƯƠNG CHẬU (PELVIS)
        if (adjustPelvisHeight)
        {
            float lOffset = (lastLeftFootWeight > 0) ? (targetLeftPos.y - origLeftPos.y) : 0f;
            float rOffset = (lastRightFootWeight > 0) ? (targetRightPos.y - origRightPos.y) : 0f;

            // Tìm chân phải với xuống sâu nhất
            float totalOffset = Mathf.Min(lOffset, rOffset);
            
            // Chỉ hạ hông xuống (khi chân phải với xuống vị trí thấp hơn), không nâng hông lên
            float targetPelvisOffset = (totalOffset < 0) ? totalOffset : 0f;

            lastPelvisOffsetY = Mathf.Lerp(lastPelvisOffsetY, targetPelvisOffset, Time.deltaTime * pelvisSmoothSpeed);
            
            // Hạ thấp trọng tâm cơ thể
            animator.bodyPosition = animator.bodyPosition + Vector3.up * lastPelvisOffsetY;
        }

        // 5. Áp dụng IK cho chân
        ApplyFootIK(AvatarIKGoal.LeftFoot, targetLeftPos, targetLeftRot, lastLeftFootWeight);
        ApplyFootIK(AvatarIKGoal.RightFoot, targetRightPos, targetRightRot, lastRightFootWeight);
    }

    private void CalculateIKTarget(Vector3 origPos, Quaternion origRot, out Vector3 targetPos, out Quaternion targetRot)
    {
        targetPos = origPos;
        targetRot = origRot;

        Vector3 raycastStartPos = origPos + Vector3.up * raycastStartYOffset;

        if (Physics.Raycast(raycastStartPos, Vector3.down, out RaycastHit hit, raycastDistance + raycastStartYOffset, groundLayerMask))
        {
            float terrainHeightDiff = hit.point.y - transform.position.y;
            float targetY = origPos.y + terrainHeightDiff;
            
            // Không lún dưới đất
            targetY = Mathf.Max(targetY, hit.point.y + footYOffset);

            targetPos = new Vector3(origPos.x, targetY, origPos.z);

            // Xoay bàn chân nếu gần đất
            float footHeightFromGround = targetY - (hit.point.y + footYOffset);
            if (footHeightFromGround < 0.2f)
            {
                Vector3 forward = origRot * Vector3.forward;
                Vector3 projForward = Vector3.ProjectOnPlane(forward, hit.normal).normalized;
                
                if (projForward != Vector3.zero)
                {
                    Quaternion hitRotation = Quaternion.LookRotation(projForward, hit.normal);
                    float rotationWeight = 1f - (footHeightFromGround / 0.2f);
                    targetRot = Quaternion.Slerp(origRot, hitRotation, rotationWeight);
                }
            }
        }
    }

    private void ApplyFootIK(AvatarIKGoal foot, Vector3 pos, Quaternion rot, float weight)
    {
        animator.SetIKPositionWeight(foot, weight);
        animator.SetIKRotationWeight(foot, weight);
        if (weight > 0)
        {
            animator.SetIKPosition(foot, pos);
            animator.SetIKRotation(foot, rot);
        }
    }
}
