using UnityEngine;

/// <summary>
/// 危险物（尖刺 / 敌人）：碰到玩家扣生命并回到检查点。
/// 挂在危险物上（Collider2D 勾选 Is Trigger）。
/// </summary>
public class Hazard : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance != null) GameManager.Instance.DamagePlayer(damage);
    }
}
