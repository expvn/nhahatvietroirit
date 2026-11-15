using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    [System.Serializable]
    public class UpgradeBranchData
    {
        public string branchName = "Nhánh Nâng Cấp";
        public int currentLevel = 0;
        public int maxLevel = 10;
        public double[] upgradeCosts;
        public float[] statValues;

        public bool IsMaxLevel() => currentLevel >= maxLevel;

        public double GetNextCost()
        {
            if (upgradeCosts != null && currentLevel >= 0 && currentLevel < upgradeCosts.Length)
                return upgradeCosts[currentLevel];
            return 50000;
        }

        public float GetCurrentValue(float fallback = 0f)
        {
            if (currentLevel <= 0) return fallback;
            int idx = currentLevel - 1;
            if (statValues != null && idx >= 0 && idx < statValues.Length)
                return statValues[idx];
            return fallback;
        }
    }

    public class StageUpgradeManager : Singleton<StageUpgradeManager>
    {
        [Header("1. LƯỢT KHÁCH (Capacity)")]
        public UpgradeBranchData capacityUpgrade = new UpgradeBranchData
        {
            branchName = "Lượt khách",
            currentLevel = 0,
            maxLevel = 10,
            upgradeCosts = new double[] { 5000, 15000, 35000, 70000, 120000, 200000, 350000, 600000, 1000000, 2000000 },
            statValues = new float[] { 5, 8, 12, 16, 22, 30, 40, 55, 75, 100 }
        };

        [Header("2. GIÁ VÉ (Ticket Price)")]
        public UpgradeBranchData ticketPriceUpgrade = new UpgradeBranchData
        {
            branchName = "Giá vé",
            currentLevel = 0,
            maxLevel = 10,
            upgradeCosts = new double[] { 10000, 25000, 50000, 100000, 200000, 400000, 800000, 1500000, 3000000, 6000000 },
            statValues = new float[] { 500, 700, 1000, 1500, 2200, 3200, 4500, 6500, 9000, 13000 }
        };

        [Header("3. TỐC ĐỘ (Service Speed)")]
        public UpgradeBranchData speedUpgrade = new UpgradeBranchData
        {
            branchName = "Tốc độ",
            currentLevel = 0,
            maxLevel = 10,
            upgradeCosts = new double[] { 8000, 20000, 45000, 90000, 180000, 350000, 700000, 1300000, 2500000, 5000000 },
            statValues = new float[] { 0.8f, 0.72f, 0.65f, 0.58f, 0.5f, 0.43f, 0.36f, 0.3f, 0.24f, 0.18f }
        };

        [Header("4. CHỖ DIỄN (Stage Slots)")]
        public UpgradeBranchData slotUpgrade = new UpgradeBranchData
        {
            branchName = "Chỗ diễn",
            currentLevel = 1,
            maxLevel = 6,
            upgradeCosts = new double[] { 1000, 5000, 15000, 50000, 150000, 500000 },
            statValues = new float[] { 1, 2, 3, 4, 5, 6 }
        };

        public int CurrentFameStars { get; private set; } = 0;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            ApplyAllUpgrades();
        }

        public bool UpgradeBranch(UpgradeBranchData branch)
        {
            if (branch.IsMaxLevel()) return false;
            double cost = branch.GetNextCost();

            bool paid = EconomyManager.Instance != null ? EconomyManager.Instance.SpendMoney(cost) :
                        (TopBarController.Instance != null && TopBarController.Instance.SpendMoney(cost));

            if (paid)
            {
                branch.currentLevel++;
                ApplyAllUpgrades();
                return true;
            }
            return false;
        }

        public void ApplyAllUpgrades()
        {
            // 1. Capacity
            if (ShowManager.Instance != null)
            {
                int cap = Mathf.RoundToInt(capacityUpgrade.GetCurrentValue(5));
                ShowManager.Instance.audiencePerLevel = cap;
                ShowManager.Instance.currentLevel = capacityUpgrade.currentLevel > 0 ? capacityUpgrade.currentLevel : 1;
            }

            // 2. Ticket Price
            int currentTicket = Mathf.RoundToInt(ticketPriceUpgrade.GetCurrentValue(500));
            if (ShowManager.Instance != null)
            {
                ShowManager.Instance.currentTicketPrice = currentTicket;
            }
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.SetBaseTicketPrice(currentTicket);
            }
            if (TopBarController.Instance != null)
            {
                TopBarController.Instance.SetTicketPrice(currentTicket);
            }

            // 3. Service Speed
            if (ShowManager.Instance != null)
            {
                ShowManager.Instance.serviceInterval = speedUpgrade.GetCurrentValue(0.6f);
            }

            // 4. Slots
            if (PuppetStageManager.Instance != null)
            {
                PuppetStageManager.Instance.currentUnlockedSlots = Mathf.Max(1, slotUpgrade.currentLevel);
                PuppetStageManager.Instance.RefreshStageSlots();
                PuppetStageManager.Instance.RecalculateAllBuffs();
            }

            // 5. Stars
            UpdateFameStars();
        }

        private void UpdateFameStars()
        {
            int total = capacityUpgrade.currentLevel + ticketPriceUpgrade.currentLevel + speedUpgrade.currentLevel + slotUpgrade.currentLevel;
            int max = capacityUpgrade.maxLevel + ticketPriceUpgrade.maxLevel + speedUpgrade.maxLevel + slotUpgrade.maxLevel;

            if (max <= 0) return;
            float ratio = (float)total / max;

            int stars = 0;
            if (ratio >= 1.0f) stars = 5;
            else if (ratio >= 0.75f) stars = 4;
            else if (ratio >= 0.50f) stars = 3;
            else if (ratio >= 0.25f) stars = 2;
            else if (ratio > 0.05f) stars = 1;

            CurrentFameStars = stars;
            GameEvents.TriggerFameStarsChanged(stars);

            if (TopBarController.Instance != null)
            {
                TopBarController.Instance.SetStars(stars);
            }
        }
    }
}
