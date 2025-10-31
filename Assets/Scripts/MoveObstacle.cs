using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveObstacle : MonoBehaviour
{
    [Header("�ړ����x�ݒ�")]
    public float speed = 2f; // �ړ��X�s�[�h
    public Vector2 moveDir = Vector2.right; // �����̈ړ�����

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // ��]�h�~
        rb.linearVelocity = moveDir.normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // �ǃ^�O�ɓ��������甽�Ε����֔��]
        if (collision.collider.CompareTag("Wall"))
        {
            // �i�s�����𔽓]
            moveDir = -moveDir;
            rb.linearVelocity = moveDir.normalized * speed;
        }
    }
}
