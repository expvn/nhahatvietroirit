namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;

// Một dòng nâng cấp: kéo nút và chữ của nó vào đây trong Inspector
[System.Serializable]
public class UpgradeUI
{
    public string displayName;   // ví dụ: Ghế
    public Button button;
    public TMP_Text label;
    public double baseCost = 10000;
}

// BƯỚC 1: tiền tự tăng + 4 nâng cấp. (Chưa có khách, nhân vật, sao. Sẽ thêm ở các bước sau.)
public class EconomyManager : MonoBehaviour
{
    [Header("Kéo thả từ Hierarchy vào các ô này")]
    public TMP_Text moneyText;
    public TMP_Text incomeText;
    public Image progressFill;        // Image Type = Filled, Horizontal
    public UpgradeUI[] upgrades;      // đúng 4 phần tử: Ghế, Giá vé, Tốc độ, Chỗ diễn

    // ===== SỐ LIỆU: chỉnh ở đây =====
    const int MaxLevel = 10;
    const float Growth = 1.6f;                       // Giá = Base x 1.6 ^ Cấp
    const int IDX_SEATS = 0, IDX_PRICE = 1, IDX_SPEED = 2, IDX_SLOTS = 3;

    int Seats => 5 + level[IDX_SEATS];                          // 5 -> 15 ghế
    double TicketPrice => 2000 + 800 * level[IDX_PRICE];        // 2.000 -> 10.000 đ
    float CycleTime => 6f - 0.35f * level[IDX_SPEED];           // 6s -> 2.5s
    public int Slots => 2 + Mathf.FloorToInt(level[IDX_SLOTS] * 0.4f); // 2 -> 6 chỗ (dùng ở bước nhân vật)

    static readonly CultureInfo VN = new CultureInfo("vi-VN");
    double money = 100000;
    int[] level = new int[4];
    float timer;

    void Start()
    {
        for (int i = 0; i < upgrades.Length; i++)
        {
            int idx = i; // bắt buộc phải copy ra biến mới
            upgrades[i].button.onClick.AddListener(() => Buy(idx));
        }
        Refresh();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= CycleTime)
        {
            timer -= CycleTime;
            money += Seats * TicketPrice;     // thu nhập mỗi buổi = ghế x giá vé
        }
        progressFill.fillAmount = timer / CycleTime;
        Refresh();
    }

    double Cost(int i)
    {
        return upgrades[i].baseCost * Mathf.Pow(Growth, level[i]);
    }

    void Buy(int i)
    {
        if (level[i] >= MaxLevel) return;
        double c = Cost(i);
        if (money < c) return;
        money -= c;
        level[i]++;
    }

    string Fmt(double v)
    {
        return System.Math.Floor(v).ToString("N0", VN) + " đ";
    }

    void Refresh()
    {
        moneyText.text = Fmt(money);
        incomeText.text = "+" + Fmt(Seats * TicketPrice / CycleTime) + "/s";
        for (int i = 0; i < upgrades.Length; i++)
        {
            bool max = level[i] >= MaxLevel;
            double c = Cost(i);
            upgrades[i].label.text = upgrades[i].displayName + "\n" + level[i] + "/" + MaxLevel + "\n" + (max ? "TỐI ĐA" : Fmt(c));
            upgrades[i].button.interactable = !max && money >= c;
        }
    }

    // Để thử nhanh: chuột phải vào tên script trong Inspector, chọn dòng này
    [ContextMenu("Cheat +1.000.000 đ")]
    void Cheat() { money += 1000000; }
}

}
