namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;

public class PuppetWorkshopManager : MonoBehaviour
{
    public static PuppetWorkshopManager Instance;

    [Header("--- 1. CẤU HÌNH THỜI GIAN BÁN TÒ HE ---")]
    [Tooltip("Thời gian bán hết tò he cơ bản khi không có khách (300s = 5 phút)")]
    public float baseSellDuration = 300f;

    [Tooltip("Số giây rút ngắn cho mỗi người khách trong rạp (5s/khách)")]
    public float reductionPerAudience = 5f;

    [Tooltip("Thời gian bán nhanh nhất cho phép (60s = 1 phút)")]
    public float minSellDuration = 60f;

    [Header("--- 2. CƠ CHẾ KINH TẾ TÒ HE ---")]
    [Tooltip("Tiền thưởng ngay khi hoàn thành mini-game (20k)")]
    public int craftBonusReward = 20000;

    [Tooltip("Tần suất nhận tiền bán tò he (5 giây / lần)")]
    public float payoutInterval = 5f;

    [Tooltip("Tỷ lệ giá que tò he cơ bản so với vé (30% = 0.3)")]
    public float basePricePercent = 0.30f;

    [Tooltip("Tỷ lệ cộng thêm mỗi 2 khách (5% = 0.05)")]
    public float bonusPercentPer2Audience = 0.05f;

    [Tooltip("Tỷ lệ trần tối đa so với giá vé (67% = 0.67)")]
    public float maxPricePercent = 0.67f;

    [Header("--- 3. UI VÀ THAM CHIẾU TÒ HE ---")]
    public Image toHeFillImage;
    public Slider toHeSlider;
    public Button toHeButton;
    public GameObject toHePopup;

    [Range(0f, 1f)] public float currentToHeStock = 0f; // 1 = Đầy, 0 = Hết hàng

    [Header("--- 4. CẤU HÌNH CON RỐI (CHUẨN 5 PHÚT MỚI HỎNG) ---")]
    public Image puppetDurabilityFillImage;
    public Slider puppetDurabilitySlider;
    public Button repairPuppetButton;
    public GameObject repairPuppetPopup;

    [Tooltip("Thời gian sử dụng tối đa tính bằng giây: 300s = đúng 5 phút")]
    public float totalDurabilitySeconds = 300f;

    [Range(0f, 1f)] public float currentPuppetDurability = 1f;
    public bool isPuppetBroken = false;

    private float payoutTimer = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (toHeButton != null) 
            toHeButton.onClick.AddListener(OpenToHeMiniGame);

        if (repairPuppetButton != null) 
            repairPuppetButton.onClick.AddListener(OpenRepairMiniGame);

        currentPuppetDurability = 1f;
        isPuppetBroken = false;

        UpdateUI();
    }

    void Update()
    {
        // ==========================================
        // 1. TIÊU HAO HÀNG & BÁN TÒ HE LIÊN TỤC
        // ==========================================
        if (currentToHeStock > 0f)
        {
            int audienceCount = ShowManager.Instance != null ? ShowManager.Instance.GetInsideAudienceCount() : 0;

            float totalDuration = baseSellDuration - (audienceCount * reductionPerAudience);
            totalDuration = Mathf.Max(totalDuration, minSellDuration);

            float drainSpeed = 1f / totalDuration;
            currentToHeStock -= drainSpeed * Time.deltaTime;

            payoutTimer += Time.deltaTime;
            if (payoutTimer >= payoutInterval)
            {
                payoutTimer = 0f;
                SellSingleToHe(audienceCount);
            }

            if (currentToHeStock <= 0f)
            {
                currentToHeStock = 0f;
                payoutTimer = 0f;
                if (InGameNotification.Instance != null)
                {
                    InGameNotification.Instance.ShowWarning("Tò he đã bán hết! Hãy làm thêm để tiếp tục bán.");
                }
            }
        }

        // ==========================================
        // 2. HAO MÒN CON RỐI (300 GIÂY = 5 PHÚT)
        // ==========================================
        bool isShowing = ShowManager.Instance != null && ShowManager.Instance.isGameStarted;
        bool hasPuppets = PuppetStageManager.Instance != null && PuppetStageManager.Instance.activePuppets.Count > 0;

        if (isShowing && hasPuppets && !isPuppetBroken)
        {
            float wearRatePerSecond = 1f / totalDurabilitySeconds;
            currentPuppetDurability -= wearRatePerSecond * Time.deltaTime;

            if (currentPuppetDurability <= 0f)
            {
                currentPuppetDurability = 0f;
                OnPuppetBroken();
            }
        }

        UpdateUI();
    }

    private void SellSingleToHe(int audienceCount)
    {
        int ticketPrice = ShowManager.Instance != null ? ShowManager.Instance.GetEffectiveTicketPrice() : 1000;

        int pairsOfAudience = audienceCount / 2;
        float calculatedPercent = basePricePercent + (pairsOfAudience * bonusPercentPer2Audience);
        float finalPercent = Mathf.Min(calculatedPercent, maxPricePercent);

        int toHePrice = Mathf.RoundToInt(ticketPrice * finalPercent);

        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.AddMoney(toHePrice);
        }

        // Báo doanh thu bán Tò He lên hàng đợi thông báo
        if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowToHeSold(toHePrice);
        }

        Debug.Log($"[Bán Tò He] Số khách: {audienceCount} | Tỷ lệ giá vé: {finalPercent * 100:F1}% | Thu được: +{toHePrice}đ");
    }

    public void OnToHeCraftedSuccess()
    {
        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.AddMoney(craftBonusReward);
        }

        if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowSuccess($"Hoàn thành Tò He! Nhận ngay +{craftBonusReward:N0}đ và bắt đầu mở bán.");
        }

        currentToHeStock = 1f; 
        payoutTimer = 0f;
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
        {
            InGameNotification.Instance.ShowError("Con rối đã hỏng hoàn toàn! Giảm 50% tiền thu nhập và tạm ngừng biểu diễn.");
        }
    }

    public void OnPuppetRepairedSuccess()
    {
        currentPuppetDurability = 1f; 
        isPuppetBroken = false;

        if (PuppetStageManager.Instance != null)
        {
            PuppetStageManager.Instance.RecalculateAllBuffs();
        }

        UpdateUI();

        if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowSuccess("Đã sửa chữa con rối hoàn tất! Buổi diễn tiếp tục bình thường thêm 5 phút.");
        }
    }

    void UpdateUI()
    {
        if (toHeFillImage != null) toHeFillImage.fillAmount = currentToHeStock;
        if (puppetDurabilityFillImage != null) puppetDurabilityFillImage.fillAmount = currentPuppetDurability;

        if (toHeSlider != null) toHeSlider.value = currentToHeStock;
        if (puppetDurabilitySlider != null) puppetDurabilitySlider.value = currentPuppetDurability;

        if (toHeButton != null) 
            toHeButton.interactable = (currentToHeStock <= 0.05f);

        if (repairPuppetButton != null) 
            repairPuppetButton.interactable = (currentPuppetDurability < 0.5f || isPuppetBroken);
    }

    public void OpenToHeMiniGame()
    {
        if (toHePopup != null) 
            toHePopup.SetActive(true);
    }

    public void OpenRepairMiniGame()
    {
        if (repairPuppetPopup != null)
        {
            repairPuppetPopup.SetActive(true);
        }
        else
        {
            OnPuppetRepairedSuccess();
        }
    }
}
}
