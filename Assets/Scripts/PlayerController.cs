using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float boundaryY = 3.8f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float input = Input.GetAxisRaw("Vertical"); // W/S atau Arrow Up/Down
        rb.linearVelocity = new Vector2(0, input * speed);

        // Batasi posisi agar tidak keluar arena
        float clampedY = Mathf.Clamp(transform.position.y, -boundaryY, boundaryY);
        transform.position = new Vector2(transform.position.x, clampedY);
    }
}