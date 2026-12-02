using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    /// <summary>
    /// Clean informational modal opened when clicking the village ticket booth.
    /// Shows ticket price (10 coin/visitor) and live village crowd count.
    /// </summary>
    public class TicketBoothModalUI : MonoBehaviour
    {
        public TextMeshProUGUI txtTitle;
        public TextMeshProUGUI txtBody;
        public Button btnClose;

        private void Awake()
        {
            if (btnClose != null)
            {
                btnClose.onClick.AddListener(() =>
                {
                    if (UIManager.Instance != null) UIManager.Instance.CloseAllModals();
                });
            }
        }

        private void OnEnable()
        {
            GameEvents.OnAudienceCountChanged += OnAudienceUpdated;
            RefreshView();
        }

        private void OnDisable()
        {
            GameEvents.OnAudienceCountChanged -= OnAudienceUpdated;
        }

        public void Open()
        {
            gameObject.SetActive(true);
            RefreshView();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        private void OnAudienceUpdated(int count)
        {
            if (gameObject.activeInHierarchy) RefreshView();
        }

        public void RefreshView()
        {
            if (txtTitle != null)
            {
                txtTitle.text = "Cổng Soát Vé Làng Rối Nước";
            }

            if (txtBody != null)
            {
                int ticketPrice = EconomyManager.Instance != null ? EconomyManager.Instance.baseTicketPrice : 10;
                int guestsNow = ShowManager.Instance != null ? ShowManager.Instance.GetInsideAudienceCount() : 0;

                txtBody.text =
                    $"<b>Giá vé vào rạp:</b> {ticketPrice} coin / lượt khách\n\n" +
                    "Mỗi du khách vừa ghé làng đều qua quầy mua vé trước khi ra Thủy Đình xem múa rối và dạo quanh các gian hàng truyền thống.\n\n" +
                    $"<b>Khách đang tham quan làng:</b> {guestsNow} người\n" +
                    "<i>Mẹo: Bấm vào Nhà Rạp Thủy Đình để mời các con rối ra diễn và thu hút thêm đông đảo du khách!</i>";
            }
        }
    }
}
