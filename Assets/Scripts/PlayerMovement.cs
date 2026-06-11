using UnityEngine;

public class PlayerM : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 7f;
    public float pushForce = 10f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;

    public float bounceForce = 10f;
    public float bounceUpForce = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Move();
        CheckGround();
        Jump();
    }

    void Move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Player direction movement
        Vector3 moveDir = transform.forward * v + transform.right * h;

        Vector3 move = moveDir * speed;
        Vector3 velocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        rb.linearVelocity = velocity;
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") ||
            collision.gameObject.CompareTag("Pendulum"))
        {
            Rigidbody rb = GetComponent<Rigidbody>();

            // direction away from obstacle
            Vector3 dir = (transform.position - collision.transform.position).normalized;

            // add upward force for bounce feel
            dir.y = 0.6f;

            // reset current velocity (important for clean bounce)
            //rb.linearVelocity = Vector3.zero;

            // apply bounce
            //rb.AddForce(dir * bounceForce + Vector3.up * bounceUpForce, ForceMode.Impulse);
        }
    }

  
}