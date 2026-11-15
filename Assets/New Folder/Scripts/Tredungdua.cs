using UnityEngine;

public class TreeSway : MonoBehaviour
{
    [Header("Cài đặt rung rinh")]
    [Tooltip("Góc lắc lư tối đa (độ)")]
    public float swayAngle = 3.5f; 

    [Tooltip("Tốc độ đung đưa nhanh hay chậm")]
    public float swaySpeed = 2.0f; 

    // Biến tạo độ lệch ngẫu nhiên để các cây không lắc đồng loạt như robot
    private float timeOffset;
    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.localRotation;
        // Mỗi bụi tre sẽ có nhịp lắc hơi lệch nhau một chút cho tự nhiên
        timeOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        // Tính toán góc nghiêng nhịp nhàng theo thời gian
        float angle = Mathf.Sin((Time.time + timeOffset) * swaySpeed) * swayAngle;
        
        // Quay quanh trục Z (trong không gian 2D)
        transform.localRotation = initialRotation * Quaternion.Euler(0, 0, angle);
    }
}