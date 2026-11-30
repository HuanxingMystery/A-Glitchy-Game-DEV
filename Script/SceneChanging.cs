using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Net.NetworkInformation;
using Unity.VisualScripting;

public class SceneChanging : MonoBehaviour
{
    public Image blackScreen;
    public Transform playerTransform; // 在面板里把玩家拖进来
    public float fadeSpeed = 2f;
    public float BlackTime = 1f;
    public GameObject winText; // 在面板里把通关文字拖进来

    playerController PC;

    void Start()
    {
        winText.SetActive(false);
        PC =  FindObjectOfType<playerController>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
    // 死亡或通关时调用这个方法
    public void StartTransitionAndReset()
    {
        StartCoroutine(TransitionRoutine());
    }

    public void blackScene()
    {
        StartCoroutine(BlackSceneRoutine());
    }

    IEnumerator BlackSceneRoutine()
    {
        // 1. 画面渐黑（让玩家看不见接下来的瞬移）
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            blackScreen.color = new Color(0, 0, 0, t); // RGB黑，Alpha从0到1
            yield return null;
        }

        t = 0f;
        while (t < BlackTime)
        {
            t += Time.deltaTime;
            yield return null;
        }
    // 画面渐亮（复活）
        // ==========================================
        t = 1f;
        while (t > 0f)
        {
            t -= Time.deltaTime * fadeSpeed;
            blackScreen.color = new Color(0, 0, 0, t); // 保持黑色，Alpha从1回0
            yield return null;
        }
        
        // 确保最后彻底透明
        blackScreen.color = new Color(0, 0, 0, 0); 
        PC.CanMove = true;
                
    }

    IEnumerator TransitionRoutine()
    {
        // 1. 画面渐黑（让玩家看不见接下来的瞬移）
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            blackScreen.color = new Color(0, 0, 0, t); // RGB黑，Alpha从0到1
            yield return null;
        }

        // ==========================================
        // 2. 画面全黑了！开始执行复位操作（老师要的功能全在这里）
        // ==========================================
       
        // A. 复位玩家位置（传回检查点）
               // A. 复位玩家位置（传回检查点）
        if (playerTransform != null && GameManager.Instance != null)
        {
            playerTransform.position = GameManager.Instance.GetCheckpointPos();
            
            Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();
            if (rb != null) 
            {
                rb.velocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Dynamic; // 恢复动态刚体
            }

            // 🌟 极其关键：把玩家死机的大脑重新唤醒！
            playerController pc = playerTransform.GetComponent<playerController>();
            if (pc != null)
            {
                pc.enabled = true; // 恢复玩家脚本
                pc.isDead = false; // 如果 isDead 是 private，请去 PlayerController 里把它改成 public
            }

            Collider2D col = playerTransform.GetComponent<Collider2D>();
            if (col != null) col.enabled = true; // 恢复玩家碰撞
        }

        // ==========================================
    // 画面渐亮（复活）
        // ==========================================
        t = 1f;
        while (t > 0f)
        {
            t -= Time.deltaTime * fadeSpeed;
            blackScreen.color = new Color(0, 0, 0, t); // 保持黑色，Alpha从1回0
            yield return null;
        }
        
        // 确保最后彻底透明
        blackScreen.color = new Color(0, 0, 0, 0); 
        PC.CanMove = true;
        
    }
        // 专门用于通关的平滑黑屏方法
    public void TriggerWinScreen()
    {
        StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        // 1. 让黑屏慢慢浮现
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            blackScreen.color = new Color(0, 0, 0, t);
            yield return null;
        }

        // 2. 🌟 屏幕全黑后，显示通关文字！
        if (winText != null)
        {
            winText.SetActive(true); 
        }

        
    }
}