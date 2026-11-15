using RoiRit.Managers;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaffHandbookController : MonoBehaviour
{
    [Header("--- 1. BA KHU VỰC ĐẶT ẢNH PHÔI THỢ NGHỀ ---")]
    public GameObject avatarSlot1;
    public GameObject avatarSlot2;
    public GameObject avatarSlot3;

    [Header("--- 2. TÊN NGHỀ & CÂU CHUYỆN ---")]
    public TextMeshProUGUI txtJobTitle;
    public TextMeshProUGUI txtStory;

    [Header("--- 3. CÁC Ô TEXT CHỈ SỐ VÀ PHẦN TRĂM ---")]
    public TextMeshProUGUI txtCurrentPercent;
    public TextMeshProUGUI txtNextPercent;
    public TextMeshProUGUI txtCurrentStat;
    public TextMeshProUGUI txtNextStat;

    [Header("--- 4. THANH BAR MỨC ĐỘ ---")]
    public GameObject experienceBar;

    [Header("--- 5. NÚT HÀNH ĐỘNG (THUÊ / NÂNG CẤP) ---")]
    public Button btnUpgrade;
    public Image btnUpgradeImage;
    [Tooltip("Text nhãn trên nút, ví dụ: 'THUÊ' hoặc 'NÂNG CẤP'")]
    public TextMeshProUGUI txtButtonLabel;
    public TextMeshProUGUI txtCost;

    public Color colorCanAfford = new Color(0.2f, 0.8f, 0.2f, 1f);   // Xanh lá (Đủ tiền)
    public Color colorCannotAfford = new Color(0.85f, 0.2f, 0.2f, 1f); // Đỏ (Thiếu tiền / Max)
    public Color colorHireButton = new Color(0.95f, 0.6f, 0.1f, 1f);   // Vàng cam nổi bật khi Chưa Thuê

    [Header("--- 6. CÁC NÚT ĐIỀU HƯỚNG ---")]
    public Button btnPrevPage;
    public Button btnNextPage;
    public Button btnClose;

    [Header("--- DỮ LIỆU CÁC TRANG ---")]
    public int currentPage = 0; // 0: Tò he, 1: Sửa rối, 2: Bán quà

    private readonly string[] jobTitles = {
        "Làm Tò He Truyền Thống",
        "Bảo Trì & Sửa Rối Nước",
        "Bán Đồ Lưu Niệm Hội Làng"
    };

    private readonly string[] jobStories = {
        "Bà sinh ra tại làng nghề tò he Xuân La cổ truyền. Từ đôi bàn tay thoăn thoắt nhào bột gạo nếp, nhuộm từ hoa quả tự nhiên, từng chú rồng, phượng, gà trống dân gian sống động ra đời. Tiếng cười reo vui của con trẻ chính là niềm vui lớn nhất đời thợ nặn.",
        "Cả đời gắn bó với gỗ sung, gỗ mít bên bờ ao làng. Đôi tay gân guốc thoăn thoắt từng đường đục, tỉ mẩn quét từng lớp sơn son thếp vàng để chú Tễu, rồng vàng luôn tươi tắn, ngâm mình dưới nước mà không mục nát. Với ông, mỗi lần phục chế con rối là một lần thổi hồn cho nghệ thuật truyền thống sống mãi.",
        "Mỗi độ tan buổi diễn dưới mái Thủy đình, sạp hàng tre nhỏ của bà lại tấp nập tiếng cười ríu rít của trẻ thơ và du khách thập phương. Từng chiếc nón lá tí hon, chú rối que gỗ xinh xắn hay chiếc sáo trúc mộc mạc đều được bà gói ghém cẩn thận như gửi gắm một mảnh hồn quê."
    };

    private readonly string[] percentLabels = { "0%", "25%", "50%", "75%", "100%" };
    private readonly float[] fillAmounts = { 0f, 0.25f, 0.5f, 0.75f, 1f };

    private bool[] fallbackHired = new bool[3] { false, false, false };
    private int[] fallbackLevels = new int[3] { 0, 0, 0 };

    void Start()
    {
        if (btnPrevPage != null) btnPrevPage.onClick.AddListener(PrevPage);
        if (btnNextPage != null) btnNextPage.onClick.AddListener(NextPage);
        if (btnClose != null) btnClose.onClick.AddListener(CloseHandbook);
        if (btnUpgrade != null) btnUpgrade.onClick.AddListener(OnActionButtonClicked);

        UpdateHandbookUI();
    }

    void OnEnable()
    {
        UpdateHandbookUI();
    }

    void Update()
    {
        CheckMoneyAndRefreshButtonColor();
    }

    public void NextPage()
    {
        if (currentPage < 2)
        {
            currentPage++;
            UpdateHandbookUI();
        }
    }

    public void PrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdateHandbookUI();
        }
    }

    public void CloseHandbook()
    {
        gameObject.SetActive(false);
    }

    public void UpdateHandbookUI()
    {
        // 1. Phôi ảnh 3 nhân viên
        if (avatarSlot1) avatarSlot1.SetActive(currentPage == 0);
        if (avatarSlot2) avatarSlot2.SetActive(currentPage == 1);
        if (avatarSlot3) avatarSlot3.SetActive(currentPage == 2);

        // 2. Tiêu đề và câu chuyện
        if (txtJobTitle) txtJobTitle.text = jobTitles[currentPage];
        if (txtStory) txtStory.text = jobStories[currentPage];

        bool isHired = GetCurrentHiredState();
        int level = GetCurrentLevel();

        // 3. Cập nhật thanh bar tiến độ
        UpdateExperienceBar(isHired ? level : 0);

        // 4. TRƯỜNG HỢP A: CHƯA THUÊ NHÂN VIÊN
        if (!isHired)
        {
            if (txtButtonLabel) txtButtonLabel.text = "THUÊ";
            if (txtCurrentPercent) txtCurrentPercent.text = "--";
            if (txtNextPercent) txtNextPercent.text = "Cấp 1";

            if (currentPage == 0 || currentPage == 1)
            {
                if (txtCurrentStat) txtCurrentStat.text = "Chưa làm";
                if (txtNextStat) txtNextStat.text = "60 giây";
            }
            else
            {
                if (txtCurrentStat) txtCurrentStat.text = "Chưa bán";
                if (txtNextStat) txtNextStat.text = "30s - 10%";
            }

            double hireCost = GetCurrentCost();
            if (txtCost) txtCost.text = TopBarController.FormatCurrency(hireCost) + " đ";
            if (btnUpgrade) btnUpgrade.interactable = true;
        }
        // 5. TRƯỜNG HỢP B: ĐÃ THUÊ - ĐÃ MAX CẤP
        else if (level >= 4)
        {
            if (txtButtonLabel) txtButtonLabel.text = "TỐI ĐA";
            if (txtCurrentPercent) txtCurrentPercent.text = "100%";
            if (txtNextPercent) txtNextPercent.text = "MAX";

            if (currentPage == 0 || currentPage == 1)
            {
                if (txtCurrentStat) txtCurrentStat.text = "10 giây";
                if (txtNextStat) txtNextStat.text = "Tối đa";
            }
            else
            {
                if (txtCurrentStat) txtCurrentStat.text = "10s - 35% vé";
                if (txtNextStat) txtNextStat.text = "Tối đa";
            }

            if (txtCost) txtCost.text = "TỐI ĐA";
            if (btnUpgrade) btnUpgrade.interactable = false;
        }
        // 6. TRƯỜNG HỢP C: ĐÃ THUÊ - CÒN NÂNG CẤP ĐƯỢC
        else
        {
            if (txtButtonLabel) txtButtonLabel.text = "NÂNG CẤP";
            if (txtCurrentPercent) txtCurrentPercent.text = percentLabels[level];
            if (txtNextPercent) txtNextPercent.text = percentLabels[level + 1];

            if (currentPage == 0 || currentPage == 1)
            {
                int curSec = 60 - (level * 10);
                int nextSec = 60 - ((level + 1) * 10);
                if (txtCurrentStat) txtCurrentStat.text = $"{curSec} giây";
                if (txtNextStat) txtNextStat.text = $"{nextSec} giây";
            }
            else
            {
                float[] intervals = (StaffManager.Instance != null) ? StaffManager.Instance.souvenirIntervals : new float[] { 30f, 25f, 20f, 15f, 10f };
                float[] percents = (StaffManager.Instance != null) ? StaffManager.Instance.souvenirPricePercents : new float[] { 0.10f, 0.1625f, 0.225f, 0.2875f, 0.35f };

                float curSec = intervals[level];
                float nextSec = intervals[level + 1];
                float curP = percents[level] * 100f;
                float nextP = percents[level + 1] * 100f;

                if (txtCurrentStat) txtCurrentStat.text = $"{curSec:0}s - {curP:0.#}%";
                if (txtNextStat) txtNextStat.text = $"{nextSec:0}s - {nextP:0.#}%";
            }

            double currentCost = GetCurrentCost();
            if (txtCost) txtCost.text = TopBarController.FormatCurrency(currentCost) + " đ";
            if (btnUpgrade) btnUpgrade.interactable = true;
        }

        CheckMoneyAndRefreshButtonColor();

        if (btnPrevPage) btnPrevPage.interactable = (currentPage > 0);
        if (btnNextPage) btnNextPage.interactable = (currentPage < 2);
    }

    private void UpdateExperienceBar(int level)
    {
        if (experienceBar == null) return;

        int clamped = Mathf.Clamp(level, 0, 4);
        float targetFill = fillAmounts[clamped];

        Slider slider = experienceBar.GetComponent<Slider>();
        if (slider == null) slider = experienceBar.GetComponentInChildren<Slider>();

        if (slider != null)
        {
            if (slider.maxValue <= 4)
                slider.value = clamped;
            else
                slider.value = targetFill * slider.maxValue;
            return;
        }

        Image img = experienceBar.GetComponent<Image>();
        if (img == null || img.type != Image.Type.Filled)
        {
            Image[] childImgs = experienceBar.GetComponentsInChildren<Image>();
            foreach (var cImg in childImgs)
            {
                if (cImg.type == Image.Type.Filled)
                {
                    img = cImg;
                    break;
                }
            }
        }

        if (img != null)
        {
            img.type = Image.Type.Filled;
            img.fillAmount = targetFill;
        }
    }

    private void CheckMoneyAndRefreshButtonColor()
    {
        bool isHired = GetCurrentHiredState();
        int level = GetCurrentLevel();

        if (isHired && level >= 4)
        {
            if (btnUpgradeImage) btnUpgradeImage.color = colorCannotAfford;
            return;
        }

        double cost = GetCurrentCost();
        bool hasEnough = TopBarController.Instance != null ? TopBarController.Instance.HasEnoughMoney(cost) : true;

        if (btnUpgradeImage != null)
        {
            if (!hasEnough)
            {
                btnUpgradeImage.color = colorCannotAfford;
            }
            else
            {
                btnUpgradeImage.color = (!isHired) ? colorHireButton : colorCanAfford;
            }
        }
    }

    void OnActionButtonClicked()
    {
        bool isHired = GetCurrentHiredState();

        if (StaffManager.Instance != null)
        {
            if (!isHired)
            {
                // Hành động: THUÊ
                bool success = StaffManager.Instance.HireStaff(currentPage);
                if (success) UpdateHandbookUI();
            }
            else
            {
                // Hành động: NÂNG CẤP
                int level = GetCurrentLevel();
                if (level >= 4) return;

                bool success = StaffManager.Instance.UpgradeStaff(currentPage);
                if (success) UpdateHandbookUI();
            }
        }
        else
        {
            // Dự phòng nếu test độc lập không có StaffManager
            if (!fallbackHired[currentPage])
                fallbackHired[currentPage] = true;
            else if (fallbackLevels[currentPage] < 4)
                fallbackLevels[currentPage]++;

            UpdateHandbookUI();
        }
    }

    private bool GetCurrentHiredState()
    {
        return StaffManager.Instance != null ? StaffManager.Instance.IsStaffHired(currentPage) : fallbackHired[currentPage];
    }

    private int GetCurrentLevel()
    {
        return StaffManager.Instance != null ? StaffManager.Instance.GetStaffLevel(currentPage) : fallbackLevels[currentPage];
    }

    private double GetCurrentCost()
    {
        if (StaffManager.Instance != null)
        {
            if (!StaffManager.Instance.IsStaffHired(currentPage))
                return StaffManager.Instance.GetHireCost(currentPage);
            
            return StaffManager.Instance.GetUpgradeCost(currentPage, StaffManager.Instance.GetStaffLevel(currentPage));
        }

        return 20000;
    }
}