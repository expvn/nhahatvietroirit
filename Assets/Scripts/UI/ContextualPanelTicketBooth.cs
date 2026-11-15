using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Managers;

namespace RoiRit.UI
{
    public class ContextualPanelTicketBooth : MonoBehaviour
    {
        [System.Serializable]
        public class BranchUIElements
        {
            public TextMeshProUGUI txtLevel;
            public TextMeshProUGUI txtCost;
            public Button btnUpgrade;
        }

        [Header("Branches UI")]
        public BranchUIElements capacityUI;
        public BranchUIElements ticketPriceUI;
        public BranchUIElements speedUI;
        public BranchUIElements slotUI;

        [Header("General")]
        public Button btnClose;

        private void Awake()
        {
            if (btnClose != null) btnClose.onClick.AddListener(() => UIManager.Instance?.CloseAllModals());

            if (capacityUI.btnUpgrade != null)
                capacityUI.btnUpgrade.onClick.AddListener(() => TryUpgrade(StageUpgradeManager.Instance?.capacityUpgrade));

            if (ticketPriceUI.btnUpgrade != null)
                ticketPriceUI.btnUpgrade.onClick.AddListener(() => TryUpgrade(StageUpgradeManager.Instance?.ticketPriceUpgrade));

            if (speedUI.btnUpgrade != null)
                speedUI.btnUpgrade.onClick.AddListener(() => TryUpgrade(StageUpgradeManager.Instance?.speedUpgrade));

            if (slotUI.btnUpgrade != null)
                slotUI.btnUpgrade.onClick.AddListener(() => TryUpgrade(StageUpgradeManager.Instance?.slotUpgrade));
        }

        private void OnEnable()
        {
            UpdateAllBranchesUI();
        }

        private void Update()
        {
            UpdateAllBranchesUI();
        }

        private void TryUpgrade(UpgradeBranchData branch)
        {
            if (branch == null || StageUpgradeManager.Instance == null) return;
            StageUpgradeManager.Instance.UpgradeBranch(branch);
            UpdateAllBranchesUI();
        }

        private void UpdateAllBranchesUI()
        {
            if (StageUpgradeManager.Instance == null) return;

            UpdateBranch(capacityUI, StageUpgradeManager.Instance.capacityUpgrade);
            UpdateBranch(ticketPriceUI, StageUpgradeManager.Instance.ticketPriceUpgrade);
            UpdateBranch(speedUI, StageUpgradeManager.Instance.speedUpgrade);
            UpdateBranch(slotUI, StageUpgradeManager.Instance.slotUpgrade);
        }

        private void UpdateBranch(BranchUIElements ui, UpgradeBranchData branch)
        {
            if (ui == null || branch == null) return;

            if (ui.txtLevel != null)
                ui.txtLevel.text = $"{branch.currentLevel}/{branch.maxLevel}";

            if (branch.IsMaxLevel())
            {
                if (ui.txtCost != null) ui.txtCost.text = "Tối đa";
                if (ui.btnUpgrade != null) ui.btnUpgrade.interactable = false;
            }
            else
            {
                double cost = branch.GetNextCost();
                if (ui.txtCost != null)
                    ui.txtCost.text = EconomyManager.FormatCurrency(cost) + "đ";

                bool canAfford = EconomyManager.Instance != null && EconomyManager.Instance.HasEnoughMoney(cost);
                if (ui.btnUpgrade != null) ui.btnUpgrade.interactable = canAfford;
            }
        }
    }
}
