using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private Transform _player;

    [Header("Camera settings")]
    [SerializeField] private float _sensitivity = 2f;
    private float xRotation = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * _sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        _player.Rotate(Vector3.up * mouseX);
    }
}