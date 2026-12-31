using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;

    private InputActionMap player;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction sprintAction;
    private InputAction interactAction;

    public Vector2 Move => moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
    public Vector2 Look => lookAction?.ReadValue<Vector2>() ?? Vector2.zero;
    public bool SprintHeld => sprintAction?.IsPressed() ?? false;
    public bool InteractPressed => interactAction?.WasPressedThisFrame() ?? false;

    private void Awake()
    {
        if (inputActions == null)
        {
            Debug.LogError("未设置输入资源", this);
            enabled = false;
            return;
        }

        player = inputActions.FindActionMap("Player");
        moveAction = player?.FindAction("Move");
        lookAction = player?.FindAction("Look");
        sprintAction = player?.FindAction("Sprint");
        interactAction = player?.FindAction("Interact");

        if (moveAction == null ||
            lookAction == null ||
            sprintAction == null ||
            interactAction == null)
        {
            Debug.LogError("请检查输入资源中的 Player 动作表和 Move、Look、Sprint 动作", this);
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        player?.Enable();
    }

    private void OnDisable()
    {
        player?.Disable();
    }
}
