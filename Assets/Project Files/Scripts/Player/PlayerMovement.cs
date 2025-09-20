using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    #region Variables
    [Header("Movement Settings")]
    private float moveSpeed = 5f;

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    #endregion
    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        HandleMovement();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = transform.forward * vertical;
        Vector3 right = transform.right * horizontal;

        Vector3 desiredMove = (forward + right).normalized * moveSpeed;

        moveDirection.x = desiredMove.x;
        moveDirection.z = desiredMove.z;
    }

    private void ApplyMovement()
    {
        controller.Move(moveDirection * Time.deltaTime);
    }
}