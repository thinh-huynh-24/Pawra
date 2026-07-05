using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float followSpeed = 5f;

    [Header("Optional")]
    [SerializeField] private float initialY = 10f;
    [SerializeField] private float initialX = 10f;
    [SerializeField] private float initialZ = 10f;

    private Transform playerTransform;

    void Start()
    {
        initialY = transform.position.y;
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null) playerTransform = player.transform;
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        Vector3 targetPosition = new Vector3(playerTransform.position.x + initialX, initialY, playerTransform.position.z + initialZ);
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}