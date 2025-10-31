using UnityEngine;
using UnityEngine.UI;

public class PerfectBounceShooter : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform startPoint;
    public Slider angleSlider;
    public Button shootButton;
    public LineRenderer aimLine;
    public Text angleLabel;
    public Text resultText;  

    private GameObject currentBall;

    void Start()
    {
        angleSlider.minValue = 0f;
        angleSlider.maxValue = 180f;

        shootButton.onClick.AddListener(Shoot);

        aimLine.positionCount = 2;
        aimLine.startWidth = 0.05f;
        aimLine.endWidth = 0.05f;
        aimLine.material = new Material(Shader.Find("Sprites/Default"));
        aimLine.startColor = Color.yellow;
        aimLine.endColor = Color.yellow;

        resultText.text = ""; // 初期化
    }

    void Update()
    {
        float angle = angleSlider.value;
        angleLabel.text = "角度: " + angle.ToString("F0") + "°";

        float rad = angle * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
        aimLine.SetPosition(0, startPoint.position);
        aimLine.SetPosition(1, startPoint.position + dir * 2f);
    }

    void Shoot()
    {
        // 既存ボールを削除
        if (currentBall != null) Destroy(currentBall);

        // 新しいボール生成
        currentBall = Instantiate(ballPrefab, startPoint.position, Quaternion.identity);

        float angle = angleSlider.value;
        float rad = angle * Mathf.Deg2Rad;

        // Ball スクリプトを設定して発射
        var ballScript = currentBall.AddComponent<PerfectBounceBall>();
        ballScript.direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;

        // ゴール結果の表示先を渡す
        ballScript.resultText = resultText;
    }
}
