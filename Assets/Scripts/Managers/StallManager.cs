using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    [System.Serializable]
    public class CraftStallRuntimeData
    {
        public StallType stallType;
        public string stallTitle;
        public string artisanTitle;
        [TextArea(3, 5)]
        public string artisanStory;
        public Sprite artisanPortrait;

        [Header("Base Reward Range (đ)")]
        public int baseMinReward = 2;
        public int baseMaxReward = 4;
        public float baseBuyChance = 0.28f;

        [Header("Runtime Progress")]
        [Range(1, StallManager.MAX_SKILL_LEVEL)]
        public int skillLevel = 1;
        public int totalSoldCount = 0;

        public bool IsArtisan => skillLevel >= StallManager.MAX_SKILL_LEVEL;

        public float CurrentBuyChance => Mathf.Clamp01(baseBuyChance + (skillLevel - 1) * 0.03f);
        public float NextBuyChance => Mathf.Clamp01(baseBuyChance + skillLevel * 0.03f);

        public int CurrentMinReward => baseMinReward + ((skillLevel - 1) / 2);
        public int CurrentMaxReward => baseMaxReward + (skillLevel / 2);
        public int NextMinReward => baseMinReward + (skillLevel / 2);
        public int NextMaxReward => baseMaxReward + ((skillLevel + 1) / 2);
    }

    public class StallManager : Singleton<StallManager>
    {
        public const int MAX_SKILL_LEVEL = 10;

        // Balanced upgrade thresholds & coin costs for 30+ min progression curve
        private static readonly int[] UPGRADE_COIN_COSTS = new int[]
        {
            40,   // Lv 1 -> 2
            80,   // Lv 2 -> 3
            140,  // Lv 3 -> 4
            220,  // Lv 4 -> 5
            320,  // Lv 5 -> 6
            440,  // Lv 6 -> 7
            580,  // Lv 7 -> 8
            750,  // Lv 8 -> 9
            960   // Lv 9 -> 10
        };

        private static readonly int[] SALES_REQUIREMENTS = new int[]
        {
            5,    // Lv 1 -> 2
            18,   // Lv 2 -> 3
            45,   // Lv 3 -> 4
            90,   // Lv 4 -> 5
            155,  // Lv 5 -> 6
            240,  // Lv 6 -> 7
            350,  // Lv 7 -> 8
            480,  // Lv 8 -> 9
            650   // Lv 9 -> 10
        };

        [Header("Artisan Portraits")]
        public Sprite portraitToHe;
        public Sprite portraitPuppetWorkshop;
        public Sprite portraitSouvenir;

        [Header("Stalls Configuration")]
        public CraftStallRuntimeData toHeStall;
        public CraftStallRuntimeData puppetWorkshopStall;
        public CraftStallRuntimeData souvenirStall;

        private readonly Dictionary<StallType, CraftStallRuntimeData> _stallMap = new Dictionary<StallType, CraftStallRuntimeData>();

        protected override void Awake()
        {
            base.Awake();
            InitializeStalls();
        }

        private void InitializeStalls()
        {
            toHeStall = EnsureStallData(
                toHeStall,
                StallType.ToHe,
                "Quầy Tò He Xuân La",
                "Thợ Nghề: Làm Tò He Truyền Thống",
                "Bà sinh ra tại làng nghề tò he Xuân La cổ truyền. Từ đôi bàn tay thoăn thoắt nhào bột gạo nếp, nhuộm từ sắc hoa quả tự nhiên, từng chú rồng, phượng, gà trống dân gian sống động ra đời. Tiếng cười reo vui của con trẻ bên sạp hàng chính là niềm vui lớn nhất đời người thợ nặn.",
                portraitToHe,
                baseMin: 2,
                baseMax: 4,
                baseChance: 0.28f
            );

            puppetWorkshopStall = EnsureStallData(
                puppetWorkshopStall,
                StallType.PuppetWorkshop,
                "Xưởng Mộc & Con Rối Nước",
                "Thợ Nghề: Thợ Rối Nước Truyền Thống",
                "Cả đời gắn bó với gỗ sung, gỗ mít bên bờ ao làng. Đôi tay gân guốc thoăn thoắt từng đường đục, tỉ mẩn quét từng lớp sơn son thếp vàng để chú Tễu, rồng vàng luôn tươi tắn, ngâm mình dưới nước mà không mục nát. Với ông, mỗi lần phục chế con rối là một lần thổi hồn cho nghệ thuật truyền thống của cha ông sống mãi.",
                portraitPuppetWorkshop,
                baseMin: 3,
                baseMax: 6,
                baseChance: 0.28f
            );

            souvenirStall = EnsureStallData(
                souvenirStall,
                StallType.Souvenir,
                "Cửa Hàng Quà Lưu Niệm",
                "Thợ Nghề: Đồ Lưu Niệm Truyền Thống",
                "Mỗi độ tan buổi diễn dưới mái Thủy đình, sạp hàng tre nhỏ của bà lại tấp nập tiếng cười ríu rít của trẻ thơ và du khách thập phương. Từng chiếc nón lá tí hon, chú rối que gỗ xinh xắn hay chiếc sáo trúc mộc mạc đều được bà gói ghém cẩn thận như gửi gắm một mảnh hồn quê, mang nét đẹp văn hóa Việt đi xa khắp muôn nơi.",
                portraitSouvenir,
                baseMin: 4,
                baseMax: 8,
                baseChance: 0.28f
            );

            _stallMap[StallType.ToHe] = toHeStall;
            _stallMap[StallType.PuppetWorkshop] = puppetWorkshopStall;
            _stallMap[StallType.Souvenir] = souvenirStall;
        }

        private CraftStallRuntimeData EnsureStallData(
            CraftStallRuntimeData existing,
            StallType type,
            string title,
            string artisanTitle,
            string story,
            Sprite fallbackPortrait,
            int baseMin,
            int baseMax,
            float baseChance)
        {
            if (existing == null) existing = new CraftStallRuntimeData();
            existing.stallType = type;
            if (string.IsNullOrEmpty(existing.stallTitle)) existing.stallTitle = title;
            if (string.IsNullOrEmpty(existing.artisanTitle)) existing.artisanTitle = artisanTitle;
            if (string.IsNullOrEmpty(existing.artisanStory)) existing.artisanStory = story;
            if (existing.artisanPortrait == null) existing.artisanPortrait = fallbackPortrait;
            existing.baseMinReward = baseMin;
            existing.baseMaxReward = baseMax;
            existing.baseBuyChance = baseChance;
            existing.skillLevel = Mathf.Clamp(existing.skillLevel < 1 ? 1 : existing.skillLevel, 1, MAX_SKILL_LEVEL);
            return existing;
        }

        public CraftStallRuntimeData GetStallData(StallType type)
        {
            if (_stallMap.Count == 0) InitializeStalls();
            return _stallMap.TryGetValue(type, out var data) ? data : null;
        }

        public int GetUpgradeCoinCost(int currentLevel)
        {
            if (currentLevel >= MAX_SKILL_LEVEL) return 0;
            int idx = Mathf.Clamp(currentLevel - 1, 0, UPGRADE_COIN_COSTS.Length - 1);
            return UPGRADE_COIN_COSTS[idx];
        }

        public int GetUpgradeSalesRequired(int currentLevel)
        {
            if (currentLevel >= MAX_SKILL_LEVEL) return 0;
            int idx = Mathf.Clamp(currentLevel - 1, 0, SALES_REQUIREMENTS.Length - 1);
            return SALES_REQUIREMENTS[idx];
        }

        public bool CanUpgradeStall(StallType type)
        {
            CraftStallRuntimeData data = GetStallData(type);
            if (data == null || data.IsArtisan) return false;

            int coinCost = GetUpgradeCoinCost(data.skillLevel);
            int salesReq = GetUpgradeSalesRequired(data.skillLevel);

            bool hasCoin = EconomyManager.Instance != null && EconomyManager.Instance.HasEnoughMoney(coinCost);
            return hasCoin && data.totalSoldCount >= salesReq;
        }

        public bool TryUpgradeStall(StallType type)
        {
            CraftStallRuntimeData data = GetStallData(type);
            if (data == null || data.IsArtisan) return false;

            int coinCost = GetUpgradeCoinCost(data.skillLevel);
            int salesReq = GetUpgradeSalesRequired(data.skillLevel);

            if (data.totalSoldCount < salesReq)
            {
                if (InGameNotification.Instance != null)
                {
                    InGameNotification.Instance.ShowError($"Cần thêm {salesReq - data.totalSoldCount} lượt bán để nâng cấp!");
                }
                return false;
            }

            if (EconomyManager.Instance == null || !EconomyManager.Instance.SpendMoney(coinCost))
            {
                if (InGameNotification.Instance != null)
                {
                    InGameNotification.Instance.ShowError($"Cần {coinCost}đ để nâng cấp tay nghề!");
                }
                return false;
            }

            data.skillLevel = Mathf.Min(MAX_SKILL_LEVEL, data.skillLevel + 1);
            GameEvents.TriggerStallUpgraded(type, data.skillLevel);
            GameEvents.TriggerStallDataUpdated(type);

            if (InGameNotification.Instance != null)
            {
                if (data.IsArtisan)
                {
                    InGameNotification.Instance.ShowSuccess($"Chúc mừng! {data.stallTitle} đã đạt danh hiệu NGHỆ NHÂN!");
                }
                else
                {
                    InGameNotification.Instance.ShowSuccess($"{data.stallTitle} lên Cấp {data.skillLevel}!");
                }
            }

            return true;
        }

        /// <summary>
        /// Evaluates whether a visiting guest buys from this stall, awards random coins within the tier,
        /// and updates the stall's cumulative sold count.
        /// </summary>
        public bool TryProcessGuestPurchase(StallType type, Vector3 guestWorldPos, out int coinsEarned)
        {
            coinsEarned = 0;
            CraftStallRuntimeData data = GetStallData(type);
            if (data == null) return false;

            // Not every visitor uses the stall's service
            if (Random.value > data.CurrentBuyChance)
            {
                return false;
            }

            coinsEarned = Random.Range(data.CurrentMinReward, data.CurrentMaxReward + 1);
            data.totalSoldCount++;

            string sourceLabel = type switch
            {
                StallType.ToHe => "Tò He",
                StallType.PuppetWorkshop => "Con Rối",
                StallType.Souvenir => "Quà Lưu Niệm",
                _ => "Quầy"
            };

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoneyAtWorldPosition(coinsEarned, guestWorldPos, sourceLabel);
            }

            GameEvents.TriggerStallSaleCompleted(type, coinsEarned);
            GameEvents.TriggerStallDataUpdated(type);
            return true;
        }
    }
}
