using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    public class EconomyManager : Singleton<EconomyManager>
    {
        [Header("Starting Economy")]
        public double currentMoney = 50;
        public int baseTicketPrice = 4;

        public double CurrentMoney => currentMoney;

        protected override void Awake()
        {
            base.Awake();
            // Clamp unreasonable legacy serialized values cleanly to balanced starting values
            if (currentMoney > 10000)
            {
                currentMoney = 50;
            }
            if (baseTicketPrice > 100 || baseTicketPrice <= 0)
            {
                baseTicketPrice = 4;
            }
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

            if (TopBarController.Instance != null && TopBarController.Instance.currentMoney != currentMoney)
            {
                TopBarController.Instance.currentMoney = currentMoney;
                TopBarController.Instance.UpdateEconomyUI();
            }
        }

        public void AddMoneyAtWorldPosition(int amount, Vector3 worldPos, string source)
        {
            if (amount <= 0) return;
            AddMoney(amount, source);
            GameEvents.TriggerWorldCoinEarned(worldPos, amount, source);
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
            baseTicketPrice = Mathf.Max(1, price);
            GameEvents.TriggerTicketPriceChanged(baseTicketPrice);
        }

        public static string FormatCurrency(double amount)
        {
            if (amount >= 1_000_000_000)
                return (amount / 1_000_000_000D).ToString("0.#") + "B đ";
            if (amount >= 1_000_000)
                return (amount / 1_000_000D).ToString("0.#") + "M đ";

            return amount.ToString("N0") + "đ";
        }
    }
}
