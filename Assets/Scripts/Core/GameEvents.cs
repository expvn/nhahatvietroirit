using System;
using UnityEngine;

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
        public static event Action<Vector3, int, string> OnWorldCoinEarned; // worldPos, coinAmount, label

        // Workshop & Stall Events
        public static event Action<float> OnToHeStockChanged;
        public static event Action<float, bool> OnPuppetDurabilityChanged;
        public static event Action<StallType> OnStallDataUpdated;
        public static event Action<StallType, int> OnStallSaleCompleted; // stall, coinsEarned
        public static event Action<StallType, int> OnStallUpgraded; // stall, newLevel

        // Show Events
        public static event Action<bool> OnShowStateChanged; // isGameStarted
        public static event Action OnShowClimax;
        public static event Action<int> OnAudienceCountChanged;

        // Puppet Stage & Play Events
        public static event Action<int> OnSlotUnlocked;
        public static event Action OnPuppetBuffsRecalculated;
        public static event Action OnStageScheduleUpdated;
        public static event Action<string, int, float> OnPuppetPerformanceStarted;
        public static event Action<string, int> OnPuppetPerformanceEnded;
        public static event Action<string, float> OnPlayShowStarted;
        public static event Action<string> OnPlayShowEnded;

        // Staff Events
        public static event Action<int, bool> OnStaffHired;
        public static event Action<int, int> OnStaffUpgraded;

        // UI Modal & Achievement Events
        public static event Action<string> OnOpenModalRequested;
        public static event Action OnCloseAllModalsRequested;
        public static event Action OnGuestServed;
        public static event Action<int> OnBonusCoinCollected;
        public static event Action<string> OnMiniGameCompleted;
        public static event Action OnAchievementsUpdated;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearAllSubscribersOnEnterPlayMode()
        {
            OnMoneyChanged = null;
            OnTicketPriceChanged = null;
            OnFameStarsChanged = null;
            OnWorldCoinEarned = null;
            OnToHeStockChanged = null;
            OnPuppetDurabilityChanged = null;
            OnStallDataUpdated = null;
            OnStallSaleCompleted = null;
            OnStallUpgraded = null;
            OnShowStateChanged = null;
            OnShowClimax = null;
            OnAudienceCountChanged = null;
            OnSlotUnlocked = null;
            OnPuppetBuffsRecalculated = null;
            OnStageScheduleUpdated = null;
            OnPuppetPerformanceStarted = null;
            OnPuppetPerformanceEnded = null;
            OnPlayShowStarted = null;
            OnPlayShowEnded = null;
            OnStaffHired = null;
            OnStaffUpgraded = null;
            OnOpenModalRequested = null;
            OnCloseAllModalsRequested = null;
            OnGuestServed = null;
            OnBonusCoinCollected = null;
            OnMiniGameCompleted = null;
            OnAchievementsUpdated = null;
        }

        // Triggers
        public static void TriggerMoneyChanged(double current, double delta, string source)
            => OnMoneyChanged?.Invoke(current, delta, source);

        public static void TriggerTicketPriceChanged(int price)
            => OnTicketPriceChanged?.Invoke(price);

        public static void TriggerFameStarsChanged(int stars)
            => OnFameStarsChanged?.Invoke(stars);

        public static void TriggerWorldCoinEarned(Vector3 worldPos, int coinAmount, string label)
            => OnWorldCoinEarned?.Invoke(worldPos, coinAmount, label);

        public static void TriggerToHeStockChanged(float stock)
            => OnToHeStockChanged?.Invoke(stock);

        public static void TriggerPuppetDurabilityChanged(float durability, bool isBroken)
            => OnPuppetDurabilityChanged?.Invoke(durability, isBroken);

        public static void TriggerStallDataUpdated(StallType stall)
            => OnStallDataUpdated?.Invoke(stall);

        public static void TriggerStallSaleCompleted(StallType stall, int coinsEarned)
            => OnStallSaleCompleted?.Invoke(stall, coinsEarned);

        public static void TriggerStallUpgraded(StallType stall, int newLevel)
            => OnStallUpgraded?.Invoke(stall, newLevel);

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

        public static void TriggerStageScheduleUpdated()
            => OnStageScheduleUpdated?.Invoke();

        public static void TriggerPuppetPerformanceStarted(string puppetName, int slotIndex, float durationSeconds)
            => OnPuppetPerformanceStarted?.Invoke(puppetName, slotIndex, durationSeconds);

        public static void TriggerPuppetPerformanceEnded(string puppetName, int slotIndex)
            => OnPuppetPerformanceEnded?.Invoke(puppetName, slotIndex);

        public static void TriggerPlayShowStarted(string playTitle, float durationSeconds)
            => OnPlayShowStarted?.Invoke(playTitle, durationSeconds);

        public static void TriggerPlayShowEnded(string playTitle)
            => OnPlayShowEnded?.Invoke(playTitle);

        public static void TriggerStaffHired(int staffIndex, bool hired)
            => OnStaffHired?.Invoke(staffIndex, hired);

        public static void TriggerStaffUpgraded(int staffIndex, int level)
            => OnStaffUpgraded?.Invoke(staffIndex, level);

        public static void TriggerOpenModal(string modalName)
            => OnOpenModalRequested?.Invoke(modalName);

        public static void TriggerCloseAllModals()
            => OnCloseAllModalsRequested?.Invoke();

        public static void TriggerGuestServed()
            => OnGuestServed?.Invoke();

        public static void TriggerBonusCoinCollected(int amount)
            => OnBonusCoinCollected?.Invoke(amount);

        public static void TriggerMiniGameCompleted(string gameId)
            => OnMiniGameCompleted?.Invoke(gameId);

        public static void TriggerAchievementsUpdated()
            => OnAchievementsUpdated?.Invoke();
    }
}
