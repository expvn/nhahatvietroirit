namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;

public class StallAndPuppetManager : MonoBehaviour
{
    public static StallAndPuppetManager Instance;

    [Header("--- 1. CẤU HÌNH TÒ HE ---")]
    public Slider toHeSlider;              // Thanh "Tiến độ bán hàng" (Min: 0, Max: 1)
    public Button toHeButton;              // Nút "Làm Tò He"
    public GameObject toHePopup;           // Panel Popup Mini-game Tò He
    public float toHeBaseDrainRate = 0.02f;// Tốc độ bán cơ bản mỗi giây
    public float toHeDrainPerAudience = 0.008f; // Càng đông khách càng bán nhanh
    [Range(0f, 1f)] public float currentToHeStock = 0f; // 0 = hết hàng, 1 = đầy hàng

    [Header("--- 2. CẤU HÌNH CON RỐI ---")]
    public Slider puppetDurabilitySlider;  // Thanh "Độ bền con rối" (Min: 0, Max: 1)
    public Button repairPuppetButton;      // Nút "Sửa Con Rối"
    public GameObject repairPuppetPopup;   // Panel Popup Mini-game Sửa Rối (nếu có)
    public float puppetWearRate = 0.015f;  // Tốc độ mòn rối mỗi giây khi đang diễn
    [Range(0f, 1f)] public float currentPuppetDurability = 1f; // 1 = nguyên vẹn, 0 = hỏng hoàn toàn
    public bool isPuppetBroken = false;    // Đang bị hỏng 100%?

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (toHeButton != null) toHeButton.onClick.AddListener(OpenToHeMiniGame);
        if (repairPuppetButton != null) repairPuppetButton.onClick.AddListener(OpenRepairMiniGame);

        UpdateUI();
    }

    void Update()
    {
        // 1. Logic bán Tò He (Giảm dần theo số lượng khách đang xem trong rạp)
        if (currentToHeStock > 0f)
        {
            int audienceCount = ShowManager.Instance != null ? ShowManager.Instance.GetInsideAudienceCount() : 0;
            float drainSpeed = toHeBaseDrainRate + (audienceCount * toHeDrainPerAudience);
            currentToHeStock -= drainSpeed * Time.deltaTime;

            if (currentToHeStock <= 0f)
            {
                currentToHeStock = 0f;
                if (InGameNotification.Instance != null)
                    InGameNotification.Instance.ShowWarning("Tò he đã bán hết! Hãy làm thêm để tiếp tục bán.");
            }
        }

        // 2. Logic hao mòn con rối (Chỉ mòn khi rạp đang bật và có rối đang diễn)
        bool isShowing = ShowManager.Instance != null && ShowManager.Instance.isGameStarted;
        bool hasPuppets = PuppetStageManager.Instance != null && PuppetStageManager.Instance.activePuppets.Count > 0;

        if (isShowing && hasPuppets && !isPuppetBroken)
        {
            currentPuppetDurability -= puppetWearRate * Time.deltaTime;

            if (currentPuppetDurability <= 0f)
            {
                currentPuppetDurability = 0f;
                OnPuppetBroken();
            }
        }

        UpdateUI();
    }

    void OnPuppetBroken()
    {
        isPuppetBroken = true;
        if (PuppetStageManager.Instance != null)
        {
            PuppetStageManager.Instance.RecalculateAllBuffs();
        }

        if (InGameNotification.Instance != null)
            InGameNotification.Instance.ShowError("Con rối đã hỏng hoàn toàn! Giảm 50% tiền và tạm dừng diễn.");
    }

    public void OnToHeCraftedSuccess()
    {
        currentToHeStock = 1f; // Nạp đầy hàng
        UpdateUI();
    }

    public void OnPuppetRepairedSuccess()
    {
        currentPuppetDurability = 1f; // Hồi phục 100% độ bền
        isPuppetBroken = false;
        if (PuppetStageManager.Instance != null)
        {
            PuppetStageManager.Instance.RecalculateAllBuffs();
        }
        UpdateUI();

        if (InGameNotification.Instance != null)
            InGameNotification.Instance.ShowSuccess("Đã sửa chữa con rối hoàn tất! Buổi diễn tiếp tục bình thường.");
    }

    void UpdateUI()
    {
        // Cập nhật Slider
        if (toHeSlider != null) toHeSlider.value = currentToHeStock;
        if (puppetDurabilitySlider != null) puppetDurabilitySlider.value = currentPuppetDurability;

        // Bật/tắt nút tương tác:
        // Hết tò he (stock = 0) mới cho bấm nút "Làm Tò He"
        if (toHeButton != null) toHeButton.interactable = (currentToHeStock <= 0.05f);

        // Hỏng rối mới cần bấm nút "Sửa Con Rối" (hoặc độ bền dưới 30%)
        if (repairPuppetButton != null) repairPuppetButton.interactable = (currentPuppetDurability < 0.5f);
    }

    public void OpenToHeMiniGame()
    {
        if (toHePopup != null) toHePopup.SetActive(true);
    }

    public void OpenRepairMiniGame()
    {
        if (repairPuppetPopup != null)
        {
            repairPuppetPopup.SetActive(true);
        }
        else
        {
            // Dự phòng nếu chưa làm popup sửa rối: bấm vào sẽ tự sửa và trừ chút phí
            OnPuppetRepairedSuccess();
        }
    }
}
}
