using RoiRit.Managers;
using RoiRit.Pooling;
using RoiRit.Puppets;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TopBarController : MonoBehaviour
{
    public static TopBarController Instance;

    [Header("1. Kinh Tế (Bên Trái)")]
    public TextMeshProUGUI txtMoney;
    public TextMeshProUGUI txtIncomeRate;
    public double currentMoney = 100000;
    public double ticketPrice = 500;

    [Header("Tùy Chọn Màu Hiển Thị Buff Vé")]
    public string buffBonusColorHex = "#44FF44";

    [Header("--- HIỆU ỨNG CHỮ TIỀN BAY XUỐNG ---")]
    [Tooltip("Khoảng cách rơi xuống từ trên chữ tiền (pixels)")]
    public float floatingTextSpawnOffsetY = 45f;
    public Color colorTicketIncome = new Color(0.35f, 1f, 0.35f, 1f); // Xanh lá sáng (Vé)
    public Color colorTipIncome = new Color(1f, 0.75f, 0.15f, 1f);     // Vàng cam rực rỡ (Tip)

    [Header("2. Huy Hiệu Sao & Danh Tiếng")]
    public TextMeshProUGUI txtStarRating;
    public TextMeshProUGUI txtStageTitle;
    [Range(0, 5)]
    public int currentStars = 0;
    public int maxStars = 5;

    [Header("Thanh Sao Dạng Loading Bar")]
    public Image imgStarsFill;

    [Header("Hiệu Ứng Hào Quang Full Sao")]
    public GameObject objSunburstEffect;

    [Header("3. Tiến Độ Biểu Diễn (Bên Phải)")]
    public Image imgProgressFill;
    public TextMeshProUGUI txtProgressPercent;
    [Tooltip("Thời gian chuẩn của một vở kịch khi đủ 6 con rối (giây)")]
    public float baseShowDuration = 10f; 

    private float currentShowTimer = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateEconomyUI();
        UpdateStarUI();

        if (imgProgressFill != null) imgProgressFill.fillAmount = 0f;
        if (txtProgressPercent != null) txtProgressPercent.text = "Chờ rối...";
    }

    void Update()
    {
        UpdateShowProgress();
    }

    void OnValidate()
    {
        UpdateEconomyUI();
        UpdateStarUI();
    }

    public void AddMoney(double amount)
    {
        currentMoney += amount;
        UpdateEconomyUI();
    }

    /// <summary>
    /// Cộng tiền kèm hiệu ứng Text bay từ trên xuống ghi rõ nguồn thu (Vé / Tip / Lưu Niệm)
    /// </summary>
    public void AddMoneyWithVisual(double amount, string source = "Vé")
    {
        AddMoney(amount);

        if (FloatingTextManager.Instance != null && txtMoney != null)
        {
            // Vị trí xuất hiện: ở trên dòng text tiền một chút
            Vector2 spawnPos = (Vector2)txtMoney.transform.position + new Vector2(0f, floatingTextSpawnOffsetY);

            string formattedAmount = amount >= 0 ? $"+{FormatCurrency(amount)}" : $"{FormatCurrency(amount)}";
            string displayMessage = $"{formattedAmount}đ ({source})";

            // Phân biệt màu sắc: Tip màu vàng cam, Vé/Lưu niệm màu xanh lá
            Color chosenColor = source.ToLower().Contains("tip") ? colorTipIncome : colorTicketIncome;

            // Chữ rơi từ trên xuống (Vector3.down)
            FloatingTextManager.Instance.SpawnText(
                displayMessage,
                spawnPos,
                chosenColor,
                Vector3.down,
                35f,
                1.3f
            );
        }
    }

    public bool SpendMoney(double amount)
    {
        if (currentMoney >= amount)
        {
            currentMoney -= amount;
            UpdateEconomyUI();
            return true;
        }
        return false;
    }

    public bool HasEnoughMoney(double amount)
    {
        return currentMoney >= amount;
    }

    public void SetTicketPrice(double price)
    {
        ticketPrice = price;
        UpdateEconomyUI();
    }

    public void AddTicketPrice(double amount)
    {
        ticketPrice += amount;
        UpdateEconomyUI();
    }

    public void AddIncomeRate(double amount)
    {
        ticketPrice += amount;
        UpdateEconomyUI();
    }

    public void UpdateEconomyUI()
    {
        if (txtMoney != null)
        {
            txtMoney.text = FormatCurrency(currentMoney);
        }

        if (txtIncomeRate != null)
        {
            float multiplier = 1f;
            if (PuppetStageManager.Instance != null)
            {
                multiplier = PuppetStageManager.Instance.totalTicketMultiplier;
            }

            double effectivePrice = System.Math.Round(ticketPrice * multiplier);

            if (effectivePrice > ticketPrice)
            {
                double bonus = effectivePrice - ticketPrice;
                txtIncomeRate.text = $"{FormatCurrency(ticketPrice)} <color={buffBonusColorHex}>(+{FormatCurrency(bonus)})</color>/vé";
            }
            else
            {
                txtIncomeRate.text = $"{FormatCurrency(ticketPrice)}/vé";
            }
        }
    }

    public void UpdateTicketPriceDisplay(double basePrice, double effectivePrice)
    {
        ticketPrice = basePrice;

        if (txtIncomeRate != null)
        {
            if (effectivePrice > basePrice)
            {
                double bonus = effectivePrice - basePrice;
                txtIncomeRate.text = $"{FormatCurrency(basePrice)} <color={buffBonusColorHex}>(+{FormatCurrency(bonus)})</color>/vé";
            }
            else
            {
                txtIncomeRate.text = $"{FormatCurrency(basePrice)}/vé";
            }
        }
    }

    public void SetStars(int stars)
    {
        currentStars = Mathf.Clamp(stars, 0, maxStars);
        UpdateStarUI();
    }

    public void AddStar()
    {
        if (currentStars < maxStars)
        {
            currentStars++;
            UpdateStarUI();
        }
    }

    public void UpdateStarUI()
    {
        if (txtStarRating != null)
        {
            txtStarRating.text = $"{currentStars}/{maxStars}";
        }

        if (imgStarsFill != null)
        {
            imgStarsFill.fillAmount = (float)currentStars / (float)maxStars;
        }

        if (objSunburstEffect != null)
        {
            objSunburstEffect.SetActive(currentStars >= maxStars);
        }

        if (txtStageTitle != null)
        {
            switch (currentStars)
            {
                case 0: txtStageTitle.text = "Sân Khấu Mới"; break;
                case 1: txtStageTitle.text = "Gánh Rối Làng"; break;
                case 2: txtStageTitle.text = "Nhà Rối Huyện"; break;
                case 3: txtStageTitle.text = "Phường Rối Tỉnh"; break;
                case 4: txtStageTitle.text = "Rạp Rối Quốc Gia"; break;
                case 5: txtStageTitle.text = "Huyền Thoại Múa Rối"; break;
            }
        }
    }

    // ==========================================
    // TIẾN ĐỘ BIỂU DIỄN VẪN CHẠY BÌNH THƯỜNG
    // ==========================================
    void UpdateShowProgress()
    {
        int activePuppetCount = GetRealActivePuppetCount();

        if (activePuppetCount <= 0)
        {
            currentShowTimer = 0f;

            if (imgProgressFill != null) imgProgressFill.fillAmount = 0f;
            if (txtProgressPercent != null) txtProgressPercent.text = "Chờ rối...";
            return;
        }

        // Kiểm tra xem rối có đang bị hỏng không
        bool isBroken = WorkshopManager.Instance != null && WorkshopManager.Instance.isPuppetBroken;

        // Nếu hỏng rối: chạy ở tốc độ cơ bản (không buff tốc độ)
        float effectiveDuration = baseShowDuration;
        if (!isBroken)
        {
            int puppetClamp = Mathf.Clamp(activePuppetCount, 1, 6);
            float debuffRatio = (6f - puppetClamp) / 5f; 
            float debuffMultiplier = 1f + (0.90f * debuffRatio);
            effectiveDuration = baseShowDuration * debuffMultiplier;
        }

        // TIẾN ĐỘ VẪN LIÊN TỤC CHẠY TỪ 0 - 100%
        currentShowTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(currentShowTimer / effectiveDuration);

        if (imgProgressFill != null)
        {
            imgProgressFill.fillAmount = progress;
        }

        if (txtProgressPercent != null)
        {
            if (isBroken)
                txtProgressPercent.text = $"<color=orange>{Mathf.RoundToInt(progress * 100)}% (Hỏng)</color>";
            else
                txtProgressPercent.text = $"{Mathf.RoundToInt(progress * 100)}%";
        }

        if (currentShowTimer >= effectiveDuration)
        {
            currentShowTimer = 0f;
            OnShowFinished();
        }
    }

    private int GetRealActivePuppetCount()
    {
        if (PuppetStageManager.Instance == null) return 0;

        int count = 0;
        if (PuppetStageManager.Instance.activePuppets != null)
        {
            for (int i = 0; i < PuppetStageManager.Instance.activePuppets.Count; i++)
            {
                if (PuppetStageManager.Instance.activePuppets[i] != null) count++;
            }
        }
        return count;
    }

    void OnShowFinished()
    {
        // Khi hết giờ vở diễn: gọi sang ShowManager (nếu rối hỏng thì ShowManager tự bỏ qua hoan hô)
        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.TriggerShowCompletedClimax();
        }
    }

    public static string FormatCurrency(double amount)
    {
        if (amount >= 1000000000)
            return (amount / 1000000000D).ToString("0.#") + "B";
        if (amount >= 1000000)
            return (amount / 1000000D).ToString("0.#") + "M";
        if (amount >= 1000)
            return (amount / 1000D).ToString("0.#") + "K";

        return amount.ToString("N0");
    }
}