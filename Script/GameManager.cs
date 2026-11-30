using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private Vector3 currentCheckpointPos;
    private int currentScore = 0;

    // ===== 数据碎片 =====
    private const int TOTAL_SHARDS = 1;   // Jam 版只有 1 个碎片（以后加碎片改这个数字）

    void Awake()
    {
        // 单例防护
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // ✅ 监听场景加载事件
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        // 清理监听，防止内存泄漏
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // ✅ 每次场景加载后自动执行
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 延迟一帧等玩家生成
        Invoke(nameof(InitCheckpoint), 0.1f);
    }

    void InitCheckpoint()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            SaveCheckpoint(player.transform.position);
            Debug.Log($"[GameManager] 新场景检查点：{player.transform.position}");
        }
        else
        {
            Debug.LogWarning("[GameManager] 场景加载后找不到玩家！");
        }
    }

    // ===== 检查点系统 =====
    public void SaveCheckpoint(Vector3 playerPos)
    {
        currentCheckpointPos = playerPos;
    }

    public Vector3 GetCheckpointPos()
    {
        return currentCheckpointPos;
    }

    // ===== 数据碎片系统 =====
    public void CollectShard(int id)
    {
        PlayerPrefs.SetInt("shard_" + id, 1);
        PlayerPrefs.Save();
        Debug.Log($"[GameManager] 获得数据碎片 {id}（{GetShardCount()}/{TOTAL_SHARDS}）");
    }

    public bool HasShard(int id)
    {
        return PlayerPrefs.GetInt("shard_" + id, 0) == 1;
    }

    public int GetShardCount()
    {
        int count = 0;
        for (int i = 1; i <= TOTAL_SHARDS; i++)
            count += PlayerPrefs.GetInt("shard_" + i, 0);
        return count;
    }

    public int GetTotalShards()
    {
        return TOTAL_SHARDS;
    }

    // 测试用：清空碎片存档（编辑器右键组件标题可用）
    [ContextMenu("清空碎片存档")]
    public void ClearShards()
    {
        for (int i = 1; i <= TOTAL_SHARDS; i++)
            PlayerPrefs.DeleteKey("shard_" + i);
        Debug.Log("[GameManager] 碎片存档已清空");
    }
}