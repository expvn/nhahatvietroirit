using RoiRit.Managers;
using RoiRit.Core;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseMenuController : MonoBehaviour
{
    public static PauseMenuController Instance;

    [Header("1. Nút Bắt Đầu Chơi Ở Menu Chính")]
    public Button btnPlayFromMenu;

    [Header("2. Nút Tạm Dừng Trong Game (HUD)")]
    public Button btnPauseHUD;

    [Header("3. Bảng Menu Tạm Dừng (Popup)")]
    public GameObject pauseMenuPanel; 
    public Button btnResume;          
    public Button btnQuit;            

    [Header("4. Giao diện (Dùng chung 1 Scene)")]
    public GameObject gameplayUIPanel;
    public GameObject mainMenuPanel;
    public GameObject loadingScreenPanel;

    [Header("5. Tấm Ảnh Che Đỏ")]
    [Tooltip("Kéo GameObject Menucoverbackground vào đây")]
    public GameObject menuCoverBackground;

    [Header("6. Cài đặt biến mất tấm đỏ")]
    [Tooltip("Tổng thời gian để tấm đỏ mờ dần đến trong suốt hẳn (giây)")]
    public float coverFadeDuration = 3f;

    [Header("7. Trạng thái")]
    public bool isPaused = false;

    private Coroutine coverRoutine;
    private Image coverImage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        Time.timeScale = 1f;
    }

    void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;

        // Tự động tìm tấm đỏ nếu trong Inspector quên chưa kéo
        if (menuCoverBackground == null)
        {
            menuCoverBackground = GameObject.Find("Menucoverbackground");
        }

        if (menuCoverBackground != null)
        {
            coverImage = menuCoverBackground.GetComponent<Image>();
        }

        ResetCoverToVisible();

        // Không bao giờ tự tắt chính GameObject đang giữ PauseMenuController
        if (pauseMenuPanel != null && pauseMenuPanel != gameObject)
        {
            pauseMenuPanel.SetActive(false);
        }

        if (btnPlayFromMenu != null)
        {
            btnPlayFromMenu.onClick.RemoveAllListeners();
            btnPlayFromMenu.onClick.AddListener(OnClick_StartPlay);
        }

        if (btnPauseHUD != null)
        {
            btnPauseHUD.onClick.RemoveAllListeners();
            btnPauseHUD.onClick.AddListener(TogglePause);
            btnPauseHUD.gameObject.SetActive(true);
        }

        if (btnResume != null)
        {
            btnResume.onClick.RemoveAllListeners();
            btnResume.onClick.AddListener(ResumeGame);
        }

        if (btnQuit != null)
        {
            btnQuit.onClick.RemoveAllListeners();
            btnQuit.onClick.AddListener(QuitToMainMenu);
        }
    }

    void Update()
    {
        bool pausePressed = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame)
            {
                pausePressed = true;
            }
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            pausePressed = true;
        }
#endif

        if (pausePressed)
        {
            if (mainMenuPanel != null && mainMenuPanel.activeSelf) return;
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
            pauseMenuPanel.transform.SetAsLastSibling();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseMenuPanel != null && pauseMenuPanel != gameObject) pauseMenuPanel.SetActive(false);
        if (btnPauseHUD != null) btnPauseHUD.gameObject.SetActive(true);
    }

    /// <summary>
    /// KHI BẤM NÚT PLAY
    /// </summary>
    public void OnClick_StartPlay()
    {
        Debug.Log("<color=cyan>[PauseMenu] Đã bấm nút Play thành công!</color>");

        Time.timeScale = 1f;
        isPaused = false;

        // Tìm lại nếu thiếu liên kết
        if (menuCoverBackground == null)
        {
            menuCoverBackground = GameObject.Find("Menucoverbackground");
        }

        if (menuCoverBackground != null && coverImage == null)
        {
            coverImage = menuCoverBackground.GetComponent<Image>();
        }

        SceneLoader activeSceneLoader = FindAnyObjectByType<SceneLoader>();
        if (activeSceneLoader != null && activeSceneLoader.loadingCG != null)
        {
            if (btnPauseHUD != null) btnPauseHUD.gameObject.SetActive(true);
            return;
        }

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (loadingScreenPanel != null) loadingScreenPanel.SetActive(false);

        if (gameplayUIPanel != null) gameplayUIPanel.SetActive(true);
        if (btnPauseHUD != null) btnPauseHUD.gameObject.SetActive(true);

        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.TurnOnGame();
        }

        // KÍCH HOẠT COROUTINE LÀM MỜ DẦN TẤM ĐỎ TRONG 3 GIÂY
        if (coverRoutine != null) StopCoroutine(coverRoutine);
        coverRoutine = StartCoroutine(FadeCoverToInvisibleRealtime(coverFadeDuration));
    }

    /// <summary>
    /// Coroutine làm mờ dần tấm đỏ sang trong suốt theo thời gian thực
    /// </summary>
    IEnumerator FadeCoverToInvisibleRealtime(float duration)
    {
        if (menuCoverBackground == null || coverImage == null)
        {
            yield break;
        }

        menuCoverBackground.SetActive(true);
        Debug.Log($"<color=yellow>[PauseMenu] Bắt đầu làm mờ tấm đỏ trong {duration} giây...</color>");

        float startAlpha = 1f;
        float endAlpha = 0f;
        float elapsed = 0f;

        Color baseColor = coverImage.color;

        // Đảm bảo tấm đỏ hiển thị rõ lúc đầu
        baseColor.a = startAlpha;
        coverImage.color = baseColor;

        // Vòng lặp hạ dần độ alpha xuống 0 trong vòng 3 giây
        while (elapsed < duration)
        {
            // Tăng biến đếm thời gian thực (bất chấp timeScale)
            elapsed += Time.unscaledDeltaTime; 
            
            float progress = Mathf.Clamp01(elapsed / duration);
            
            // Tính toán alpha mới dựa trên tỷ lệ phần trăm thời gian
            float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, progress);

            // Gán lại màu kèm alpha mới cho Image
            baseColor.a = currentAlpha;
            coverImage.color = baseColor;

            yield return null; // Chờ đến khung hình tiếp theo
        }

        // Ép dứt điểm về 0 để không bị lệch, sau đó tắt hẳn GameObject
        baseColor.a = endAlpha;
        coverImage.color = baseColor;
        menuCoverBackground.SetActive(false);

        Debug.Log("<color=green>[PauseMenu] THÀNH CÔNG: Tấm đỏ đã mờ hoàn toàn và biến mất!</color>");
    }

    private void ResetCoverToVisible()
    {
        if (menuCoverBackground == null) return;

        menuCoverBackground.SetActive(true);

        if (coverImage == null)
        {
            coverImage = menuCoverBackground.GetComponent<Image>();
        }

        if (coverImage != null)
        {
            Color c = coverImage.color;
            c.a = 1f;
            coverImage.color = c;
        }
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (coverRoutine != null) StopCoroutine(coverRoutine);

        ResetCoverToVisible();

        if (pauseMenuPanel != null && pauseMenuPanel != gameObject) pauseMenuPanel.SetActive(false);
        if (gameplayUIPanel != null && gameplayUIPanel.GetComponent<UnityEngine.EventSystems.EventSystem>() == null)
        {
            gameplayUIPanel.SetActive(false);
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
            mainMenuPanel.transform.SetAsLastSibling();

            CanvasGroup cg = mainMenuPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }
        }

        if (ShowManager.Instance != null)
        {
            ShowManager.Instance.TurnOffGame();
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}