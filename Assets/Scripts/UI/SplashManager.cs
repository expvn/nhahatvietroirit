using System.Collections;
using UnityEngine;

public class SplashManager : MonoBehaviour
{
    [Header("Cac Panel Logo")]
    public CanvasGroup studioLogo; // Logo Littler
    public CanvasGroup gameLogo;   // Logo Rối! Rít
    public CanvasGroup mainMenu;   // Màn hình chính (Rạp Hát Việt)

    [Header("Thoi gian")]
    public float fadeDuration = 0.8f; // Thời gian mờ dần/hiện dần
    public float waitDuration = 1.5f; // Thời gian dừng lại cho người chơi nhìn rõ

    void Start()
    {
        // Khởi tạo trạng thái ban đầu: mờ hoàn toàn và KHÔNG chặn thao tác chuột
        InitCanvasGroup(studioLogo);
        InitCanvasGroup(gameLogo);
        InitCanvasGroup(mainMenu);

        // Bắt đầu chuỗi hiệu ứng
        StartCoroutine(PlaySplashScreenSequence());
    }

    IEnumerator PlaySplashScreenSequence()
    {
        // 1. Hiện Logo Studio Littler -> Chờ -> Tắt
        if (studioLogo != null)
        {
            yield return StartCoroutine(Fade(studioLogo, 0, 1, fadeDuration));
            yield return new WaitForSeconds(waitDuration);
            yield return StartCoroutine(Fade(studioLogo, 1, 0, fadeDuration));
            studioLogo.gameObject.SetActive(false);
        }

        // 2. Hiện Logo Game Rối! Rít -> Chờ -> Tắt
        if (gameLogo != null)
        {
            yield return StartCoroutine(Fade(gameLogo, 0, 1, fadeDuration));
            yield return new WaitForSeconds(waitDuration);
            yield return StartCoroutine(Fade(gameLogo, 1, 0, fadeDuration));
            gameLogo.gameObject.SetActive(false);
        }

        // 3. Hiện Menu Rạp Hát Việt lên
        if (mainMenu != null)
        {
            yield return StartCoroutine(Fade(mainMenu, 0, 1, fadeDuration));
            // CHỈ bật tương tác chuột khi Main Menu đã hiện lên đầy đủ
            mainMenu.interactable = true;
            mainMenu.blocksRaycasts = true;
        }
    }

    // Hiệu ứng mờ dần / hiện dần mượt mà
    IEnumerator Fade(CanvasGroup cg, float start, float end, float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, end, timer / duration);
            yield return null;
        }
        cg.alpha = end;
    }

    // Hàm hỗ trợ khởi tạo CanvasGroup an toàn, tránh lỗi Null
    void InitCanvasGroup(CanvasGroup cg)
    {
        if (cg != null)
        {
            cg.alpha = 0;
            cg.interactable = false; // Tắt tương tác để không chắn click
            cg.blocksRaycasts = false; // Tránh tàng hình nhưng vẫn chặn chuột
            cg.gameObject.SetActive(true);
        }
    }
}