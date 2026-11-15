using RoiRit.Managers;
using RoiRit.Puppets;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PuppetDetailPopupAlternate : MonoBehaviour
{
    public static PuppetDetailPopupAlternate Instance;

    [Header("Dữ liệu con rối hiện tại")]
    public PuppetData currentPuppetData;

    [Header("1. Thành phần hiển thị thông tin")]
    public Image imgPuppetAvatar;
    public TextMeshProUGUI txtPuppetName;
    [Tooltip("Ô KÉO THẢ TEXT HIỂN THỊ TÊN VỞ KỊCH (Ví dụ: Vở: Làng Quê)")]
    public TextMeshProUGUI txtScenarioName; 
    public TextMeshProUGUI txtPuppetStory;     
    public TextMeshProUGUI txtBuffDetails;     
    public TextMeshProUGUI txtPrice;           

    [Header("2. Nút hành động chính (Mua / Biểu Diễn / Cất Rối)")]
    public Button btnMainAction;
    public Image imgButtonBg;
    public TextMeshProUGUI txtButtonLabel;

    [Header("3. Nút Nâng Cấp Con Rối (Tùy chọn)")]
    public Button btnUpgradePuppet;
    public TextMeshProUGUI txtUpgradePuppetLabel;

    [Header("4. Nút tròn câu chuyện (i)")]
    public Button btnStoryInfo;                
    public GameObject storyPanel;              

    [Header("5. Bảng màu trạng thái nút")]
    public Color colorBuy = new Color(0.95f, 0.65f, 0.15f);     
    public Color colorCantAfford = new Color(0.5f, 0.5f, 0.5f); 
    public Color colorDeploy = new Color(0.2f, 0.75f, 0.35f);   
    public Color colorRecall = new Color(0.85f, 0.3f, 0.25f);   

    private bool isShowingStory = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) { Destroy(gameObject); return; }

        if (btnMainAction != null)
        {
            btnMainAction.onClick.RemoveAllListeners();
            btnMainAction.onClick.AddListener(OnClick_MainActionButton);

            if (imgButtonBg == null)
                imgButtonBg = btnMainAction.GetComponent<Image>();
        }

        if (btnUpgradePuppet != null)
        {
            btnUpgradePuppet.onClick.RemoveAllListeners();
            btnUpgradePuppet.onClick.AddListener(OnClick_UpgradePuppet);
        }

        if (btnStoryInfo != null)
        {
            btnStoryInfo.onClick.RemoveAllListeners();
            btnStoryInfo.onClick.AddListener(OnClick_StoryInfoButton);
        }
    }

    public void OpenPopup(PuppetData data)
    {
        if (data == null) return;

        currentPuppetData = data;
        gameObject.SetActive(true);

        if (imgPuppetAvatar != null && data.puppetAvatar != null)
            imgPuppetAvatar.sprite = data.puppetAvatar;

        if (txtPuppetName != null)
            txtPuppetName.text = $"{data.puppetName} (Cấp {data.currentLevel})";

        // Hiển thị tên vở kịch theo mã số ID
        if (txtScenarioName != null)
        {
            string scenName = string.IsNullOrEmpty(data.scenarioName) ? $"Vở kịch #{data.scenarioId}" : data.scenarioName;
            txtScenarioName.text = $"Vở diễn: <color=#FFE600>{scenName}</color>";
        }

        if (txtPuppetStory != null)
            txtPuppetStory.text = string.IsNullOrEmpty(data.description) ? $"Nhân vật trong vở {data.scenarioName}" : data.description;

        UpdateBuffDescription();

        if (txtPrice != null)
            txtPrice.text = data.isUnlocked ? "Đã sở hữu" : $"{TopBarController.FormatCurrency(data.unlockPrice)}";

        isShowingStory = false;
        if (storyPanel != null) storyPanel.SetActive(false);

        UpdateButtonState();
    }

    void UpdateBuffDescription()
    {
        if (currentPuppetData == null || txtBuffDetails == null) return;

        float ticket = currentPuppetData.buffStats != null ? currentPuppetData.buffStats.ticketBonusPercent * 100f : currentPuppetData.bonusIncomePercent;
        float tip = currentPuppetData.buffStats != null ? currentPuppetData.buffStats.tipChanceBonus * 100f : currentPuppetData.bonusTipRatePercent;

        // Kiểm tra xem vở kịch này có đang được kích hoạt ghép cặp trên sân khấu không
        string pairStatus = "";
        if (PuppetStageManager.Instance != null)
        {
            bool isPairActive = PuppetStageManager.Instance.IsScenarioComboActive(currentPuppetData.scenarioId);
            if (isPairActive)
                pairStatus = "\n<color=#44FF44>[✓ Đang kích hoạt Buff Vở Diễn]</color>";
            else
                pairStatus = $"\n<color=#FFAA44>[Ghép >= 2 rối Vở {currentPuppetData.scenarioName} để nhận Buff Vở]</color>";
        }

        txtBuffDetails.text = $"Buff rối: +{ticket:0.#}% Vé | +{tip:0.#}% Tip{pairStatus}";
    }

    public void UpdateButtonState()
    {
        if (currentPuppetData == null) return;

        if (btnMainAction != null)
        {
            btnMainAction.gameObject.SetActive(true);
        }

        // 1. CHƯA MỞ KHÓA -> NÚT MUA
        if (!currentPuppetData.isUnlocked)
        {
            bool canAfford = TopBarController.Instance != null && TopBarController.Instance.HasEnoughMoney(currentPuppetData.unlockPrice);

            if (txtButtonLabel != null)
            {
                string priceStr = TopBarController.FormatCurrency(currentPuppetData.unlockPrice);
                txtButtonLabel.text = canAfford ? $"Mua ({priceStr})" : $"Thiếu Tiền ({priceStr})";
            }

            if (imgButtonBg != null) imgButtonBg.color = canAfford ? colorBuy : colorCantAfford;
            if (btnUpgradePuppet != null) btnUpgradePuppet.gameObject.SetActive(false);
            return;
        }

        // 2. ĐÃ MỞ KHÓA -> BIỂU DIỄN HOẶC CẤT RỐI
        bool isDeploying = PuppetStageManager.Instance != null && PuppetStageManager.Instance.activePuppets.Contains(currentPuppetData);

        if (isDeploying)
        {
            if (txtButtonLabel != null) txtButtonLabel.text = "Cất Rối";
            if (imgButtonBg != null) imgButtonBg.color = colorRecall;
        }
        else
        {
            if (txtButtonLabel != null) txtButtonLabel.text = "Biểu Diễn";
            if (imgButtonBg != null) imgButtonBg.color = colorDeploy;
        }

        if (btnUpgradePuppet != null)
        {
            btnUpgradePuppet.gameObject.SetActive(true);
            int upCost = currentPuppetData.upgradePrice;
            if (txtUpgradePuppetLabel != null)
            {
                txtUpgradePuppetLabel.text = $"Nâng Cấp ({TopBarController.FormatCurrency(upCost)})";
            }
        }
    }

    public void OnClick_MainActionButton()
    {
        if (currentPuppetData == null) return;

        // Trường hợp 1: Mua con rối
        if (!currentPuppetData.isUnlocked)
        {
            if (TopBarController.Instance != null && !TopBarController.Instance.SpendMoney(currentPuppetData.unlockPrice))
            {
                if (InGameNotification.Instance != null)
                    InGameNotification.Instance.ShowError("Không đủ tiền mua con rối này!");
                return;
            }

            currentPuppetData.isUnlocked = true;

            // Đồng bộ thẻ ngoài danh sách
            RefreshAllPuppetCards();

            if (txtPrice != null) txtPrice.text = "Đã sở hữu";
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowSuccess($"Đã mở khóa {currentPuppetData.puppetName}!");

            UpdateButtonState();
            UpdateBuffDescription();
            return;
        }

        // Trường hợp 2: Biểu diễn hoặc cất rối
        if (PuppetStageManager.Instance == null) return;

        bool isDeploying = PuppetStageManager.Instance.activePuppets.Contains(currentPuppetData);
        if (isDeploying)
        {
            PuppetStageManager.Instance.RecallPuppet(currentPuppetData);
        }
        else
        {
            PuppetStageManager.Instance.TryDeployPuppet(currentPuppetData);
        }

        RefreshAllPuppetCards();
        UpdateButtonState();
        UpdateBuffDescription();
    }

    public void OnClick_UpgradePuppet()
    {
        if (currentPuppetData == null) return;

        int cost = currentPuppetData.upgradePrice;
        if (TopBarController.Instance != null && !TopBarController.Instance.SpendMoney(cost))
        {
            if (InGameNotification.Instance != null)
                InGameNotification.Instance.ShowError("Không đủ tiền nâng cấp con rối!");
            return;
        }

        currentPuppetData.currentLevel++;
        currentPuppetData.upgradePrice = Mathf.RoundToInt(currentPuppetData.upgradePrice * 1.5f);

        if (currentPuppetData.buffStats != null)
        {
            currentPuppetData.buffStats.ticketBonusPercent += 0.05f;
            currentPuppetData.buffStats.tipChanceBonus += 0.03f;
        }

        if (PuppetStageManager.Instance != null)
            PuppetStageManager.Instance.RecalculateAllBuffs();

        if (txtPuppetName != null)
            txtPuppetName.text = $"{currentPuppetData.puppetName} (Cấp {currentPuppetData.currentLevel})";

        RefreshAllPuppetCards();
        UpdateBuffDescription();
        UpdateButtonState();

        if (InGameNotification.Instance != null)
            InGameNotification.Instance.ShowSuccess($"Đã nâng {currentPuppetData.puppetName} lên Cấp {currentPuppetData.currentLevel}!");
    }

    public void OnClick_StoryInfoButton()
    {
        if (currentPuppetData == null) return;
        isShowingStory = !isShowingStory;
        if (storyPanel != null) storyPanel.SetActive(isShowingStory);
    }

    private void RefreshAllPuppetCards()
    {
        PuppetCardUI[] allCards = Object.FindObjectsByType<PuppetCardUI>(FindObjectsSortMode.None);
        foreach (var card in allCards)
        {
            if (card != null && card.puppetData == currentPuppetData)
                card.UpdateCardDisplay();
        }
    }

    public void ClosePopup()
    {
        gameObject.SetActive(false);
    }
}