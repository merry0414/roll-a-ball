using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float horizontal;
    private float vertical;
    public int speed = 5;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameActive())
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive())
            return;

        Vector3 force = new Vector3(horizontal, 0, vertical) * speed;
        rb.AddForce(force);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("iscollected"))
        {
            Destroy(other.gameObject);
            GameManager.Instance.CollectPickup();
        }
    }
}