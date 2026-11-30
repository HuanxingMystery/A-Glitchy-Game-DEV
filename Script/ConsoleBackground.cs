using UnityEngine;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class ConsoleBackground : MonoBehaviour
{
    public TMP_Text targetText;      // TMP 文本
    public RectTransform background; // 背景 Image 的 RectTransform
    public Vector2 padding = new Vector2(20, 10); // 内边距

    void LateUpdate()
    {
        if (targetText == null || background == null) return;

        // 获取文本的渲染边界
        Vector2 textSize = targetText.GetRenderedValues(false);
        
        // 设置背景大小 = 文本大小 + 内边距
        background.sizeDelta = textSize + padding;
        
        // 背景位置 = 文本位置（居中）
        background.position = targetText.rectTransform.position;
    }
}