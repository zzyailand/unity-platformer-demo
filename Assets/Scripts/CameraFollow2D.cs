using UnityEngine;

/// <summary>
/// 2D 相机平滑跟随玩家。挂在主相机上，target 拖入玩家物体。
/// </summary>
public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector2 offset = new Vector2(0f, 1f);
    public float smoothSpeed = 5f;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 targetPos = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
}
