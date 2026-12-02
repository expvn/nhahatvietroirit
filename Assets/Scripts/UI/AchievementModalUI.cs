using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    [System.Serializable]
    public class AchievementRowWidget
    {
        public GameObject root;
        public Image imgCardBg;
        public TextMeshProUGUI txtTitle;
        public TextMeshProUGUI txtDescription;
        public Image imgProgressFill;
        public TextMeshProUGUI txtProgressCount;
        public Button btnClaim;
        public Image imgBtnBg;
        public TextMeshProUGUI txtBtnLabel;
    }

    /// <summary>
    /// Scrollable achievement / mission modal displaying live progress bars,
    /// milestone status, and reward claims across all village & theater goals.
    /// </summary>
    public class AchievementModalUI : MonoBehaviour
    {
        [Header("Header & Controls")]
        public TextMeshProUGUI txtHeaderTitle;
        public TextMeshProUGUI txtSummaryBanner;
        public Button btnClaimAll;
        public Image imgClaimAllBg;
        public TextMeshProUGUI txtClaimAllLabel;
        public Button btnClose;

        [Header("Scrollable Rows")]
        public Transform rowsContainer;
        public GameObject rowTemplate;

        private readonly List<AchievementRowWidget> _poolRows = new List<AchievementRowWidget>();
        private readonly List<AchievementEntry> _sortedBuffer = new List<AchievementEntry>();

        private static readonly Color CardLockedBg = new Color(1f, 0.98f, 0.94f, 1f);
        private static readonly Color CardReadyBg = new Color(1f, 0.95f, 0.78f, 1f);
        private static readonly Color CardClaimedBg = new Color(0.90f, 0.95f, 0.90f, 1f);

        private static readonly Color BtnReadyColor = new Color(0.14f, 0.60f, 0.34f, 1f);
        private static readonly Color BtnLockedColor = new Color(0.55f, 0.50f, 0.46f, 1f);
        private static readonly Color BtnClaimedColor = new Color(0.32f, 0.56f, 0.40f, 1f);
        private static readonly Color FillInProgressColor = new Color(0.745098f, 0.117647f, 0.176471f, 1f);
        private static readonly Color FillDoneColor = new Color(0.18f, 0.68f, 0.36f, 1f);

        private void Awake()
        {
            if (btnClose != null)
            {
                btnClose.onClick.AddListener(() =>
                {
                    if (UIManager.Instance != null) UIManager.Instance.CloseAllModals();
                });
            }

            if (btnClaimAll != null)
            {
                btnClaimAll.onClick.AddListener(HandleClaimAllClicked);
            }

            if (rowTemplate != null)
            {
                rowTemplate.SetActive(false);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnAchievementsUpdated += HandleAchievementsUpdated;
            RefreshView();
        }

        private void OnDisable()
        {
            GameEvents.OnAchievementsUpdated -= HandleAchievementsUpdated;
        }

        public void Open()
        {
            gameObject.SetActive(true);
            RefreshView();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        private void HandleAchievementsUpdated()
        {
            if (gameObject.activeInHierarchy) RefreshView();
        }

        public void RefreshView()
        {
            AchievementManager mgr = AchievementManager.Instance;
            if (mgr == null) return;

            mgr.EvaluateAllAchievements(notifyNewUnlock: false);

            var all = mgr.Achievements;
            int unlocked = mgr.GetUnlockedCount();
            int claimable = mgr.GetClaimableCount();

            if (txtHeaderTitle != null)
            {
                txtHeaderTitle.text = "BẢNG THÀNH TỰU & NHIỆM VỤ";
            }

            if (txtSummaryBanner != null)
            {
                txtSummaryBanner.text =
                    $"Đã hoàn thành: <b>{unlocked} / {all.Count}</b> nhiệm vụ  •  Chờ nhận thưởng: <b>{claimable}</b>";
            }

            if (btnClaimAll != null) btnClaimAll.interactable = claimable > 0;
            if (imgClaimAllBg != null) imgClaimAllBg.color = claimable > 0 ? BtnReadyColor : BtnLockedColor;
            if (txtClaimAllLabel != null)
            {
                txtClaimAllLabel.text = claimable > 0 ? $"NHẬN TẤT CẢ ({claimable})" : "CHƯA CÓ THƯỞNG";
            }

            BuildSortedList(all);
            EnsureRowPool(_sortedBuffer.Count);

            for (int i = 0; i < _poolRows.Count; i++)
            {
                AchievementRowWidget row = _poolRows[i];
                if (i >= _sortedBuffer.Count)
                {
                    if (row.root != null) row.root.SetActive(false);
                    continue;
                }

                AchievementEntry entry = _sortedBuffer[i];
                BindRow(row, entry);
            }
        }

        private void BuildSortedList(IReadOnlyList<AchievementEntry> source)
        {
            _sortedBuffer.Clear();
            // Order: 0 = CanClaim, 1 = InProgress, 2 = Claimed
            for (int tier = 0; tier < 3; tier++)
            {
                for (int i = 0; i < source.Count; i++)
                {
                    AchievementEntry e = source[i];
                    int eTier = e.CanClaim ? 0 : (!e.isUnlocked ? 1 : 2);
                    if (eTier == tier) _sortedBuffer.Add(e);
                }
            }
        }

        private void EnsureRowPool(int neededCount)
        {
            if (rowTemplate == null || rowsContainer == null) return;

            while (_poolRows.Count < neededCount)
            {
                GameObject go = Instantiate(rowTemplate, rowsContainer);
                go.name = $"AchievementRow_{_poolRows.Count:00}";
                go.SetActive(true);
                _poolRows.Add(BindWidgetFromClone(go));
            }
        }

        private static AchievementRowWidget BindWidgetFromClone(GameObject rootGo)
        {
            Transform t = rootGo.transform;
            return new AchievementRowWidget
            {
                root = rootGo,
                imgCardBg = rootGo.GetComponent<Image>(),
                txtTitle = t.Find("Txt_RowTitle")?.GetComponent<TextMeshProUGUI>(),
                txtDescription = t.Find("Txt_RowDesc")?.GetComponent<TextMeshProUGUI>(),
                imgProgressFill = t.Find("RowProgressTrack/Img_RowFill")?.GetComponent<Image>(),
                txtProgressCount = t.Find("RowProgressTrack/Txt_RowProgress")?.GetComponent<TextMeshProUGUI>(),
                btnClaim = t.Find("Btn_ClaimRow")?.GetComponent<Button>(),
                imgBtnBg = t.Find("Btn_ClaimRow")?.GetComponent<Image>(),
                txtBtnLabel = t.Find("Btn_ClaimRow/Txt_ClaimLabel")?.GetComponent<TextMeshProUGUI>()
            };
        }

        private void BindRow(AchievementRowWidget row, AchievementEntry entry)
        {
            if (row.root != null) row.root.SetActive(true);

            if (row.imgCardBg != null)
            {
                row.imgCardBg.color = entry.CanClaim ? CardReadyBg : (entry.isRewardClaimed ? CardClaimedBg : CardLockedBg);
            }

            if (row.txtTitle != null) row.txtTitle.text = entry.title;
            if (row.txtDescription != null) row.txtDescription.text = entry.description;

            int shownCurrent = Mathf.Min(entry.currentValue, entry.targetValue);
            if (row.imgProgressFill != null)
            {
                row.imgProgressFill.type = Image.Type.Filled;
                row.imgProgressFill.fillMethod = Image.FillMethod.Horizontal;
                row.imgProgressFill.fillOrigin = 0;
                row.imgProgressFill.fillAmount = entry.ProgressRatio;
                row.imgProgressFill.color = entry.isUnlocked ? FillDoneColor : FillInProgressColor;
            }

            if (row.txtProgressCount != null)
            {
                row.txtProgressCount.text = $"{shownCurrent} / {entry.targetValue}";
            }

            if (row.btnClaim != null)
            {
                row.btnClaim.onClick.RemoveAllListeners();
                string capturedId = entry.id;
                row.btnClaim.onClick.AddListener(() => HandleRowClaimClicked(capturedId));
                row.btnClaim.interactable = entry.CanClaim;
            }

            if (row.imgBtnBg != null)
            {
                row.imgBtnBg.color = entry.CanClaim ? BtnReadyColor : (entry.isRewardClaimed ? BtnClaimedColor : BtnLockedColor);
            }

            if (row.txtBtnLabel != null)
            {
                row.txtBtnLabel.text = entry.CanClaim
                    ? $"NHẬN +{entry.coinReward}đ"
                    : (entry.isRewardClaimed ? "ĐÃ NHẬN" : $"THƯỞNG {entry.coinReward}đ");
            }
        }

        private void HandleRowClaimClicked(string achievementId)
        {
            if (AchievementManager.Instance != null && AchievementManager.Instance.TryClaimReward(achievementId))
            {
                RefreshView();
            }
        }

        private void HandleClaimAllClicked()
        {
            if (AchievementManager.Instance != null && AchievementManager.Instance.ClaimAllReadyRewards() > 0)
            {
                RefreshView();
            }
        }
    }
}
