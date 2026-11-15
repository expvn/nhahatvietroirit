namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class UpgradeBranchConfig
{
    public string branchName = "Tên Nhánh";
    public int currentLevel = 0; // Bắt đầu 0/10
    public int maxLevel = 10;

    [Header("Giá tiền từng cấp (Index 0 = Phí lên Cấp 1, Index 1 = Phí lên Cấp 2...)")]
    public double[] upgradeCosts;

    [Header("Chỉ số nhận được tương ứng từng cấp (Index 0 = Giá trị ở Cấp 1...)")]
    public float[] statValues;

    [Header("Liên kết UI trong Ô này")]
    public Button btnUpgrade;
    public TextMeshProUGUI txtLevelProgress; // Text hiển thị 0/10
    public TextMeshProUGUI txtCostPrice;     // Text hiển thị 50.000 đ

    public bool IsMaxLevel() => currentLevel >= maxLevel;

    public double GetNextCost()
    {
        if (upgradeCosts != null && currentLevel >= 0 && currentLevel < upgradeCosts.Length)
        {
            return upgradeCosts[currentLevel];
        }
        return 50000;
    }

    public float GetCurrentValue(float fallbackDefault = 0f)
    {
        if (currentLevel <= 0) return fallbackDefault;

        int index = currentLevel - 1;
        if (statValues != null && index >= 0 && index < statValues.Length)
        {
            return statValues[index];
        }
        return fallbackDefault;
    }
}

public class StageUpgradeManager : MonoBehaviour
{
    public static StageUpgradeManager Instance;

    [Header("==================================================")]
    [Header("4 NHÁNH NÂNG CẤP TRỰC TIẾP TRÊN GIAO DIỆN")]
    [Header("==================================================")]

    [Header("1. Ô TRÊN TRÁI: LƯỢT KHÁCH (Tăng sức chứa rạp)")]
    public UpgradeBranchConfig capacityUpgrade = new UpgradeBranchConfig
    {
        branchName = "Lượt khách",
        currentLevel = 0,
        maxLevel = 10,
        upgradeCosts = new double[] { 5000, 15000, 35000, 70000, 120000, 200000, 350000, 600000, 1000000, 2000000 },
        statValues = new float[] { 5, 8, 12, 16, 22, 30, 40, 55, 75, 100 }
    };

    [Header("2. Ô TRÊN PHẢI: GIÁ VÉ (Tăng tiền vé cơ bản)")]
    public UpgradeBranchConfig ticketPriceUpgrade = new UpgradeBranchConfig
    {
        branchName = "Giá vé",
        currentLevel = 0,
        maxLevel = 10,
        upgradeCosts = new double[] { 10000, 25000, 50000, 100000, 200000, 400000, 800000, 1500000, 3000000, 6000000 },
        statValues = new float[] { 500, 700, 1000, 1500, 2200, 3200, 4500, 6500, 9000, 13000 }
    };

    [Header("3. Ô DƯỚI TRÁI: TỐC ĐỘ (Thời gian soát vé - giây càng nhỏ càng nhanh)")]
    public UpgradeBranchConfig speedUpgrade = new UpgradeBranchConfig
    {
        branchName = "Tốc độ",
        currentLevel = 0,
        maxLevel = 10,
        upgradeCosts = new double[] { 8000, 20000, 45000, 90000, 180000, 350000, 700000, 1300000, 2500000, 5000000 },
        statValues = new float[] { 0.8f, 0.72f, 0.65f, 0.58f, 0.5f, 0.43f, 0.36f, 0.3f, 0.24f, 0.18f }
    };

