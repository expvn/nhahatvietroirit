using UnityEngine;

[System.Serializable]
public class PuppetBuffStats
{
    [Tooltip("Tăng % giá vé (0.2 = +20% giá vé)")]
    public float ticketBonusPercent = 0f;

    [Tooltip("Tăng % tỷ lệ khách tip (0.15 = +15% tỷ lệ)")]
    public float tipChanceBonus = 0f;

    [Tooltip("Tăng % tiền tip (0.5 = +50% số tiền tip)")]
    public float tipAmountBonusPercent = 0f;

    [Tooltip("Giảm thời gian phục vụ vé (giây)")]
    public float serviceTimeReduction = 0f;

    [Tooltip("Cộng thêm sức chứa khán giả")]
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

    [Header("2. Phân loại vở kịch (Ghép cặp nhận Buff)")]
    [Tooltip("Mã số vở kịch (Ví dụ: 1 = Làng Quê, 2 = Hồ Gươm, 3 = Tứ Linh...)")]
    public int scenarioId = 1;
    [Tooltip("Tên vở kịch để hiển thị lên Popup UI")]
    public string scenarioName = "Làng Quê";

    // Hình ảnh hiển thị
    public Sprite puppetAvatar;       // Dùng cho thẻ bài & kéo thả
    public Sprite puppetIcon;
    public Sprite avatar;
    public Material puppetCropMaterial; // Dùng trong PuppetSlot
    public GameObject puppetPrefab;

    [Header("3. Trạng thái & Sở hữu")]
    public bool isUnlocked = false;
    public bool isEquipped = false;

    [Header("4. Kinh tế & Cấp độ")]
    public int unlockPrice = 100000;
    public int price = 100000;
    public int currentLevel = 1;
    public int level = 1;
    public int currentStars = 1;
    public int stars = 1;
    public int upgradePrice = 50000;

    [Header("5. Buff cũ hiển thị trên Popup UI")]
    public float bonusIncomePercent = 0f;
    public float bonusTipRatePercent = 0f;

    [Header("6. BUFF RIÊNG CỦA CON RỐI NÀY")]
    public PuppetBuffStats buffStats = new PuppetBuffStats();

    void OnValidate()
    {
        if (buffStats != null)
        {
            if (buffStats.ticketBonusPercent == 0f && bonusIncomePercent > 0f)
            {
                buffStats.ticketBonusPercent = bonusIncomePercent / 100f;
            }
            if (buffStats.tipChanceBonus == 0f && bonusTipRatePercent > 0f)
            {
                buffStats.tipChanceBonus = bonusTipRatePercent / 100f;
            }
        }
    }

    public bool IsUnlocked() => isUnlocked;
    public void Unlock() => isUnlocked = true;
}