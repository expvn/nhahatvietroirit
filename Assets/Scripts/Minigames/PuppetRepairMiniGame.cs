using RoiRit.Managers;
using RoiRit.Core;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PuppetRepairMiniGame : MonoBehaviour
{
    [Header("--- GIAO DIỆN CHÍNH CẦN ẨN ---")]
    public GameObject mainHUD;

    [Header("--- GIAI ĐOẠN 1: KHẮC RỐI ---")]
    public GameObject woodBoard;          // Tấm thớt gỗ phẳng ban đầu
    public GameObject dottedOutline;      // Nét đứt đường viền
    public Button[] carveButtons = new Button[6]; // 6 nút khắc gỗ dọc theo line
    public Color carvedColor = new Color(0.5f, 0.5f, 0.5f, 0.4f);
    public bool hideButtonAfterClick = true;

    [Header("--- GIAI ĐOẠN 2: TÔ MÀU CON RỐI ---")]
    public GameObject rawPuppetImage;     // Hình con rối mộc (gỗ chưa sơn)
    [Tooltip("Ảnh con rối có màu đầy đủ (Image Type = Filled, Fill Method = Vertical, Origin = Top)")]
    public Image coloredPuppetFillImage;  // Hoặc dùng Slider (Direction = Top To Bottom)
    public Slider coloredPuppetSlider;    // Dự phòng nếu dùng Slider
    public Button paintButton;            // Nút "Tô Rối" cuối cùng
    public int totalPaintClicksRequired = 3; // Cần bấm 3 lần để tô xong

    [Header("--- THÔNG BÁO HOÀN THÀNH ---")]
    public int coinReward = 12;
    public float rewardCooldownSeconds = 45f;
    public GameObject victoryUI;          // Bảng hiệu ứng hoàn thành (nếu có)
    public float autoCloseDelay = 2.0f;

    private int carvedCount = 0;
    private int paintCount = 0;
    private bool isCarvePhaseFinished = false;
    private bool isFinished = false;
    private float lastRewardRealtime = -999f;

    void Awake()
    {
        // Gán sự kiện click cho 6 nút khắc
        for (int i = 0; i < carveButtons.Length; i++)
        {
            int index = i;
            if (carveButtons[i] != null)
            {
                carveButtons[i].onClick.AddListener(() => OnCarveButtonClicked(index));
            }
        }

        // Gán sự kiện click cho nút Tô Rối
        if (paintButton != null)
        {
            paintButton.onClick.AddListener(OnPaintButtonClicked);
        }
    }

    void OnEnable()
    {
        if (mainHUD != null) mainHUD.SetActive(false);
        ResetGame();
    }

    void OnDisable()
    {
        if (mainHUD != null) mainHUD.SetActive(true);
    }

    public void ResetGame()
    {
        carvedCount = 0;
        paintCount = 0;
        isCarvePhaseFinished = false;
        isFinished = false;

        // Bật thớt gỗ & nét đứt
        if (woodBoard != null) woodBoard.SetActive(true);
        if (dottedOutline != null) dottedOutline.SetActive(true);

        // Ẩn rối mộc, rối có màu và nút tô
        if (rawPuppetImage != null) rawPuppetImage.SetActive(false);
        if (paintButton != null) paintButton.gameObject.SetActive(false);
        if (victoryUI != null) victoryUI.SetActive(false);

        // Reset thanh màu về 0%
        SetColoredFill(0f);

        // Reset 6 nút khắc
        for (int i = 0; i < carveButtons.Length; i++)
        {
            if (carveButtons[i] != null)
            {
                carveButtons[i].gameObject.SetActive(true);
                carveButtons[i].interactable = true;

                Image btnImg = carveButtons[i].GetComponent<Image>();
                if (btnImg != null) btnImg.color = Color.white;
            }
        }
    }

    void OnCarveButtonClicked(int index)
    {
        if (isCarvePhaseFinished || isFinished) return;

        Button clickedBtn = carveButtons[index];
        if (clickedBtn == null || !clickedBtn.interactable) return;

        clickedBtn.interactable = false;

        if (hideButtonAfterClick)
            clickedBtn.gameObject.SetActive(false);
        else
        {
            Image btnImg = clickedBtn.GetComponent<Image>();
            if (btnImg != null) btnImg.color = carvedColor;
        }

        carvedCount++;

        // Khi bấm đủ 6 nút khắc -> Chuyển sang giai đoạn Tô Màu
        if (carvedCount >= carveButtons.Length)
        {
            StartPaintPhase();
        }
    }

    void StartPaintPhase()
    {
        isCarvePhaseFinished = true;

        // Ẩn thớt gỗ và đường viền
        if (woodBoard != null) woodBoard.SetActive(false);
        if (dottedOutline != null) dottedOutline.SetActive(false);

        // Hiện phôi rối gỗ mộc
        if (rawPuppetImage != null) rawPuppetImage.SetActive(true);

        // Đảm bảo rối màu ở mức 0% và hiển thị
        SetColoredFill(0f);
        if (coloredPuppetFillImage != null) coloredPuppetFillImage.gameObject.SetActive(true);
        if (coloredPuppetSlider != null) coloredPuppetSlider.gameObject.SetActive(true);

        // Bật nút Tô Rối
        if (paintButton != null)
        {
            paintButton.gameObject.SetActive(true);
            paintButton.interactable = true;
        }
    }

    void OnPaintButtonClicked()
    {
        if (!isCarvePhaseFinished || isFinished) return;

        paintCount++;
        float progress = Mathf.Clamp01((float)paintCount / totalPaintClicksRequired);

        // Cập nhật hiện dần con rối màu từ trên xuống dưới
        SetColoredFill(progress);

        // Đã bấm đủ 3 lần -> Tô màu hoàn tất!
        if (paintCount >= totalPaintClicksRequired)
        {
            CompleteRepair();
        }
    }

    void SetColoredFill(float amount)
    {
        if (coloredPuppetFillImage != null)
        {
            coloredPuppetFillImage.fillAmount = amount;
        }

        if (coloredPuppetSlider != null)
        {
            coloredPuppetSlider.value = amount;
        }
    }

    void CompleteRepair()
    {
        isFinished = true;

        if (paintButton != null)
        {
            paintButton.interactable = false;
            paintButton.gameObject.SetActive(false);
        }

        if (victoryUI != null) victoryUI.SetActive(true);

        if (Time.realtimeSinceStartup - lastRewardRealtime >= rewardCooldownSeconds)
        {
            lastRewardRealtime = Time.realtimeSinceStartup;
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(coinReward, "Tu Sửa Rối");
            }
            if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowSuccess($"Hoàn thành Tu Sửa Rối: +{coinReward}đ!");
            }
        }
        else if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowSuccess("Hoàn thành Tu Sửa Rối!");
        }

        // Khôi phục 100% độ bền và hủy debuff
        if (WorkshopManager.Instance != null)
        {
            WorkshopManager.Instance.OnPuppetRepairedSuccess();
        }

        GameEvents.TriggerMiniGameCompleted("PuppetRepair");
        StartCoroutine(AutoCloseRoutine());
    }

    IEnumerator AutoCloseRoutine()
    {
        yield return new WaitForSeconds(autoCloseDelay);
        ClosePopup();
    }

    public void ClosePopup()
    {
        gameObject.SetActive(false);
    }
}