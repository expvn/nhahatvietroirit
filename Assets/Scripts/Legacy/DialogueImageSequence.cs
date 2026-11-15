namespace RoiRit.Legacy
{
using UnityEngine;
using UnityEngine.UI;

public class DialogueImageSequence : MonoBehaviour
{
    [Header("--- CÁC ẢNH HỘP THOẠI (THEO THỨ TỰ) ---")]
    [Tooltip("Kéo lần lượt các GameObject ảnh thoại từ 1 đến hết vào đây")]
    public GameObject[] dialoguePages;

    [Header("--- NÚT HOẶC KHUNG NHẬN CLICK ---")]
    [Tooltip("Kéo Button phủ toàn bộ hộp thoại vào đây. Nếu để trống, script sẽ tự nhận Button trên chính đối tượng này")]
    public Button clickZoneButton;

    [Header("--- PANEL GỐC / DIALOGUE PANEL ---")]
    [Tooltip("Kéo Panel tổng chứa toàn bộ hộp thoại vào đây để tự tắt khi hết thoại")]
    public GameObject fullDialoguePanel;

    private int currentIndex = 0;

    void Awake()
    {
        // Nếu chưa kéo Button, tự lấy Button trên chính GameObject này
        if (clickZoneButton == null)
        {
            clickZoneButton = GetComponent<Button>();
        }

        if (clickZoneButton != null)
        {
            clickZoneButton.onClick.AddListener(NextDialogue);
        }
    }

    void OnEnable()
    {
        // Mỗi khi bật màn hội thoại lên, đưa về trang đầu tiên
        currentIndex = 0;
        ShowCurrentPage();
    }

    /// <summary>
    /// Hiển thị đúng trang hiện tại và ẩn toàn bộ các trang khác
    /// </summary>
    void ShowCurrentPage()
    {
        if (dialoguePages == null || dialoguePages.Length == 0) return;

        for (int i = 0; i < dialoguePages.Length; i++)
        {
            if (dialoguePages[i] != null)
            {
                dialoguePages[i].SetActive(i == currentIndex);
            }
        }
    }

    /// <summary>
    /// Chuyển sang ảnh thoại kế tiếp khi bấm vào
    /// </summary>
    public void NextDialogue()
    {
        currentIndex++;

        // Nếu đã qua hết tất cả các trang ảnh -> Ẩn toàn bộ hộp thoại
        if (currentIndex >= dialoguePages.Length)
        {
            CloseDialogue();
        }
        else
        {
            ShowCurrentPage();
        }
    }

    /// <summary>
    /// Đóng hoàn toàn hộp thoại
    /// </summary>
    public void CloseDialogue()
    {
        if (fullDialoguePanel != null)
        {
            fullDialoguePanel.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }

        Debug.Log("[Dialogue] Đã hoàn thành hướng dẫn thoại của Chú Tễu!");
    }
}
}
