using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    /// <summary>
    /// Centralized UI HUD and contextual modal coordinator for Scene Play.
    /// Keeps Topbar stats updated live and opens the standalone Craft Stall,
    /// Stage Performance, Ticket Booth, and Pause windows on demand.
    /// </summary>
    public class UIManager : Singleton<UIManager>
    {
        [Header("1. Topbar HUD")]
        public TextMeshProUGUI txtMoney;
        public TextMeshProUGUI txtIncomeRate;
        public TextMeshProUGUI txtStarRating;
        public TextMeshProUGUI txtStageTitle;
        public Image imgStarsFill;
        public Image imgProgressFill;
        public TextMeshProUGUI txtProgressPercent;
        public Button btnPause;
        public Button btnAchievement;
        public GameObject objAchievementBadge;
        public TextMeshProUGUI txtAchievementBadge;

        [Header("2. New Redesigned Modals")]
        public GameObject modalBackdrop;
        public CraftStallModalUI craftStallModal;
        public StagePerformanceModalUI stagePerformanceModal;
        public TicketBoothModalUI ticketBoothModal;
        public AchievementModalUI achievementModal;

        [Header("3. Legacy / Optional References")]
        public GameObject modalToHe;
        public GameObject modalPuppetRepair;
        public GameObject modalStage;
        public GameObject modalTicketBooth;
        public GameObject modalStaff;
        public GameObject modalPause;

        [Header("4. Minigame Popups")]
        public GameObject toHeMiniGamePopup;
        public GameObject puppetRepairMiniGamePopup;

        [Header("5. Compatibility Fields")]
        public Button btnDockTicket;
        public Button btnDockStage;
        public Button btnDockToHe;
        public Button btnDockRepair;
        public Button btnDockStaff;
        public float baseShowDuration = 60f;

        private string _activeModalName = string.Empty;

        protected override void Awake()
        {
            base.Awake();

            if (modalBackdrop != null)
            {
                Button backdropBtn = modalBackdrop.GetComponent<Button>();
                if (backdropBtn != null)
                {
                    backdropBtn.onClick.AddListener(CloseAllModals);
                }
            }

            if (btnPause != null && PauseMenuController.Instance == null)
            {
                btnPause.onClick.AddListener(TogglePauseModal);
            }

            if (btnAchievement != null)
            {
                btnAchievement.onClick.AddListener(() => OpenModal("Achievements"));
            }

            BindDockButtons();
        }

        private void OnEnable()
        {
            GameEvents.OnMoneyChanged += OnMoneyChanged;
            GameEvents.OnTicketPriceChanged += OnTicketPriceChanged;
            GameEvents.OnStallUpgraded += OnStallUpgraded;
            GameEvents.OnStageScheduleUpdated += OnStageUpdated;
            GameEvents.OnAchievementsUpdated += RefreshAchievementBadge;
            GameEvents.OnOpenModalRequested += OpenModal;
            GameEvents.OnCloseAllModalsRequested += CloseAllModals;
        }

        private void OnDisable()
        {
            GameEvents.OnMoneyChanged -= OnMoneyChanged;
            GameEvents.OnTicketPriceChanged -= OnTicketPriceChanged;
            GameEvents.OnStallUpgraded -= OnStallUpgraded;
            GameEvents.OnStageScheduleUpdated -= OnStageUpdated;
            GameEvents.OnAchievementsUpdated -= RefreshAchievementBadge;
            GameEvents.OnOpenModalRequested -= OpenModal;
            GameEvents.OnCloseAllModalsRequested -= CloseAllModals;
        }

        private void Start()
        {
            RefreshAllHUD();
            CloseAllModals();
        }

        private void Update()
        {
            UpdateStageBannerHUD();
        }

        private void BindDockButtons()
        {
            if (btnDockTicket != null) btnDockTicket.onClick.AddListener(() => OpenModal("TicketBooth"));
            if (btnDockStage != null) btnDockStage.onClick.AddListener(() => OpenModal("Stage"));
            if (btnDockToHe != null) btnDockToHe.onClick.AddListener(() => OpenModal("Stall_ToHe"));
            if (btnDockRepair != null) btnDockRepair.onClick.AddListener(() => OpenModal("Stall_PuppetWorkshop"));
            if (btnDockStaff != null) btnDockStaff.onClick.AddListener(() => OpenModal("Stall_Souvenir"));
        }

        public bool IsAnyModalOpen() => !string.IsNullOrEmpty(_activeModalName);

        public void OpenModal(string modalName)
        {
            if (string.IsNullOrEmpty(modalName)) return;

            bool isSameModal = _activeModalName == modalName;
            CloseAllModals();
            if (isSameModal) return;

            _activeModalName = modalName;
            if (modalBackdrop != null) modalBackdrop.SetActive(true);

            switch (modalName)
            {
                case "Stall_ToHe":
                    OpenCraftStallOrFallback(StallType.ToHe, modalToHe);
                    break;
                case "Stall_PuppetWorkshop":
                    OpenCraftStallOrFallback(StallType.PuppetWorkshop, modalPuppetRepair);
                    break;
                case "Stall_Souvenir":
                    OpenCraftStallOrFallback(StallType.Souvenir, modalStaff);
                    break;
                case "Stage":
                    if (stagePerformanceModal != null) stagePerformanceModal.Open();
                    else SetActiveSafe(modalStage, true);
                    break;
                case "TicketBooth":
                    if (ticketBoothModal != null) ticketBoothModal.Open();
                    else SetActiveSafe(modalTicketBooth, true);
                    break;
                case "Achievements":
                    if (achievementModal != null) achievementModal.Open();
                    break;
                case "Pause":
                    SetActiveSafe(modalPause, true);
                    Time.timeScale = 0f;
                    break;
            }
        }

        private void OpenCraftStallOrFallback(StallType stallType, GameObject legacyFallback)
        {
            if (craftStallModal != null)
            {
                craftStallModal.Open(stallType);
            }
            else
            {
                SetActiveSafe(legacyFallback, true);
            }
        }

        public void CloseAllModals()
        {
            _activeModalName = string.Empty;

            SetActiveSafe(modalBackdrop, false);

            if (craftStallModal != null) craftStallModal.Close();
            if (stagePerformanceModal != null) stagePerformanceModal.Close();
            if (ticketBoothModal != null) ticketBoothModal.Close();
            if (achievementModal != null) achievementModal.Close();

            SetActiveSafe(modalToHe, false);
            SetActiveSafe(modalPuppetRepair, false);
            SetActiveSafe(modalStage, false);
            SetActiveSafe(modalTicketBooth, false);
            SetActiveSafe(modalStaff, false);
            SetActiveSafe(toHeMiniGamePopup, false);
            SetActiveSafe(puppetRepairMiniGamePopup, false);

            if (modalPause != null && modalPause.activeSelf)
            {
                modalPause.SetActive(false);
            }

            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
        }

        public void OpenToHeMiniGame()
        {
            CloseAllModals();
            if (toHeMiniGamePopup != null)
            {
                SetActiveSafe(modalBackdrop, true);
                toHeMiniGamePopup.SetActive(true);
            }
            else if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowWarning("Không tìm thấy giao diện trò chơi Nặn Tò He!");
            }
        }

        public void OpenPuppetRepairMiniGame()
        {
            CloseAllModals();
            if (puppetRepairMiniGamePopup != null)
            {
                SetActiveSafe(modalBackdrop, true);
                puppetRepairMiniGamePopup.SetActive(true);
            }
            else if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowWarning("Không tìm thấy giao diện trò chơi Sửa Rối!");
            }
        }

        private static void SetActiveSafe(GameObject target, bool active)
        {
            if (target != null) target.SetActive(active);
        }

        private void TogglePauseModal()
        {
            PauseMenuController pauseController = PauseMenuController.Instance != null
                ? PauseMenuController.Instance
                : FindAnyObjectByType<PauseMenuController>(FindObjectsInactive.Include);

            if (pauseController != null)
            {
                if (pauseController.isPaused) pauseController.ResumeGame();
                else pauseController.PauseGame();
                return;
            }

            OpenModal("Pause");
        }

        public void RefreshAllHUD()
        {
            if (EconomyManager.Instance != null)
            {
                UpdateMoneyText(EconomyManager.Instance.CurrentMoney);
                UpdateTicketRateText(EconomyManager.Instance.baseTicketPrice);
            }

            UpdateVillageStarRating();
            UpdateStageBannerHUD();
            RefreshAchievementBadge();
        }

        private void RefreshAchievementBadge()
        {
            int claimable = AchievementManager.Instance != null ? AchievementManager.Instance.GetClaimableCount() : 0;
            if (objAchievementBadge != null) objAchievementBadge.SetActive(claimable > 0);
            if (txtAchievementBadge != null) txtAchievementBadge.text = claimable.ToString();
        }

        private void OnMoneyChanged(double currentMoney, double delta, string source) => UpdateMoneyText(currentMoney);
        private void OnTicketPriceChanged(int newPrice) => UpdateTicketRateText(newPrice);
        private void OnStallUpgraded(StallType stall, int newLevel) => UpdateVillageStarRating();
        private void OnStageUpdated()
        {
            UpdateVillageStarRating();
            UpdateStageBannerHUD();
            RefreshAchievementBadge();
        }

        private void UpdateMoneyText(double currentMoney)
        {
            if (txtMoney != null)
            {
                txtMoney.text = EconomyManager.FormatCurrency(currentMoney);
            }
        }

        private void UpdateTicketRateText(int ticketPrice)
        {
            if (txtIncomeRate != null)
            {
                txtIncomeRate.text = $"Vé: {ticketPrice}đ";
            }
        }

        private void UpdateVillageStarRating()
        {
            float progressRatio = 0.2f;
            int stars = 1;

            if (StallManager.Instance != null)
            {
                int l1 = StallManager.Instance.GetStallData(StallType.ToHe)?.skillLevel ?? 1;
                int l2 = StallManager.Instance.GetStallData(StallType.PuppetWorkshop)?.skillLevel ?? 1;
                int l3 = StallManager.Instance.GetStallData(StallType.Souvenir)?.skillLevel ?? 1;
                float avgLevel = (l1 + l2 + l3) / 3f;
                progressRatio = Mathf.Clamp01(avgLevel / StallManager.MAX_SKILL_LEVEL);
                stars = Mathf.Clamp(Mathf.CeilToInt(avgLevel / 2f), 1, 5);
            }

            if (imgStarsFill != null)
            {
                imgStarsFill.type = Image.Type.Filled;
                imgStarsFill.fillMethod = Image.FillMethod.Horizontal;
                imgStarsFill.fillOrigin = 0;
                imgStarsFill.fillAmount = progressRatio;
            }
            if (txtStarRating != null) txtStarRating.text = $"{stars}/5";

            if (txtStageTitle != null)
            {
                txtStageTitle.text = stars switch
                {
                    5 => "Đệ Nhất Phường Rối",
                    4 => "Rạp Thủy Đình Nức Tiếng",
                    3 => "Rạp Hát Đông Khách",
                    2 => "Sân Rối Làng Quê",
                    _ => "Phường Rối Mới Lập"
                };
            }
        }

        private void UpdateStageBannerHUD()
        {
            PuppetStageManager stage = PuppetStageManager.Instance;
            if (stage == null) return;

            if (stage.IsSpecialPlayActive && stage.ActivePlay != null)
            {
                float total = Mathf.Max(1f, stage.ActivePlay.durationSeconds);
                float rem = Mathf.Clamp(stage.ActivePlayRemainingSeconds, 0f, total);
                if (imgProgressFill != null)
                {
                    imgProgressFill.type = Image.Type.Filled;
                    imgProgressFill.fillMethod = Image.FillMethod.Horizontal;
                    imgProgressFill.fillOrigin = 0;
                    imgProgressFill.fillAmount = rem / total;
                }
                if (txtProgressPercent != null)
                {
                    int sec = Mathf.CeilToInt(rem);
                    txtProgressPercent.text = $"{stage.ActivePlay.playTitle} ({sec / 60}p{sec % 60:00}s)";
                }
                return;
            }

            int activeCount = stage.activePuppets != null ? stage.activePuppets.Count : 0;
            if (imgProgressFill != null)
            {
                imgProgressFill.type = Image.Type.Filled;
                imgProgressFill.fillMethod = Image.FillMethod.Horizontal;
                imgProgressFill.fillOrigin = 0;
                imgProgressFill.fillAmount = Mathf.Clamp01((float)activeCount / PuppetStageManager.MAX_SLOTS);
            }

            if (txtProgressPercent != null)
            {
                int guests = ShowManager.Instance != null ? ShowManager.Instance.GetInsideAudienceCount() : 0;
                txtProgressPercent.text = activeCount > 0
                    ? $"Đang diễn {activeCount}/{PuppetStageManager.MAX_SLOTS} rối • {guests} khách"
                    : $"Rạp Thủy Đình • {guests} khách";
            }
        }
    }
}
