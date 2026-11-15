namespace RoiRit.Legacy
{
using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    private TextMeshProUGUI textMesh;
    private float speed = 50f;          // Tốc độ di chuyển (pixel/giây)
    private float duration = 1.2f;      // Thời gian tồn tại (giây)
    private float timer = 0f;
    private Vector3 moveDirection = Vector3.up; // Mặc định bay lên
    private Color originalColor;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    /// <summary>
    /// Khởi tạo nội dung, màu sắc và hướng bay của chữ
    /// </summary>
    public void Setup(string text, Color color, Vector3 direction, float customSpeed = 50f, float customDuration = 1.2f)
    {
        if (textMesh == null) textMesh = GetComponent<TextMeshProUGUI>();
        
        textMesh.text = text;
        textMesh.color = color;
        originalColor = color;
        moveDirection = direction.normalized;
        speed = customSpeed;
        duration = customDuration;
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Di chuyển chữ theo hướng đã định
        transform.position += moveDirection * speed * Time.deltaTime;

        // Hiệu ứng mờ dần (Fade Out)
        if (textMesh != null)
        {
            float alpha = Mathf.Lerp(1f, 0f, timer / duration);
            textMesh.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
        }

        // Tự hủy khi hết thời gian
        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
}