    [Header("4. Ô DƯỚI PHẢI: CHỖ DIỄN (Số bục múa rối)")]
    public UpgradeBranchConfig slotUpgrade = new UpgradeBranchConfig
    {
        branchName = "Chỗ diễn",
        currentLevel = 0,
        maxLevel = 6,
        upgradeCosts = new double[] { 1000, 5000, 15000, 50000, 150000, 500000 },
        statValues = new float[] { 1, 2, 3, 4, 5, 6 }
    };

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Gỡ sạch Listener cũ trước khi gán để triệt tiêu lỗi nhảy 2 Level
        if (capacityUpgrade.btnUpgrade != null)
        {
            capacityUpgrade.btnUpgrade.onClick.RemoveAllListeners();
            capacityUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeCapacity);
        }

        if (ticketPriceUpgrade.btnUpgrade != null)
        {
            ticketPriceUpgrade.btnUpgrade.onClick.RemoveAllListeners();
            ticketPriceUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeTicketPrice);
        }

        if (speedUpgrade.btnUpgrade != null)
        {
            speedUpgrade.btnUpgrade.onClick.RemoveAllListeners();
            speedUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeSpeed);
        }

        if (slotUpgrade.btnUpgrade != null)
        {
            slotUpgrade.btnUpgrade.onClick.RemoveAllListeners();
            slotUpgrade.btnUpgrade.onClick.AddListener(OnClick_UpgradeSlot);
        }

        ApplyAllUpgradesToGame();
        UpdateAllUI();
    }

    void Update()
    {
        RefreshButtonStates();
    }

    // ==========================================
    // CÁC HÀM XỬ LÝ CLICK NÂNG CẤP
    // ==========================================
    public void OnClick_UpgradeCapacity()
    {
        ExecuteUpgrade(capacityUpgrade, () => {
            ApplyAllUpgradesToGame();
            int cap = Mathf.RoundToInt(capacityUpgrade.GetCurrentValue(5));
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Lượt khách rạp đạt: {cap} người!");
        });
    }

    public void OnClick_UpgradeTicketPrice()
    {
        ExecuteUpgrade(ticketPriceUpgrade, () => {
            ApplyAllUpgradesToGame();
            int price = Mathf.RoundToInt(ticketPriceUpgrade.GetCurrentValue(500));
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Giá vé cơ bản tăng lên: {price} đ!");
        });
    }

    public void OnClick_UpgradeSpeed()
    {
        ExecuteUpgrade(speedUpgrade, () => {
            ApplyAllUpgradesToGame();
            float spd = speedUpgrade.GetCurrentValue(0.8f);
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Tốc độ soát vé: {spd:F2}s/khách!");
        });
    }

    public void OnClick_UpgradeSlot()
    {
        ExecuteUpgrade(slotUpgrade, () => {
            ApplyAllUpgradesToGame();
            int slots = slotUpgrade.currentLevel;
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Mở thành công bục diễn thứ {slots}!");
        });
    }

    private void ExecuteUpgrade(UpgradeBranchConfig branch, System.Action onSuccess)
    {
        if (branch.IsMaxLevel())
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowWarning($"{branch.branchName} đã đạt cấp tối đa!");
            return;
        }

        double cost = branch.GetNextCost();
        if (TopBarController.Instance == null || !TopBarController.Instance.SpendMoney(cost))
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowError($"Không đủ tiền! Cần {FormatMoney(cost)} để nâng cấp.");
            return;
        }

        branch.currentLevel++;
        onSuccess?.Invoke();
        UpdateAllUI();
    }

    // ==========================================
    // ĐỒNG BỘ CHỈ SỐ VÀO GAMEPLAY RUNTIME
    // ==========================================
    public void ApplyAllUpgradesToGame()
    {
        // 1. Áp dụng Lượt khách
        if (ShowManager.Instance != null)
        {
            int cap = Mathf.RoundToInt(capacityUpgrade.GetCurrentValue(5));
            ShowManager.Instance.currentLevel = capacityUpgrade.currentLevel > 0 ? capacityUpgrade.currentLevel : 1;
            ShowManager.Instance.audiencePerLevel = cap;
        }

        // 2. Áp dụng Giá vé
        int currentTicket = Mathf.RoundToInt(ticketPriceUpgrade.GetCurrentValue(500));
        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.currentTicketPrice = currentTicket;
        }
        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.SetTicketPrice(currentTicket);
        }

        // 3. Áp dụng Tốc độ soát vé
        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.serviceInterval = speedUpgrade.GetCurrentValue(0.6f);
        }

        // 4. Áp dụng Chỗ diễn: Đồng bộ trực tiếp theo currentLevel của slotUpgrade
        if (PuppetStageManager.Instance != null)
        {
            PuppetStageManager.Instance.currentUnlockedSlots = slotUpgrade.currentLevel;
            PuppetStageManager.Instance.RefreshStageSlots();
            PuppetStageManager.Instance.RecalculateAllBuffs();
        }

        // 5. ĐỒNG BỘ DANH TIẾNG (SAO) VÀO TOPBAR
        UpdateFameStarsRating();
    }

    /// <summary>
    /// Tính toán và đồng bộ số Sao danh tiếng (0 -> 5 sao) sang TopBarController
    /// </summary>
    private void UpdateFameStarsRating()
    {
        if (TopBarController.Instance == null) return;

        int totalCurrentLevels = capacityUpgrade.currentLevel + ticketPriceUpgrade.currentLevel + speedUpgrade.currentLevel + slotUpgrade.currentLevel;
        int totalMaxLevels = capacityUpgrade.maxLevel + ticketPriceUpgrade.maxLevel + speedUpgrade.maxLevel + slotUpgrade.maxLevel;

        if (totalMaxLevels <= 0) return;

        float progressRatio = (float)totalCurrentLevels / (float)totalMaxLevels;

        int stars = 0;
        if (progressRatio >= 1.0f) stars = 5;       // Nâng tối đa cả 4 mục -> 5 Sao
        else if (progressRatio >= 0.75f) stars = 4;
        else if (progressRatio >= 0.50f) stars = 3;
        else if (progressRatio >= 0.25f) stars = 2;
        else if (progressRatio > 0.05f) stars = 1;

        TopBarController.Instance.SetStars(stars);
    }

    // ==========================================
    // HIỂN THỊ UI
    // ==========================================
    public void UpdateAllUI()
    {
        UpdateBranchUI(capacityUpgrade);
        UpdateBranchUI(ticketPriceUpgrade);
        UpdateBranchUI(speedUpgrade);
        UpdateBranchUI(slotUpgrade);
    }

    private void UpdateBranchUI(UpgradeBranchConfig branch)
    {
        if (branch.txtLevelProgress != null)
        {
            branch.txtLevelProgress.text = $"{branch.currentLevel}/{branch.maxLevel}";
        }

        if (branch.IsMaxLevel())
        {
            if (branch.txtCostPrice != null) branch.txtCostPrice.text = "Tối đa";
            if (branch.btnUpgrade != null) branch.btnUpgrade.interactable = false;
        }
        else
        {
            double cost = branch.GetNextCost();
            if (branch.txtCostPrice != null)
            {
                branch.txtCostPrice.text = FormatMoney(cost);
            }
        }
    }

    private void RefreshButtonStates()
    {
        CheckButtonInteractable(capacityUpgrade);
        CheckButtonInteractable(ticketPriceUpgrade);
        CheckButtonInteractable(speedUpgrade);
        CheckButtonInteractable(slotUpgrade);
    }

    private void CheckButtonInteractable(UpgradeBranchConfig branch)
    {
        if (branch.btnUpgrade == null) return;
        if (branch.IsMaxLevel())
        {
            branch.btnUpgrade.interactable = false;
            return;
        }
        bool canAfford = TopBarController.Instance != null && TopBarController.Instance.HasEnoughMoney(branch.GetNextCost());
        branch.btnUpgrade.interactable = canAfford;
    }

    public static string FormatMoney(double amount)
    {
        return $"{amount:N0} đ";
    }
}
}
