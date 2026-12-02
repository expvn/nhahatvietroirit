using UnityEngine;

[System.Serializable]
public class PuppetBuffStats
{
    public float ticketBonusPercent = 0f;
    public float tipChanceBonus = 0f;
    public float tipAmountBonusPercent = 0f;
    public float serviceTimeReduction = 0f;
    public int extraCapacity = 0;
}

[CreateAssetMenu(fileName = "NewPuppetData", menuName = "WaterPuppet/Puppet Data")]
public class PuppetData : ScriptableObject
{
    [Header("1. Thông tin cơ bản")]
    public string puppetId = "puppet_01";
    public string puppetName = "Tên Con Rối";
    [TextArea(2, 4)]
    public string description = "Mô tả truyền thuyết con rối...";

    [Header("2. Hiển thị & Prefab")]
    public Sprite puppetAvatar;
    public Sprite puppetIcon;
    public Sprite avatar;
    public Material puppetCropMaterial;
    public GameObject puppetPrefab;

    [Header("3. Thông số Biểu Diễn Rạp Thủy Đình")]
    [Tooltip("Số coin cần để thuê con rối biểu diễn")]
    public int performCost = 30;
    [Tooltip("Thời gian hiệu lực mỗi lần diễn (mặc định 60 giây)")]
    public float performDurationSeconds = 60f;
    [Tooltip("Số lượng khách gọi thêm mỗi chu kỳ")]
    public int guestBatchCount = 2;
    [Tooltip("Chu kỳ gọi thêm khách (giây)")]
    public float guestCallIntervalSeconds = 15f;
    [Tooltip("Thời gian nghỉ ngơi sau khi diễn xong (giây)")]
    public float restCooldownSeconds = 30f;

    [Header("4. Trường Tương Thích (Legacy)")]
    public int scenarioId = 1;
    public string scenarioName = "Làng Quê";
    public bool isUnlocked = true;
    public bool isEquipped = false;
    public int unlockPrice = 100;
    public int price = 100;
    public int currentLevel = 1;
    public int level = 1;
    public int currentStars = 1;
    public int stars = 1;
    public int upgradePrice = 50;
    public float bonusIncomePercent = 0f;
    public float bonusTipRatePercent = 0f;
    public PuppetBuffStats buffStats = new PuppetBuffStats();

    public string GetPerformanceSummary()
    {
        int minutes = Mathf.RoundToInt(performDurationSeconds / 60f);
        string durStr = minutes >= 1 ? $"{minutes} phút" : $"{Mathf.RoundToInt(performDurationSeconds)} giây";
        int restSec = Mathf.RoundToInt(restCooldownSeconds > 0f ? restCooldownSeconds : 30f);
        return $"Gọi {guestBatchCount} khách / {Mathf.RoundToInt(guestCallIntervalSeconds)}s • Diễn {durStr} • Nghỉ {restSec}s.";
    }

    public bool IsUnlocked() => isUnlocked;
    public void Unlock() => isUnlocked = true;
}
