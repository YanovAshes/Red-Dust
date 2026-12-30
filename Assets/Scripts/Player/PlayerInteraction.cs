using UnityEngine;

// 本项目的 CinemachineBrain 在 LateUpdate（顺序 100）更新主相机。
// 在它之后发射射线，让快速转动镜头时的命中点也跟随这一帧画面。
[DefaultExecutionOrder(200)]
public class PlayerInteraction : MonoBehaviour
{
    [Header("交互检测")]
    [SerializeField, Min(0f)] private float detectionDistance = 10f;
    [SerializeField] private LayerMask detectionMask;

    private Camera mainCamera;
    private Collider lastHitCollider;
    private IInteractable currentTarget;

    // 接口引用本身无法识别 Unity 已销毁的组件。
    private bool HasActiveTarget =>
        currentTarget is Behaviour target && target != null && target.isActiveAndEnabled;

    private void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("未找到主摄像机", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        DetectTarget();
    }

    private void OnDisable()
    {
        SetTarget(null);
    }

    private void DetectTarget()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, detectionDistance, detectionMask);
        SetTarget(hasHit ? hit.collider : null);

#if UNITY_EDITOR
        rayEnd = hasHit ? hit.point : ray.GetPoint(detectionDistance);
        Debug.DrawLine(ray.origin, rayEnd, RayColor);
#endif
    }

    private void SetTarget(Collider hitCollider)
    {
        if (hitCollider == null)
        {
            lastHitCollider = null;
            currentTarget = null;
            return;
        }

        if (lastHitCollider == hitCollider)
            return;

        // Door 的碰撞体和交互脚本在同一个物体上。查找失败时 out 会清空旧目标。
        lastHitCollider = hitCollider;
        hitCollider.TryGetComponent(out currentTarget);

#if UNITY_EDITOR
        string state = HasActiveTarget ? "可交互" : "不可交互";
        Debug.Log($"{state}：{hitCollider.name}", hitCollider);
#endif
    }

#if UNITY_EDITOR
    [SerializeField] private bool showGameRay = true;
    private Vector3 rayEnd;

    private Color RayColor
    {
        get
        {
            if (lastHitCollider == null)
                return Color.red;

            return HasActiveTarget ? Color.green : Color.yellow;
        }
    }

    private void OnGUI()
    {
        if (!showGameRay || Event.current.type != EventType.Repaint || mainCamera == null)
            return;

        // 从相机看，真实射线会缩成一个点。只将辅助线的起点移到角色胸前。
        Vector3 chest = mainCamera.WorldToScreenPoint(transform.position + Vector3.up * 1.2f);
        Vector3 target = mainCamera.WorldToScreenPoint(rayEnd);
        if (target.z <= 0f)
            return;

        // 屏幕坐标从左下角开始，GUI 坐标从左上角开始。
        Vector2 start = new Vector2(chest.x, Screen.height - chest.y);
        Vector2 end = new Vector2(target.x, Screen.height - target.y);
        if (chest.z < mainCamera.nearClipPlane || (end - start).sqrMagnitude < 24f * 24f)
            start = end + new Vector2(-48f, 48f);

        Vector2 delta = end - start;
        Matrix4x4 oldMatrix = GUI.matrix;
        Color oldColor = GUI.color;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, start);
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(start.x, start.y - 2f, delta.magnitude, 4f), Texture2D.whiteTexture);
        GUI.color = RayColor;
        GUI.DrawTexture(new Rect(start.x, start.y - 1f, delta.magnitude, 2f), Texture2D.whiteTexture);
        GUI.matrix = oldMatrix;
        GUI.DrawTexture(new Rect(end.x - 3f, end.y - 3f, 6f, 6f), Texture2D.whiteTexture);
        GUI.color = oldColor;
    }
#endif
}
