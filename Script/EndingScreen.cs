using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndingScreen : MonoBehaviour
{
    public TMP_Text endingText;
    [TextArea] public string fullText;
    public float typeSpeed = 0.03f;

    public float flickTimeMin = 0.5f;
    public float flickTimeMax = 3.0f;

    void Start()
    {
        endingText.text = fullText;
        endingText.maxVisibleCharacters = 0;
        StartCoroutine(TypeText());
        StartCoroutine(GlitchFlicker());   // ✅ 启动闪烁协程
    }

    IEnumerator TypeText()
    {
        int visible = 0;
        while (visible < fullText.Length)
        {
            visible++;
            endingText.maxVisibleCharacters = visible;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    // ✅ 随机闪烁：打字完成后才开始闪
    IEnumerator GlitchFlicker()
    {
        // 等打字完成
        while (endingText.maxVisibleCharacters < fullText.Length)
            yield return null;

        // 无限闪烁
        while (true)
        {
            // 随机间隔 0.5~3 秒
            float wait = Random.Range(flickTimeMin, flickTimeMax);
            yield return new WaitForSeconds(wait);

            // 闪一下：隐藏 → 等 0.05 秒 → 恢复
            endingText.enabled = false;
            yield return new WaitForSeconds(0.05f);
            endingText.enabled = true;
        }
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            if (endingText.maxVisibleCharacters < fullText.Length)
            {
                StopCoroutine("TypeText");   // 只停打字，不停闪烁
                endingText.maxVisibleCharacters = fullText.Length;
            }
            else
            {
                StopAllCoroutines();   // 回标题前清理
                SceneManager.LoadScene("StartingScene");
            }
        }
    }
}