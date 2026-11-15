namespace RoiRit.Legacy
{
using UnityEngine;
using System.Collections;

public class TicketPopEffect : MonoBehaviour
{
    [Header("Cấu hình nảy")]
    public float popHeight = 0.8f;      // Độ cao nảy lên
    public float duration = 0.6f;       // Thời gian bay và mờ dần
    public Vector3 popScale = new Vector3(1.2f, 1.2f, 1f);

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void TriggerPop(Vector3 spawnPos)
    {
        transform.position = spawnPos + new Vector3(0, 0.2f, -0.5f);
        StartCoroutine(PopRoutine());
    }

    IEnumerator PopRoutine()
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + Vector3.up * popHeight;

        Vector3 startScale = Vector3.zero;
        transform.localScale = startScale;

        Color originalColor = sr != null ? sr.color : Color.white;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Di chuyển lên trên theo đường cong nhẹ
            transform.position = Vector3.Lerp(startPos, targetPos, Mathf.Sin(t * Mathf.PI * 0.5f));

            // Hiệu ứng scale nở ra rồi co lại nhẹ
            if (t < 0.3f)
                transform.localScale = Vector3.Lerp(startScale, popScale, t / 0.3f);
            else
                transform.localScale = Vector3.Lerp(popScale, popScale * 0.8f, (t - 0.3f) / 0.7f);

            // Mờ dần về cuối (Fade out)
            if (sr != null && t > 0.5f)
            {
                float alpha = Mathf.Lerp(1f, 0f, (t - 0.5f) / 0.5f);
                sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
}
