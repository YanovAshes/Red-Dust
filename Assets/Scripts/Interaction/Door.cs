using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour, IInteractable
{
    [Header("门的配置")]
    [SerializeField]
    private float openAngle = 90f;
    [SerializeField, Min(0.01f)]
    private float rotationDuration = 1f;
    [SerializeField]
    private AnimationCurve rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    private enum DoorState
    {
        Closed,
        Opening,
        Open,
        Closing
    }

    private DoorState currentState;

    private void Awake()
    {
        currentState = DoorState.Closed;
        closedRotation = transform.localRotation;
    }

    public void Interact(InteractionContext context)
    {
        switch (currentState)
        {
            case DoorState.Closed:
                Open(context.InteractorPosition);
                break;

            case DoorState.Open:
                Close();
                break;
        }
    }

    private void Open(Vector3 interactorPosition)
    {
        // 将交互者的位置转换为门的局部坐标
        Vector3 playerLocalPos =
            transform.InverseTransformPoint(interactorPosition);

        // 判断开门方向
        float angle = playerLocalPos.x > 0f
            ? -openAngle
            : openAngle;

        // 计算目标旋转
        openedRotation = closedRotation *
            Quaternion.Euler(0f, angle, 0f);

        currentState = DoorState.Opening;

        StartCoroutine(
            RotateDoor(openedRotation, DoorState.Open)
        );
    }

    private void Close()
    {
        currentState = DoorState.Closing;

        StartCoroutine(
            RotateDoor(closedRotation, DoorState.Closed)
        );
    }

    private IEnumerator RotateDoor(Quaternion targetRotation, DoorState targetState)
    {
        Quaternion startRotation = transform.localRotation;

        float elapsedTime = 0f;

        while (elapsedTime < rotationDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / rotationDuration);

            float curveValue = rotationCurve.Evaluate(t);

            transform.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                curveValue
            );

            yield return null;
        }

        transform.localRotation = targetRotation;
        currentState = targetState;
    }


}
