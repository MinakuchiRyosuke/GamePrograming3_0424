using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float jumpSpeed;
    [SerializeField] LayerMask groundLayer;

    PlayerInput playerInput;
    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < -1) Kill();


        var move = playerInput.actions["Move"].ReadValue<Vector2>();

        rb.linearVelocityX = move.x * speed;

        if(move.x < 0)  transform.eulerAngles = new Vector2(0, 180);
        if (move.x > 0) transform.eulerAngles = new Vector2(0, 0);

        if (playerInput.actions["Jump"].WasPressedThisFrame() && IsGround()) rb.linearVelocityY = jumpSpeed;

    }

    bool IsGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 2.0f, groundLayer);
        Debug.DrawRay(transform.position, Vector2.down * 2.0f, Color.red);
        bool isGround = hit.collider != null;
        Debug.Log(isGround);

        return isGround;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Enemy"))
        {
            Kill();
        }
    }

    void Kill()
    {
        Destroy(gameObject);
    }
}
