using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackScenePure : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = new Vector4(0, 0, 0, 0);  // 隐藏触发器
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 调 FadeManager 做黑屏闪烁效果
            FadeManager.Instance.StartCoroutine(FlashBlack());
        }
    }

    IEnumerator FlashBlack()
    {
        // 黑屏淡入（0.2秒）
        float t = 0f;
        while (t < 0.2f)
        {
            t += Time.unscaledDeltaTime;
            FadeManager.Instance.blackScreen.alpha = Mathf.Clamp01(t / 0.2f);
            yield return null;
        }
        FadeManager.Instance.blackScreen.alpha = 1f;

        // 保持黑屏 0.5 秒（玩家掉落中）
        yield return new WaitForSeconds(0.5f);

        // 黑屏淡出（0.2秒）
        t = 0.2f;
        while (t > 0f)
        {
            t -= Time.unscaledDeltaTime;
            FadeManager.Instance.blackScreen.alpha = Mathf.Clamp01(t / 0.2f);
            yield return null;
        }
        FadeManager.Instance.blackScreen.alpha = 0f;
    }
}