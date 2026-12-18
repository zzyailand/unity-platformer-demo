using UnityEngine;

/// <summary>
/// 终点触发器：玩家到达后由 GameManager 判定是否满足收集目标。
/// </summary>
public class GoalTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance != null) GameManager.Instance.ReachGoal();
    }
}
