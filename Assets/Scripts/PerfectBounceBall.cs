using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PerfectBounceBall : MonoBehaviour
{
    public Vector2 direction;   // 発射方向
    public Text resultText;     // ← これがないとCS1061が出る！
    private Rigidbody2D rb;
    private int bounceCount = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearDamping = 0f;
        rb.linearVelocity = direction * 8f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wall"))
        {
            Vector2 inDir = rb.linearVelocity.normalized;
            Vector2 normal = collision.contacts[0].normal;
            Vector2 reflectDir = Vector2.Reflect(inDir, normal);
            rb.linearVelocity = reflectDir * rb.linearVelocity.magnitude;
            bounceCount++;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            if (resultText != null)
            {
                resultText.text = $"ゴール！反射回数：{bounceCount}";
            }

            Destroy(gameObject);
        }
    }
}
