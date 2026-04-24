using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float jumpSpeed;
    [SerializeField] LayerMask groundLayer;

    Rigidbody2D rb;

    private Vector3 direction;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (transform.position.y < -1) Kill();

        if (direction.x < 0) transform.eulerAngles = new Vector2(0, 180);
        if (direction.x > 0) transform.eulerAngles = new Vector2(0, 0);
    }
    void FixedUpdate()
    {
        if (target == null) return;

        direction = (target.position - transform.position);
        direction = direction.normalized;

        rb.AddForce(direction * speed);

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        if(IsWall())
        {
            rb.linearVelocityY = jumpSpeed;
        }
    }

    bool IsWall()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, 2.0f, groundLayer);
        Debug.DrawRay(transform.position, Vector2.down * 2.0f, Color.red);
        bool isWall = hit.collider != null;
        Debug.Log(isWall);

        return isWall;
    }

    void Kill()
    {
        Destroy(gameObject);
    }
}
