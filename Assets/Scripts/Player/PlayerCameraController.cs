using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
public class PlayerCameraController : MonoBehaviour
{

    [Header("摄像机控制")]
    [SerializeField]
    private CinemachineOrbitalFollow orbitalFollow;
    [SerializeField]
    private float sensitivity = 0.1f;

    private PlayerInputReader inputReader;
    private Vector2 look;

    private void Awake()
    {
        inputReader = this.GetComponent<PlayerInputReader>();

        if (orbitalFollow == null)
        {
            Debug.LogError("未设置摄像机轨道组件", this);
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        Look();
    }

    private void Look()
    {
        look = inputReader.Look;

        orbitalFollow.HorizontalAxis.Value =
            orbitalFollow.HorizontalAxis.ClampValue(orbitalFollow.HorizontalAxis.Value + look.x * sensitivity);

        orbitalFollow.VerticalAxis.Value =
            orbitalFollow.VerticalAxis.ClampValue(orbitalFollow.VerticalAxis.Value - look.y * sensitivity);
    }
}
