namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class SlideUpOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("--- HÌNH ẢNH HOẶC KHUNG CẦN TRƯỢT ---")]
    [Tooltip("Kéo RectTransform của hình ảnh muốn trượt lên vào đây")]
    public RectTransform targetImageRect;

    [Header("--- THÔNG SỐ VỊ TRÍ (ANCHORED POSITION Y) ---")]
    [Tooltip("Vị trí Y ẩn bên dưới ban đầu")]
    public float hiddenPosY = -200f;

    [Tooltip("Vị trí Y khi trượt lên")]
    public float shownPosY = 50f;

    [Header("--- TỐC ĐỘ TRƯỢT ---")]
    [Tooltip("Thời gian trượt hoàn thành (giây)")]
    public float slideDuration = 0.25f;

    private Coroutine slideCoroutine;

    void Start()
    {
        if (targetImageRect != null)
        {
            // Đặt vị trí ban đầu ở trạng thái ẩn
            Vector2 pos = targetImageRect.anchoredPosition;
            pos.y = hiddenPosY;
            targetImageRect.anchoredPosition = pos;
        }
    }

    // Khi đưa chuột vào nút Play
    public void OnPointerEnter(PointerEventData eventData)
    {
        StartSlide(shownPosY);
    }

    // Khi rê chuột ra khỏi nút Play
    public void OnPointerExit(PointerEventData eventData)
    {
        StartSlide(hiddenPosY);
    }

    void StartSlide(float targetY)
    {
        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideRoutine(targetY));
    }

    IEnumerator SlideRoutine(float targetY)
    {
        if (targetImageRect == null) yield break;

        Vector2 startPos = targetImageRect.anchoredPosition;
        Vector2 endPos = new Vector2(startPos.x, targetY);
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime; // Dùng unscaledDeltaTime để vẫn trượt mượt kể cả khi timeScale = 0
            float t = Mathf.Clamp01(elapsed / slideDuration);

            // Hàm làm mượt chuyển động (SmoothStep / Ease Out)
            t = Mathf.SmoothStep(0f, 1f, t);

            targetImageRect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }

        targetImageRect.anchoredPosition = endPos;
    }
}
}
