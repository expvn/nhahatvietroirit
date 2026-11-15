using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class MiniGameTrigger : MonoBehaviour
{
    [Header("Tên Mini Game")]
    public string miniGameName = "Tò He Mini Game";

    [Header("Hiệu ứng khi di chuột qua (Tùy chọn)")]
    public SpriteRenderer visualRenderer;
    public Color hoverColor = new Color(1f, 1f, 0.8f, 1f);
    private Color originalColor = Color.white;

    [Header("Sự kiện mở Mini Game")]
    public UnityEvent onInteract;

    void Awake()
    {
        if (visualRenderer == null)
        {
            visualRenderer = GetComponent<SpriteRenderer>();
        }

        if (visualRenderer != null)
        {
            originalColor = visualRenderer.color;
        }
    }

    // Xử lý khi click chuột / chạm vào gian hàng
    void OnMouseDown()
    {
        // Tránh click xuyên qua UI (nếu người chơi bấm trúng nút menu hay HUD)
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        TriggerMiniGame();
    }

    void OnMouseEnter()
    {
        if (visualRenderer != null)
        {
            visualRenderer.color = hoverColor;
        }
    }

    void OnMouseExit()
    {
        if (visualRenderer != null)
        {
            visualRenderer.color = originalColor;
        }
    }

    public void TriggerMiniGame()
    {
        Debug.Log("Mở mini game: " + miniGameName);
        onInteract?.Invoke();
    }
}