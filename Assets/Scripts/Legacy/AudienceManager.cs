namespace RoiRit.Legacy
{
using System.Collections.Generic;
using UnityEngine;

public class AudienceManager : MonoBehaviour
{
    public static AudienceManager Instance { get; private set; }

    [Header("1. Vùng sân đứng của khán giả")]
    public Transform spawnPoint; // Cổng vào rạp hát
    public BoxCollider2D audienceZoneCollider; // Vùng Collider xác định phạm vi sân khán giả

    [Header("2. Prefab Khán giả")]
    public GameObject[] audiencePrefabs; // Các mẫu ngoại hình khán giả

    [Header("3. Quy mô khán giả theo cấp độ")]
    public int baseCapacity = 5;      // 1 sao: 5 khách
    public int perStarCapacity = 5;   // Mỗi sao cộng thêm 5 khách (5 sao = 25 khách)

    private List<GameObject> activeAudiences = new List<GameObject>();
    private Vector2 minZone;
    private Vector2 maxZone;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        CalculateZoneBounds();
        UpdateAudienceCapacity();
    }

    void Update()
    {
        // Kiểm tra nếu cần sinh thêm khách cho đủ số lượng cho phép
        int maxCapacity = GetCurrentMaxCapacity();
        if (activeAudiences.Count < maxCapacity)
        {
            SpawnSingleAudience();
        }
    }

    private void CalculateZoneBounds()
    {
        if (audienceZoneCollider != null)
        {
            Bounds b = audienceZoneCollider.bounds;
            minZone = new Vector2(b.min.x, b.min.y);
            maxZone = new Vector2(b.max.x, b.max.y);
        }
        else
        {
            // Mặc định nếu chưa gắn collider sân
            minZone = new Vector2(-10f, -8f);
            maxZone = new Vector2(10f, 2f);
        }
    }

    public int GetCurrentMaxCapacity()
    {
        int stars = 1;
        if (TopBarController.Instance != null)
        {
            stars = TopBarController.Instance.currentStars;
        }
        return baseCapacity + (stars - 1) * perStarCapacity;
    }

    public void UpdateAudienceCapacity()
    {
        int targetCapacity = GetCurrentMaxCapacity();
        while (activeAudiences.Count < targetCapacity)
        {
            SpawnSingleAudience();
        }
    }

    private void SpawnSingleAudience()
    {
        if (audiencePrefabs == null || audiencePrefabs.Length == 0) return;

        // Chọn ngẫu nhiên mẫu khán giả
        GameObject prefab = audiencePrefabs[Random.Range(0, audiencePrefabs.Length)];
        Vector3 startPos = spawnPoint != null ? spawnPoint.position : (Vector3)minZone;

        GameObject guest = Instantiate(prefab, startPos, Quaternion.identity);
        activeAudiences.Add(guest);

        AudienceAgent agent = guest.GetComponent<AudienceAgent>();
        if (agent != null)
        {
            agent.InitArea(minZone, maxZone);
        }
    }
}
}
