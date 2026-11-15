using UnityEngine;

[System.Serializable]
public class BuffStats
{
    [Tooltip("Tăng % giá vé (0.2 = +20% giá vé)")]
    public float ticketBonusPercent = 0f;

    [Tooltip("Tăng % tỷ lệ khách cho tiền tip (0.15 = +15% tip)")]
    public float tipChanceBonus = 0f;

    [Tooltip("Tăng % giá trị tiền tip khi khách thưởng (0.5 = +50% tiền tip)")]
    public float tipAmountBonusPercent = 0f;

    [Tooltip("Giảm thời gian phục vụ vé/khách (giây)")]
    public float serviceTimeReduction = 0f;

    [Tooltip("Tăng thêm sức chứa khách tối đa")]
    public int extraCapacity = 0;
}

[System.Serializable]
public class PlayScenarioData
{
    public string playName = "Vở Kịch Mặc Định";
    [TextArea(2, 4)]
    public string description = "Mô tả vở kịch";
    
    [Header("Chỉ Số Buff Của Vở Kịch (Có Thể Chỉnh Sửa Tùy Ý)")]
    public BuffStats scenarioBuff = new BuffStats();
}