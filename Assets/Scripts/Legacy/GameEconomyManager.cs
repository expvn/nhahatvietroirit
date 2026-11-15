namespace RoiRit.Legacy
{
using UnityEngine;
using TMPro;

public class GameEconomyManager : MonoBehaviour
{
    public static GameEconomyManager Instance { get; private set; }

    [Header("1. Giao diện Tiền Tệ")]
    public TextMeshProUGUI txtCurrentMoney; // Kéo Text hiển thị tiền trên góc màn hình vào

    [Header("2. Cấu hình ban đầu")]
    public long startingMoney = 500000;    // Số tiền khởi tạo khi người chơi mới vào game (500k)

    private long currentMoney;
    private const string MONEY_KEY = "Player_Current_Money";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Tải số tiền đã lưu (nếu lần đầu chơi thì cấp tiền khởi tạo)
        currentMoney = (long)PlayerPrefs.GetFloat(MONEY_KEY, startingMoney);
        UpdateMoneyUI();
    }

    public long GetCurrentMoney()
    {
        return currentMoney;
    }

    /// <summary>
    /// Thêm tiền (Vé diễn, tiền tip khán giả)
    /// </summary>
    public void AddMoney(long amount)
    {
        if (amount <= 0) return;
        currentMoney += amount;
        SaveMoney();
        UpdateMoneyUI();
    }

    /// <summary>
    /// Trừ tiền khi mua con rối (Trả về true nếu đủ tiền mua)
    /// </summary>
    public bool SpendMoney(long amount)
    {
        if (currentMoney >= amount)
        {
            currentMoney -= amount;
            SaveMoney();
            UpdateMoneyUI();
            return true;
        }
        return false;
    }

    private void SaveMoney()
    {
        PlayerPrefs.SetFloat(MONEY_KEY, (float)currentMoney);
        PlayerPrefs.Save();
    }

    public void UpdateMoneyUI()
    {
        if (txtCurrentMoney != null)
        {
            txtCurrentMoney.text = $"{currentMoney:N0} đ";
        }
    }
}
}
