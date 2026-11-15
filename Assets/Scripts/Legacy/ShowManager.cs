namespace RoiRit.Legacy
{
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class AudienceSpawnData
{
    [Header("1. Thông tin loại khách")]
    public string audienceName = "Khách Dân Thường";
    public GameObject audiencePrefab;

    [Header("2. Tỷ lệ xuất hiện theo mốc Sao (Trọng số %)")]
    public float weightAt0Star = 50f;
    public float weightAt1Star = 40f;
    public float weightAt2Star = 30f;
    public float weightAt3Star = 20f;
    public float weightAt4Star = 10f;
    public float weightAt5Star = 5f;

    [Header("3. Cài đặt Tỷ lệ & Mức Tip")]
    [Range(0f, 1f)]
    public float baseTipChance = 0.35f;
    public float minTipPercent = 0.3f;
    public float maxTipPercent = 0.6f;

    public float GetWeightByStars(int stars)
    {
        switch (stars)
        {
            case 0: return weightAt0Star;
            case 1: return weightAt1Star;
            case 2: return weightAt2Star;
            case 3: return weightAt3Star;
            case 4: return weightAt4Star;
            case 5: return weightAt5Star;
            default: return weightAt5Star;
        }
    }
}

public class ShowManager : MonoBehaviour
{
    public static ShowManager Instance;

    [Header("--- CÔNG TẮC BẬT GAME ---")]
    public bool isGameStarted = false;

    [Header("--- HỆ THỐNG CẤP ĐỘ KHÁN GIẢ ---")]
    [Range(1, 20)]
    public int currentLevel = 1;
    public int audiencePerLevel = 5;

    [Header("--- KỊCH BẢN KINH TẾ CƠ BẢN ---")]
    public int currentTicketPrice = 1000;
    public float serviceInterval = 0.6f;
    public float spawnInterval = 1.2f;

    [Header("--- PREFAB ĐỒNG XU RƠI ---")]
    public GameObject coinPrefab;

    [Header("Bộ Điều Khiển Giao Diện")]
    public TopBarController topBarController; 

    [Header("Các Điểm Mốc")]
    public Transform spawnPoint;
    public Transform ticketCounter;
    public Transform entranceGate;
    public Transform exitGate;
    public BoxCollider2D watchArea;

    [Header("Cấu hình Hàng Đợi")]
    public Vector2 queueDirection = new Vector2(-1f, 0f);
    public float spacing = 0.8f;

    [Header("Danh Sách Cấu Hình Khách")]
    public List<AudienceSpawnData> audienceConfigs = new List<AudienceSpawnData>();

    private List<AudienceController> waitingQueue = new List<AudienceController>();
    private List<AudienceController> insideAudience = new List<AudienceController>();

    private Coroutine spawnCoroutine;
    private Coroutine serveCoroutine;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (topBarController == null)
        {
            topBarController = Object.FindFirstObjectByType<TopBarController>();
        }
    }

    void Update()
    {
        if (isGameStarted && Time.timeScale == 0f)
        {
            if (PauseMenuController.Instance == null || !PauseMenuController.Instance.isPaused)
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void TurnOnGame()
    {
        isGameStarted = true;
        Time.timeScale = 1f;

        if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
        if (serveCoroutine != null) StopCoroutine(serveCoroutine);

        spawnCoroutine = StartCoroutine(ContinuousSpawnRoutine());
        serveCoroutine = StartCoroutine(TicketServingRoutine());

        Debug.Log("<color=green>[ShowManager] ĐÃ BẬT CÔNG TẮC THÀNH CÔNG! BẮT ĐẦU VÒNG LẶP KHÁCH!</color>");
    }

    public void TurnOffGame()
    {
        isGameStarted = false;

        if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
        if (serveCoroutine != null) StopCoroutine(serveCoroutine);

        for (int i = waitingQueue.Count - 1; i >= 0; i--)
        {
            if (waitingQueue[i] != null) Destroy(waitingQueue[i].gameObject);
        }
        waitingQueue.Clear();

        for (int i = insideAudience.Count - 1; i >= 0; i--)
        {
            if (insideAudience[i] != null) Destroy(insideAudience[i].gameObject);
        }
        insideAudience.Clear();
    }

    public int GetInsideAudienceCount()
    {
        return insideAudience != null ? insideAudience.Count : 0;
    }

    public void SetLevel(int newLevel)
    {
        currentLevel = newLevel;
    }

    public void UpdateTicketPrice(int newPrice)
    {
        currentTicketPrice = newPrice;
    }

    public int GetMaxAudienceCapacity()
    {
        int baseCap = Mathf.Max(1, currentLevel * audiencePerLevel);
        int buffExtra = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalExtraCapacity : 0;
        return baseCap + buffExtra;
    }

    public float GetEffectiveServiceInterval()
    {
        float reduction = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalServiceTimeReduction : 0f;
        return Mathf.Max(0.1f, serviceInterval - reduction);
    }

    public int GetEffectiveTicketPrice()
    {
        float multiplier = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalTicketMultiplier : 1f;
        return Mathf.RoundToInt(currentTicketPrice * multiplier);
    }

    /// <summary>
    /// KẾT MÀN: NẾU RỐI HỎNG THÌ BỎ QUA HOAN HÔ (KHÔNG BUFF TIP CLIMAX)
    /// </summary>
    public void TriggerShowCompletedClimax()
    {
        if (!isGameStarted) return;

        // Bỏ qua hoan hô khi rối bị hỏng
        if (PuppetWorkshopManager.Instance != null && PuppetWorkshopManager.Instance.isPuppetBroken)
        {
            Debug.Log("<color=orange>[ShowManager] Rối đang hỏng -> Không có hiệu ứng khán giả hoan hô!</color>");
            return;
        }

        foreach (var aud in insideAudience)
        {
            if (aud != null) aud.OnShowCompletedClimax();
        }
    }

    IEnumerator ContinuousSpawnRoutine()
    {
        // KHÁCH VẪN LIÊN TỤC SINH RA KỂ CẢ KHI RỐI HỎNG
        while (isGameStarted)
        {
            if (audienceConfigs != null && audienceConfigs.Count > 0 && spawnPoint != null && ticketCounter != null)
            {
                int maxCapacity = GetMaxAudienceCapacity();
                int currentTotal = waitingQueue.Count + insideAudience.Count;

                if (currentTotal < maxCapacity)
                {
                    SpawnAndQueueAudience();
                }
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    IEnumerator TicketServingRoutine()
    {
        // VẪN SOÁT VÉ ĐÓN KHÁCH VÀO RẠP BÌNH THƯỜNG KỂ CẢ KHI RỐI HỎNG
        while (isGameStarted)
        {
            if (waitingQueue.Count > 0)
            {
                AudienceController firstInLine = waitingQueue[0];
                waitingQueue.RemoveAt(0);

                if (firstInLine != null)
                {
                    insideAudience.Add(firstInLine);
                    firstInLine.AdmitIntoTheater();
                    UpdateQueuePositions();
                }
            }

            yield return new WaitForSeconds(GetEffectiveServiceInterval());
        }
    }

    AudienceSpawnData GetRandomAudienceByStars()
    {
        int currentStars = 0;
        if (TopBarController.Instance != null) currentStars = TopBarController.Instance.currentStars;

        float totalWeight = 0f;
        foreach (var config in audienceConfigs)
        {
            if (config.audiencePrefab != null) totalWeight += config.GetWeightByStars(currentStars);
        }

        if (totalWeight <= 0f) return audienceConfigs[0];

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var config in audienceConfigs)
        {
            if (config.audiencePrefab != null)
            {
                cumulative += config.GetWeightByStars(currentStars);
                if (roll <= cumulative) return config;
            }
        }

        return audienceConfigs[0];
    }

    void SpawnAndQueueAudience()
    {
        AudienceSpawnData selectedData = GetRandomAudienceByStars();
        if (selectedData == null || selectedData.audiencePrefab == null) return;

        Vector3 spawnPos = spawnPoint.position + new Vector3(Random.Range(-0.2f, 0.2f), 0, 0);
        GameObject newObj = Instantiate(selectedData.audiencePrefab, spawnPos, Quaternion.identity);
        AudienceController aud = newObj.GetComponent<AudienceController>();

        if (aud != null)
        {
            aud.customTipChance = selectedData.baseTipChance;
            aud.customMinTipPercent = selectedData.minTipPercent;
            aud.customMaxTipPercent = selectedData.maxTipPercent;

            int myIndex = waitingQueue.Count;
            waitingQueue.Add(aud);

            Vector3 queuePos = GetQueueSlotPosition(myIndex);
            aud.SetupQueue(this, watchArea, ticketCounter, entranceGate, exitGate, queuePos, topBarController);
        }
    }

    public Vector3 GetQueueSlotPosition(int index)
    {
        Vector3 basePos = ticketCounter.position;
        Vector3 offset = new Vector3(queueDirection.x, queueDirection.y, 0f).normalized * (index * spacing);
        return basePos + offset;
    }

    void UpdateQueuePositions()
    {
        for (int i = 0; i < waitingQueue.Count; i++)
        {
            if (waitingQueue[i] != null)
            {
                waitingQueue[i].MoveToQueueSlot(GetQueueSlotPosition(i));
            }
        }
    }

    public void OnAudienceLeft(AudienceController aud)
    {
        if (insideAudience.Contains(aud)) insideAudience.Remove(aud);
    }
}
}
