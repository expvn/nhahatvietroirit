using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class StagePosterData
{
    [Header("1. Tên Sân Khấu")]
    public string categoryTitle = "Sân khấu";
    public string stageTitle = "Múa Rối Nước";

    [Header("2. Hình ảnh Poster")]
    public Sprite posterSprite;

    [Header("3. Trạng thái")]
    [Tooltip("Tích chọn nếu là sân khấu Tuồng / Chưa hoàn thiện")]
    public bool isComingSoon = false;
    public int stageId = 0;
}

public class StagePosterCarousel : MonoBehaviour
{
    public static StagePosterCarousel Instance;

    [Header("--- 1. DANH SÁCH 3 SÂN KHẤU (CẤU HÌNH TRÊN INSPECTOR) ---")]
    public List<StagePosterData> stageList = new List<StagePosterData>
    {
        new StagePosterData { categoryTitle = "Sân khấu", stageTitle = "Múa Rối Nước", isComingSoon = false, stageId = 0 },
        new StagePosterData { categoryTitle = "Sân khấu", stageTitle = "Nghệ Thuật Tuồng", isComingSoon = true, stageId = 1 },
        new StagePosterData { categoryTitle = "Sân khấu", stageTitle = "Hát Xèo / Hát Xẩm", isComingSoon = true, stageId = 2 }
    };

    [Header("--- 2. UI HIỂN THỊ TIÊU ĐỀ ---")]
    public TextMeshProUGUI txtCategoryTitle; // Text "Sân khấu"
    public TextMeshProUGUI txtStageTitle;    // Text "Múa Rối Nước"

    [Header("--- 3. UI POSTER & COMING SOON ---")]
    public Image imgPoster;                  // Ảnh poster ở giữa
    public GameObject comingSoonOverlay;     // Panel phủ mờ (chứa chữ Coming Soon)
    public TextMeshProUGUI txtComingSoon;    // Text "Coming Soon"

    [Header("--- 4. NÚT ĐIỀU HƯỚNG TRÁI / PHẢI ---")]
    public Button btnPrev;                   // Nút tròn đỏ bên trái
    public Button btnNext;                   // Nút tròn đỏ bên phải

    [Header("--- 5. 3 CHẤM BÁO TRANG (Ở ĐÁY KHUNG) ---")]
    public Image[] dotIndicators = new Image[3];
    public Color dotActiveColor = new Color(0.78f, 0.15f, 0.15f, 1f);   // Đỏ đậm giống hình
    public Color dotInactiveColor = new Color(0.85f, 0.5f, 0.55f, 0.8f); // Hồng nhạt giống hình

    private int currentIndex = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        // Gán sự kiện click cho 2 nút tròn mũi tên
        if (btnPrev != null)
        {
            btnPrev.onClick.RemoveAllListeners();
            btnPrev.onClick.AddListener(OnClick_Prev);
        }

        if (btnNext != null)
        {
            btnNext.onClick.RemoveAllListeners();
            btnNext.onClick.AddListener(OnClick_Next);
        }

        UpdateDisplay();
    }

    public void OnClick_Prev()
    {
        if (stageList == null || stageList.Count == 0) return;
        currentIndex--;
        if (currentIndex < 0) currentIndex = stageList.Count - 1; // Xoay vòng về cuối
        UpdateDisplay();
    }

    public void OnClick_Next()
    {
        if (stageList == null || stageList.Count == 0) return;
        currentIndex++;
        if (currentIndex >= stageList.Count) currentIndex = 0;   // Xoay vòng về đầu
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (stageList == null || stageList.Count == 0 || currentIndex >= stageList.Count) return;

        StagePosterData current = stageList[currentIndex];

        // 1. Cập nhật tiêu đề chữ
        if (txtCategoryTitle != null) txtCategoryTitle.text = current.categoryTitle;
        if (txtStageTitle != null) txtStageTitle.text = current.stageTitle;

        // 2. Cập nhật hình ảnh poster
        if (imgPoster != null)
        {
            if (current.posterSprite != null)
            {
                imgPoster.sprite = current.posterSprite;
                imgPoster.gameObject.SetActive(true);
            }
            else
            {
                // Nếu chưa có ảnh thì để màu nền nhạt
                imgPoster.gameObject.SetActive(false);
            }
        }

        // 3. Hiển thị lớp phủ Coming Soon nếu là sân khấu chưa hoàn thiện
        if (comingSoonOverlay != null)
        {
            comingSoonOverlay.SetActive(current.isComingSoon);
        }

        if (txtComingSoon != null && current.isComingSoon)
        {
            txtComingSoon.text = "SẮP RA MẮT\n<size=65%>Coming Soon</size>";
        }

        // 4. Đồng bộ 3 chấm tròn bên dưới
        UpdateDots();
    }

    private void UpdateDots()
    {
        if (dotIndicators == null || dotIndicators.Length == 0) return;

        for (int i = 0; i < dotIndicators.Length; i++)
        {
            if (dotIndicators[i] != null)
            {
                bool isActive = (i == currentIndex);
                dotIndicators[i].color = isActive ? dotActiveColor : dotInactiveColor;
                dotIndicators[i].transform.localScale = isActive ? new Vector3(1.15f, 1.15f, 1f) : Vector3.one;
            }
        }
    }
}