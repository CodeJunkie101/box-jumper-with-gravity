using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;
    private Rigidbody2D rb;
    private int direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = transform.position.x < 0 ? 1 : -1;
        speed += Random.Range(-0.5f, 1.5f);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * speed, 0);
    }

}
