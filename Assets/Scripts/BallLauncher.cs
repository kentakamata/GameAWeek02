using UnityEngine;
using UnityEngine.UI;

public class BallLauncher : MonoBehaviour
{
    [Header("発射設定")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform launchPoint;
    [SerializeField] private float launchSpeed = 8f;

    [Header("UI")]
    [SerializeField] private Slider angleSlider;
    [SerializeField] private Text angleText;  // ← ここがTextMeshPro版との違い！

    [Header("ガイド線")]
    [SerializeField] private LineRenderer lineRenderer;

    private GameObject currentBall;

    void Start()
    {
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // LineRenderer 初期化
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.yellow;
        lineRenderer.endColor = Color.yellow;
    }

    void Update()
    {
        DrawGuideLine();

        // 💡 スライダーの値をTextに反映
        if (angleText != null)
        {
            angleText.text = $"角度：{angleSlider.value:F0}°";
        }
    }

    private void DrawGuideLine()
    {
        float angle = angleSlider.value;
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

        Vector3 startPos = launchPoint.position;
        Vector3 endPos = startPos + (Vector3)(dir * 2f);

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
    }

    public void LaunchBall()
    {
        if (currentBall != null) Destroy(currentBall);

        float angle = angleSlider.value;
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

        currentBall = Instantiate(ballPrefab, launchPoint.position, Quaternion.identity);
        Rigidbody2D rb = currentBall.GetComponent<Rigidbody2D>();
        rb.linearVelocity = dir * launchSpeed;
    }
}
