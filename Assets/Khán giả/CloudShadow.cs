using UnityEngine;

public class CloudShadow : MonoBehaviour
{
    private float moveSpeed;
    private Vector2 moveDirection = Vector2.right;
    private float boundaryLimit;
    private bool isVerticalMovement = false;

    public void Initialize(float speed, Vector2 direction, float limit, bool isVertical)
    {
        this.moveSpeed = speed;
        this.moveDirection = direction.normalized;
        this.boundaryLimit = limit;
        this.isVerticalMovement = isVertical;
    }

    void Update()
    {
        // Di chuyển đám mây theo hướng gió
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);

        // Kiểm tra điều kiện tự hủy khi vượt ra khỏi mép khu vực
        if (isVerticalMovement)
        {
            // Bay từ Dưới lên Trên (Y dương)
            if (moveDirection.y > 0 && transform.position.y > boundaryLimit)
            {
                Destroy(gameObject);
            }
            // Bay từ Trên xuống Dưới (Y âm)
            else if (moveDirection.y < 0 && transform.position.y < boundaryLimit)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            // Bay từ Trái sang Phải (X dương)
            if (moveDirection.x > 0 && transform.position.x > boundaryLimit)
            {
                Destroy(gameObject);
            }
            // Bay từ Phải sang Trái (X âm)
            else if (moveDirection.x < 0 && transform.position.x < boundaryLimit)
            {
                Destroy(gameObject);
            }
        }
    }
}