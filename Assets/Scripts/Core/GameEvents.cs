using System;

namespace RoiRit.Core
{
    /// <summary>
    /// Centralized Event Aggregator (Observer Pattern) for loosely coupled game communication.
    /// </summary>
    public static class GameEvents
    {
        // Economy Events
        public static event Action<double, double, string> OnMoneyChanged; // currentMoney, delta, source
        public static event Action<int> OnTicketPriceChanged;
        public static event Action<int> OnFameStarsChanged; // 0 to 5 stars

        // Workshop Events
        public static event Action<float> OnToHeStockChanged; // 0.0 to 1.0
        public static event Action<float, bool> OnPuppetDurabilityChanged; // durability (0 to 1), isBroken

        // Show Events
        public static event Action<bool> OnShowStateChanged; // isGameStarted
        public static event Action OnShowClimax; // When show finishes full progress
        public static event Action<int> OnAudienceCountChanged; // insideAudience count

        // Puppet Stage Events
        public static event Action<int> OnSlotUnlocked;
        public static event Action OnPuppetBuffsRecalculated;

        // Staff Events
        public static event Action<int, bool> OnStaffHired; // staffIndex, isHired
        public static event Action<int, int> OnStaffUpgraded; // staffIndex, newLevel

        // UI Modal Events
        public static event Action<string> OnOpenModalRequested;
        public static event Action OnCloseAllModalsRequested;

        // Triggers
        public static void TriggerMoneyChanged(double current, double delta, string source) 
            => OnMoneyChanged?.Invoke(current, delta, source);

        public static void TriggerTicketPriceChanged(int price) 
            => OnTicketPriceChanged?.Invoke(price);

        public static void TriggerFameStarsChanged(int stars) 
            => OnFameStarsChanged?.Invoke(stars);

        public static void TriggerToHeStockChanged(float stock) 
            => OnToHeStockChanged?.Invoke(stock);

        public static void TriggerPuppetDurabilityChanged(float durability, bool isBroken) 
            => OnPuppetDurabilityChanged?.Invoke(durability, isBroken);

        public static void TriggerShowStateChanged(bool running) 
            => OnShowStateChanged?.Invoke(running);

        public static void TriggerShowClimax() 
            => OnShowClimax?.Invoke();

        public static void TriggerAudienceCountChanged(int count) 
            => OnAudienceCountChanged?.Invoke(count);

        public static void TriggerSlotUnlocked(int slotIndex) 
            => OnSlotUnlocked?.Invoke(slotIndex);

        public static void TriggerPuppetBuffsRecalculated() 
            => OnPuppetBuffsRecalculated?.Invoke();

        public static void TriggerStaffHired(int staffIndex, bool hired) 
            => OnStaffHired?.Invoke(staffIndex, hired);

        public static void TriggerStaffUpgraded(int staffIndex, int level) 
            => OnStaffUpgraded?.Invoke(staffIndex, level);

        public static void TriggerOpenModal(string modalName) 
            => OnOpenModalRequested?.Invoke(modalName);

        public static void TriggerCloseAllModals() 
            => OnCloseAllModalsRequested?.Invoke();
    }
}
