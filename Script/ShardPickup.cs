using UnityEngine;

public class ShardPickup : MonoBehaviour
{
    public int shardId = 1;
    [TextArea] public string logText;
    public AudioClip collectSound;   // ✅ 收集音效

    private bool collected = false;

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasShard(shardId))
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;

        // ✅ 播放收集音效
        if (collectSound != null)
        {
            AudioSource audioSource = other.GetComponent<AudioSource>();
            if (audioSource != null)
                audioSource.PlayOneShot(collectSound);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CollectShard(shardId);
        }

        ShardUI.ShowLog(logText);

        Destroy(gameObject);
    }
}