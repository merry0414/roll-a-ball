using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 5f;               // 追逐速度
    public float stoppingDistance = 1f;    // 距离玩家多近时停止移动（防止抖动）
    private Transform player;
    private Rigidbody rb;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError("未找到 Player 物体，请确保玩家有 'Player' 标签");

        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        // 冻结旋转，防止滚动
        rb.freezeRotation = true;
        // 可选：降低摩擦力（增加材质）
        Debug.Log("找到玩家：" + (player != null));
    }

    void FixedUpdate()
    {
        if (player == null) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive())
            return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > stoppingDistance)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            Vector3 force = direction * speed;
            rb.AddForce(force);
        }
        else
        {
            rb.velocity = Vector3.zero;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.FailGame();
        }
    }
}
