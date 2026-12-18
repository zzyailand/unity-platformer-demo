using UnityEngine;

/// <summary>
/// 检查点：触发后更新重生位置。
/// 挂在检查点物体上（Collider2D 勾选 Is Trigger）。
/// </summary>
public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance != null) GameManager.Instance.SetCheckpoint(transform);
    }
}
