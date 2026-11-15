namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraPanningController : MonoBehaviour
{
    [Header("Tốc độ lia Camera")]
    public float moveSpeed = 15f;

    [Header("Vùng giới hạn (Kéo sàn nhà hoặc BoxCollider2D vào đây)")]
    public BoxCollider2D boundsBox;

    private Camera cam;
    private float minX, maxX, minY, maxY;

    void Start()
    {
        cam = GetComponent<Camera>();
        UpdateBounds();
    }

    /// <summary>
    /// Tính toán ranh giới camera dựa theo kích thước của BoxCollider2D và tầm nhìn Camera
    /// </summary>
    public void UpdateBounds()
    {
        if (boundsBox == null) return;
        if (cam == null) cam = GetComponent<Camera>();

        // Tính nửa chiều cao và nửa chiều rộng tầm nhìn Camera
        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        Bounds b = boundsBox.bounds;

        // Nếu sàn to hơn tầm nhìn camera thì giới hạn
        if (b.size.x > camHalfWidth * 2)
        {
            minX = b.min.x + camHalfWidth;
            maxX = b.max.x - camHalfWidth;
        }
        else
        {
            minX = maxX = b.center.x; // Nếu sàn nhỏ hơn camera thì khóa ở giữa
        }

        if (b.size.y > camHalfHeight * 2)
        {
            minY = b.min.y + camHalfHeight;
            maxY = b.max.y - camHalfHeight;
        }
        else
        {
            minY = maxY = b.center.y;
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float h = 0f;
        float v = 0f;

        // Nhận phím W, A, S, D hoặc 4 phím mũi tên
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;

        if (h != 0f || v != 0f)
        {
            Vector3 moveDir = new Vector3(h, v, 0f).normalized;
            Vector3 targetPos = transform.position + moveDir * moveSpeed * Time.deltaTime;

            // Nếu có gắn vùng giới hạn thì kẹp chặt trong biên
            if (boundsBox != null)
            {
                targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
                targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);
            }

            transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);
        }
    }
}
}
