using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallBehavior : MonoBehaviour
{
    private Rigidbody2D rb;
    private int bounceCount = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 壁と衝突したら反射
        if (collision.collider.CompareTag("Wall"))
        {
            Vector2 inDir = rb.linearVelocity.normalized;
            Vector2 normal = collision.contacts[0].normal;
            Vector2 reflectDir = Vector2.Reflect(inDir, normal);
            rb.linearVelocity = reflectDir * rb.linearVelocity.magnitude;

            rb.linearVelocity = reflectDir * rb.linearVelocity.magnitude;

            bounceCount++;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            Debug.Log("ゴール！反射回数：{bounceCount}");
            Destroy(gameObject);
        }
    }
}
