using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;
    public CanvasGroup blackScreen;
    public float fadeSpeed = 2f;
    public GameObject winText;
    
    public AudioClip deathSound;   // ✅ 死亡音效

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (winText != null) winText.SetActive(false);
        if (blackScreen != null) blackScreen.alpha = 0f;
    }

    public void LoadSceneWithFade(string sceneName)
    {
        StartCoroutine(FadeAndLoadScene(sceneName));
    }

    IEnumerator FadeAndLoadScene(string sceneName)
    {
        yield return FadeOut(0.5f);
        SceneManager.LoadScene(sceneName);
        yield return null;
        yield return FadeIn(0.5f);
    }

    public void PlayerDieAndRespawn(playerController pc)
    {
        StartCoroutine(DieRoutine(pc));
    }

    IEnumerator DieRoutine(playerController pc)
    {
        // ✅ 播放死亡音效
        if (deathSound != null && pc != null)
        {
            AudioSource audioSource = pc.GetComponent<AudioSource>();
            if (audioSource != null)
                audioSource.PlayOneShot(deathSound);
        }
        
        yield return new WaitForSeconds(0.5f);
        yield return FadeOut(0.3f);

        if (pc != null && GameManager.Instance != null)
        {
            Transform pt = pc.transform;
            pt.position = GameManager.Instance.GetCheckpointPos();

            Rigidbody2D rb = pt.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Dynamic;
            }

            pc.enabled = true;
            pc.isDead = false;
            pc.CanMove = true;

            Collider2D col = pt.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;

            pc.GetComponent<Animator>().Play("playerIdle Animation", 0, 0f);
        }

        yield return FadeIn(0.3f);
    }

    public void TriggerWinScreen()
    {
        StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        yield return FadeOut(1f);
        if (winText != null) winText.SetActive(true);
    }

    IEnumerator FadeOut(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            blackScreen.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        blackScreen.alpha = 1f;
    }

    IEnumerator FadeIn(float duration)
    {
        float t = duration;
        while (t > 0f)
        {
            t -= Time.unscaledDeltaTime;
            blackScreen.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        blackScreen.alpha = 0f;
    }
}