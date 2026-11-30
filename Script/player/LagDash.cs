using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LagDash : MonoBehaviour
{
    public AudioClip dashSound;   // ✅ Dash 音效
    private AudioSource audioSource;   // ✅ 音频播放器

    [Header("Dash 距离（两段式：保底快闪 + 弹簧尾巴）")]
    public float dashMinDist = 1.2f;
    public float dashBaseDist = 4f;
    public float dashMaxDist = 7.5f;
    [Range(0.05f, 0.5f)] public float fastZone = 0.3f;
    [Range(1f, 3f)] public float easeOutPower = 2f;

    [Header("Lag Dash Settings")]
    public float dashDuration = 0.5f;

    [Header("扫掠截断（实心墙才挡冲刺）")]
    public LayerMask solidWallLayer;

    [Header("Preview Settings")]
    public bool isPreviewing = true;
    private Transform ghostPreview;
    SpriteRenderer ghostSprite;
    private bool isHoldingLag = false;

    public static event System.Action<bool> OnLagStateChanged;

    private bool CanDetecteInput = true;
    private float HorizontalInput;
    private int FinalDerection;
    private Vector3 priviewTargetPos;
    private float currentT;
    private float currentDist;

    playerController pc;
    Rigidbody2D CB2D;
    BoxCollider2D Box2D;

    public enum Lagstate
    {
        Normal,
        Lagging,
        Dashing
    }

    private Lagstate Currentstate = Lagstate.Normal;

    void Start()
    {
        // ✅ 获取或添加 AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) 
            audioSource = gameObject.AddComponent<AudioSource>();

        ghostPreview = GameObject.FindGameObjectWithTag("Ghost").transform;
        pc = GetComponent<playerController>();
        CB2D = GetComponent<Rigidbody2D>();
        Box2D = GetComponent<BoxCollider2D>();

        if (ghostPreview != null)
        {
            ghostSprite = ghostPreview.GetComponent<SpriteRenderer>();
        }
        Color temperColor = ghostSprite.color;
        temperColor.a = 0.5f;
        ghostSprite.color = temperColor;

        ghostPreview.transform.position = transform.position;
        ghostPreview.gameObject.SetActive(false);
    }

    void Update()
    {
        HorizontalInput = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.LeftShift) && Currentstate == Lagstate.Normal)
        {
            onLagButtonPressed();
        }
    }

    void onLagButtonPressed()
    {
        if (Currentstate == Lagstate.Normal)
        {
            StartCoroutine(CoroutineStartLag());
        }
    }

    float CalculateLagDash(float t)
    {
        if (t < fastZone)
        {
            return Mathf.Lerp(dashMinDist, dashBaseDist, t / fastZone);
        }
        float u = (t - fastZone) / (1f - fastZone);
        float eased = 1f - Mathf.Pow(1f - u, easeOutPower);
        return Mathf.Lerp(dashBaseDist, dashMaxDist, eased);
    }

    IEnumerator CoroutineStartLag()
    {
        Currentstate = Lagstate.Lagging;
        OnLagStateChanged?.Invoke(true);

        FinalDerection = 0;
        float holdtime = 0f;
        float CurrentTime = 0f;
        float displayDist = 0f;

        while (CurrentTime < dashDuration)
        {
            CurrentTime += Time.unscaledDeltaTime;
            holdtime += Time.unscaledDeltaTime;

            if (HorizontalInput > 0f) FinalDerection = 1;
            else if (HorizontalInput < 0f) FinalDerection = -1;

            if (FinalDerection != 0)
            {
                isHoldingLag = true;

                currentT = Mathf.Clamp01(holdtime / dashDuration);
                currentDist = CalculateLagDash(currentT);

                RaycastHit2D hit = Physics2D.BoxCast(
                    CB2D.position, Box2D.bounds.size, 0f,
                    new Vector2(FinalDerection, 0f), currentDist, solidWallLayer);

                displayDist = currentDist;
                if (hit.collider != null)
                    displayDist = Mathf.Max(hit.distance - 0.05f, 0f);

                priviewTargetPos = transform.position + new Vector3(FinalDerection * displayDist, 0, 0);

                if (!ghostPreview.gameObject.activeSelf)
                {
                    ghostPreview.gameObject.SetActive(true);
                    ghostPreview.position = transform.position;
                }
                ghostPreview.position = Vector3.Lerp(
                    ghostPreview.position, priviewTargetPos,
                    Time.unscaledDeltaTime * 20f);
            }

            if (Input.GetKeyUp(KeyCode.LeftShift))
                break;

            yield return null;
        }

        playerController pc = GetComponent<playerController>();
        if (pc != null)
        {
            pc.ExecuteTeleport(FinalDerection, displayDist);
            
            // ✅ 播放 Dash 音效
            if (dashSound != null && audioSource != null)
                audioSource.PlayOneShot(dashSound);
        }

        Currentstate = Lagstate.Normal;
        OnLagStateChanged?.Invoke(false);
        ghostPreview.gameObject.SetActive(false);
    }
}