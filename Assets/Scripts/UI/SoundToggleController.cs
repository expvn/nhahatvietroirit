using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SoundToggleController : MonoBehaviour
{
    // Sự kiện tĩnh để mọi nút âm thanh trong toàn bộ game tự động đồng bộ theo nhau
    public static event Action<bool> OnSoundStateChanged;

    [Header("UI Của Nút")]
    public Button btnSound;              // Nút bấm
    public Image borderImage;            // Viền nút
    public TextMeshProUGUI statusText;   // Chữ "Bật" / "Tắt"

    [Header("Màu sắc viền")]
    public Color onBorderColor = new Color(0.745098f, 0.117647f, 0.176471f);  // #BE1E2D
    public Color offBorderColor = new Color(0.45f, 0.08f, 0.12f);             // Đỏ sẫm khi tắt

    [Header("Màu chữ")]
    public Color textColor = Color.white; // Màu chữ trắng

    private static bool isSoundOn = true;
    private static bool isInitialized = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        OnSoundStateChanged = null;
        isSoundOn = true;
        isInitialized = false;
    }

    void Awake()
    {
        // Tự động tìm Button nếu chưa kéo vào Inspector
        if (btnSound == null)
        {
            btnSound = GetComponent<Button>();
        }

        // Đọc dữ liệu đã lưu một lần đầu duy nhất khi mở game
        if (!isInitialized)
        {
            isSoundOn = PlayerPrefs.GetInt("SoundState", 1) == 1;
            ApplySoundState(isSoundOn);
            isInitialized = true;
        }
    }

    void OnEnable()
    {
        // Đăng ký nhận thông báo khi có bất kỳ nút âm thanh nào được bấm
        OnSoundStateChanged += HandleSoundStateChanged;

        // Đảm bảo nút được gán sự kiện click
        if (btnSound != null)
        {
            btnSound.onClick.RemoveListener(OnToggleClicked);
            btnSound.onClick.AddListener(OnToggleClicked);
        }

        // Cập nhật ngay giao diện đúng với trạng thái âm thanh hiện tại
        UpdateUI(isSoundOn);
    }

    void OnDisable()
    {
        // Hủy đăng ký khi đối tượng bị ẩn/tắt
        OnSoundStateChanged -= HandleSoundStateChanged;

        if (btnSound != null)
        {
            btnSound.onClick.RemoveListener(OnToggleClicked);
        }
    }

    public void OnToggleClicked()
    {
        isSoundOn = !isSoundOn;

        // Lưu trạng thái vào máy
        PlayerPrefs.SetInt("SoundState", isSoundOn ? 1 : 0);
        PlayerPrefs.Save();

        // Áp dụng âm thanh toàn cục
        ApplySoundState(isSoundOn);

        // Gửi thông báo cho TOÀN BỘ các nút âm thanh đang tồn tại cập nhật giao diện
        OnSoundStateChanged?.Invoke(isSoundOn);
    }

    /// <summary>
    /// Áp dụng ngắt/bật âm thanh chuẩn xác trên Unity
    /// </summary>
    private static void ApplySoundState(bool state)
    {
        AudioListener.volume = state ? 1f : 0f;
        AudioListener.pause = !state; // Đảm bảo dừng hoàn toàn âm thanh khi Tắt
    }

    private void HandleSoundStateChanged(bool state)
    {
        UpdateUI(state);
    }

    private void UpdateUI(bool state)
    {
        if (borderImage != null)
        {
            borderImage.color = state ? onBorderColor : offBorderColor;
        }

        if (statusText != null)
        {
            statusText.text = state ? "Bật" : "Tắt";
            statusText.color = textColor;
        }
    }
}