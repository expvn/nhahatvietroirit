namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class UpgradeStepConfig
{
    [Header("1. Giới hạn cấp độ")]
    public string upgradeName = "Tên Nhánh";
    public int currentLevel = 0; // Bắt đầu từ 0/10 như giao diện
    public int maxLevel = 10;

    [Header("2. Bảng Giá Tiền Từng Cấp")]
    [Tooltip("Index 0 = Phí lên Cấp 1, Index 1 = Phí lên Cấp 2...")]
    public double[] costPerLevel;

    [Header("3. Bảng Giá Trị Nhận Được Từng Cấp")]
    [Tooltip("Chỉ số tương ứng ở mỗi cấp: Index 0 = Giá trị khi đạt Cấp 1, Index 1 = Cấp 2...")]
    public float[] valuePerLevel;

    [Header("4. Thành phần Giao diện (Kéo từ UI vào)")]
    public Button btnUpgrade;
    public TextMeshProUGUI txtLevelProgress; // Ô hiển thị 0/10
    public TextMeshProUGUI txtCostPrice;     // Ô hiển thị 50.000 đ

    public bool IsMaxLevel() => currentLevel >= maxLevel;

    public double GetCurrentUpgradeCost()
    {
        if (costPerLevel != null && currentLevel >= 0 && currentLevel < costPerLevel.Length)
        {
            return costPerLevel[currentLevel];
        }
        return 50000; // Giá mặc định nếu chưa điền mảng
    }

    public float GetCurrentStatValue(float defaultValue = 0f)
    {
        if (currentLevel <= 0) return defaultValue;

        int index = currentLevel - 1;
        if (valuePerLevel != null && index >= 0 && index < valuePerLevel.Length)
        {
            return valuePerLevel[index];
        }
        return defaultValue;
    }
}

public class TheaterUpgradeManager : MonoBehaviour
{
    public static TheaterUpgradeManager Instance;

    [Header("==================================================")]
    [Header("CÀI ĐẶT 4 NÚT NÂNG CẤP SÂN KHẤU (CHỈNH TỪNG CẤP TẠI ĐÂY)")]
    [Header("==================================================")]

    [Header("1. NÚT: LƯỢT KHÁCH (Tăng sức chứa rạp)")]
    public UpgradeStepConfig customerCapacityUpgrade = new UpgradeStepConfig
    {
        upgradeName = "Lượt khách",
        currentLevel = 0,
        maxLevel = 10,
        costPerLevel = new double[] { 5000, 15000, 35000, 70000, 120000, 200000, 350000, 600000, 1000000, 2000000 },
        valuePerLevel = new float[] { 5, 8, 12, 16, 22, 30, 40, 55, 75, 100 }
    };

    [Header("2. NÚT: GIÁ VÉ (Tăng tiền vé cơ bản)")]
    public UpgradeStepConfig ticketPriceUpgrade = new UpgradeStepConfig
    {
        upgradeName = "Giá vé",
        currentLevel = 0,
        maxLevel = 10,
        costPerLevel = new double[] { 10000, 25000, 50000, 100000, 200000, 400000, 800000, 1500000, 3000000, 6000000 },
        valuePerLevel = new float[] { 500, 700, 1000, 1500, 2200, 3200, 4500, 6500, 9000, 13000 }
    };

    [Header("3. NÚT: TỐC ĐỘ (Giảm giây soát vé - giây càng bé càng nhanh)")]
    public UpgradeStepConfig speedUpgrade = new UpgradeStepConfig
    {
        upgradeName = "Tốc độ",
        currentLevel = 0,
        maxLevel = 10,
        costPerLevel = new double[] { 8000, 20000, 45000, 90000, 180000, 350000, 700000, 1300000, 2500000, 5000000 },
        valuePerLevel = new float[] { 0.8f, 0.72f, 0.65f, 0.58f, 0.5f, 0.43f, 0.36f, 0.3f, 0.24f, 0.18f }
    };

