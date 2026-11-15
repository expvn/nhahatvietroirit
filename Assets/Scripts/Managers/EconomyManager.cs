using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    public class EconomyManager : Singleton<EconomyManager>
    {
        [Header("Starting Economy")]
        public double currentMoney = 100000;
        public int baseTicketPrice = 1000;

        public double CurrentMoney => currentMoney;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            GameEvents.TriggerMoneyChanged(currentMoney, 0, "Khởi tạo");
            GameEvents.TriggerTicketPriceChanged(baseTicketPrice);
        }

        public void AddMoney(double amount, string source = "Doanh thu")
        {
            if (amount <= 0) return;

            currentMoney += amount;
            GameEvents.TriggerMoneyChanged(currentMoney, amount, source);

            // Also synchronize with legacy TopBarController if present
            if (TopBarController.Instance != null && TopBarController.Instance.currentMoney != currentMoney)
            {
                TopBarController.Instance.currentMoney = currentMoney;
                TopBarController.Instance.UpdateEconomyUI();
            }
        }

        public bool SpendMoney(double amount)
        {
            if (amount <= 0) return true;

            if (currentMoney >= amount)
            {
                currentMoney -= amount;
                GameEvents.TriggerMoneyChanged(currentMoney, -amount, "Chi tiêu");

                if (TopBarController.Instance != null)
                {
                    TopBarController.Instance.currentMoney = currentMoney;
                    TopBarController.Instance.UpdateEconomyUI();
                }
                return true;
            }

            return false;
        }

        public bool HasEnoughMoney(double amount)
        {
            return currentMoney >= amount;
        }

        public void SetBaseTicketPrice(int price)
        {
            baseTicketPrice = Mathf.Max(100, price);
            GameEvents.TriggerTicketPriceChanged(baseTicketPrice);
        }

        public static string FormatCurrency(double amount)
        {
            if (amount >= 1_000_000_000)
                return (amount / 1_000_000_000D).ToString("0.#") + "B";
            if (amount >= 1_000_000)
                return (amount / 1_000_000D).ToString("0.#") + "M";
            if (amount >= 1_000)
                return (amount / 1_000D).ToString("0.#") + "K";

            return amount.ToString("N0");
        }
    }
}
