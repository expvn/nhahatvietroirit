namespace RoiRit.Legacy
{
using System.Collections;
using UnityEngine;

public class AudienceAgent : MonoBehaviour
{
    [Header("Cấu hình di chuyển")]
    public float moveSpeed = 2.5f;
    public float minWaitTime = 2f;
    public float maxWaitTime = 5f;

    private Vector2 minArea;
    private Vector2 maxArea;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private SpriteRenderer spriteRenderer;

    public void InitArea(Vector2 minZone, Vector2 maxZone)
    {
        minArea = minZone;
        maxArea = maxZone;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        StartCoroutine(RoutineWander());
    }

    private IEnumerator RoutineWander()
    {
        while (true)
        {
            // Chọn một vị trí ngẫu nhiên trong vùng đứng xem
            float randomX = Random.Range(minArea.x, maxArea.x);
            float randomY = Random.Range(minArea.y, maxArea.y);
            targetPosition = new Vector3(randomX, randomY, transform.position.z);
            isMoving = true;

            // Di chuyển đến điểm ngắm
            while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

                // Lật mặt nhân vật theo hướng đi (trái/phải)
                if (spriteRenderer != null)
                {
                    if (targetPosition.x < transform.position.x)
                        spriteRenderer.flipX = true;
                    else if (targetPosition.x > transform.position.x)
                        spriteRenderer.flipX = false;
                }

                yield return null;
            }

            isMoving = false;

            // Đứng lại xem múa rối trong một khoảng thời gian
            float watchTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(watchTime);
        }
    }
}
}
