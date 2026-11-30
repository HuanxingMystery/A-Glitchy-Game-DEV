using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform tracingTarget; // 玩家
    
    [Header("死区设置")]
    public Vector2 deadZoneSize = new Vector2(4f, 6f); // 宽4米，高6米（垂直更大）
    
    [Header("跟随参数")]
    public float lerpSpeed = 5f;
    
    // 内部状态
    private Vector3 targetPos; // 相机目标位置（不是玩家位置！）
    private bool isFollowing = false; // 玩家是否在死区外
    
    // 属性简化访问（你之前问的）
    Vector3 PlayerPos => tracingTarget.position;
    Vector3 CamPos => transform.position;

    void Start()
    {
        tracingTarget = GameObject.FindGameObjectWithTag("Player").transform;
    }
    
    void LateUpdate()
    {
        if (tracingTarget == null) return;
        
        // 核心：计算死区边缘位置，而不是玩家中心
        Vector3 edgePos = CalculateEdgePosition(PlayerPos);
        
        // 检查玩家是否出了死区（只有出了才更新 targetPos）
        if (IsOutsideDeadZone(PlayerPos))
        {
            isFollowing = true;
            targetPos = edgePos; // 更新目标为死区边缘
        }
        else
        {
            isFollowing = false;
            // targetPos 保持不变（相机停在当前位置）
        }
        
        // 插值移动（只在 isFollowing 时）
        if (isFollowing)
        {
            transform.position = Vector3.Lerp(CamPos, targetPos, lerpSpeed * Time.deltaTime);
        }
    }
    
    // 计算玩家贴在死区边缘的位置
    Vector3 CalculateEdgePosition(Vector3 playerPos)
    {
        float newX = CamPos.x;
        float newY = CamPos.y;
        
        // 水平：如果玩家超出死区，目标位置 = 玩家位置 - 死区半径
        float deltaX = playerPos.x - CamPos.x;
        if (Mathf.Abs(deltaX) > deadZoneSize.x / 2)
        {
            newX = playerPos.x - Mathf.Sign(deltaX) * (deadZoneSize.x / 2);
        }
        
        // 垂直：同理
        float deltaY = playerPos.y - CamPos.y;
        if (Mathf.Abs(deltaY) > deadZoneSize.y / 2)
        {
            newY = playerPos.y - Mathf.Sign(deltaY) * (deadZoneSize.y / 2);
        }
        
        return new Vector3(newX, newY, CamPos.z);
    }
    
    // 检查玩家是否在死区外
    bool IsOutsideDeadZone(Vector3 playerPos)
    {
        float deltaX = Mathf.Abs(playerPos.x - CamPos.x);
        float deltaY = Mathf.Abs(playerPos.y - CamPos.y);
        
        return deltaX > deadZoneSize.x / 2 || deltaY > deadZoneSize.y / 2;
    }
    
    // 可视化死区（在 Scene 视图显示）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(deadZoneSize.x, deadZoneSize.y, 0));
    }
}