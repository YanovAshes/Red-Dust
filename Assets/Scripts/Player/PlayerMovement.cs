using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]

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

    [Header("玩家转向所需组件及变量")]
    [SerializeField]
    private Transform model;                // 玩家模型
    [SerializeField]    
    private float rotateSpeed = 360f;       // 转身速度

    // 组件引用
    private CharacterController controller;
    private PlayerInputReader inputReader;
    private Transform cameraTransform;

    // 移动状态
    private float currentSpeed;
    private float verticalVelocity;
    private Vector3 moveDirection;

    private void Awake()
    {
        inputReader = GetComponent<PlayerInputReader>();
        controller = GetComponent<CharacterController>();

        cameraTransform = Camera.main?.transform;
        if (cameraTransform == null)
        {
            Debug.LogError("未找到主摄像机", this);
            enabled = false;
            return;
        }

        if (model == null)
        {
            Debug.LogError("未设置角色模型引用", this);
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector2 input = inputReader.Move;

        // 计算摄像机投影 x z相对于y轴的投影
        Vector3 cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 cameraRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;

        moveDirection = cameraForward * input.y + cameraRight * input.x;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        // 旋转
        Rotate();
        // 加速减速
        UpdateSpeed();
        // 重力
        Gravity();

        Vector3 velocity = moveDirection * currentSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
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

    private void UpdateSpeed()
    {
        if (moveDirection.sqrMagnitude < 0.001f)
        {
            // 让玩家及时停止，动画缓冲，操作感更好
            currentSpeed = 0;
            return;
        }

        float targetSpeed = inputReader.SprintHeld ? sprintSpeed : moveSpeed;
        float rate = targetSpeed > currentSpeed ? acceleration : deceleration;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.deltaTime);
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
