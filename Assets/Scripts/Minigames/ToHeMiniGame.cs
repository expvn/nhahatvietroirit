using RoiRit.Managers;
using RoiRit.Core;
using UnityEngine;
using System.Collections;
using TMPro;

public class ToHeMiniGame : MonoBehaviour
{
    [Header("Giao diện chính cần ẩn khi chơi")]
    [Tooltip("Kéo GameObject chứa HUD (thanh tiền trên, thanh menu đỏ bên trái...) vào đây")]
    public GameObject mainHUD;

    [Header("Cài đặt mảnh ghép")]
    public PuzzlePiece[] pieces;           // Mảng chứa các mảnh ghép của con gà
    public GameObject completedImage;      // Hình ảnh tò he con gà hoàn chỉnh
    public GameObject incompleteGroup;     // Khung bóng mờ/khay lắp ráp dang dở

    [Header("Giao diện & UI Thưởng")]
    public int coinReward = 50;             // Tiền thưởng khi hoàn thành
    public GameObject victoryUI;            // Panel hoặc banner hiệu ứng chúc mừng
    public TextMeshProUGUI rewardText;      // Text hiển thị số tiền thưởng (+50đ)

    [Header("Thời gian tự đóng")]
    public float closeDelay = 2.0f;         // Thời gian chờ trước khi tự tắt popup lúc thắng (giây)

    private int snappedCount = 0;
    private bool isFinished = false;

    void OnEnable()
    {
        // 1. Tự động ẩn toàn bộ UI chơi game chính (HUD)
        if (mainHUD != null)
        {
            mainHUD.SetActive(false);
        }

        // 2. RESET TOÀN BỘ TRẠNG THÁI TRÒ CHƠI CHO LƯỢT MỚI
        ResetMiniGame();
    }

    void OnDisable()
    {
        // Tự động khôi phục hiện lại UI chính khi popup đóng
        if (mainHUD != null)
        {
            mainHUD.SetActive(true);
        }
    }

    /// <summary>
    /// Đưa mini-game về trạng thái ban đầu để người chơi ghép lại từ đầu
    /// </summary>
    public void ResetMiniGame()
    {
        snappedCount = 0;
        isFinished = false;

        // Reset từng mảnh ghép về lại khay
        if (pieces != null)
        {
            foreach (var piece in pieces)
            {
                if (piece != null)
                {
                    piece.ResetPiece();
                }
            }
        }

        // Đặt lại hiển thị hình ảnh
        if (completedImage != null) completedImage.SetActive(false);
        if (incompleteGroup != null) incompleteGroup.SetActive(true);
        if (victoryUI != null) victoryUI.SetActive(false);
        if (rewardText != null) rewardText.text = $"+{coinReward}đ";
    }

    public void OnPieceSnapped()
    {
        snappedCount++;

        int totalRequired = pieces != null ? pieces.Length : 0;
        if (snappedCount >= totalRequired && !isFinished)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        isFinished = true;

        if (incompleteGroup != null) incompleteGroup.SetActive(false);
        if (completedImage != null) completedImage.SetActive(true);
        if (victoryUI != null) victoryUI.SetActive(true);

        // 1. Thưởng tiền
        if (TopBarController.Instance != null)
        {
            TopBarController.Instance.AddMoney(coinReward);
        }
        else if (InGameNotification.Instance != null)
        {
            InGameNotification.Instance.ShowTip(coinReward);
        }

        // 2. Nạp đầy lại thanh hàng Tò He
        if (WorkshopManager.Instance != null)
        {
            WorkshopManager.Instance.OnToHeCraftedSuccess();
        }

        StartCoroutine(AutoCloseRoutine());
    }

    private IEnumerator AutoCloseRoutine()
    {
        yield return new WaitForSeconds(closeDelay);
        ClosePopup();
    }

    public void ClosePopup()
    {
        gameObject.SetActive(false);
    }
}