using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    public class UIManager : Singleton<UIManager>
    {
        [Header("=== TOPBAR HUD ===")]
        public TextMeshProUGUI txtMoney;
        public TextMeshProUGUI txtIncomeRate;
        public TextMeshProUGUI txtStarRating;
        public TextMeshProUGUI txtStageTitle;
        public Image imgStarsFill;
        public Image imgProgressFill;
        public TextMeshProUGUI txtProgressPercent;
        public Button btnPause;

        [Header("=== MODAL DIALOGS ===")]
        public GameObject modalBackdrop;
        public GameObject modalToHe;
        public GameObject modalPuppetRepair;
        public GameObject modalStage;
        public GameObject modalTicketBooth;
        public GameObject modalStaff;
        public GameObject modalPause;

        [Header("=== MINI-GAME POPUPS ===")]
        public GameObject toHeMiniGamePopup;
        public GameObject puppetRepairMiniGamePopup;

        [Header("=== BOTTOM DOCK QUICK BUTTONS ===")]
        public Button btnDockTicket;
        public Button btnDockStage;
        public Button btnDockToHe;
        public Button btnDockRepair;
        public Button btnDockStaff;

        [Header("=== SHOW PROGRESS SETTINGS ===")]
        public float baseShowDuration = 10f;
        private float showTimer = 0f;

        private GameObject activeModal = null;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            // Subscribe to Game Events
            GameEvents.OnMoneyChanged += HandleMoneyChanged;
            GameEvents.OnTicketPriceChanged += HandleTicketPriceChanged;
            GameEvents.OnFameStarsChanged += HandleFameStarsChanged;
            GameEvents.OnPuppetBuffsRecalculated += HandleBuffsChanged;
            GameEvents.OnOpenModalRequested += OpenModal;
            GameEvents.OnCloseAllModalsRequested += CloseAllModals;

            // Bind Dock Buttons
            if (btnDockTicket != null) btnDockTicket.onClick.AddListener(() => OpenModal("TicketBooth"));
            if (btnDockStage != null) btnDockStage.onClick.AddListener(() => OpenModal("Stage"));
            if (btnDockToHe != null) btnDockToHe.onClick.AddListener(() => OpenModal("ToHe"));
            if (btnDockRepair != null) btnDockRepair.onClick.AddListener(() => OpenModal("PuppetRepair"));
            if (btnDockStaff != null) btnDockStaff.onClick.AddListener(() => OpenModal("Staff"));
            if (btnPause != null) btnPause.onClick.AddListener(() => OpenModal("Pause"));

            // Initialize HUD state
            if (EconomyManager.Instance != null)
                HandleMoneyChanged(EconomyManager.Instance.CurrentMoney, 0, "");
            
            CloseAllModals();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvents.OnMoneyChanged -= HandleMoneyChanged;
            GameEvents.OnTicketPriceChanged -= HandleTicketPriceChanged;
            GameEvents.OnFameStarsChanged -= HandleFameStarsChanged;
            GameEvents.OnPuppetBuffsRecalculated -= HandleBuffsChanged;
            GameEvents.OnOpenModalRequested -= OpenModal;
            GameEvents.OnCloseAllModalsRequested -= CloseAllModals;
        }

        private void Update()
        {
            UpdateShowProgress();
        }

        // ==========================================
        // TOPBAR HUD UPDATE
        // ==========================================
        private void HandleMoneyChanged(double currentMoney, double delta, string source)
        {
            if (txtMoney != null)
            {
                txtMoney.text = EconomyManager.FormatCurrency(currentMoney);
            }
        }

        private void HandleTicketPriceChanged(int price)
        {
            UpdateTicketIncomeText();
        }

        private void HandleBuffsChanged()
        {
            UpdateTicketIncomeText();
        }

        private void UpdateTicketIncomeText()
        {
            if (txtIncomeRate == null) return;

            int basePrice = ShowManager.Instance != null ? ShowManager.Instance.currentTicketPrice : 1000;
            float multiplier = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalTicketMultiplier : 1f;

            if (multiplier > 1.0f)
            {
                int bonus = Mathf.RoundToInt(basePrice * (multiplier - 1f));
                txtIncomeRate.text = $"{EconomyManager.FormatCurrency(basePrice)} <color=#44FF44>(+{EconomyManager.FormatCurrency(bonus)})</color>/vé";
            }
            else
            {
                txtIncomeRate.text = $"{EconomyManager.FormatCurrency(basePrice)}/vé";
            }
        }

        private void HandleFameStarsChanged(int stars)
        {
            if (txtStarRating != null) txtStarRating.text = $"{stars}/5";
            if (imgStarsFill != null) imgStarsFill.fillAmount = stars / 5f;

            if (txtStageTitle != null)
            {
                switch (stars)
                {
                    case 0: txtStageTitle.text = "Sân Khấu Mới"; break;
                    case 1: txtStageTitle.text = "Gánh Rối Làng"; break;
                    case 2: txtStageTitle.text = "Nhà Rối Huyện"; break;
                    case 3: txtStageTitle.text = "Phường Rối Tỉnh"; break;
                    case 4: txtStageTitle.text = "Nhà Hát Quốc Gia"; break;
                    case 5: txtStageTitle.text = "Huyền Thoại Múa Rối"; break;
                }
            }
        }

        private void UpdateShowProgress()
        {
            int puppetCount = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.activePuppets.Count : 0;
            if (puppetCount <= 0)
            {
                showTimer = 0f;
                if (imgProgressFill != null) imgProgressFill.fillAmount = 0f;
                if (txtProgressPercent != null) txtProgressPercent.text = "Chờ rối...";
                return;
            }

            bool isBroken = WorkshopManager.Instance != null && WorkshopManager.Instance.isPuppetBroken;

            float duration = baseShowDuration;
            if (!isBroken)
            {
                float ratio = (6f - Mathf.Clamp(puppetCount, 1, 6)) / 5f;
                duration = baseShowDuration * (1f + 0.90f * ratio);
            }

            showTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(showTimer / duration);

            if (imgProgressFill != null) imgProgressFill.fillAmount = progress;
            if (txtProgressPercent != null)
            {
                if (isBroken)
                    txtProgressPercent.text = $"<color=orange>{Mathf.RoundToInt(progress * 100)}% (Hỏng)</color>";
                else
                    txtProgressPercent.text = $"{Mathf.RoundToInt(progress * 100)}%";
            }

            if (showTimer >= duration)
            {
                showTimer = 0f;
                ShowManager.Instance?.TriggerShowCompletedClimax();
            }
        }

        // ==========================================
        // CONTEXTUAL MODAL NAVIGATION
        // ==========================================
        public void OpenModal(string modalKey)
        {
            CloseAllModals();

            GameObject targetModal = null;
            switch (modalKey)
            {
                case "ToHe":
                    targetModal = modalToHe;
                    break;
                case "PuppetRepair":
                    targetModal = modalPuppetRepair;
                    break;
                case "Stage":
                    targetModal = modalStage;
                    break;
                case "TicketBooth":
                    targetModal = modalTicketBooth;
                    break;
                case "Staff":
                    targetModal = modalStaff;
                    break;
                case "Pause":
                    targetModal = modalPause;
                    break;
            }

            if (targetModal != null)
            {
                activeModal = targetModal;
                if (modalBackdrop != null) modalBackdrop.SetActive(true);
                targetModal.SetActive(true);
            }
        }

        public void CloseAllModals()
        {
            if (modalBackdrop != null) modalBackdrop.SetActive(false);
            if (modalToHe != null) modalToHe.SetActive(false);
            if (modalPuppetRepair != null) modalPuppetRepair.SetActive(false);
            if (modalStage != null) modalStage.SetActive(false);
            if (modalTicketBooth != null) modalTicketBooth.SetActive(false);
            if (modalStaff != null) modalStaff.SetActive(false);
            if (modalPause != null) modalPause.SetActive(false);

            activeModal = null;
        }

        public void OpenToHeMiniGame()
        {
            CloseAllModals();
            if (toHeMiniGamePopup != null)
            {
                toHeMiniGamePopup.SetActive(true);
            }
        }

        public void OpenPuppetRepairMiniGame()
        {
            CloseAllModals();
            if (puppetRepairMiniGamePopup != null)
            {
                puppetRepairMiniGamePopup.SetActive(true);
            }
        }
    }
}
