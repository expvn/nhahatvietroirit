using UnityEngine;

public class NutNhay : MonoBehaviour
{
    [Header("Cài đặt nhấp nhô")]
    public float doCaoNhay = 15f;    // Độ cao nút nảy lên xuống
    public float tocDoNhay = 3f;     // Tốc độ nhấp nhô

    private Vector3 viTriBanDau;

    void Start()
    {
        viTriBanDau = transform.localPosition;
    }

    void Update()
    {
        // Dùng unscaledTime để nút vẫn nảy bình thường kể cả khi Time.timeScale = 0
        float bienDo = Mathf.Sin(Time.unscaledTime * tocDoNhay) * doCaoNhay;
        transform.localPosition = viTriBanDau + new Vector3(0f, bienDo, 0f);
    }
}