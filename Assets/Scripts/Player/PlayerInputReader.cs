using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;

    private InputActionMap player;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction sprintAction;

    public Vector2 Move => moveAction.ReadValue<Vector2>();
    public Vector2 Look => lookAction.ReadValue<Vector2>();
    public bool SprintHeld => sprintAction.IsPressed();

    private void Awake()
    {
        player = inputActions.FindActionMap("Player", true);
        moveAction = player.FindAction("Move", true);
        lookAction = player.FindAction("Look", true);
        sprintAction = player.FindAction("Sprint", true);
    }

    private void OnEnable()
    {
        player.Enable();
    }

    private void OnDisable()
    {
        player.Disable();
    }
}
