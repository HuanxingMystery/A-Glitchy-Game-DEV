using UnityEngine;

public class FlagCheckpoint : MonoBehaviour
{
    [Header("旗帜视觉部分（如果是子物体，拖进来）")]
    public Transform flagVisual; 
    
    [Header("升旗参数")]
    public float raiseSpeed = 3f;
    public float maxHeight = 3f;

    private bool isTriggered = false;
    private Vector3 targetVisualPos;

    void Start()
    {
        if (flagVisual != null)
        {
            // 记录旗帜本来应该在的最高位置
            targetVisualPos = flagVisual.localPosition + Vector3.up * maxHeight;
        }
    }

    void Update()
    {
        // 如果被触发了，让旗帜平滑升上去
        if (isTriggered && flagVisual != null)
        {
            flagVisual.localPosition = Vector3.MoveTowards(
                flagVisual.localPosition, 
                targetVisualPos, 
                raiseSpeed * Time.deltaTime
            );
        }
    }

    // 玩家碰到旗帜触发
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;

            // 1. 呼叫 GameManager 保存玩家当前的坐标作为存档点
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SaveCheckpoint(other.transform.position);
            }

            // 2. 顺便播放个音效或者通关UI（如果你有的话）
            Debug.Log("存档点已触发！玩家位置已保存。");
        }
    }
}