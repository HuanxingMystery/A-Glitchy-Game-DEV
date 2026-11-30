using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LightWall : MonoBehaviour
{
    [Header("LightWall speed") ]
    public float MovingSpeed = 4.0f;
    
    public bool chasing = false;

    private playerController pc;
    private Vector3 OriginPosition;
    void OnTriggerEnter2D(Collider2D collision)   // ✅ 不是 OnCollisionEnter2D
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("player touch light wall");
            pc = collision.GetComponent<playerController>();
            if (pc != null)
            {
                StartCoroutine(LightWallReStart());
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        OriginPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(chasing) startMoving();
    }

    public IEnumerator LightWallReStart()
    {
        // 0.25 秒倒带回起点
        Vector3 from = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.25f;
            transform.position = Vector3.Lerp(from, OriginPosition, t);
            yield return null;
        }
        transform.position = OriginPosition;  
        if (pc != null) pc._on_Player_Touch_Enemy();
        chasing = false;
    }

    void startMoving()
    {
        if (chasing)
        transform.position += Vector3.right * MovingSpeed * Time.deltaTime;
    }

    public void ReStart()
    {
         StartCoroutine(LightWallReStart());
    }
}
