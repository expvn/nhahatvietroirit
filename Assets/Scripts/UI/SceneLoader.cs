using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    [Header("1. Cac Panel Logo (Splash Screen)")]
    public CanvasGroup studioLogoCG; // Logo Littler
    public CanvasGroup gameLogoCG;   // Logo Rối! Rít
    public float logoWaitTime = 1.2f; // Thoi gian dung hien logo

    [Header("2. Cac Giao Dien Chinh")]
    public CanvasGroup mainMenuCG;   // Man hinh Menu (Rap Hat Viet)
    public CanvasGroup loadingCG;    // Man hinh Loading
    public CanvasGroup gameplayCG;   // Man hinh Gameplay San khau

    [Header("3. Thanh Tien Trinh Loading")]
    [Tooltip("Keo UI Image (kieu Filled) vao day neu dung cach 1")]
    public Image loadingFillImage;
    [Tooltip("Hoac keo UI Slider cu vao day neu van dung Slider")]
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    [Header("4. Cai Dat Thoi Gian")]
    public float fadeDuration = 0.5f;     // Toc do mo/sang dan
    public float fakeLoadDuration = 2.0f; // Thoi gian thanh chay tu 0% den 100%

    void Awake()
    {
        // Ep tat ca an di va dua Alpha ve 0 de chong nhay man hinh
        ResetPanel(studioLogoCG);
        ResetPanel(gameLogoCG);
        ResetPanel(mainMenuCG);
        ResetPanel(loadingCG);
        ResetPanel(gameplayCG);
    }

    void Start()
    {
        // Chay chuoi xuat hien Logo dau game
        StartCoroutine(PlaySplashScreenSequence());
    }

    // --- CHUOI HIEN THI LOGO DAU GAME ---
    IEnumerator PlaySplashScreenSequence()
    {
        yield return null; // Cho 1 frame de render sach se

        // 1. Logo Studio Littler
        if (studioLogoCG != null)
        {
            studioLogoCG.gameObject.SetActive(true);
            yield return StartCoroutine(Fade(studioLogoCG, 0f, 1f, fadeDuration));
            yield return new WaitForSeconds(logoWaitTime);
            yield return StartCoroutine(Fade(studioLogoCG, 1f, 0f, fadeDuration));
            ResetPanel(studioLogoCG);
        }

        // 2. Logo Game Roi! Rit
        if (gameLogoCG != null)
        {
            gameLogoCG.gameObject.SetActive(true);
            yield return StartCoroutine(Fade(gameLogoCG, 0f, 1f, fadeDuration));
            yield return new WaitForSeconds(logoWaitTime);
            yield return StartCoroutine(Fade(gameLogoCG, 1f, 0f, fadeDuration));
            ResetPanel(gameLogoCG);
        }

        // 3. Hien Menu Chinh
        if (mainMenuCG != null)
        {
            ShowPanel(mainMenuCG);
            yield return StartCoroutine(Fade(mainMenuCG, 0f, 1f, fadeDuration));
        }
    }

    // --- HAM GAN VAO NUT BAM 'CHOI NAO' ---
    public void StartGameWithLoading()
    {
        StartCoroutine(LoadingTransitionRoutine());
    }

    IEnumerator LoadingTransitionRoutine()
    {
        // Khoa tuong tac menu
        if (mainMenuCG != null)
        {
            mainMenuCG.interactable = false;
            mainMenuCG.blocksRaycasts = false;
        }

        // 1. Lam mo Menu
        yield return StartCoroutine(Fade(mainMenuCG, 1f, 0f, fadeDuration));
        ResetPanel(mainMenuCG);

        // 2. Reset thanh tien do ve 0 va hien Loading Screen
        UpdateProgress(0f);
        if (loadingCG != null)
        {
            ShowPanel(loadingCG);
            yield return StartCoroutine(Fade(loadingCG, 0f, 1f, fadeDuration));
        }

        // 3. Chay tien do tu 0% den 100%
        float timer = 0f;
        while (timer < fakeLoadDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / fakeLoadDuration);

            UpdateProgress(progress);

            yield return null;
        }

        UpdateProgress(1f);
        yield return new WaitForSeconds(0.2f); // Dung 1 nhip o 100%

        // 4. Lam mo Loading Screen
        yield return StartCoroutine(Fade(loadingCG, 1f, 0f, fadeDuration));
        ResetPanel(loadingCG);

        // 5. Sang dan Gameplay Screen
        if (gameplayCG != null)
        {
            ShowPanel(gameplayCG);
            yield return StartCoroutine(Fade(gameplayCG, 0f, 1f, fadeDuration));
        }
    }

    // Cap nhat thanh tien do (Tu dong nhan ca Image Filled hoac Slider)
    void UpdateProgress(float value)
    {
        if (loadingFillImage != null)
        {
            loadingFillImage.fillAmount = value;
        }

        if (progressBar != null)
        {
            progressBar.value = value;
        }

        if (progressText != null)
        {
            progressText.text = "Đang vào rạp... " + Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    // Ham lam mo/sang dan
    IEnumerator Fade(CanvasGroup cg, float start, float end, float duration)
    {
        if (cg == null) yield break;

        cg.alpha = start;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, end, elapsed / duration);
            yield return null;
        }

        cg.alpha = end;
    }

    void ShowPanel(CanvasGroup cg)
    {
        if (cg == null) return;
        cg.gameObject.SetActive(true);
        cg.interactable = true;
        cg.blocksRaycasts = true;
    }

    void ResetPanel(CanvasGroup cg)
    {
        if (cg == null) return;
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;
        cg.gameObject.SetActive(false);
    }
}