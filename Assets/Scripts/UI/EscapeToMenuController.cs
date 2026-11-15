using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeToMenuController : MonoBehaviour
{
    [Header("1. Cụm Màn Hình Bắt Đầu (Start Menu)")]
    public GameObject startScreenPanel;   // Cụm chứa "RẠP HÁT VIỆT", nút Play

    [Header("2. Màn Hình Loading (Nền đỏ Rối Rít)")]
    public GameObject loadingScreenPanel; // Cụm màn hình đỏ loading

    [Header("3. Cụm Màn Hình Chơi Game (Gameplay)")]
    public GameObject gameplayHUD;         // Cụm chứa TopBar, bảng Nâng cấp

    void Update()
    {
        if (Keyboard.current == null) return;

        // Bấm phím ESC trên bàn phím
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ReturnToMainMenu();
        }
    }

    public void ReturnToMainMenu()
    {
        // 1. Tắt màn hình chơi game
        if (gameplayHUD != null)
        {
            gameplayHUD.SetActive(false);
        }

        // 2. Tắt luôn màn hình loading nền đỏ (để không bị che màn hình)
        if (loadingScreenPanel != null)
        {
            loadingScreenPanel.SetActive(false);
        }

        // 3. Bật lại màn hình menu chính Rạp Hát Việt
        if (startScreenPanel != null)
        {
            startScreenPanel.SetActive(true);
        }
    }
}