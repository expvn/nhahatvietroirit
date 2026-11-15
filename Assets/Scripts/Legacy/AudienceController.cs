namespace RoiRit.Legacy
{
using UnityEngine;
using System.Collections;

public enum AudienceState
{
    Queueing,
    EnteringTicketGate,
    WatchingAndWandering,
    WalkingToExit
}

public class AudienceController : MonoBehaviour
{
    [Header("Cài đặt Di chuyển")]
    public float moveSpeed = 2.0f;
    public bool isFacingRight = true;
    public float fixedZ = -1f;

    [Header("Cài đặt Vùng Cấm / Vật cản (Đài phun nước, Hồ sen...)")]
    public LayerMask obstacleLayer;             // Chọn Layer "Obstacle" trên Inspector
    public float obstacleCheckRadius = 0.4f;

    [Header("Hiệu ứng Tấm Vé")]
    public GameObject ticketPrefab;             // Kéo TicketPop_Prefab vào đây

    [Header("Thời gian ở lại xem kịch (15s - 60s)")]
    public float minStayDuration = 15f; 
    public float maxStayDuration = 60f; 

    [Header("Thông số Tip Riêng (Nhận từ ShowManager)")]
    public float customTipChance = 0.35f;       // Tỷ lệ tip mỗi 5s
    public float customMinTipPercent = 0.3f;    // % tối thiểu giá vé
    public float customMaxTipPercent = 0.6f;    // % tối đa giá vé

    public AudienceState currentState = AudienceState.Queueing;

    // --- BIẾN LOGIC TIP ---
    private bool hasTipped = false;             
    private float tipIntervalTimer = 5.0f;      
    private bool isClimaxBuffActive = false;    

    private ShowManager manager;
    private Collider2D watchArea;               // Hỗ trợ cả Box, Polygon và Composite Collider
    private Transform ticketCounter;
    private Transform entranceGate;
    private Transform exitGate;
    private TopBarController topBar;

    private Vector3 initialScale;
    private Vector3 targetDestination;
    private bool isMoving = false;

    private float minX, maxX, minY, maxY;

    void Awake()
    {
        initialScale = transform.localScale;
        if (Mathf.Approximately(initialScale.x, 0f))
        {
            initialScale = new Vector3(1.6f, 2.25f, 1f);
        }
    }

    void Update()
    {
        if (isMoving)
        {
            Vector3 target = new Vector3(targetDestination.x, targetDestination.y, fixedZ);
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

            ApplyFacing(target.x > transform.position.x);

            if (Vector2.Distance(new Vector2(transform.position.x, transform.position.y), 
                                new Vector2(target.x, target.y)) < 0.05f)
            {
                transform.position = target;
                isMoving = false;
            }
        }
    }

    public void SetupQueue(ShowManager mgr, Collider2D area, Transform counter, Transform entrance, Transform exit, Vector3 targetQueueSlot, TopBarController topBarRef)
    {
        manager = mgr;
        watchArea = area;
        ticketCounter = counter;
        entranceGate = entrance;
        exitGate = exit;
        topBar = topBarRef;

        if (watchArea != null)
        {
            Bounds b = watchArea.bounds;
            minX = b.min.x + 0.5f; maxX = b.max.x - 0.5f;
            minY = b.min.y + 0.5f; maxY = b.max.y - 0.5f;
        }
        else
        {
            minX = -3f; maxX = 3f; minY = -2f; maxY = 2f;
        }

        transform.position = new Vector3(transform.position.x, transform.position.y, fixedZ);
        currentState = AudienceState.Queueing;
        MoveToQueueSlot(targetQueueSlot);
    }

    public void MoveToQueueSlot(Vector3 slotPos)
    {
        targetDestination = slotPos;
        isMoving = true;
    }

    public void AdmitIntoTheater()
    {
        StartCoroutine(EnterTheaterRoutine());
    }

    IEnumerator EnterTheaterRoutine()
    {
        currentState = AudienceState.EnteringTicketGate;

        // 1. Đi tới quầy mua vé
        if (ticketCounter != null)
        {
            targetDestination = ticketCounter.position;
            isMoving = true;
            while (isMoving) yield return null;
        }

        // --- HIỆU ỨNG TẤM VÉ NẢY LÊN KHI MUA VÉ XONG ---
        if (ticketPrefab != null)
        {
            GameObject ticketObj = Instantiate(ticketPrefab, transform.position, Quaternion.identity);
            TicketPopEffect pop = ticketObj.GetComponent<TicketPopEffect>();
            if (pop != null)
            {
                pop.TriggerPop(transform.position);
            }
        }

        // 2. Thu tiền vé (Đã cộng dồn Buff từ PuppetStageManager)
        int baseTicket = manager != null ? manager.currentTicketPrice : 1000;
        float ticketMultiplier = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalTicketMultiplier : 1f;
        int effectiveTicketPrice = Mathf.RoundToInt(baseTicket * ticketMultiplier);

        if (topBar != null)
        {
            topBar.AddMoney(effectiveTicketPrice);
        }

        // Báo khách mua vé lên thanh thông báo
        if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowTicket(effectiveTicketPrice);
        }

        // 3. Bước qua cổng vào rạp
        if (entranceGate != null)
        {
            targetDestination = entranceGate.position;
            isMoving = true;
            while (isMoving) yield return null;
        }

        currentState = AudienceState.WatchingAndWandering;
        StartCoroutine(WanderAndWatchRoutine());
    }

    IEnumerator WanderAndWatchRoutine()
    {
        float totalStayTime = Random.Range(minStayDuration, maxStayDuration);
        float elapsedStayTime = 0f;
        tipIntervalTimer = 5.0f;

        while (elapsedStayTime < totalStayTime && currentState == AudienceState.WatchingAndWandering)
        {
            targetDestination = GetSafeWanderTarget();
            isMoving = true;

            while (isMoving && currentState == AudienceState.WatchingAndWandering)
            {
                elapsedStayTime += Time.deltaTime;
                HandleTipTimer();
                yield return null;
            }

            float standDuration = Random.Range(3f, 5f);
            float standTimer = 0f;

            while (standTimer < standDuration && elapsedStayTime < totalStayTime && currentState == AudienceState.WatchingAndWandering)
            {
                standTimer += Time.deltaTime;
                elapsedStayTime += Time.deltaTime;
                HandleTipTimer();
                yield return null;
            }
        }

        if (currentState == AudienceState.WatchingAndWandering)
        {
            StartCoroutine(LeaveRoutine());
        }
    }

    Vector3 GetSafeWanderTarget()
    {
        int maxAttempts = 30;

        for (int i = 0; i < maxAttempts; i++)
        {
            float rx = Random.Range(minX, maxX);
            float ry = Random.Range(minY, maxY);
            Vector2 candidatePos = new Vector2(rx, ry);

            if (watchArea != null && !watchArea.OverlapPoint(candidatePos))
            {
                continue;
            }

            if (obstacleLayer.value != 0)
            {
                Collider2D hit = Physics2D.OverlapCircle(candidatePos, obstacleCheckRadius, obstacleLayer);
                if (hit != null)
                {
                    continue;
                }
            }

            return new Vector3(candidatePos.x, candidatePos.y, fixedZ);
        }

        return new Vector3(transform.position.x, transform.position.y, fixedZ);
    }

    void HandleTipTimer()
    {
        if (hasTipped) return;

        tipIntervalTimer -= Time.deltaTime;
        if (tipIntervalTimer <= 0f)
        {
            tipIntervalTimer = 5.0f;
            TryEvaluateTip();
        }
    }

    void TryEvaluateTip()
    {
        if (hasTipped) return;

        float currentChance = customTipChance;
        float tipAmountMultiplier = 1f;

        if (PuppetStageManager.Instance != null)
        {
            currentChance += PuppetStageManager.Instance.totalTipChanceBonus;
            tipAmountMultiplier = PuppetStageManager.Instance.totalTipAmountMultiplier;
        }

        if (isClimaxBuffActive)
        {
            currentChance += 0.10f;
        }

        if (Random.value <= currentChance)
        {
            hasTipped = true;

            int baseTicket = manager != null ? manager.currentTicketPrice : 1000;
            float chosenRate = Random.Range(customMinTipPercent, customMaxTipPercent);

            if (isClimaxBuffActive)
            {
                chosenRate *= 1.5f;
            }

            chosenRate *= tipAmountMultiplier;

            int finalTipAmount = Mathf.RoundToInt(baseTicket * chosenRate);
            if (finalTipAmount < 100) finalTipAmount = 100;

            SpawnTipCoin(finalTipAmount);
        }

        isClimaxBuffActive = false;
    }

    public void OnShowCompletedClimax()
    {
        StartCoroutine(CheerAnimationRoutine());

        if (!hasTipped)
        {
            isClimaxBuffActive = true;
        }
    }

    void SpawnTipCoin(int amount)
    {
        StartCoroutine(CheerAnimationRoutine());

        if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowTip(amount);
        }

        if (manager != null && manager.coinPrefab != null)
        {
            GameObject coinObj = Instantiate(manager.coinPrefab, transform.position, Quaternion.identity);
            TipCoin coinScript = coinObj.GetComponent<TipCoin>();
            if (coinScript != null)
            {
                coinScript.InitCoin(amount, transform.position);
            }
        }
        else if (topBar != null)
        {
            topBar.AddMoney(amount);
        }
    }

    IEnumerator CheerAnimationRoutine()
    {
        Vector3 basePos = transform.position;
        float jumpHeight = 0.25f;
        int jumpCount = 2;

        for (int j = 0; j < jumpCount; j++)
        {
            float t = 0f;
            while (t < 0.12f)
            {
                t += Time.deltaTime;
                transform.position = basePos + new Vector3(0, Mathf.Lerp(0, jumpHeight, t / 0.12f), 0);
                yield return null;
            }
            t = 0f;
            while (t < 0.12f)
            {
                t += Time.deltaTime;
                transform.position = basePos + new Vector3(0, Mathf.Lerp(jumpHeight, 0, t / 0.12f), 0);
                yield return null;
            }
        }
        transform.position = basePos;
    }

    void ApplyFacing(bool wantMoveRight)
    {
        float absX = Mathf.Abs(initialScale.x);
        if (isFacingRight)
        {
            transform.localScale = wantMoveRight 
                ? new Vector3(absX, initialScale.y, initialScale.z) 
                : new Vector3(-absX, initialScale.y, initialScale.z);
        }
        else
        {
            transform.localScale = wantMoveRight 
                ? new Vector3(-absX, initialScale.y, initialScale.z) 
                : new Vector3(absX, initialScale.y, initialScale.z);
        }
    }

    IEnumerator LeaveRoutine()
    {
        currentState = AudienceState.WalkingToExit;

        if (exitGate != null)
        {
            targetDestination = exitGate.position;
            isMoving = true;
            while (isMoving) yield return null;
        }

        manager?.OnAudienceLeft(this);
        Destroy(gameObject);
    }
}
}
