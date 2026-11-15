namespace RoiRit.Legacy
{
using UnityEngine;
using System.Collections;

public class AudienceWander : MonoBehaviour
{
    [Header("Tốc độ di chuyển")]
    public float moveSpeed = 1.5f;

    [Header("Thời gian đứng yên nghỉ chân (giây)")]
    public float minWaitTime = 2f;
    public float maxWaitTime = 5f;

    [Header("Cài đặt Hướng Mặt")]
    [Tooltip("Tích chọn nếu nhân vật gốc nhìn sang phải. Bỏ tích nếu nhân vật gốc nhìn sang trái.")]
    public bool isFacingRight = true;

    [Header("Khu vực giới hạn (Kéo Camera_Bounds vào đây)")]
    public BoxCollider2D walkAreaCollider;
    public float padding = 0.5f;
    public float fixedZ = -1f;

    private Vector3 targetPos;
    private Vector3 initialScale;
    private float minX, maxX, minY, maxY;

    void Start()
    {
        initialScale = transform.localScale;
        // Phòng hờ nếu scale X ban đầu bằng 0
        if (initialScale.x == 0) initialScale = new Vector3(1.6f, 2.25f, 1f);

        transform.position = new Vector3(transform.position.x, transform.position.y, fixedZ);
        CalculateBounds();
        StartCoroutine(WanderRoutine());
    }

    void CalculateBounds()
    {
        if (walkAreaCollider != null)
        {
            Bounds b = walkAreaCollider.bounds;
            minX = b.min.x + padding;
            maxX = b.max.x - padding;
            minY = b.min.y + padding;
            maxY = b.max.y - padding;
        }
        else
        {
            minX = transform.position.x - 3f; maxX = transform.position.x + 3f;
            minY = transform.position.y - 2f; maxY = transform.position.y + 2f;
        }
    }

    IEnumerator WanderRoutine()
    {
        while (true)
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            targetPos = new Vector3(randomX, randomY, fixedZ);

            bool wantMoveRight = targetPos.x > transform.position.x;
            ApplyFacing(wantMoveRight);

            while (Vector3.Distance(new Vector2(transform.position.x, transform.position.y), new Vector2(targetPos.x, targetPos.y)) > 0.05f)
            {
                Vector3 nextPos = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                nextPos.z = fixedZ;
                transform.position = nextPos;
                yield return null;
            }

            transform.position = new Vector3(targetPos.x, targetPos.y, fixedZ);

            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(waitTime);
        }
    }

    void ApplyFacing(bool wantMoveRight)
    {
        float absX = Mathf.Abs(initialScale.x);

        if (isFacingRight)
        {
            if (wantMoveRight)
                transform.localScale = new Vector3(absX, initialScale.y, initialScale.z);
            else
                transform.localScale = new Vector3(-absX, initialScale.y, initialScale.z);
        }
        else
        {
            if (wantMoveRight)
                transform.localScale = new Vector3(-absX, initialScale.y, initialScale.z);
            else
                transform.localScale = new Vector3(absX, initialScale.y, initialScale.z);
        }
    }
}
}
