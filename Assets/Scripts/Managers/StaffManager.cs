using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    public class StaffManager : Singleton<StaffManager>
    {
        public const int MAX_LEVEL = 4;

        [Header("=== HIRE COSTS ===")]
        public double toHeHireCost = 15000;
        public double puppetHireCost = 25000;
        public double souvenirHireCost = 20000;

        [Header("=== HIRE STATUS ===")]
        public bool isToHeHired = false;
        public bool isPuppetHired = false;
        public bool isSouvenirHired = false;

        [Header("=== 1. BÀ CỤ TÒ HE ===")]
        public float baseToHeDelay = 60f;
        public int toHeLevel = 0;
        public double[] toHeUpgradeCosts = new double[4] { 20000, 35000, 60000, 100000 };
        private float toHeTimer = 0f;
        private bool isWaitingCraftToHe = false;

        [Header("=== 2. BÁC THỢ SỬA RỐI ===")]
        public float basePuppetDelay = 60f;
        public int puppetRepairLevel = 0;
        public double[] puppetUpgradeCosts = new double[4] { 30000, 50000, 85000, 150000 };
        private float puppetTimer = 0f;
        private bool isWaitingRepairPuppet = false;

        [Header("=== 3. CÔ BÁN ĐỒ LƯU NIỆM ===")]
        public int souvenirLevel = 0;
        public double[] souvenirUpgradeCosts = new double[4] { 25000, 45000, 75000, 120000 };
        public readonly float[] souvenirIntervals = { 30f, 25f, 20f, 15f, 10f };
        public readonly float[] souvenirPricePercents = { 0.10f, 0.1625f, 0.225f, 0.2875f, 0.35f };
        private float souvenirTimer = 0f;

        private void Update()
        {
            if (isToHeHired) HandleAutoToHe();
            if (isPuppetHired) HandleAutoPuppetRepair();
            if (isSouvenirHired) HandleSouvenirSales();
        }

        private void HandleAutoToHe()
        {
            if (WorkshopManager.Instance == null) return;
            float effectiveDelay = Mathf.Max(10f, baseToHeDelay - (toHeLevel * 10f));

            if (WorkshopManager.Instance.currentToHeStock <= 0.01f)
            {
                if (!isWaitingCraftToHe)
                {
                    isWaitingCraftToHe = true;
                    toHeTimer = effectiveDelay;
                }
                else
                {
                    toHeTimer -= Time.deltaTime;
                    if (toHeTimer <= 0f)
                    {
                        isWaitingCraftToHe = false;
                        WorkshopManager.Instance.OnToHeCraftedSuccess();
                    }
                }
            }
            else
            {
                isWaitingCraftToHe = false;
            }
        }

        private void HandleAutoPuppetRepair()
        {
            if (WorkshopManager.Instance == null) return;
            float effectiveDelay = Mathf.Max(10f, basePuppetDelay - (puppetRepairLevel * 10f));

            if (WorkshopManager.Instance.isPuppetBroken)
            {
                if (!isWaitingRepairPuppet)
                {
                    isWaitingRepairPuppet = true;
                    puppetTimer = effectiveDelay;
                }
                else
                {
                    puppetTimer -= Time.deltaTime;
                    if (puppetTimer <= 0f)
                    {
                        isWaitingRepairPuppet = false;
                        WorkshopManager.Instance.OnPuppetRepairedSuccess();
                    }
                }
            }
            else
            {
                isWaitingRepairPuppet = false;
            }
        }

        private void HandleSouvenirSales()
        {
            if (ShowManager.Instance != null && !ShowManager.Instance.isGameStarted) return;

            int clamped = Mathf.Clamp(souvenirLevel, 0, MAX_LEVEL);
            float interval = souvenirIntervals[clamped];

            souvenirTimer += Time.deltaTime;
            if (souvenirTimer >= interval)
            {
                souvenirTimer = 0f;
                SellSouvenir();
            }
        }

        private void SellSouvenir()
        {
            int ticketPrice = ShowManager.Instance != null ? ShowManager.Instance.GetEffectiveTicketPrice() : 1000;
            int clamped = Mathf.Clamp(souvenirLevel, 0, MAX_LEVEL);
            float percent = souvenirPricePercents[clamped];
            int income = Mathf.Max(100, Mathf.RoundToInt(ticketPrice * percent));

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(income, "Đồ Lưu Niệm");
            }
            else if (TopBarController.Instance != null)
            {
                TopBarController.Instance.AddMoney(income);
            }
        }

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

            bool paid = EconomyManager.Instance != null ? EconomyManager.Instance.SpendMoney(cost) :
                        (TopBarController.Instance != null && TopBarController.Instance.SpendMoney(cost));

            if (paid)
            {
                switch (staffIndex)
                {
                    case 0: isToHeHired = true; break;
                    case 1: isPuppetHired = true; break;
                    case 2: isSouvenirHired = true; break;
                }
                GameEvents.TriggerStaffHired(staffIndex, true);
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
            bool paid = EconomyManager.Instance != null ? EconomyManager.Instance.SpendMoney(cost) :
                        (TopBarController.Instance != null && TopBarController.Instance.SpendMoney(cost));

            if (paid)
            {
                if (staffIndex == 0) toHeLevel++;
                else if (staffIndex == 1) puppetRepairLevel++;
                else if (staffIndex == 2) souvenirLevel++;

                GameEvents.TriggerStaffUpgraded(staffIndex, GetStaffLevel(staffIndex));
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
                case 0: return (level < toHeUpgradeCosts.Length) ? toHeUpgradeCosts[level] : 20000;
                case 1: return (level < puppetUpgradeCosts.Length) ? puppetUpgradeCosts[level] : 30000;
                case 2: return (level < souvenirUpgradeCosts.Length) ? souvenirUpgradeCosts[level] : 25000;
                default: return 0;
            }
        }
    }
}