    [Header("4. NÚT: CHỖ DIỄN (Số Slot bục múa rối)")]
    public UpgradeStepConfig slotUpgrade = new UpgradeStepConfig
    {
        upgradeName = "Chỗ diễn",
        currentLevel = 0,
        maxLevel = 6, // 6 bục diễn
        costPerLevel = new double[] { 1000, 5000, 15000, 50000, 150000, 500000 },
        valuePerLevel = new float[] { 1, 2, 3, 4, 5, 6 }
    };

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Gán sự kiện click cho từng nút
        if (customerCapacityUpgrade.btnUpgrade != null)
            customerCapacityUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeCapacity);

        if (ticketPriceUpgrade.btnUpgrade != null)
            ticketPriceUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeTicketPrice);

        if (speedUpgrade.btnUpgrade != null)
            speedUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeSpeed);

        if (slotUpgrade.btnUpgrade != null)
            slotUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeSlot);

        // Áp dụng chỉ số ban đầu vào gameplay
        ApplyUpgradesToGame();
        UpdateAllButtonsUI();
    }

    void Update()
    {
        // Cập nhật trạng thái màu sắc/bấm được của nút theo số tiền người chơi đang có
        UpdateButtonInteractable(customerCapacityUpgrade);
        UpdateButtonInteractable(ticketPriceUpgrade);
        UpdateButtonInteractable(speedUpgrade);
        UpdateButtonInteractable(slotUpgrade);
    }

    // ==========================================
    // XỬ LÝ CLICK NÂNG CẤP
    // ==========================================
    public void OnClick_UpgradeCapacity()
    {
        ExecuteUpgrade(customerCapacityUpgrade, () => {
            ApplyUpgradesToGame();
            int cap = Mathf.RoundToInt(customerCapacityUpgrade.GetCurrentStatValue(5));
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Lượt khách rạp tăng lên: {cap} người!");
        });
    }

    public void OnClick_UpgradeTicketPrice()
    {
        ExecuteUpgrade(ticketPriceUpgrade, () => {
            ApplyUpgradesToGame();
            int price = Mathf.RoundToInt(ticketPriceUpgrade.GetCurrentStatValue(500));
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Giá vé cơ bản tăng lên: {price} đ!");
        });
    }

    public void OnClick_UpgradeSpeed()
    {
        ExecuteUpgrade(speedUpgrade, () => {
            ApplyUpgradesToGame();
            float spd = speedUpgrade.GetCurrentStatValue(0.8f);
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Tốc độ soát vé tăng: còn {spd:F2}s/khách!");
        });
    }

    public void OnClick_UpgradeSlot()
    {
        ExecuteUpgrade(slotUpgrade, () => {
            ApplyUpgradesToGame();
            int slots = Mathf.RoundToInt(slotUpgrade.GetCurrentStatValue(1));
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Mở thành công bục diễn thứ {slots}!");
        });
    }

    private void ExecuteUpgrade(UpgradeStepConfig config, System.Action onSuccess)
    {
        if (config.IsMaxLevel())
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowWarning($"{config.upgradeName} đã đạt cấp tối đa!");
            return;
        }

        double cost = config.GetCurrentUpgradeCost();
        if (TopBarController.Instance == null || !TopBarController.Instance.SpendMoney(cost))
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowError($"Không đủ tiền! Cần {FormatVietnameseMoney(cost)} để nâng cấp.");
            return;
        }

        // Tăng cấp độ
        config.currentLevel++;
        onSuccess?.Invoke();
        UpdateAllButtonsUI();
    }

    // ==========================================
    // ĐỒNG BỘ CHỈ SỐ VÀO GAMEPLAY THỰC TẾ
    // ==========================================
    public void ApplyUpgradesToGame()
    {
        // 1. Áp dụng Giá vé sang ShowManager và TopBar
        int currentTicket = Mathf.RoundToInt(ticketPriceUpgrade.GetCurrentStatValue(500));
        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.currentTicketPrice = currentTicket;
        }
        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.SetTicketPrice(currentTicket);
        }

        // 2. Áp dụng Sức chứa khách
        if (ShowManager.Instance != null)
        {
            int cap = Mathf.RoundToInt(customerCapacityUpgrade.GetCurrentStatValue(5));
            ShowManager.Instance.SetLevel(customerCapacityUpgrade.currentLevel > 0 ? customerCapacityUpgrade.currentLevel : 1);
            ShowManager.Instance.audiencePerLevel = cap;
        }

        // 3. Áp dụng Tốc độ soát vé
        if (ShowManager.Instance != null)
        {
            float spd = speedUpgrade.GetCurrentStatValue(0.6f);
            ShowManager.Instance.serviceInterval = spd;
        }

        // 4. Áp dụng Chỗ diễn (Bục múa rối)
        if (PuppetStageManager.Instance != null)
        {
            int slotCount = Mathf.RoundToInt(slotUpgrade.GetCurrentStatValue(0));
            PuppetStageManager.Instance.currentUnlockedSlots = slotCount;
            PuppetStageManager.Instance.RefreshStageSlots();
        }

        // 5. Cập nhật lại Buff trên sân khấu
        if (PuppetStageManager.Instance != null)
        {
            PuppetStageManager.Instance.RecalculateAllBuffs();
        }
    }

    // ==========================================
    // CẬP NHẬT GIAO DIỆN NÚT VÀ TEXT
    // ==========================================
    public void UpdateAllButtonsUI()
    {
        UpdateSingleUI(customerCapacityUpgrade);
        UpdateSingleUI(ticketPriceUpgrade);
        UpdateSingleUI(speedUpgrade);
        UpdateSingleUI(slotUpgrade);
    }

    private void UpdateSingleUI(UpgradeStepConfig config)
    {
        // Cập nhật text cấp độ: 0/10, 1/10...
        if (config.txtLevelProgress != null)
        {
            config.txtLevelProgress.text = $"{config.currentLevel}/{config.maxLevel}";
        }

        // Cập nhật giá tiền hoặc hiển thị Tối Đa
        if (config.IsMaxLevel())
        {
            if (config.txtCostPrice != null) config.txtCostPrice.text = "Tối đa";
            if (config.btnUpgrade != null) config.btnUpgrade.interactable = false;
        }
        else
        {
            double cost = config.GetCurrentUpgradeCost();
            if (config.txtCostPrice != null)
            {
                config.txtCostPrice.text = FormatVietnameseMoney(cost);
            }
        }
    }

    private void UpdateButtonInteractable(UpgradeStepConfig config)
    {
        if (config.btnUpgrade == null) return;
        if (config.IsMaxLevel())
        {
            config.btnUpgrade.interactable = false;
            return;
        }

        double cost = config.GetCurrentUpgradeCost();
        bool canAfford = TopBarController.Instance != null && TopBarController.Instance.HasEnoughMoney(cost);
        config.btnUpgrade.interactable = canAfford;
    }

    public static string FormatVietnameseMoney(double amount)
    {
        return $"{amount:N0} đ";
    }
}
}
