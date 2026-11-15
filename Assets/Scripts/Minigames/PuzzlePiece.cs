using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class PuzzlePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Cấu hình Ghép")]
    public RectTransform targetSlot;      // Vị trí đích cần lắp vào
    public float snapDistance = 60f;      // Khoảng cách hút (pixel UI)

    [HideInInspector]
    public bool isSnapped = false;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Vector2 originalAnchoredPosition;
    private ToHeMiniGame gameManager;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();
        gameManager = Object.FindFirstObjectByType<ToHeMiniGame>();

        // Lưu lại vị trí ban đầu trong khay ngay khi khởi tạo
        originalAnchoredPosition = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isSnapped) return;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0.75f;
            canvasGroup.blocksRaycasts = false;
        }

        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isSnapped) return;

        if (canvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isSnapped) return;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        if (targetSlot != null && Vector2.Distance(rectTransform.position, targetSlot.position) <= snapDistance)
        {
            rectTransform.position = targetSlot.position;
            isSnapped = true;

            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = false;
            }

            if (gameManager != null)
            {
                gameManager.OnPieceSnapped();
            }
        }
        else
        {
            StartCoroutine(ReturnToOriginRoutine());
        }
    }

    private System.Collections.IEnumerator ReturnToOriginRoutine()
    {
        float elapsed = 0f;
        float duration = 0.2f;
        Vector2 startPos = rectTransform.anchoredPosition;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, originalAnchoredPosition, elapsed / duration);
            yield return null;
        }

        rectTransform.anchoredPosition = originalAnchoredPosition;
    }

    /// <summary>
    /// HÀM RESET MẢNH GHÉP VỀ VỊ TRÍ BAN ĐẦU TRONG KHAY
    /// </summary>
    public void ResetPiece()
    {
        StopAllCoroutines();
        isSnapped = false;
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalAnchoredPosition;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }
    }
}