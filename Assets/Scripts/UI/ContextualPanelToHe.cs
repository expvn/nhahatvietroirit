using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    public class ContextualPanelToHe : MonoBehaviour
    {
        [Header("UI References")]
        public Image imgStockFill;
        public Slider sliderStock;
        public TextMeshProUGUI txtStockPercent;
        public Button btnCraftMiniGame;
        public Button btnClose;

        [Header("Staff Status")]
        public TextMeshProUGUI txtStaffStatus;

        private void Awake()
        {
            if (btnClose != null) btnClose.onClick.AddListener(() => UIManager.Instance?.CloseAllModals());
            if (btnCraftMiniGame != null) btnCraftMiniGame.onClick.AddListener(OnCraftButtonClicked);
        }

        private void OnEnable()
        {
            UpdateUI();
        }

        private void Update()
        {
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (WorkshopManager.Instance == null) return;

            float stock = WorkshopManager.Instance.currentToHeStock;
            if (imgStockFill != null) imgStockFill.fillAmount = stock;
            if (sliderStock != null) sliderStock.value = stock;
            if (txtStockPercent != null) txtStockPercent.text = $"{Mathf.RoundToInt(stock * 100)}%";

            if (btnCraftMiniGame != null)
            {
                // Can craft when stock is low
                btnCraftMiniGame.interactable = (stock <= 0.2f);
            }

            if (txtStaffStatus != null)
            {
                bool isHired = StaffManager.Instance != null && StaffManager.Instance.isToHeHired;
                int level = StaffManager.Instance != null ? StaffManager.Instance.toHeLevel : 0;
                txtStaffStatus.text = isHired 
                    ? $"Bà Cụ Tò He (Cấp {level}/4): Đang tự động nặn khi hết hàng"
                    : "Chưa thuê Bà Cụ Tò He (Mở Sổ Tay Nghệ Nhân để thuê tự động)";
            }
        }

        private void OnCraftButtonClicked()
        {
            UIManager.Instance?.OpenToHeMiniGame();
        }
    }
}
