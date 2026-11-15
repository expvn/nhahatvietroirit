using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    public class ContextualPanelPuppetRepair : MonoBehaviour
    {
        [Header("UI References")]
        public Image imgDurabilityFill;
        public Slider sliderDurability;
        public TextMeshProUGUI txtDurabilityPercent;
        public TextMeshProUGUI txtStatusWarning;
        public Button btnRepairMiniGame;
        public Button btnClose;

        [Header("Staff Status")]
        public TextMeshProUGUI txtStaffStatus;

        private void Awake()
        {
            if (btnClose != null) btnClose.onClick.AddListener(() => UIManager.Instance?.CloseAllModals());
            if (btnRepairMiniGame != null) btnRepairMiniGame.onClick.AddListener(OnRepairButtonClicked);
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

            float durability = WorkshopManager.Instance.currentPuppetDurability;
            bool isBroken = WorkshopManager.Instance.isPuppetBroken;

            if (imgDurabilityFill != null) imgDurabilityFill.fillAmount = durability;
            if (sliderDurability != null) sliderDurability.value = durability;

            if (txtDurabilityPercent != null)
            {
                txtDurabilityPercent.text = isBroken 
                    ? "<color=red>ĐÃ HỎNG 100%</color>" 
                    : $"{Mathf.RoundToInt(durability * 100)}%";
            }

            if (txtStatusWarning != null)
            {
                if (isBroken)
                    txtStatusWarning.text = "<color=red>Rối đã hỏng! Giảm 50% thu nhập và mất toàn bộ hiệu ứng Buff.</color>";
                else if (durability < 0.3f)
                    txtStatusWarning.text = "<color=orange>Độ bền sắp cạn, chuẩn bị sửa chữa để không gián đoạn buổi diễn.</color>";
                else
                    txtStatusWarning.text = "<color=green>Con rối đang hoạt động bền bỉ dưới nước.</color>";
            }

            if (btnRepairMiniGame != null)
            {
                btnRepairMiniGame.interactable = (durability < 0.5f || isBroken);
            }

            if (txtStaffStatus != null)
            {
                bool isHired = StaffManager.Instance != null && StaffManager.Instance.isPuppetHired;
                int level = StaffManager.Instance != null ? StaffManager.Instance.puppetRepairLevel : 0;
                txtStaffStatus.text = isHired 
                    ? $"Bác Thợ Sửa Rối (Cấp {level}/4): Đang tự động sửa khi hỏng"
                    : "Chưa thuê Bác Thợ Sửa Rối (Mở Sổ Tay Nghệ Nhân để thuê)";
            }
        }

        private void OnRepairButtonClicked()
        {
            UIManager.Instance?.OpenPuppetRepairMiniGame();
        }
    }
}
