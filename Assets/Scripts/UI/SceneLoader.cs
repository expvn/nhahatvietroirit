using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Managers;

public class SceneLoader : MonoBehaviour
{
    [Header("1. Cac Panel Logo (Splash Screen)")]
    public CanvasGroup studioLogoCG;
    public CanvasGroup gameLogoCG;
    public float logoWaitTime = 1.2f;

    [Header("2. Cac Giao Dien Chinh")]
    public CanvasGroup mainMenuCG;
    public CanvasGroup loadingCG;
    public CanvasGroup gameplayCG;

    [Header("3. Thanh Tien Trinh Loading")]
    public Image loadingFillImage;
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    [Header("4. Cai Dat Thoi Gian")]
    public float fadeDuration = 0.5f;
    public float fakeLoadDuration = 2.0f;

    void Awake()
    {
        ResetPanel(studioLogoCG);
        ResetPanel(gameLogoCG);
        ResetPanel(mainMenuCG);
        ResetPanel(loadingCG);
        ResetPanel(gameplayCG);

        // Defer spawning audience until Loading finishes into Gameplay
        if (ShowManager.Instance != null && mainMenuCG != null)
        {
            ShowManager.Instance.isGameStarted = false;
        }
    }

    void Start()
    {
        StartCoroutine(PlaySplashScreenSequence());
    }

    IEnumerator PlaySplashScreenSequence()
    {
        yield return null;

        if (studioLogoCG != null)
        {
            studioLogoCG.gameObject.SetActive(true);
            yield return StartCoroutine(Fade(studioLogoCG, 0f, 1f, fadeDuration));
            yield return new WaitForSecondsRealtime(logoWaitTime);
            yield return StartCoroutine(Fade(studioLogoCG, 1f, 0f, fadeDuration));
            ResetPanel(studioLogoCG);
        }

        if (gameLogoCG != null)
        {
            gameLogoCG.gameObject.SetActive(true);
            yield return StartCoroutine(Fade(gameLogoCG, 0f, 1f, fadeDuration));
            yield return new WaitForSecondsRealtime(logoWaitTime);
            yield return StartCoroutine(Fade(gameLogoCG, 1f, 0f, fadeDuration));
            ResetPanel(gameLogoCG);
        }

        if (mainMenuCG != null)
        {
            ShowPanel(mainMenuCG);
            yield return StartCoroutine(Fade(mainMenuCG, 0f, 1f, fadeDuration));
        }
        else if (gameplayCG != null)
        {
            ShowPanel(gameplayCG);
            if (ShowManager.Instance != null) ShowManager.Instance.TurnOnGame();
        }
    }

    public void StartGameWithLoading()
    {
        StartCoroutine(LoadingTransitionRoutine());
    }

    IEnumerator LoadingTransitionRoutine()
    {
        if (mainMenuCG != null)
        {
            mainMenuCG.interactable = false;
            mainMenuCG.blocksRaycasts = false;
        }

        yield return StartCoroutine(Fade(mainMenuCG, 1f, 0f, fadeDuration));
        ResetPanel(mainMenuCG);

        UpdateProgress(0f);
        if (loadingCG != null)
        {
            ShowPanel(loadingCG);
            yield return StartCoroutine(Fade(loadingCG, 0f, 1f, fadeDuration));
        }

        float timer = 0f;
        while (timer < fakeLoadDuration)
        {
            timer += Time.unscaledDeltaTime;
            UpdateProgress(Mathf.Clamp01(timer / fakeLoadDuration));
            yield return null;
        }

        UpdateProgress(1f);
        yield return new WaitForSecondsRealtime(0.2f);

        yield return StartCoroutine(Fade(loadingCG, 1f, 0f, fadeDuration));
        ResetPanel(loadingCG);

        if (gameplayCG != null)
        {
            ShowPanel(gameplayCG);
            yield return StartCoroutine(Fade(gameplayCG, 0f, 1f, fadeDuration));
        }

        Time.timeScale = 1f;

        // Now start village gameplay & audience spawning cleanly
        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.TurnOnGame();
        }
    }

    void UpdateProgress(float value)
    {
        if (loadingFillImage != null) loadingFillImage.fillAmount = value;
        if (progressBar != null) progressBar.value = value;
        if (progressText != null) progressText.text = "Đang vào rạp... " + Mathf.RoundToInt(value * 100f) + "%";
    }

    IEnumerator Fade(CanvasGroup cg, float start, float end, float duration)
    {
        if (cg == null) yield break;

        cg.alpha = start;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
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
