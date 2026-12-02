using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InGameNotification : MonoBehaviour
{
    public static InGameNotification Instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticInstance()
    {
        Instance = null;
    }

    [Header("--- CẤU HÌNH HÀNG ĐỢI (FEED LOG) ---")]
    [Tooltip("Khung chứa danh sách các dòng thông báo (Vertical Layout Group)")]
    public Transform notificationContainer;

    [Tooltip("Dòng Text mẫu (TextMeshProUGUI) để sinh ra dòng mới")]
    public TextMeshProUGUI textItemPrefab;

    [Tooltip("Số lượng thông báo tối đa cùng lúc trên màn hình")]
    public int maxItems = 6;

    [Header("--- THỜI GIAN HIỂN THỊ ---")]
    public float displayDuration = 2.5f;
    public float fadeSpeed = 3f;

    // Danh sách các thông báo đang hiển thị
    private List<GameObject> activeNotifications = new List<GameObject>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        if (notificationContainer == null) notificationContainer = transform;

        // Nếu quên tạo prefab riêng, tự giấu dòng text mẫu trên Inspector đi
        if (textItemPrefab != null && textItemPrefab.gameObject.scene.name != null)
        {
            textItemPrefab.gameObject.SetActive(false);
        }
    }

    void OnDisable()
    {
        for (int i = 0; i < activeNotifications.Count; i++)
        {
            if (activeNotifications[i] != null) Destroy(activeNotifications[i]);
        }
        activeNotifications.Clear();
    }

    /// <summary>
    /// Đẩy 1 thông báo mới vào hàng đợi
    /// </summary>
    public void PushMessage(string message, Color textColor)
    {
        if (textItemPrefab == null || notificationContainer == null) return;
        if (!isActiveAndEnabled) return;

        activeNotifications.RemoveAll(item => item == null);

        // Nếu đã đủ 6 thông báo, xóa ngay thông báo cũ nhất trên đầu
        if (activeNotifications.Count >= maxItems)
        {
            GameObject oldest = activeNotifications[0];
            activeNotifications.RemoveAt(0);
            if (oldest != null) Destroy(oldest);
        }

        // Tạo dòng text mới
        TextMeshProUGUI newItem = Instantiate(textItemPrefab, notificationContainer);
        newItem.gameObject.SetActive(true);
        newItem.text = message;
        newItem.color = textColor;
        newItem.transform.SetAsLastSibling();

        CanvasGroup cg = newItem.GetComponent<CanvasGroup>();
        if (cg == null) cg = newItem.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        activeNotifications.Add(newItem.gameObject);

        // Chạy hiệu ứng hiện -> chờ -> mờ dần -> tự hủy
        StartCoroutine(NotificationLifeRoutine(newItem.gameObject, cg));
    }

    private IEnumerator NotificationLifeRoutine(GameObject itemObj, CanvasGroup cg)
    {
        // 1. Hiện dần (Fade in)
        while (cg != null && cg.alpha < 1f)
        {
            cg.alpha += Time.unscaledDeltaTime * fadeSpeed * 2f;
            yield return null;
        }
        if (cg != null) cg.alpha = 1f;

        // 2. Giữ trên màn hình
        yield return new WaitForSecondsRealtime(displayDuration);

        // 3. Mờ dần (Fade out)
        while (cg != null && cg.alpha > 0f)
        {
            cg.alpha -= Time.unscaledDeltaTime * fadeSpeed;
            yield return null;
        }

        // 4. Biến mất và loại khỏi danh sách
        if (itemObj != null)
        {
            if (activeNotifications.Contains(itemObj)) activeNotifications.Remove(itemObj);
            Destroy(itemObj);
        }
    }

    // =========================================================================
    // CÁC HÀM TIỆN ÍCH CHO TỪNG LOẠI NGUỒN TIỀN & SỰ KIỆN
    // =========================================================================
    public void ShowTicket(double amount)
    {
        PushMessage($"Khách mua vé: +{TopBarController.FormatCurrency(amount)}đ", new Color(0.35f, 1f, 0.45f)); // Xanh lá
    }

    public void ShowTip(double amount)
    {
        PushMessage($"Khách tip: +{TopBarController.FormatCurrency(amount)}đ!", new Color(1f, 0.85f, 0.15f)); // Vàng óng
    }

    public void ShowToHeSold(double amount)
    {
        PushMessage($"Bán tò he: +{TopBarController.FormatCurrency(amount)}đ", new Color(1f, 0.55f, 0.2f)); // Cam ấm
    }

    public void ShowSouvenirSold(double amount)
    {
        PushMessage($"Bán quà lưu niệm: +{TopBarController.FormatCurrency(amount)}đ", new Color(0.35f, 0.85f, 1f)); // Xanh lam
    }

    public void ShowWarning(string warning)
    {
        PushMessage($"[Cảnh báo] {warning}", new Color(1f, 0.35f, 0.35f));
    }

    public void ShowSuccess(string msg)
    {
        PushMessage(msg, new Color(0.4f, 1f, 0.5f));
    }

    public void ShowError(string err)
    {
        PushMessage(err, new Color(1f, 0.25f, 0.25f));
    }

    // Giữ tương thích ngược với code cũ nếu có chỗ nào gọi ShowToast
    public void ShowToast(string message, Color textColor)
    {
        PushMessage(message, textColor);
    }
}