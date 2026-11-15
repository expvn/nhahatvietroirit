namespace RoiRit.Legacy
{
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TipCoin : MonoBehaviour
{
    // Danh sách toàn bộ đồng xu đang có mặt trên sàn
    public static List<TipCoin> activeCoins = new List<TipCoin>();
    public const int MAX_UNCOLLECTED_COINS = 10; // Giới hạn tối đa 10 xu

    [Header("Giá trị đồng xu")]
    public int coinValue = 100;

    [Header("Cài đặt hiệu ứng nảy")]
    public float bounceHeight = 0.5f;
    public float bounceDuration = 0.35f;

    [Header("Độ nhạy nhặt (Pixel màn hình)")]
    public float pickupPixelRadius = 80f; 

    private bool isCollected = false;
    private Vector3 startPos;
    private Vector3 landPos;
    private SpriteRenderer sr;
    private Camera mainCam;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        mainCam = Camera.main;
    }

    void OnEnable()
    {
        if (!activeCoins.Contains(this))
        {
            activeCoins.Add(this);
        }
    }

    void OnDisable()
    {
        if (activeCoins.Contains(this))
        {
            activeCoins.Remove(this);
        }
    }

    public void InitCoin(int value, Vector3 spawnOrigin)
    {
        coinValue = value;
        startPos = spawnOrigin;

        float randomX = Random.Range(-0.6f, 0.6f);
        float randomY = Random.Range(-0.4f, -0.1f);
        landPos = spawnOrigin + new Vector3(randomX, randomY, 0f);

        landPos.z = -2f;
        transform.position = new Vector3(startPos.x, startPos.y, -2f);

        if (sr != null)
        {
            sr.sortingOrder = 50;
        }

        StartCoroutine(BounceRoutine());

        // Kiểm tra nếu tổng số xu trên sàn vượt quá 10 xu
        CheckAutoCollectThreshold();
    }

    IEnumerator BounceRoutine()
    {
        float timer = 0f;
        while (timer < bounceDuration && !isCollected)
        {
            timer += Time.deltaTime;
            float t = timer / bounceDuration;

            Vector3 currentGround = Vector3.Lerp(startPos, landPos, t);
            float arc = Mathf.Sin(t * Mathf.PI) * bounceHeight;

            transform.position = new Vector3(currentGround.x, currentGround.y + arc, -2f);
            yield return null;
        }

        if (!isCollected)
        {
            transform.position = landPos;
            StartCoroutine(IdleFloatingRoutine());
        }
    }

    IEnumerator IdleFloatingRoutine()
    {
        Vector3 basePos = transform.position;
        while (!isCollected)
        {
            float wave = Mathf.Sin(Time.time * 6f) * 0.05f;
            transform.position = basePos + new Vector3(0, wave, 0);
            yield return null;
        }
    }

    void Update()
    {
        if (isCollected) return;

        CheckMouseScreenDistance();
    }

    // Quét chuột nhặt thủ công (Được 100% tiền)
    void CheckMouseScreenDistance()
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        Vector2 mouseScreenPos = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            mouseScreenPos = Mouse.current.position.ReadValue();
        }
#else
        mouseScreenPos = Input.mousePosition;
#endif

        Vector3 coinScreenPos = mainCam.WorldToScreenPoint(transform.position);

        if (coinScreenPos.z > 0)
        {
            float distInPixels = Vector2.Distance(mouseScreenPos, new Vector2(coinScreenPos.x, coinScreenPos.y));
            if (distInPixels <= pickupPixelRadius)
            {
                // Nhặt tay bằng chuột -> nhận đủ 100% tiền
                CollectCoin(false);
            }
        }
    }

    // ==========================================
    // CƠ CHẾ TỰ ĐỘNG THU THẬP KHI QUÁ 10 XU
    // ==========================================
    static void CheckAutoCollectThreshold()
    {
        // Lọc danh sách những đồng xu chưa bị nhặt
        List<TipCoin> uncollectedCoins = new List<TipCoin>();
        for (int i = 0; i < activeCoins.Count; i++)
        {
            if (activeCoins[i] != null && !activeCoins[i].isCollected)
            {
                uncollectedCoins.Add(activeCoins[i]);
            }
        }

        // Nếu vượt quá 10 xu trên sàn
        if (uncollectedCoins.Count > MAX_UNCOLLECTED_COINS)
        {
            Debug.Log($"<color=orange>[TipCoin] Quá {MAX_UNCOLLECTED_COINS} xu trên sàn! Tự động thu gom và trừ 30% giá trị!</color>");

            // Tự động thu gom toàn bộ số xu thừa (hoặc toàn bộ xu đang có) bị trừ 30% giá trị
            foreach (var coin in uncollectedCoins)
            {
                if (coin != null && !coin.isCollected)
                {
                    coin.CollectCoin(true); // true = Tự động thu thập (bị trừ 30%)
                }
            }
        }
    }

    /// <summary>
    /// Hàm nhặt tiền:
    /// isAutoPenalty = true: Tự động gom (nhận 70% tiền, trừ 30%)
    /// isAutoPenalty = false: Rê chuột nhặt tay (nhận 100% tiền)
    /// </summary>
    public void CollectCoin(bool isAutoPenalty)
    {
        if (isCollected) return;
        isCollected = true;
        StopAllCoroutines();

        int finalValue = coinValue;

        if (isAutoPenalty)
        {
            // Bị trừ 30% giá trị (chỉ còn nhận 70%)
            finalValue = Mathf.RoundToInt(coinValue * 0.7f);
            if (finalValue < 1) finalValue = 1;
        }

        // Cộng tiền vào TopBar
        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.AddMoney(finalValue);
        }

        StartCoroutine(CollectAnimationRoutine(isAutoPenalty));
    }

    IEnumerator CollectAnimationRoutine(bool isAutoPenalty)
    {
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 originPos = transform.position;
        Vector3 originScale = transform.localScale;

        // Nếu bị tự thu gom và phạt 30%, đổi màu đỏ cam nhẹ để người chơi biết bị phạt
        if (isAutoPenalty && sr != null)
        {
            sr.color = new Color(1f, 0.4f, 0.4f, 1f);
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position = originPos + new Vector3(0, t * 0.8f, 0);
            transform.localScale = Vector3.Lerp(originScale, Vector3.zero, t);

            if (sr != null)
            {
                Color c = sr.color;
                c.a = Mathf.Lerp(1f, 0f, t);
                sr.color = c;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
}
