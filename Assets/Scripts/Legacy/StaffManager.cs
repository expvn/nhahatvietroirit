namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaffManager : MonoBehaviour
{
    public static StaffManager Instance;

    public const int MAX_LEVEL = 4; // 0 (0%), 1 (25%), 2 (50%), 3 (75%), 4 (100% - Tối đa)

    [Header("=== CHI PHÍ THUÊ BAN ĐẦU (CHỈNH TRỰC TIẾP TRÊN INSPECTOR) ===")]
    [Tooltip("Tiền thuê Bà Cụ Tò He ban đầu (đ)")]
    public double toHeHireCost = 15000;

    [Tooltip("Tiền thuê Bác Thợ Sửa Rối ban đầu (đ)")]
    public double puppetHireCost = 25000;

    [Tooltip("Tiền thuê Bà Bán Đồ Lưu Niệm ban đầu (đ)")]
    public double souvenirHireCost = 20000;

    [Header("=== TRẠNG THÁI THUÊ ===")]
    public bool isToHeHired = false;
    public bool isPuppetHired = false;
    public bool isSouvenirHired = false;

    [Header("=== 1. BÀ CỤ TÒ HE (TRANG 0) ===")]
    public float baseToHeDelay = 60f;
    public int toHeLevel = 0; // 0 -> 4
    public double[] toHeUpgradeCosts = new double[4] { 20000, 35000, 60000, 100000 };
    private float toHeTimer = 0f;
    private bool isWaitingCraftToHe = false;

    [Header("-- THANH TIẾN ĐỘ NẶN TÒ HE --")]
    public GameObject toHeProgressRoot;
    public GameObject toHeProgressBarObject;
    public TextMeshProUGUI txtToHeTimer;

    [Header("=== 2. BÁC THỢ SỬA RỐI (TRANG 1) ===")]
    public float basePuppetDelay = 60f;
    public int puppetRepairLevel = 0; // 0 -> 4
    public double[] puppetUpgradeCosts = new double[4] { 30000, 50000, 85000, 150000 };
    private float puppetTimer = 0f;
    private bool isWaitingRepairPuppet = false;

    [Header("-- THANH TIẾN ĐỘ SỬA CHỮA RỐI --")]
    public GameObject puppetProgressRoot;
    public GameObject puppetProgressBarObject;
    public TextMeshProUGUI txtPuppetTimer;

    [Header("=== 3. BÀ BÁN ĐỒ LƯU NIỆM (TRANG 2) ===")]
    public int souvenirLevel = 0; // 0 -> 4
    public double[] souvenirUpgradeCosts = new double[4] { 25000, 45000, 75000, 120000 };
    public readonly float[] souvenirIntervals = { 30f, 25f, 20f, 15f, 10f };
    public readonly float[] souvenirPricePercents = { 0.10f, 0.1625f, 0.225f, 0.2875f, 0.35f };
    private float souvenirTimer = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (toHeProgressRoot != null) toHeProgressRoot.SetActive(false);
        if (puppetProgressRoot != null) puppetProgressRoot.SetActive(false);
    }

    private void Update()
    {
        // Chỉ chạy năng lực khi nhân viên ĐÃ ĐƯỢC THUÊ
        if (isToHeHired) HandleAutoToHe();
        if (isPuppetHired) HandleAutoPuppetRepair();
        if (isSouvenirHired) HandleSouvenirSales();
    }

    // =========================================================================
    // A. TIẾN ĐỘ TỰ ĐỘNG NẶN TÒ HE
    // =========================================================================
    private void HandleAutoToHe()
    {
        if (PuppetWorkshopManager.Instance == null) return;

        float effectiveDelay = Mathf.Max(10f, baseToHeDelay - (toHeLevel * 10f));

        if (PuppetWorkshopManager.Instance.currentToHeStock <= 0.01f)
        {
            if (!isWaitingCraftToHe)
            {
                isWaitingCraftToHe = true;
                toHeTimer = effectiveDelay;
                if (toHeProgressRoot != null) toHeProgressRoot.SetActive(true);
            }
            else
            {
                toHeTimer -= Time.deltaTime;
                float progress = Mathf.Clamp01(1f - (toHeTimer / effectiveDelay));
                UpdateProgressBar(toHeProgressBarObject, progress);

                if (txtToHeTimer != null)
                {
                    txtToHeTimer.text = $"Nặn tò he: {Mathf.CeilToInt(toHeTimer)}s";
                }

                if (toHeTimer <= 0f)
                {
                    isWaitingCraftToHe = false;
                    if (toHeProgressRoot != null) toHeProgressRoot.SetActive(false);
                    PuppetWorkshopManager.Instance.OnToHeCraftedSuccess();

                    Debug.Log($"<color=cyan>[Tò He]</color> Đã tự nặn đầy khay sau {effectiveDelay:F0}s!");
                }
            }
        }
        else
        {
            if (isWaitingCraftToHe)
            {
                isWaitingCraftToHe = false;
                if (toHeProgressRoot != null) toHeProgressRoot.SetActive(false);
            }
        }
    }

    // =========================================================================
    // B. TIẾN ĐỘ TỰ ĐỘNG BẢO TRÌ CON RỐI
    // =========================================================================
    private void HandleAutoPuppetRepair()
    {
        if (PuppetWorkshopManager.Instance == null) return;

        float effectiveDelay = Mathf.Max(10f, basePuppetDelay - (puppetRepairLevel * 10f));

        if (PuppetWorkshopManager.Instance.isPuppetBroken)
        {
            if (!isWaitingRepairPuppet)
            {
                isWaitingRepairPuppet = true;
                puppetTimer = effectiveDelay;
                if (puppetProgressRoot != null) puppetProgressRoot.SetActive(true);
            }
            else
            {
                puppetTimer -= Time.deltaTime;
                float progress = Mathf.Clamp01(1f - (puppetTimer / effectiveDelay));
                UpdateProgressBar(puppetProgressBarObject, progress);

                if (txtPuppetTimer != null)
                {
                    txtPuppetTimer.text = $"Sửa rối: {Mathf.CeilToInt(puppetTimer)}s";
                }

                if (puppetTimer <= 0f)
                {
                    isWaitingRepairPuppet = false;
                    if (puppetProgressRoot != null) puppetProgressRoot.SetActive(false);
                    PuppetWorkshopManager.Instance.OnPuppetRepairedSuccess();

                    Debug.Log($"<color=cyan>[Sửa Rối]</color> Rối đã phục hồi sau {effectiveDelay:F0}s!");
                }
            }
        }
        else
        {
            if (isWaitingRepairPuppet)
            {
                isWaitingRepairPuppet = false;
                if (puppetProgressRoot != null) puppetProgressRoot.SetActive(false);
            }
        }
    }

    private void UpdateProgressBar(GameObject barObject, float progress)
    {
        if (barObject == null) return;

        if (barObject.TryGetComponent(out Image img))
        {
            img.fillAmount = progress;
        }
        else if (barObject.TryGetComponent(out Slider slider))
        {
            slider.normalizedValue = progress;
        }
        else
        {
            Image childImg = barObject.GetComponentInChildren<Image>();
            if (childImg != null) childImg.fillAmount = progress;
        }
    }

    // =========================================================================
    // C. BÁN ĐỒ LƯU NIỆM
    // =========================================================================
    private void HandleSouvenirSales()
    {
        if (ShowManager.Instance != null && !ShowManager.Instance.isGameStarted) return;

        int clampedLevel = Mathf.Clamp(souvenirLevel, 0, MAX_LEVEL);
        float interval = souvenirIntervals[clampedLevel];

        souvenirTimer += Time.deltaTime;
        if (souvenirTimer >= interval)
        {
            souvenirTimer = 0f;
            SellSouvenir();
        }
    }

    private void SellSouvenir()
    {
        int ticketPrice = 1000;
        if (ShowManager.Instance != null)
        {
            ticketPrice = ShowManager.Instance.GetEffectiveTicketPrice();
        }
        else if (TopBarController.Instance != null)
        {
            ticketPrice = Mathf.RoundToInt((float)TopBarController.Instance.ticketPrice);
        }

        int clampedLevel = Mathf.Clamp(souvenirLevel, 0, MAX_LEVEL);
        float percent = souvenirPricePercents[clampedLevel];
        int income = Mathf.Max(1, Mathf.RoundToInt(ticketPrice * percent));

        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.AddMoney(income);
        }

        if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowSouvenirSold(income);
        }

        Debug.Log($"<color=yellow>[Lưu Niệm]</color> Bán 1 món: +{income:N0}đ");
    }

    // =========================================================================
    // D. HỆ THỐNG THUÊ & NÂNG CẤP
    // =========================================================================
    public bool IsStaffHired(int staffIndex)
    {
        switch (staffIndex)
        {
            case 0: return isToHeHired;
            case 1: return isPuppetHired;
            case 2: return isSouvenirHired;
            default: return false;
        }
    }

    public double GetHireCost(int staffIndex)
    {
        switch (staffIndex)
        {
            case 0: return toHeHireCost;
            case 1: return puppetHireCost;
            case 2: return souvenirHireCost;
            default: return 20000;
        }
    }

    public bool HireStaff(int staffIndex)
    {
        if (IsStaffHired(staffIndex)) return false;

        double cost = GetHireCost(staffIndex);
        if (TopBarController.Instance != null && TopBarController.Instance.SpendMoney(cost))
        {
            switch (staffIndex)
            {
                case 0: isToHeHired = true; break;
                case 1: isPuppetHired = true; break;
                case 2: isSouvenirHired = true; break;
            }

            if (InGameNotification.Instance != null)
            {
                string staffName = staffIndex == 0 ? "Bà cụ Tò He" : (staffIndex == 1 ? "Bác thợ Sửa Rối" : "Bà bán Đồ Lưu Niệm");
                InGameNotification.Instance.ShowSuccess($"Đã thuê thành công {staffName}!");
            }

            return true;
        }
        return false;
    }

    public bool UpgradeStaff(int staffIndex)
    {
        if (!IsStaffHired(staffIndex)) return false;

        int currentLevel = GetStaffLevel(staffIndex);
        if (currentLevel >= MAX_LEVEL) return false;

        double cost = GetUpgradeCost(staffIndex, currentLevel);

        if (TopBarController.Instance != null && TopBarController.Instance.SpendMoney(cost))
        {
            if (staffIndex == 0) toHeLevel++;
            else if (staffIndex == 1) puppetRepairLevel++;
            else if (staffIndex == 2) souvenirLevel++;

            return true;
        }

        return false;
    }

    public int GetStaffLevel(int staffIndex)
    {
        switch (staffIndex)
        {
            case 0: return toHeLevel;
            case 1: return puppetRepairLevel;
            case 2: return souvenirLevel;
            default: return 0;
        }
    }

    public double GetUpgradeCost(int staffIndex, int level)
    {
        if (level >= MAX_LEVEL) return 0;

        switch (staffIndex)
        {
            case 0:
                return (level < toHeUpgradeCosts.Length) ? toHeUpgradeCosts[level] : 20000 * Mathf.Pow(1.5f, level);
            case 1:
                return (level < puppetUpgradeCosts.Length) ? puppetUpgradeCosts[level] : 30000 * Mathf.Pow(1.5f, level);
            case 2:
                return (level < souvenirUpgradeCosts.Length) ? souvenirUpgradeCosts[level] : 25000 * Mathf.Pow(1.5f, level);
            default:
                return 0;
        }
    }
}
}
