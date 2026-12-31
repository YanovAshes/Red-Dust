using UnityEngine;

public readonly struct InteractionContext
{
    /// <summary>
    /// 交互发起者
    /// </summary>
    public Transform Interactor { get; }

    /// <summary>
    /// 发起交互时的位置
    /// </summary>
    public Vector3 InteractorPosition { get; }

    /// <summary>
    /// 射线命中的世界坐标
    /// </summary>
    public Vector3 HitPoint { get; }

    public InteractionContext(
        Transform interactor,
        Vector3 hitPoint)
    {
        Interactor = interactor;
        InteractorPosition = interactor.position;
        HitPoint = hitPoint;
    }
}