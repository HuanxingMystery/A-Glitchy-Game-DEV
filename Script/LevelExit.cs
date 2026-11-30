using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public string nextSceneName;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FadeManager.Instance.LoadSceneWithFade(nextSceneName);
        }
    }
}