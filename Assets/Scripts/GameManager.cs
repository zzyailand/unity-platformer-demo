using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 关卡全局管理：收集计数、生命、重生点、通关判定与 UI 刷新。
/// 挂在场景中一个空物体（命名 GameManager）上，UI 文本在 Inspector 拖入。
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("关卡参数")]
    public int requiredCollectibles = 5;   // 通关需要收集的数量（0 表示到达终点即通关）
    public int maxHealth = 3;

    [Header("玩家引用")]
    public Transform player;
    public Vector3 spawnPoint;

    [Header("UI 引用")]
    public Text collectText;
    public Text healthText;
    public Text messageText;

    public int Collectibles { get; private set; }
    public int CurrentHealth { get; private set; }

    private Transform currentCheckpoint;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CurrentHealth = maxHealth;
        if (player != null) spawnPoint = player.position;
        RefreshUI();
        if (messageText != null) messageText.text = "";
    }

    public void AddCollectible()
    {
        Collectibles++;
        RefreshUI();
    }

    public void DamagePlayer(int amount)
    {
        CurrentHealth -= amount;
        RefreshUI();

        if (CurrentHealth <= 0)
        {
            CurrentHealth = maxHealth;
        }
        Respawn();
        RefreshUI();
    }

    public void SetCheckpoint(Transform cp)
    {
        currentCheckpoint = cp;
        if (messageText != null) messageText.text = "检查点已记录";
    }

    public void Respawn()
    {
        Vector3 point = currentCheckpoint != null ? currentCheckpoint.position : spawnPoint;
        if (player != null) player.position = point;
    }

    public void ReachGoal()
    {
        bool cleared = requiredCollectibles <= 0 || Collectibles >= requiredCollectibles;
        if (messageText != null)
        {
            messageText.text = cleared
                ? "关卡通关！"
                : $"还需收集 {requiredCollectibles - Collectibles} 个晶体";
        }
    }

    private void RefreshUI()
    {
        if (collectText != null) collectText.text = $"晶体 {Collectibles}/{requiredCollectibles}";
        if (healthText != null) healthText.text = $"生命 {CurrentHealth}/{maxHealth}";
    }
}
