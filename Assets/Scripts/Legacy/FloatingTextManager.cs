namespace RoiRit.Legacy
{
using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance;

    [Header("--- THAM CHIẾU PREFAB ---")]
    [Tooltip("Kéo Prefab FloatingText đã tạo ở Bước 1 vào đây")]
    public GameObject floatingTextPrefab;

    [Header("--- THAM CHIẾU CANVAS ---")]
    [Tooltip("Kéo Canvas chính (đang chứa UI rạp và TopBar) vào đây")]
    public Transform canvasTransform;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Tạo chữ bay tại một vị trí cụ thể trên UI Canvas
    /// </summary>
    public void SpawnText(string text, Vector2 screenPosition, Color color, Vector3 direction, float speed = 60f, float duration = 1.2f)
    {
        if (floatingTextPrefab == null || canvasTransform == null) return;

        // Tạo chữ bay làm con của Canvas để hiển thị đè lên UI
        GameObject go = Instantiate(floatingTextPrefab, canvasTransform);
        go.transform.position = screenPosition;

        FloatingText fText = go.GetComponent<FloatingText>();
        if (fText != null)
        {
            fText.Setup(text, color, direction, speed, duration);
        }
    }

    /// <summary>
    /// Tạo chữ bay tại vị trí của một GameObject trong thế giới 2D (ví dụ sạp Tò He)
    /// </summary>
    public void SpawnTextFromWorld(string text, Vector3 worldPosition, Color color, Vector3 direction, float speed = 60f, float duration = 1.2f)
    {
        // Chuyển đổi từ tọa độ thế giới 2D sang tọa độ màn hình UI Canvas
        Vector2 screenPoint = Camera.main.WorldToScreenPoint(worldPosition);
        SpawnText(text, screenPoint, color, direction, speed, duration);
    }
}
}
