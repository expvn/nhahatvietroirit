using RoiRit.Managers;
using RoiRit.Puppets;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PuppetCardUI : MonoBehaviour
{
    [Header("1. Dữ liệu con rối (Bắt buộc kéo file ScriptableObject vào đây)")]
    public PuppetData puppetData;

    [Header("2. Thành phần giao diện thẻ")]
    public Image imgAvatar;
    public TextMeshProUGUI txtName;
    public Button btnCard;

    [Header("3. Hiệu ứng trạng thái")]
    public GameObject activeIndicator;

    void Awake()
    {
        // Tự động tìm Button nếu chưa kéo vào Inspector
        if (btnCard == null)
        {
            btnCard = GetComponent<Button>();
        }

        // Tự động lắng nghe sự kiện bấm nút mà không cần cài OnClick thủ công
        if (btnCard != null)
        {
            btnCard.onClick.RemoveAllListeners();
            btnCard.onClick.AddListener(OnClick_OpenDetail);
        }
    }

    void Start()
    {
        UpdateCardDisplay();
    }

    void OnEnable()
    {
        UpdateStatusIndicator();
    }

    public void SetupCard(PuppetData data)
    {
        puppetData = data;
        UpdateCardDisplay();
    }

    public void UpdateCardDisplay()
    {
        if (puppetData == null) return;

        if (imgAvatar != null && puppetData.puppetAvatar != null)
        {
            imgAvatar.sprite = puppetData.puppetAvatar;
        }

        if (txtName != null)
        {
            txtName.text = puppetData.puppetName;
        }

        UpdateStatusIndicator();
    }

    public void UpdateStatusIndicator()
    {
        if (activeIndicator == null) return;

        if (PuppetStageManager.Instance != null && puppetData != null)
        {
            bool isDeploying = PuppetStageManager.Instance.activePuppets.Contains(puppetData);
            activeIndicator.SetActive(isDeploying);
        }
        else
        {
            activeIndicator.SetActive(false);
        }
    }

    /// <summary>
    /// Hàm mở Popup và nạp dữ liệu con rối
    /// </summary>
    public void OnClick_OpenDetail()
    {
        Debug.Log($"<color=cyan>[PuppetCardUI] Đã nhận thao tác click vào thẻ: '{gameObject.name}'</color>");

        if (puppetData == null)
        {
            Debug.LogError($"<color=red>[LỖI NGHIÊM TRỌNG] Thẻ '{gameObject.name}' CHƯA ĐƯỢC GẮN PuppetData trong Inspector!</color>");
            return;
        }

        Debug.Log($"<color=green>[PuppetCardUI] Dữ liệu hợp lệ: {puppetData.puppetName}. Đang chuyển tiếp dữ liệu đến Popup...</color>");

        // Tìm Popup trong Scene (kể cả khi Popup đang bị Inactive/Ẩn)
        PuppetDetailPopupAlternate targetPopup = PuppetDetailPopupAlternate.Instance;
        if (targetPopup == null)
        {
            targetPopup = FindObjectOfType<PuppetDetailPopupAlternate>(true);
        }

        if (targetPopup != null)
        {
            targetPopup.OpenPopup(puppetData);
        }
        else
        {
            Debug.LogError("<color=red>[LỖI] Không tìm thấy bất kỳ Popup nào gắn script PuppetDetailPopupAlternate trong Scene!</color>");
        }
    }
}