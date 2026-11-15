using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    public class ContextualPanelStage : MonoBehaviour
    {
        [Header("Slot Display Items (6 Slots)")]
        public TextMeshProUGUI txtUnlockedSlotsCount;
        public Button btnUnlockNextSlot;
        public TextMeshProUGUI txtUnlockCost;

        [Header("Buff Overview")]
        public TextMeshProUGUI txtTotalTicketBuff;
        public TextMeshProUGUI txtTotalTipBuff;
        public TextMeshProUGUI txtActiveCombos;

        [Header("Available Puppets Catalog")]
        public List<PuppetData> availablePuppets = new List<PuppetData>();

        [Header("General")]
        public Button btnClose;

        private void Awake()
        {
            if (btnClose != null) btnClose.onClick.AddListener(() => UIManager.Instance?.CloseAllModals());
            if (btnUnlockNextSlot != null) btnUnlockNextSlot.onClick.AddListener(OnBuySlotClicked);
        }

        private void OnEnable()
        {
            UpdateUI();
        }

        public void UpdateUI()
        {
            if (PuppetStageManager.Instance == null) return;

            int unlocked = PuppetStageManager.Instance.currentUnlockedSlots;
            int max = PuppetStageManager.MAX_SLOTS;

            if (txtUnlockedSlotsCount != null)
                txtUnlockedSlotsCount.text = $"Bục diễn: {unlocked}/{max}";

            if (unlocked >= max)
            {
                if (btnUnlockNextSlot != null) btnUnlockNextSlot.interactable = false;
                if (txtUnlockCost != null) txtUnlockCost.text = "Đã mở tối đa";
            }
            else
            {
                double cost = PuppetStageManager.Instance.slotUnlockPrices[unlocked];
                if (txtUnlockCost != null)
                    txtUnlockCost.text = $"Mở bục {unlocked + 1}: {EconomyManager.FormatCurrency(cost)}đ";

                bool canAfford = EconomyManager.Instance != null && EconomyManager.Instance.HasEnoughMoney(cost);
                if (btnUnlockNextSlot != null) btnUnlockNextSlot.interactable = canAfford;
            }

            // Buff Overview
            if (txtTotalTicketBuff != null)
            {
                float tMult = PuppetStageManager.Instance.totalTicketMultiplier;
                txtTotalTicketBuff.text = $"Giá vé: +{Mathf.RoundToInt((tMult - 1f) * 100)}%";
            }

            if (txtTotalTipBuff != null)
            {
                float tipChance = PuppetStageManager.Instance.totalTipChanceBonus;
                txtTotalTipBuff.text = $"Tỷ lệ Tip: +{Mathf.RoundToInt(tipChance * 100)}%";
            }

            if (txtActiveCombos != null)
            {
                var combos = new List<string>();
                if (PuppetStageManager.Instance.IsScenarioComboActive(1)) combos.Add("Làng Quê (+25% Vé)");
                if (PuppetStageManager.Instance.IsScenarioComboActive(2)) combos.Add("Hồ Gươm (+40% Vé)");
                if (PuppetStageManager.Instance.IsScenarioComboActive(3)) combos.Add("Tứ Linh (+50% Vé)");

                txtActiveCombos.text = combos.Count > 0 
                    ? string.Join(" | ", combos)
                    : "Chưa kích hoạt combo (Cần >= 2 rối cùng vở kịch)";
            }
        }

        private void OnBuySlotClicked()
        {
            if (PuppetStageManager.Instance != null && PuppetStageManager.Instance.TryBuyNextSlot())
            {
                UpdateUI();
            }
        }

        public void TogglePuppetDeployment(PuppetData puppet)
        {
            if (puppet == null || PuppetStageManager.Instance == null) return;

            if (PuppetStageManager.Instance.activePuppets.Contains(puppet))
            {
                PuppetStageManager.Instance.RecallPuppet(puppet);
            }
            else
            {
                PuppetStageManager.Instance.TryDeployPuppet(puppet);
            }

            UpdateUI();
        }
    }
}
