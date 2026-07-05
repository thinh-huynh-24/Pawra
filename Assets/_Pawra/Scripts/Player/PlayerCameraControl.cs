using UnityEngine;

public class PlayerCameraControl : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _mouseSensitivity = 20f;
    [SerializeField] private float _upDownLimit = 85f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -10f);
    [SerializeField] private float followSpeed = 5f;

    private float _xRotation = 0f;
    private float _yRotation = 0f;


    public void RotateAroundPlayer(Vector2 lookDelta, Transform playerTransform, Transform _cameraTransform)
    {
        _xRotation -= lookDelta.y * _mouseSensitivity * Time.deltaTime;
        _xRotation = Mathf.Clamp(_xRotation, -_upDownLimit, _upDownLimit);

        _yRotation += lookDelta.x * _mouseSensitivity * Time.deltaTime;

        Quaternion rotation = Quaternion.Euler(_xRotation, _yRotation, 0f);
        Vector3 targetPosition = playerTransform.position + rotation * offset;

        _cameraTransform.position = Vector3.Lerp(_cameraTransform.position, targetPosition, followSpeed * Time.deltaTime);
        _cameraTransform.LookAt(playerTransform.position);
    }


    public void FollowPlayer(Transform playerTransform, Transform _cameraTransform)
    {
        Vector3 targetPosition = playerTransform.position + offset;
        _cameraTransform.position = Vector3.Lerp(_cameraTransform.position, targetPosition, followSpeed * Time.deltaTime);

    }
}