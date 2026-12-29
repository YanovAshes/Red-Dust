using UnityEngine;
using Unity.Cinemachine;

public class PlayerMovement : MonoBehaviour
{
    [Header("玩家速度相关")]
    [SerializeField] 
    private float moveSpeed = 3.0f;         // 行走速度
    [SerializeField] 
    private float sprintSpeed = 6.0f;       // 冲刺速度
    [SerializeField] 
    private float gravity = -10f;           // 重力
    [SerializeField]
    private float acceleration = 5;        // 加速度
    [SerializeField]    
    private float deceleration = 10f;       // 减速度
    public float currentSpeed;

    [Header("玩家转向所需组件及变量")]
    [SerializeField]
    private CinemachineOrbitalFollow orbitalFollow;
    [SerializeField] 
    private Transform model;
    [SerializeField]
    private float sensitivity = 0.1f;
    [SerializeField]
    private float rotateSpeed = 360f;

    // 在Awake阶段初始化的变量
    private CharacterController controller;
    private PlayerInputReader inputReader;
    private Transform cameraTransform;

    // 用于运算的局部变量
    private Vector2 input;
    private Vector2 look;
    public float verticalVelocity;
    private float yaw;
    private float pitch;
    private Vector3 moveDirection;

    private void Awake()
    {
        inputReader = this.GetComponent<PlayerInputReader>();
        controller = this.GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main?.transform;
        }

        if (cameraTransform == null)
        {
            Debug.LogError("未找到主摄像机", this);
            enabled = false;
        }
    }

    private void Update()
    {
        Move();
        Look();
    }

    private void Move()
    {
        input = inputReader.Move;

        Vector3 cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 cameraRight =Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        moveDirection = cameraForward * input.y + cameraRight * input.x;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        Rotate();
        UpdateSpeed();
        Gravity();

        Vector3 velocity = moveDirection * currentSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    private void UpdateSpeed()
    {
        if (moveDirection.sqrMagnitude < 0.001f)
        {
            currentSpeed = 0;
            return;
        }

        float targetSpeed= inputReader.SprintHeld ? sprintSpeed : moveSpeed;
        float rate = targetSpeed > currentSpeed ? acceleration : deceleration;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.deltaTime);
    }

    private void Rotate()
    {
        if (moveDirection.sqrMagnitude < 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        model.rotation = Quaternion.RotateTowards(
             model.rotation,
             targetRotation,
             rotateSpeed * Time.deltaTime
            );

    }

    private void Look()
    {
        look = inputReader.Look;

        orbitalFollow.HorizontalAxis.Value = 
            orbitalFollow.HorizontalAxis.ClampValue(orbitalFollow.HorizontalAxis.Value + look.x * sensitivity);

        orbitalFollow.VerticalAxis.Value =
            orbitalFollow.VerticalAxis.ClampValue(orbitalFollow.VerticalAxis.Value - look.y * sensitivity);
    }

    private void Gravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }
}
