using UnityEngine;

/// <summary>
/// 可收集晶体：触发器，碰到玩家计数并销毁。
/// 挂在收集物精灵上（Collider2D 勾选 Is Trigger）。
/// </summary>
public class Collectible : MonoBehaviour
{
    public int value = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance != null) GameManager.Instance.AddCollectible();
        Destroy(gameObject);
    }
}
