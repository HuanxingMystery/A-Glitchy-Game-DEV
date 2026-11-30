using System.Collections;
using UnityEngine;
using TMPro;

public class ShardUI : MonoBehaviour
{
    public static ShardUI Instance;   // 简单单例，开局自取

    public CanvasGroup panel;         // 日志面板的 CanvasGroup
    public TMP_Text logText;          // 文本框
    public float displayTime = 5f;    // 自动消失时间

    void Awake()
    {
        Instance = this;
        panel.alpha = 0f;
        panel.interactable = false;
        panel.blocksRaycasts = false;
    }

    // ShardPickup 捡到碎片时调这个
    public static void ShowLog(string text)
    {
        if (Instance == null) return;
        Instance.StopAllCoroutines();
        Instance.StartCoroutine(Instance.ShowRoutine(text));
    }

    IEnumerator ShowRoutine(string text)
    {
        logText.text = text;
        // 淡入
        while (panel.alpha < 1f)
        {
            panel.alpha += Time.unscaledDeltaTime * 4f;
            yield return null;
        }
        // 停留
        yield return new WaitForSecondsRealtime(displayTime);
        // 淡出
        while (panel.alpha > 0f)
        {
            panel.alpha -= Time.unscaledDeltaTime * 4f;
            yield return null;
        }
        panel.alpha = 0f;
    }
}