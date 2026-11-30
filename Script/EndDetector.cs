using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndDetector : MonoBehaviour
{

        [Header("旗帜视觉部分（如果是子物体，拖进来）")]
    public Transform flagVisual; 
    
    [Header("升旗参数")]
    public float raiseSpeed = 3f;
    public float maxHeight = 3f;

    private bool isTriggered = false;
    private Vector3 targetVisualPos;
    private bool hasWon = false;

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


    // 🌟 核心修复：大写 O，加上了防止重复触发的锁
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasWon)
        {
            hasWon = true;
            Debug.Log("End of the level reached!");

            // 1. 锁住玩家移动
            playerController pc = other.GetComponent<playerController>();
            if (pc != null) pc.enabled = false;
            
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;

            // 🌟 2. 调用平滑黑屏（而不是瞬间黑屏）
            SceneChanging fade = FindObjectOfType<SceneChanging>();
            if (fade != null)
            {
                fade.TriggerWinScreen();
            }
        }
    }
}