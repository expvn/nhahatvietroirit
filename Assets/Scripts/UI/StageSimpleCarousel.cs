using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class SimpleStagePoster
{
    public string stageTitle = "Múa Rối Nước";
    public Sprite posterSprite;
    public bool isComingSoon = false;
}

public class StageSimpleCarousel : MonoBehaviour
{
    [Header("1. Danh Sách Poster (Kéo ảnh vào đây)")]
    public List<SimpleStagePoster> posters = new List<SimpleStagePoster>();

    [Header("2. UI Trong Khung")]
    public Image imgPosterDisplay;
    public TextMeshProUGUI txtStageTitle;
    public GameObject comingSoonTag; // Nhãn hoặc lớp mờ ghi Coming Soon

    [Header("3. Nút Điều Hướng & Chấm Báo")]
    public Button btnLeft;
    public Button btnRight;
    public Image[] dotIndicators;
    public Color activeDotColor = new Color(0.78f, 0.15f, 0.15f, 1f);
    public Color inactiveDotColor = new Color(0.85f, 0.5f, 0.55f, 0.7f);

    [Header("4. Tốc độ lướt")]
    public float transitionSpeed = 5f;

    private int currentIndex = 0;
    private Coroutine slideRoutine;

    void Start()
    {
        if (btnLeft != null)
        {
            btnLeft.onClick.RemoveAllListeners();
            btnLeft.onClick.AddListener(PrevPoster);
        }

        if (btnRight != null)
        {
            btnRight.onClick.RemoveAllListeners();
            btnRight.onClick.AddListener(NextPoster);
        }

        UpdateUIImmediate();
    }

    public void NextPoster()
    {
        if (posters.Count <= 1) return;
        currentIndex = (currentIndex + 1) % posters.Count;
        SwitchPoster(1);
    }

    public void PrevPoster()
    {
        if (posters.Count <= 1) return;
        currentIndex--;
        if (currentIndex < 0) currentIndex = posters.Count - 1;
        SwitchPoster(-1);
    }

    void SwitchPoster(int direction)
    {
        if (slideRoutine != null) StopCoroutine(slideRoutine);
        slideRoutine = StartCoroutine(SlideRoutine(direction));
    }

    IEnumerator SlideRoutine(int direction)
    {
        if (imgPosterDisplay == null) yield break;

        RectTransform rect = imgPosterDisplay.rectTransform;
        Vector2 originalPos = Vector2.zero;
        Vector2 exitPos = new Vector2(-direction * 250f, 0f);
        Vector2 enterPos = new Vector2(direction * 250f, 0f);

        // 1. Trượt ảnh hiện tại ra khỏi khung
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * transitionSpeed;
            rect.anchoredPosition = Vector2.Lerp(originalPos, exitPos, t);
            yield return null;
        }

        // 2. Đổi dữ liệu ảnh và text của poster mới
        ApplyCurrentData();

        // 3. Đưa ảnh mới từ hướng đối diện trượt về tâm
        rect.anchoredPosition = enterPos;
        t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * transitionSpeed;
            rect.anchoredPosition = Vector2.Lerp(enterPos, originalPos, t);
            yield return null;
        }
        rect.anchoredPosition = originalPos;
    }

    void ApplyCurrentData()
    {
        if (posters.Count == 0 || currentIndex >= posters.Count) return;

        SimpleStagePoster current = posters[currentIndex];

        if (imgPosterDisplay != null)
        {
            imgPosterDisplay.sprite = current.posterSprite;
            imgPosterDisplay.color = current.posterSprite != null ? Color.white : new Color(1, 1, 1, 0);
        }

        if (txtStageTitle != null)
        {
            txtStageTitle.text = current.stageTitle;
        }

        if (comingSoonTag != null)
        {
            comingSoonTag.SetActive(current.isComingSoon);
        }

        UpdateDots();
    }

    void UpdateUIImmediate()
    {
        ApplyCurrentData();
        if (imgPosterDisplay != null)
        {
            imgPosterDisplay.rectTransform.anchoredPosition = Vector2.zero;
        }
    }

    void UpdateDots()
    {
        if (dotIndicators == null) return;
        for (int i = 0; i < dotIndicators.Length; i++)
        {
            if (dotIndicators[i] != null)
            {
                dotIndicators[i].color = (i == currentIndex) ? activeDotColor : inactiveDotColor;
            }
        }
    }
}