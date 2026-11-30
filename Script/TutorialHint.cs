using UnityEngine;
using TMPro;

public class TutorialHint : MonoBehaviour
{
    public CanvasGroup hintCanvasGroup;
    public float showDuration = 0f;      // 0=一直显示，>0=几秒后隐藏
    public float fadeSpeed = 3f;
    public bool useConsoleStyle = true;
    public bool showEveryTime = true;    // ✅ true=每次进入都显示，false=只显示一次

    private bool hasShown = false;
    private Coroutine currentFade;

    void Start()
    {
        GetComponent<SpriteRenderer>().color = new Vector4(0,0,0,0);
        hintCanvasGroup.alpha = 0f;
        hintCanvasGroup.gameObject.SetActive(false);
        Debug.Log("TutorialHint Start 执行了");
        hintCanvasGroup.gameObject.SetActive(false);
        Debug.Log("hintText 已隐藏");

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 如果只显示一次且已经显示过，就跳过
            if (!showEveryTime && hasShown) return;

            if (useConsoleStyle)
            {
                FormatConsoleText();
            }

            // 停止之前的淡入/淡出，重新开始
            if (currentFade != null) StopCoroutine(currentFade);

            hintCanvasGroup.gameObject.SetActive(true);
            hasShown = true;
            currentFade = StartCoroutine(FadeIn());

            // 取消之前的自动隐藏
            CancelInvoke(nameof(FadeOutAndHide));

            if (showDuration > 0)
            {
                Invoke(nameof(FadeOutAndHide), showDuration);
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        // 可选：离开触发器就隐藏（如果不想要就删掉这个方法）
        if (collision.CompareTag("Player") && showDuration == 0)
        {
            // 如果 showDuration=0（一直显示），离开时不隐藏
            // 如果想离开就隐藏，取消下面这行的注释：
            // FadeOutAndHide();
        }
    }

    System.Collections.IEnumerator FadeIn()
    {
        while (hintCanvasGroup.alpha < 1f)
        {
            hintCanvasGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        hintCanvasGroup.alpha = 1f;
    }

    void FadeOutAndHide()
    {
        currentFade = StartCoroutine(FadeOut());
    }

    System.Collections.IEnumerator FadeOut()
    {
        while (hintCanvasGroup.alpha > 0f)
        {
            hintCanvasGroup.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
        hintCanvasGroup.alpha = 0f;
        hintCanvasGroup.gameObject.SetActive(false);
    }

    void FormatConsoleText()
    {
        TMP_Text tmp = hintCanvasGroup.GetComponentInChildren<TMP_Text>();
        if (tmp != null && !tmp.text.StartsWith("C:\\>"))
        {
            tmp.text = "C:\\> " + tmp.text + "\n_";
        }
    }
}