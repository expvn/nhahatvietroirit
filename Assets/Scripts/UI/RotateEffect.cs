using UnityEngine;

public class RotateEffect : MonoBehaviour
{
    [Header("Tốc độ xoay (độ/giây)")]
    [Tooltip("Số dương: xoay theo chiều kim đồng hồ. Số âm: ngược chiều kim đồng hồ")]
    public float rotateSpeed = -30f; // -30 xoay êm dịu, không gây chóng mặt

    void Update()
    {
        // Xoay quanh trục Z trong không gian UI
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}