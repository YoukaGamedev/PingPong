using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Ball Speed")]
    public float initialSpeed = 7f;
    public float speedIncrement = 0.3f;
    public float maxSpeed = 15f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip paddleHitSFX;
    public AudioClip wallHitSFX;

    private Rigidbody2D rb;
    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Invoke(nameof(LaunchBall), 1f);
    }

    void LaunchBall()
    {
        currentSpeed = initialSpeed;

        float angle = Random.Range(-30f, 30f);
        int dir = Random.value > 0.5f ? 1 : -1;

        Vector2 direction = new Vector2(
            dir * Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ).normalized;

        rb.linearVelocity = direction * currentSpeed;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // =========================
        // HIT PADDLE / PLAYER / BOT
        // =========================
        if (col.gameObject.CompareTag("Paddle"))
        {
            // Mainkan suara paddle
            audioSource.PlayOneShot(paddleHitSFX);

            // Tambah kecepatan
            currentSpeed = Mathf.Min(currentSpeed + speedIncrement, maxSpeed);

            Vector2 vel = rb.linearVelocity.normalized * currentSpeed;

            // Variasi arah berdasarkan posisi tumbukan
            float hitFactor =
                (transform.position.y - col.transform.position.y)
                / col.transform.localScale.y;

            vel.y = hitFactor * currentSpeed * 0.7f;

            rb.linearVelocity = vel.normalized * currentSpeed;
        }
        else
        {
            // =========================
            // HIT WALL / OBJEK LAIN
            // =========================
            audioSource.PlayOneShot(wallHitSFX);
        }
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;

        Invoke(nameof(LaunchBall), 1.5f);
    }
}