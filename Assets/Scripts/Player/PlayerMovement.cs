using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.0f;
    [SerializeField] private float sprintSpeed = 6.0f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private PlayerInputReader inputReader;
    private float verticalVelocity;

    private void Awake()
    {
        inputReader = this.GetComponent<PlayerInputReader>();
        controller = this.GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector2 input = inputReader.Move;

        Vector3 moveDirection =
            transform.forward * input.y +
            transform.right * input.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        float currentSpeed = inputReader.SprintHeld
            ? sprintSpeed
            : moveSpeed;

        Vector3 velocity = moveDirection * currentSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
