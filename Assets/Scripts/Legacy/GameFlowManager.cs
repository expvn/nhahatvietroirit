namespace RoiRit.Legacy
{
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu dùng Text thường thì đổi sang UnityEngine.UI
using UnityEngine.InputSystem;

public class GameFlowManager : MonoBehaviour
{
    [Header("1. Màn Hình Loading Ban Đầu")]
    public GameObject loadingScreen;
    public Slider loadingSlider;            // Thanh trượt gợn sóng (nếu có)
    public TextMeshProUGUI txtLoadingPercent; // Text "Đang vào rạp... 0%" (hoặc Text thường)
    public float loadDuration = 2.0f;       // Thời gian chạy loading (giây)

    [Header("2. Màn Hình Menu Chính")]
    public GameObject startScreen;          // Panel "RẠP HÁT VIỆT"

    [Header("3. Màn Hình Chơi Game")]
    public GameObject gameplayHUD;          // Panel sân khấu, TopBar, nâng cấp

    void Start()
    {
        // Khi game vừa bật: Bật Loading, tắt 2 màn hình còn lại
        if (loadingScreen != null) loadingScreen.SetActive(true);
        if (startScreen != null) startScreen.SetActive(false);
        if (gameplayHUD != null) gameplayHUD.SetActive(false);

        // Bắt đầu chạy thanh loading
        StartCoroutine(LoadingRoutine());
    }

    void Update()
    {
        // Bắt phím ESC bằng New Input System
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            OnEscapePressed();
        }
    }

    // Tiến trình chạy thanh loading lúc mở game
    private IEnumerator LoadingRoutine()
    {
        float timer = 0f;

        while (timer < loadDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / loadDuration);

            // Cập nhật Slider nếu có
            if (loadingSlider != null) loadingSlider.value = progress;

            // Cập nhật % chữ hiển thị
            if (txtLoadingPercent != null)
            {
                txtLoadingPercent.text = $"Đang vào rạp... {Mathf.RoundToInt(progress * 100)}%";
            }

            yield return null;
        }

        // Chạy đủ 100%: Tắt hẳn Loading, mở Menu chính
        if (loadingScreen != null) loadingScreen.SetActive(false);
        if (startScreen != null) startScreen.SetActive(true);
    }

    // Hàm gọi khi bấm Nút Play ở Menu chính
    public void StartGameFromMenu()
    {
        if (startScreen != null) startScreen.SetActive(false);
        if (gameplayHUD != null) gameplayHUD.SetActive(true);
    }

    // Thoát ra Menu chính khi ấn ESC
    public void OnEscapePressed()
    {
        // Chỉ thoát ra menu khi đang ở trong màn hình chơi game
        if (gameplayHUD != null && gameplayHUD.activeInHierarchy)
        {
            gameplayHUD.SetActive(false);
            if (loadingScreen != null) loadingScreen.SetActive(false); // Đảm bảo luôn tắt loading
            if (startScreen != null) startScreen.SetActive(true);
        }
    }
}
}
