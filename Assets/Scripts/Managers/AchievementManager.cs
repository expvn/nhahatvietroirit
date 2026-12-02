using System;
using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    public enum AchievementMetricType
    {
        GuestsServed,
        ToHeLevel,
        PuppetWorkshopLevel,
        SouvenirLevel,
        TotalStallSales,
        PuppetPerformancesStarted,
        SpecialPlaysStarted,
        UniqueSpecialPlaysCount,
        BonusCoinsCollected,
        MiniGamesCompleted,
        PeakMoneyReached
    }

    [Serializable]
    public class AchievementEntry
    {
        public string id;
        public string title;
        public string description;
        public AchievementMetricType metricType;
        public int targetValue;
        public int coinReward;

        [NonSerialized] public int currentValue;
        [NonSerialized] public bool isUnlocked;
        [NonSerialized] public bool isRewardClaimed;

        public float ProgressRatio => targetValue > 0 ? Mathf.Clamp01((float)currentValue / targetValue) : 1f;
        public bool CanClaim => isUnlocked && !isRewardClaimed;
    }

    /// <summary>
    /// Tracks player milestones and missions across guests served, stall upgrades,
    /// water puppet performances, special plays, bonus pickups, minigames, and treasury wealth.
    /// </summary>
    public class AchievementManager : Singleton<AchievementManager>
    {
        private readonly List<AchievementEntry> _achievements = new List<AchievementEntry>();
        private readonly HashSet<string> _playedSpecialPlayTitles = new HashSet<string>();

        private int _guestsServed;
        private int _totalStallSales;
        private int _puppetPerformancesStarted;
        private int _specialPlaysStarted;
        private int _bonusCoinsCollected;
        private int _miniGamesCompleted;
        private int _peakMoneyReached;

        public IReadOnlyList<AchievementEntry> Achievements => _achievements;

        protected override void Awake()
        {
            base.Awake();
            BuildDefaultAchievements();
        }

        private void OnEnable()
        {
            GameEvents.OnGuestServed += HandleGuestServed;
            GameEvents.OnStallSaleCompleted += HandleStallSaleCompleted;
            GameEvents.OnStallUpgraded += HandleStallUpgraded;
            GameEvents.OnPuppetPerformanceStarted += HandlePuppetStarted;
            GameEvents.OnPlayShowStarted += HandleSpecialPlayStarted;
            GameEvents.OnBonusCoinCollected += HandleBonusCoinCollected;
            GameEvents.OnMiniGameCompleted += HandleMiniGameCompleted;
            GameEvents.OnMoneyChanged += HandleMoneyChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGuestServed -= HandleGuestServed;
            GameEvents.OnStallSaleCompleted -= HandleStallSaleCompleted;
            GameEvents.OnStallUpgraded -= HandleStallUpgraded;
            GameEvents.OnPuppetPerformanceStarted -= HandlePuppetStarted;
            GameEvents.OnPlayShowStarted -= HandleSpecialPlayStarted;
            GameEvents.OnBonusCoinCollected -= HandleBonusCoinCollected;
            GameEvents.OnMiniGameCompleted -= HandleMiniGameCompleted;
            GameEvents.OnMoneyChanged -= HandleMoneyChanged;
        }

        private void Start()
        {
            if (EconomyManager.Instance != null)
            {
                _peakMoneyReached = Mathf.RoundToInt((float)EconomyManager.Instance.CurrentMoney);
            }
            EvaluateAllAchievements(notifyNewUnlock: false);
        }

        private void BuildDefaultAchievements()
        {
            if (_achievements.Count > 0) return;

            AddDef("guests_15", "Khách Ghé Đầu Tiên", "Phục vụ 15 lượt khách mua vé vào rạp.", AchievementMetricType.GuestsServed, 15, 15);
            AddDef("guests_50", "Rạp Rối Nhộn Nhịp", "Phục vụ 50 lượt khách mua vé vào rạp.", AchievementMetricType.GuestsServed, 50, 30);
            AddDef("guests_100", "Tiếng Lành Đồn Xa", "Phục vụ 100 lượt khách mua vé vào rạp.", AchievementMetricType.GuestsServed, 100, 50);
            AddDef("guests_250", "Ngày Hội Làng Rối", "Phục vụ 250 lượt khách mua vé vào rạp.", AchievementMetricType.GuestsServed, 250, 90);
            AddDef("guests_500", "Danh Tiếng Bốn Phương", "Phục vụ 500 lượt khách mua vé vào rạp.", AchievementMetricType.GuestsServed, 500, 150);

            AddDef("tohe_lv3", "Thợ Lành Nghề Tò He", "Nâng cấp Quầy Tò He đạt Cấp 3.", AchievementMetricType.ToHeLevel, 3, 25);
            AddDef("tohe_lv10", "Nghệ Nhân Tò He Xuân La", "Nâng cấp Quầy Tò He lên Cấp 10 (Nghệ Nhân).", AchievementMetricType.ToHeLevel, 10, 150);

            AddDef("puppet_lv3", "Thợ Mộc Vững Tay", "Nâng cấp Xưởng Rối Nước đạt Cấp 3.", AchievementMetricType.PuppetWorkshopLevel, 3, 25);
            AddDef("puppet_lv10", "Bậc Thầy Tạc Rối", "Nâng cấp Xưởng Rối Nước lên Cấp 10 (Nghệ Nhân).", AchievementMetricType.PuppetWorkshopLevel, 10, 150);

            AddDef("souvenir_lv3", "Sạp Quà Đông Khách", "Nâng cấp Cửa Hàng Quà Lưu Niệm đạt Cấp 3.", AchievementMetricType.SouvenirLevel, 3, 25);
            AddDef("souvenir_lv10", "Đại Lý Hồn Quê", "Nâng cấp Quà Lưu Niệm lên Cấp 10 (Nghệ Nhân).", AchievementMetricType.SouvenirLevel, 10, 150);

            AddDef("sales_30", "Buôn May Bán Đắt", "Bán thành công 30 món hàng ở các quầy truyền thống.", AchievementMetricType.TotalStallSales, 30, 25);
            AddDef("sales_120", "Chợ Quê Tấp Nập", "Bán thành công 120 món hàng ở các quầy truyền thống.", AchievementMetricType.TotalStallSales, 120, 60);

            AddDef("puppets_3", "Mở Màn Thủy Đình", "Mời con rối lên biểu diễn 3 lượt trên mặt ao.", AchievementMetricType.PuppetPerformancesStarted, 3, 20);
            AddDef("puppets_15", "Đoàn Rối Sung Sức", "Tổ chức 15 lượt biểu diễn con rối đơn.", AchievementMetricType.PuppetPerformancesStarted, 15, 60);

            AddDef("play_1", "Đêm Hội Công Diễn", "Tổ chức thành công 1 vở diễn đặc biệt quy mô lớn.", AchievementMetricType.SpecialPlaysStarted, 1, 45);
            AddDef("play_all3", "Trọn Bộ Tam Tích Cổ", "Công diễn đủ cả 3 vở diễn đặc biệt của rạp hát.", AchievementMetricType.UniqueSpecialPlaysCount, 3, 120);

            AddDef("bonus_15", "Bàn Tay Nhanh Nhẹn", "Click nhặt 15 đồng xu thưởng rơi trên bản đồ.", AchievementMetricType.BonusCoinsCollected, 15, 30);
            AddDef("minigame_5", "Giữ Lửa Làng Nghề", "Hoàn thành 5 lượt minigame Nặn Tò He hoặc Tu Sửa Rối.", AchievementMetricType.MiniGamesCompleted, 5, 25);

            AddDef("wealth_500", "Khởi Nghiệp Vững Vàng", "Tích lũy ngân quỹ chạm mốc 500đ.", AchievementMetricType.PeakMoneyReached, 500, 30);
            AddDef("wealth_2000", "Phú Hộ Thủy Đình", "Tích lũy ngân quỹ đạt cột mốc 2.000đ.", AchievementMetricType.PeakMoneyReached, 2000, 200);
        }

        private void AddDef(string id, string title, string desc, AchievementMetricType metric, int target, int reward)
        {
            _achievements.Add(new AchievementEntry
            {
                id = id,
                title = title,
                description = desc,
                metricType = metric,
                targetValue = target,
                coinReward = reward
            });
        }

        private void HandleGuestServed()
        {
            _guestsServed++;
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandleStallSaleCompleted(StallType stall, int earned)
        {
            _totalStallSales++;
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandleStallUpgraded(StallType stall, int newLevel)
        {
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandlePuppetStarted(string puppetName, int slotIndex, float dur)
        {
            _puppetPerformancesStarted++;
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandleSpecialPlayStarted(string playTitle, float dur)
        {
            _specialPlaysStarted++;
            if (!string.IsNullOrEmpty(playTitle))
            {
                _playedSpecialPlayTitles.Add(playTitle);
            }
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandleBonusCoinCollected(int amount)
        {
            _bonusCoinsCollected++;
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandleMiniGameCompleted(string gameId)
        {
            _miniGamesCompleted++;
            EvaluateAllAchievements(notifyNewUnlock: true);
        }

        private void HandleMoneyChanged(double currentMoney, double delta, string source)
        {
            int moneyInt = Mathf.RoundToInt((float)currentMoney);
            if (moneyInt > _peakMoneyReached)
            {
                _peakMoneyReached = moneyInt;
                EvaluateAllAchievements(notifyNewUnlock: true);
            }
        }

        private int ReadMetricValue(AchievementMetricType metric)
        {
            return metric switch
            {
                AchievementMetricType.GuestsServed => _guestsServed,
                AchievementMetricType.ToHeLevel => StallManager.Instance?.GetStallData(StallType.ToHe)?.skillLevel ?? 1,
                AchievementMetricType.PuppetWorkshopLevel => StallManager.Instance?.GetStallData(StallType.PuppetWorkshop)?.skillLevel ?? 1,
                AchievementMetricType.SouvenirLevel => StallManager.Instance?.GetStallData(StallType.Souvenir)?.skillLevel ?? 1,
                AchievementMetricType.TotalStallSales => _totalStallSales,
                AchievementMetricType.PuppetPerformancesStarted => _puppetPerformancesStarted,
                AchievementMetricType.SpecialPlaysStarted => _specialPlaysStarted,
                AchievementMetricType.UniqueSpecialPlaysCount => _playedSpecialPlayTitles.Count,
                AchievementMetricType.BonusCoinsCollected => _bonusCoinsCollected,
                AchievementMetricType.MiniGamesCompleted => _miniGamesCompleted,
                AchievementMetricType.PeakMoneyReached => _peakMoneyReached,
                _ => 0
            };
        }

        public void EvaluateAllAchievements(bool notifyNewUnlock)
        {
            bool changed = false;

            for (int i = 0; i < _achievements.Count; i++)
            {
                AchievementEntry entry = _achievements[i];
                int latest = ReadMetricValue(entry.metricType);
                if (latest != entry.currentValue)
                {
                    entry.currentValue = latest;
                    changed = true;
                }

                if (!entry.isUnlocked && entry.currentValue >= entry.targetValue)
                {
                    entry.isUnlocked = true;
                    changed = true;
                    if (notifyNewUnlock && InGameNotification.Instance != null)
                    {
                        InGameNotification.Instance.ShowSuccess($"Đạt thành tựu: {entry.title}! (+{entry.coinReward}đ)");
                    }
                }
            }

            if (changed)
            {
                GameEvents.TriggerAchievementsUpdated();
            }
        }

        public bool TryClaimReward(string achievementId)
        {
            for (int i = 0; i < _achievements.Count; i++)
            {
                AchievementEntry entry = _achievements[i];
                if (entry.id != achievementId || !entry.CanClaim) continue;

                entry.isRewardClaimed = true;
                if (EconomyManager.Instance != null && entry.coinReward > 0)
                {
                    EconomyManager.Instance.AddMoney(entry.coinReward, "Thành Tựu");
                }
                if (InGameNotification.Instance != null)
                {
                    InGameNotification.Instance.ShowSuccess($"Nhận thưởng '{entry.title}': +{entry.coinReward}đ!");
                }

                GameEvents.TriggerAchievementsUpdated();
                return true;
            }
            return false;
        }

        public int ClaimAllReadyRewards()
        {
            int totalClaimed = 0;
            int totalCoins = 0;

            for (int i = 0; i < _achievements.Count; i++)
            {
                AchievementEntry entry = _achievements[i];
                if (!entry.CanClaim) continue;

                entry.isRewardClaimed = true;
                totalClaimed++;
                totalCoins += entry.coinReward;
            }

            if (totalClaimed > 0)
            {
                if (EconomyManager.Instance != null && totalCoins > 0)
                {
                    EconomyManager.Instance.AddMoney(totalCoins, "Thành Tựu");
                }
                if (InGameNotification.Instance != null)
                {
                    InGameNotification.Instance.ShowSuccess($"Đã nhận {totalClaimed} thành tựu: +{totalCoins}đ!");
                }
                GameEvents.TriggerAchievementsUpdated();
            }

            return totalClaimed;
        }

        public int GetUnlockedCount()
        {
            int count = 0;
            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].isUnlocked) count++;
            }
            return count;
        }

        public int GetClaimableCount()
        {
            int count = 0;
            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].CanClaim) count++;
            }
            return count;
        }
    }
}
