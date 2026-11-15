using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum CloudDirection
{
    LeftToRight,  // Trái sang Phải
    RightToLeft,  // Phải sang Trái
    BottomToTop,  // Dưới lên Trên
    TopToBottom   // Trên xuống Dưới
}

public class CloudShadowSpawner : MonoBehaviour
{
    [Header("--- 1. KHU VỰC KHOANH VÙNG (BOUNDS) ---")]
    [Tooltip("Kéo BoxCollider2D bao quanh sân khấu/đình làng vào đây")]
    public BoxCollider2D cloudZoneCollider;

    [Header("--- 2. PREFABS BÓNG MÂY ---")]
    [Tooltip("Kéo các mẫu Sprite đám mây vào đây")]
    public GameObject[] cloudPrefabs;

    [Header("--- 3. HƯỚNG MÂY TRÔI (TÙY CHỌN) ---")]
    [Tooltip("Chọn hướng mây bay mong muốn")]
    public CloudDirection cloudDirection = CloudDirection.BottomToTop;

    [Header("--- 4. SỐ LƯỢNG MÂY TRÊN TRỜI ---")]
    [Tooltip("Số mây rải rác có sẵn ngay từ đầu game")]
    public int initialCloudCount = 5;

    [Tooltip("Số lượng mây tối đa duy trì trên màn hình")]
    public int maxConcurrentClouds = 8;

    [Header("--- 5. KÍCH THƯỚC BÓNG MÂY ---")]
    [Tooltip("Kích thước nhỏ nhất")]
    public float minScale = 6.0f;

    [Tooltip("Kích thước lớn nhất")]
    public float maxScale = 12.0f;

    [Header("--- 6. THỜI GIAN & TỐC ĐỘ BAY ---")]
    [Tooltip("Thời gian chờ giữa các lần sinh mây mới (giây)")]
    public float minSpawnInterval = 2f;
    public float maxSpawnInterval = 4f;

    [Tooltip("Tốc độ trôi của bóng mây")]
    public float minSpeed = 0.8f;
    public float maxSpeed = 1.6f;

    [Tooltip("Khoảng lùi ngoài mép biên trước khi mây bay vào")]
    public float spawnOffsetPadding = 3.0f;

    private List<GameObject> activeClouds = new List<GameObject>();

    void Awake()
    {
        if (cloudZoneCollider == null)
        {
            cloudZoneCollider = GetComponent<BoxCollider2D>();
        }
    }

    void Start()
    {
        if (cloudZoneCollider == null)
        {
            Debug.LogWarning("[CloudShadowSpawner] Chưa gắn BoxCollider2D vào ô 'Cloud Zone Collider'!");
            return;
        }

        if (cloudPrefabs == null || cloudPrefabs.Length == 0)
        {
            Debug.LogError("[CloudShadowSpawner] Danh sách 'Cloud Prefabs' đang trống!");
            return;
        }

        // 1. Rải sẵn mây rải rác trong khung lúc vừa vào game
        SpawnInitialClouds();

        // 2. Chạy Coroutine sinh mây liên tục
        StartCoroutine(ContinuousSpawnRoutine());
    }

    void SpawnInitialClouds()
    {
        Bounds bounds = cloudZoneCollider.bounds;
        int countToSpawn = Mathf.Min(initialCloudCount, maxConcurrentClouds);

        for (int i = 0; i < countToSpawn; i++)
        {
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomY = Random.Range(bounds.min.y, bounds.max.y);
            Vector3 startPos = new Vector3(randomX, randomY, 0f);

            CreateCloud(startPos);
        }
    }

    IEnumerator ContinuousSpawnRoutine()
    {
        while (true)
        {
            CleanUpActiveList();

            if (activeClouds.Count < maxConcurrentClouds)
            {
                SpawnFromBoundary();
            }

            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);
        }
    }

    /// <summary>
    /// Sinh mây từ đúng mép biên đối diện với hướng bay
    /// </summary>
    void SpawnFromBoundary()
    {
        Bounds bounds = cloudZoneCollider.bounds;
        Vector3 spawnPosition = Vector3.zero;

        switch (cloudDirection)
        {
            case CloudDirection.LeftToRight:
                spawnPosition = new Vector3(bounds.min.x - spawnOffsetPadding, Random.Range(bounds.min.y, bounds.max.y), 0f);
                break;

            case CloudDirection.RightToLeft:
                spawnPosition = new Vector3(bounds.max.x + spawnOffsetPadding, Random.Range(bounds.min.y, bounds.max.y), 0f);
                break;

            case CloudDirection.BottomToTop:
                // Sinh ở mép dưới cùng
                spawnPosition = new Vector3(Random.Range(bounds.min.x, bounds.max.x), bounds.min.y - spawnOffsetPadding, 0f);
                break;

            case CloudDirection.TopToBottom:
                // Sinh ở mép trên cùng
                spawnPosition = new Vector3(Random.Range(bounds.min.x, bounds.max.x), bounds.max.y + spawnOffsetPadding, 0f);
                break;
        }

        CreateCloud(spawnPosition);
    }

    /// <summary>
    /// Tạo đám mây và gán vector vận tốc, giới hạn hủy tương ứng
    /// </summary>
    void CreateCloud(Vector3 position)
    {
        if (cloudPrefabs.Length == 0) return;

        Bounds bounds = cloudZoneCollider.bounds;
        Vector2 dirVector = Vector2.zero;
        float boundaryLimit = 0f;
        bool isVertical = false;

        switch (cloudDirection)
        {
            case CloudDirection.LeftToRight:
                dirVector = Vector2.right;
                boundaryLimit = bounds.max.x + spawnOffsetPadding;
                isVertical = false;
                break;

            case CloudDirection.RightToLeft:
                dirVector = Vector2.left;
                boundaryLimit = bounds.min.x - spawnOffsetPadding;
                isVertical = false;
                break;

            case CloudDirection.BottomToTop:
                dirVector = Vector2.up;
                boundaryLimit = bounds.max.y + spawnOffsetPadding;
                isVertical = true;
                break;

            case CloudDirection.TopToBottom:
                dirVector = Vector2.down;
                boundaryLimit = bounds.min.y - spawnOffsetPadding;
                isVertical = true;
                break;
        }

        int randomIndex = Random.Range(0, cloudPrefabs.Length);
        GameObject chosenPrefab = cloudPrefabs[randomIndex];
        if (chosenPrefab == null) return;

        GameObject newCloud = Instantiate(chosenPrefab, position, Quaternion.identity, transform);

        // Kích thước to ngẫu nhiên
        float randomScale = Random.Range(minScale, maxScale);
        newCloud.transform.localScale = new Vector3(randomScale, randomScale, 1f);

        // Tốc độ ngẫu nhiên
        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        CloudShadow shadowComp = newCloud.GetComponent<CloudShadow>();
        if (shadowComp == null)
        {
            shadowComp = newCloud.AddComponent<CloudShadow>();
        }

        shadowComp.Initialize(randomSpeed, dirVector, boundaryLimit, isVertical);

        activeClouds.Add(newCloud);
    }

    void CleanUpActiveList()
    {
        for (int i = activeClouds.Count - 1; i >= 0; i--)
        {
            if (activeClouds[i] == null)
            {
                activeClouds.RemoveAt(i);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (cloudZoneCollider != null)
        {
            Gizmos.color = new Color(0f, 1f, 0.5f, 0.35f);
            Gizmos.DrawCube(cloudZoneCollider.bounds.center, cloudZoneCollider.bounds.size);
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(cloudZoneCollider.bounds.center, cloudZoneCollider.bounds.size);
        }
    }
}