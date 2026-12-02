using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    /// <summary>
    /// Unified modal controller for the three traditional craft stalls
    /// (Tò He, Xưởng Rối, Quà Lưu Niệm): displays the artisan's folk story from ThoNghe,
    /// live sales progress, skill level up to Cấp 10 (Nghệ Nhân), and coin+sales upgrades.
    /// </summary>
    public class CraftStallModalUI : MonoBehaviour
    {
        [Header("Header & Close")]
        public TextMeshProUGUI txtHeaderTitle;
        public Button btnClose;

        [Header("Artisan Story & Portrait (ThoNghe)")]
        public Image imgArtisanPortrait;
        public TextMeshProUGUI txtArtisanTitle;
        public TextMeshProUGUI txtArtisanStory;

        [Header("Level & Stats")]
        public Image imgLevelBadgeBg;
        public TextMeshProUGUI txtLevelBadge;
        public TextMeshProUGUI txtCurrentStats;
        public TextMeshProUGUI txtNextStats;

        [Header("Upgrade Requirements")]
        public Image imgSalesFill;
        public TextMeshProUGUI txtSalesProgress;
        public TextMeshProUGUI txtCoinRequirement;
        public Button btnUpgrade;
        public Image imgUpgradeBtnBg;
        public TextMeshProUGUI txtUpgradeBtnLabel;

        [Header("Optional MiniGame Trigger")]
        public Button btnPlayMiniGame;
        public TextMeshProUGUI txtMiniGameLabel;

        private StallType _currentStall = StallType.ToHe;

        private static readonly Color BadgeNormalColor = new Color(0.55f, 0.22f, 0.14f, 1f);
        private static readonly Color BadgeArtisanColor = new Color(0.83f, 0.58f, 0.10f, 1f);
        private static readonly Color BtnReadyColor = new Color(0.15f, 0.62f, 0.34f, 1f);
        private static readonly Color BtnMissingCoinColor = new Color(0.76f, 0.45f, 0.12f, 1f);
        private static readonly Color BtnLockedColor = new Color(0.42f, 0.38f, 0.35f, 1f);
        private static readonly Color BtnArtisanColor = new Color(0.78f, 0.56f, 0.12f, 1f);

        private void Awake()
        {
            if (btnClose != null)
            {
                btnClose.onClick.AddListener(() =>
                {
                    if (UIManager.Instance != null) UIManager.Instance.CloseAllModals();
                });
            }

            if (btnUpgrade != null)
            {
                btnUpgrade.onClick.AddListener(HandleUpgradeClicked);
            }

            if (btnPlayMiniGame != null)
            {
                btnPlayMiniGame.onClick.AddListener(HandleMiniGameClicked);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnMoneyChanged += OnEconomyUpdated;
            GameEvents.OnStallDataUpdated += OnStallUpdated;
        }

        private void OnDisable()
        {
            GameEvents.OnMoneyChanged -= OnEconomyUpdated;
            GameEvents.OnStallDataUpdated -= OnStallUpdated;
        }

        /// <summary>
        /// Opens the stall window populated with the specified craft stall's data.
        /// </summary>
        public void Open(StallType stallType)
        {
            _currentStall = stallType;
            gameObject.SetActive(true);
            RefreshView();
        }

        /// <summary>
        /// Closes the stall window.
        /// </summary>
        public void Close()
        {
            gameObject.SetActive(false);
        }

        private void OnEconomyUpdated(double currentMoney, double delta, string source)
        {
            if (gameObject.activeInHierarchy) RefreshView();
        }

        private void OnStallUpdated(StallType updatedType)
        {
            if (gameObject.activeInHierarchy && updatedType == _currentStall)
            {
                RefreshView();
            }
        }

        public void RefreshView()
        {
            CraftStallRuntimeData data = StallManager.Instance != null
                ? StallManager.Instance.GetStallData(_currentStall)
                : null;

            if (data == null) return;

            if (txtHeaderTitle != null) txtHeaderTitle.text = data.stallTitle;
            if (txtArtisanTitle != null) txtArtisanTitle.text = data.artisanTitle;
            if (txtArtisanStory != null) txtArtisanStory.text = data.artisanStory;

            if (imgArtisanPortrait != null)
            {
                imgArtisanPortrait.sprite = data.artisanPortrait;
                imgArtisanPortrait.preserveAspect = true;
                imgArtisanPortrait.enabled = data.artisanPortrait != null;
            }

            bool isArtisan = data.IsArtisan;

            if (txtLevelBadge != null)
            {
                txtLevelBadge.text = isArtisan
                    ? "CẤP 10 • NGHỆ NHÂN"
                    : $"TAY NGHỀ CẤP {data.skillLevel}/{StallManager.MAX_SKILL_LEVEL}";
            }

            if (imgLevelBadgeBg != null)
            {
                imgLevelBadgeBg.color = isArtisan ? BadgeArtisanColor : BadgeNormalColor;
            }

            if (txtCurrentStats != null)
            {
                int chancePct = Mathf.RoundToInt(data.CurrentBuyChance * 100f);
                txtCurrentStats.text =
                    $"<b>Hiện tại (Cấp {data.skillLevel}):</b> Thu {data.CurrentMinReward}–{data.CurrentMaxReward}đ/lượt  •  Tỷ lệ khách mua: {chancePct}%";
            }

            if (txtNextStats != null)
            {
                if (isArtisan)
                {
                    txtNextStats.text = "<b>Danh hiệu Nghệ Nhân:</b> Tay nghề đã đạt độ tinh xảo tối đa!";
                }
                else
                {
                    int nextPct = Mathf.RoundToInt(data.NextBuyChance * 100f);
                    txtNextStats.text =
                        $"<b>Lên Cấp {data.skillLevel + 1}:</b> Thu {data.NextMinReward}–{data.NextMaxReward}đ/lượt  •  Tỷ lệ khách mua: {nextPct}%";
                }
            }

            RefreshUpgradeControls(data);
            RefreshMiniGameButton();
        }

        private void RefreshUpgradeControls(CraftStallRuntimeData data)
        {
            if (data.IsArtisan)
            {
                if (txtSalesProgress != null)
                {
                    txtSalesProgress.text = $"Tổng lượt đã bán: {data.totalSoldCount} (Đạt chuẩn Nghệ Nhân)";
                }

                if (imgSalesFill != null) imgSalesFill.fillAmount = 1f;

                if (txtCoinRequirement != null)
                {
                    txtCoinRequirement.text = "Đã đạt cấp độ tối đa — Nghệ Nhân làng nghề";
                }

                if (btnUpgrade != null) btnUpgrade.interactable = false;
                if (imgUpgradeBtnBg != null) imgUpgradeBtnBg.color = BtnArtisanColor;
                if (txtUpgradeBtnLabel != null) txtUpgradeBtnLabel.text = "NGHỆ NHÂN (TỐI ĐA)";
                return;
            }

            int coinCost = StallManager.Instance.GetUpgradeCoinCost(data.skillLevel);
            int salesReq = StallManager.Instance.GetUpgradeSalesRequired(data.skillLevel);
            double currentMoney = EconomyManager.Instance != null ? EconomyManager.Instance.CurrentMoney : 0;

            float salesRatio = salesReq > 0 ? Mathf.Clamp01((float)data.totalSoldCount / salesReq) : 1f;
            if (imgSalesFill != null)
            {
                imgSalesFill.type = Image.Type.Filled;
                imgSalesFill.fillMethod = Image.FillMethod.Horizontal;
                imgSalesFill.fillOrigin = 0;
                imgSalesFill.fillAmount = salesRatio;
            }

            if (txtSalesProgress != null)
            {
                txtSalesProgress.text = $"Đã bán cho khách: <b>{data.totalSoldCount} / {salesReq}</b> lượt";
            }

            if (txtCoinRequirement != null)
            {
                txtCoinRequirement.text =
                    $"Chi phí nâng cấp Cấp {data.skillLevel} → {data.skillLevel + 1}: <b>{coinCost}đ</b>";
            }

            bool hasEnoughSales = data.totalSoldCount >= salesReq;
            bool hasEnoughCoin = currentMoney >= coinCost;
            bool canUpgrade = hasEnoughSales && hasEnoughCoin;

            if (btnUpgrade != null) btnUpgrade.interactable = canUpgrade;

            if (canUpgrade)
            {
                if (imgUpgradeBtnBg != null) imgUpgradeBtnBg.color = BtnReadyColor;
                if (txtUpgradeBtnLabel != null) txtUpgradeBtnLabel.text = $"NÂNG CẤP TAY NGHỀ ({coinCost}đ)";
            }
            else if (!hasEnoughSales)
            {
                int remaining = Mathf.Max(0, salesReq - data.totalSoldCount);
                if (imgUpgradeBtnBg != null) imgUpgradeBtnBg.color = BtnLockedColor;
                if (txtUpgradeBtnLabel != null) txtUpgradeBtnLabel.text = $"CẦN BÁN THÊM {remaining} LƯỢT";
            }
            else
            {
                int missingCoin = Mathf.CeilToInt((float)(coinCost - currentMoney));
                if (imgUpgradeBtnBg != null) imgUpgradeBtnBg.color = BtnMissingCoinColor;
                if (txtUpgradeBtnLabel != null) txtUpgradeBtnLabel.text = $"THIẾU {missingCoin}đ ({coinCost}đ)";
            }
        }

        private void RefreshMiniGameButton()
        {
            if (btnPlayMiniGame == null) return;

            UIManager ui = UIManager.Instance;
            bool showMiniGame = ui != null && ((_currentStall == StallType.ToHe && ui.toHeMiniGamePopup != null)
                             || (_currentStall == StallType.PuppetWorkshop && ui.puppetRepairMiniGamePopup != null));

            btnPlayMiniGame.gameObject.SetActive(showMiniGame);

            if (showMiniGame && txtMiniGameLabel != null)
            {
                txtMiniGameLabel.text = _currentStall == StallType.ToHe
                    ? "TRẢI NGHIỆM NẶN TÒ HE"
                    : "TRẢI NGHIỆM TU SỬA RỐI";
            }
        }

        private void HandleUpgradeClicked()
        {
            if (StallManager.Instance == null) return;
            if (StallManager.Instance.TryUpgradeStall(_currentStall))
            {
                RefreshView();
            }
        }

        private void HandleMiniGameClicked()
        {
            if (UIManager.Instance == null) return;

            if (_currentStall == StallType.ToHe)
            {
                UIManager.Instance.OpenToHeMiniGame();
            }
            else if (_currentStall == StallType.PuppetWorkshop)
            {
                UIManager.Instance.OpenPuppetRepairMiniGame();
            }
        }
    }
}
