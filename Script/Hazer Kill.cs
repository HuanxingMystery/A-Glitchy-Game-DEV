using UnityEngine;

public class Lava : MonoBehaviour
{
    private GameObject Lightwall;

    void Start()
    {
        Lightwall = GameObject.FindGameObjectWithTag("LightWall");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Lightwall != null)
            {
                Lightwall.GetComponent<LightWall>().ReStart();
            }
            playerController pc = collision.GetComponent<playerController>();
            if (pc != null)
            {
                // 1. 立即定住玩家（锁物理+输入）
                pc.CanMove = false;
                pc.isDead = true;
                Rigidbody2D rb = pc.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.velocity = Vector2.zero;
                    rb.bodyType = RigidbodyType2D.Kinematic;
                }

                // 2. 播死亡动画
                pc.GetComponent<Animator>().Play("DyingAnimation", 0, 0f);

                // 3. 调 FadeManager 黑屏+复活
                FadeManager.Instance.PlayerDieAndRespawn(pc);
            }
        }
    }
}