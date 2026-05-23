using UnityEngine;

public class BotController : MonoBehaviour
{
    public float speed = 5f;          // Kecepatan bot (turunkan = lebih mudah)
    public float boundaryY = 3.8f;
    public float reactionOffset = 0.5f; // Ketidaksempurnaan bot

    private Rigidbody2D rb;
    private Transform ball;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ball = GameObject.FindGameObjectWithTag("Ball").transform;
    }

    void Update()
    {
        if (ball == null) return;

        // Bot hanya bergerak jika bola mengarah ke sisinya
        float targetY = ball.position.y + reactionOffset;
        float direction = 0;

        if (Mathf.Abs(targetY - transform.position.y) > 0.1f)
        {
            direction = targetY > transform.position.y ? 1 : -1;
        }

        rb.linearVelocity = new Vector2(0, direction * speed);

        // Batasi posisi
        float clampedY = Mathf.Clamp(transform.position.y, -boundaryY, boundaryY);
        transform.position = new Vector2(transform.position.x, clampedY);
    }
}