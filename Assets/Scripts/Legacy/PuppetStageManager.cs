namespace RoiRit.Legacy
{
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ScenarioDefinition
{
    public int scenarioId = 1;
    public string scenarioName = "Làng Quê";

    [Header("Buff khi ghép cặp đủ >= 2 rối cùng vở này")]
    public float comboTicketBonus = 0.3f;
    public float comboTipChanceBonus = 0.15f;
    public float comboTipAmountBonus = 0.35f;
    public int comboExtraCapacity = 3;
    public float comboServiceReduction = 0.15f;
}

public class PuppetStageManager : MonoBehaviour
{
    public static PuppetStageManager Instance;

    [Header("1. Danh sách bục diễn (Kéo 6 Slot từ trái qua phải)")]
    public PuppetSlot[] stageSlots = new PuppetSlot[6];

    [Header("2. Cấu hình mở khóa Slot")]
    public int currentUnlockedSlots = 0;
    public const int MAX_SLOTS = 6;

    [Header("3. BẢNG GIÁ MỞ TỪNG SLOT")]
    public double[] slotUnlockPrices = new double[6] { 1000, 5000, 15000, 50000, 150000, 500000 };

    [Header("4. Danh sách con rối đang diễn")]
    public List<PuppetData> activePuppets = new List<PuppetData>();

    [Header("5. DANH SÁCH ĐỊNH NGHĨA CÁC VỞ KỊCH")]
    public List<ScenarioDefinition> availableScenarios = new List<ScenarioDefinition>
    {
        new ScenarioDefinition { scenarioId = 1, scenarioName = "Làng Quê", comboTicketBonus = 0.25f, comboTipChanceBonus = 0.15f, comboTipAmountBonus = 0.3f, comboExtraCapacity = 2 },
        new ScenarioDefinition { scenarioId = 2, scenarioName = "Sự Tích Hồ Gươm", comboTicketBonus = 0.4f, comboTipChanceBonus = 0.2f, comboTipAmountBonus = 0.5f, comboExtraCapacity = 4 },
        new ScenarioDefinition { scenarioId = 3, scenarioName = "Tứ Linh", comboTicketBonus = 0.5f, comboTipChanceBonus = 0.25f, comboTipAmountBonus = 0.6f, comboExtraCapacity = 5 }
    };

    [Header("6. TỔNG HỢP CHỈ SỐ BUFF TOÀN SÂN KHẤU (READ-ONLY)")]
    public float totalTicketMultiplier = 1f;
    public float totalTipChanceBonus = 0f;
    public float totalTipAmountMultiplier = 1f;
    public float totalServiceTimeReduction = 0f;
    public int totalExtraCapacity = 0;

    private HashSet<int> activeComboScenarios = new HashSet<int>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) { Destroy(gameObject); return; }

        if (activePuppets != null) activePuppets.Clear();
        else activePuppets = new List<PuppetData>();
    }

    void Start()
    {
        RefreshStageSlots();
        RecalculateAllBuffs();
    }

    public void RefreshStageSlots()
    {
        if (stageSlots == null) return;
        for (int i = 0; i < stageSlots.Length; i++)
        {
            if (stageSlots[i] != null)
            {
                bool isSlotUnlocked = i < currentUnlockedSlots;
                stageSlots[i].SetUnlocked(isSlotUnlocked);
            }
        }
    }

    public bool TryBuyNextSlot()
    {
        if (currentUnlockedSlots >= MAX_SLOTS)
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowWarning("Đã mở tối đa 6 bục diễn!");
            return false;
        }

        if (slotUnlockPrices == null || slotUnlockPrices.Length <= currentUnlockedSlots) return false;

        double price = slotUnlockPrices[currentUnlockedSlots];

        if (TopBarController.Instance != null)
        {
            if (!TopBarController.Instance.SpendMoney(price))
            {
                if (InGameNotification.Instance != null)
                    InGameNotification.Instance.ShowError($"Thiếu tiền! Cần {TopBarController.FormatCurrency(price)} để mở Slot {currentUnlockedSlots + 1}");
                return false;
            }
        }

        currentUnlockedSlots++;
        RefreshStageSlots();

        if (InGameNotification.Instance != null)
            InGameNotification.Instance.ShowSuccess($"Đã mở thành công Bục diễn {currentUnlockedSlots}!");

        return true;
    }

    public bool TryDeployPuppet(PuppetData data, PuppetSlot targetSlot = null)
    {
        if (data == null || activePuppets.Contains(data)) return false;

        if (currentUnlockedSlots <= 0)
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowWarning("Chưa mở bục diễn nào! Hãy mở bục đầu tiên trước.");
            return false;
        }

        if (targetSlot != null)
        {
            if (targetSlot.IsAvailable())
            {
                targetSlot.PlacePuppet(data);
                activePuppets.Add(data);
                RecalculateAllBuffs();
                return true;
            }
            return false;
        }

        for (int i = 0; i < currentUnlockedSlots; i++)
        {
            if (stageSlots[i] != null && stageSlots[i].IsAvailable())
            {
                stageSlots[i].PlacePuppet(data);
                activePuppets.Add(data);
                RecalculateAllBuffs();
                return true;
            }
        }

        if (InGameNotification.Instance != null)
            InGameNotification.Instance.ShowWarning("Hết bục trống! Mở thêm bục hoặc cất bớt rối.");

        return false;
    }

    public void DeployPuppet(PuppetData data)
    {
        TryDeployPuppet(data, null);
    }

    public void RecallPuppet(PuppetData data)
    {
        if (data == null || !activePuppets.Contains(data)) return;

        if (stageSlots != null)
        {
            for (int i = 0; i < stageSlots.Length; i++)
            {
                if (stageSlots[i] != null && stageSlots[i].currentPuppet == data)
                {
                    stageSlots[i].RemovePuppet();
                    break;
                }
            }
        }

        activePuppets.Remove(data);
        RecalculateAllBuffs();
    }

    public bool IsScenarioComboActive(int scenarioId)
    {
        return activeComboScenarios.Contains(scenarioId);
    }

    /// <summary>
    /// TÍNH TỔNG BUFF (NẾU RỐI HỎNG -> HỦY 100% BUFF VỀ GỐC)
    /// </summary>
    public void RecalculateAllBuffs()
    {
        // 1. RỐI HỎNG: MẤT HẾT MỌI LOẠI BUFF RỐI VÀ COMBO VỞ KỊCH
        if (PuppetWorkshopManager.Instance != null && PuppetWorkshopManager.Instance.isPuppetBroken)
        {
            totalTicketMultiplier = 1f;       // Giá vé về 100% gốc, không có bonus
            totalTipChanceBonus = 0f;          // Tỷ lệ tip về gốc của khách, không có bonus rối
            totalTipAmountMultiplier = 1f;     // Giá trị tip về gốc, không nhân thêm
            totalServiceTimeReduction = 0f;    // Không giảm thời gian soát vé
            totalExtraCapacity = 0;            // Không cộng thêm sức chứa
            activeComboScenarios.Clear();

            if (TopBarController.Instance != null)
            {
                TopBarController.Instance.UpdateEconomyUI();
            }
            return;
        }

        // 2. RỐI BÌNH THƯỜNG: TÍNH BUFF BÌNH THƯỜNG
        float pTicketBonus = 0f;
        float pTipChance = 0f;
        float pTipAmount = 0f;
        float pServiceReduction = 0f;
        int pCapacity = 0;

        Dictionary<int, int> scenarioCounts = new Dictionary<int, int>();

        foreach (var p in activePuppets)
        {
            if (p != null)
            {
                if (p.buffStats != null)
                {
                    pTicketBonus += p.buffStats.ticketBonusPercent;
                    pTipChance += p.buffStats.tipChanceBonus;
                    pTipAmount += p.buffStats.tipAmountBonusPercent;
                    pServiceReduction += p.buffStats.serviceTimeReduction;
                    pCapacity += p.buffStats.extraCapacity;
                }

                if (!scenarioCounts.ContainsKey(p.scenarioId))
                    scenarioCounts[p.scenarioId] = 0;
                scenarioCounts[p.scenarioId]++;
            }
        }

        activeComboScenarios.Clear();
        float scenarioTicketBonus = 0f;
        float scenarioTipChanceBonus = 0f;
        float scenarioTipAmountBonus = 0f;
        float scenarioServiceReduction = 0f;
        int scenarioExtraCapacity = 0;

        foreach (var pair in scenarioCounts)
        {
            if (pair.Value >= 2)
            {
                activeComboScenarios.Add(pair.Key);

                ScenarioDefinition def = availableScenarios.Find(s => s.scenarioId == pair.Key);
                if (def != null)
                {
                    scenarioTicketBonus += def.comboTicketBonus;
                    scenarioTipChanceBonus += def.comboTipChanceBonus;
                    scenarioTipAmountBonus += def.comboTipAmountBonus;
                    scenarioServiceReduction += def.comboServiceReduction;
                    scenarioExtraCapacity += def.comboExtraCapacity;
                }
            }
        }

        totalTicketMultiplier = 1f + pTicketBonus + scenarioTicketBonus;
        totalTipChanceBonus = pTipChance + scenarioTipChanceBonus;
        totalTipAmountMultiplier = 1f + pTipAmount + scenarioTipAmountBonus;
        totalServiceTimeReduction = pServiceReduction + scenarioServiceReduction;
        totalExtraCapacity = pCapacity + scenarioExtraCapacity;

        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.UpdateEconomyUI();
        }
    }

    void OnValidate()
    {
        RecalculateAllBuffs();
    }
}
}
