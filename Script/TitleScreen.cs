using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text pressKeyText;
    [TextArea] public string fullTitle = "A GLITCHY GAME";
    public float typeSpeed = 0.08f;

    private bool canStart = false;

    void Start()
    {
        titleText.text = fullTitle;
        titleText.maxVisibleCharacters = 0;
        pressKeyText.gameObject.SetActive(false);
        StartCoroutine(TypeTitle());
    }

    IEnumerator TypeTitle()
    {
        int visible = 0;
        while (visible < fullTitle.Length)
        {
            visible++;
            titleText.maxVisibleCharacters = visible;
            yield return new WaitForSeconds(typeSpeed);
        }
        pressKeyText.gameObject.SetActive(true);
        canStart = true;
        StartCoroutine(GlitchFlicker());
    }

    IEnumerator GlitchFlicker()
    {
        while (true)
        {
            float wait = Random.Range(0.5f, 3f);
            yield return new WaitForSeconds(wait);
            titleText.enabled = false;
            yield return new WaitForSeconds(0.05f);
            titleText.enabled = true;
        }
    }

    void Update()
    {
        if (Input.anyKeyDown && canStart)
        {
            StopAllCoroutines();
            // ✅ 走 FadeManager 黑屏转场
            FadeManager.Instance.LoadSceneWithFade("Level1");
        }
    }
}