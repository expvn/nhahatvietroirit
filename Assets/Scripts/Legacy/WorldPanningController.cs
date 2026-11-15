namespace RoiRit.Legacy
{
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class WorldPanningController : MonoBehaviour
{
    [Header("Tốc độ trượt khu vực")]
    public float moveSpeed = 15f;

    [Header("Giới hạn phạm vi sân (X và Y)")]
    public Vector2 minBounds = new Vector2(-15f, -10f);
    public Vector2 maxBounds = new Vector2(15f, 10f);

    void Update()
    {
        float h = 0f;
        float v = 0f;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            // Bấm A thì cảnh trôi sang phải, bấm D cảnh trôi sang trái để tạo cảm giác lia góc nhìn
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h += 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h -= 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v -= 1f;
        }
#else
        h = -Input.GetAxisRaw("Horizontal");
        v = -Input.GetAxisRaw("Vertical");
#endif

        Vector3 moveDir = new Vector3(h, v, 0f).normalized;
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // Giới hạn biên để không bị trượt sân ra ngoài màn hình
        float clampedX = Mathf.Clamp(transform.position.x, minBounds.x, maxBounds.x);
        float clampedY = Mathf.Clamp(transform.position.y, minBounds.y, maxBounds.y);
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
}
