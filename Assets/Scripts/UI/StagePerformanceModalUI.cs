using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoiRit.Core;
using RoiRit.Managers;

namespace RoiRit.UI
{
    [System.Serializable]
    public class PuppetGridItemView
    {
        public GameObject root;
        public Image imgCardBg;
        public Image imgPortrait;
        public TextMeshProUGUI txtName;
        public TextMeshProUGUI txtCost;
        public TextMeshProUGUI txtDescription;
        public Button btnPerform;
        public Image btnBg;
        public TextMeshProUGUI txtBtnLabel;
    }

    [System.Serializable]
    public class SpecialPlayItemView
    {
        public GameObject root;
        public Image imgCardBg;
        public TextMeshProUGUI txtTitle;
        public TextMeshProUGUI txtCost;
        public TextMeshProUGUI txtDescription;
        public Button btnPerform;
        public Image btnBg;
        public TextMeshProUGUI txtBtnLabel;
    }

    /// <summary>
    /// Redesigned modal window for Stage_Theater_Visual displaying the 6 water-puppet performers
    /// in a 3x2 grid and the 3 grand 3-minute special plays below.
    /// </summary>
    public class StagePerformanceModalUI : MonoBehaviour
    {
        [Header("Header & Live Status")]
        public TextMeshProUGUI txtHeaderTitle;
        public TextMeshProUGUI txtStageStatusBanner;
        public Button btnClose;

        [Header("6 Puppets Grid (3x2)")]
        public PuppetGridItemView[] puppetCards = new PuppetGridItemView[6];

        [Header("3 Special Plays Row")]
        public SpecialPlayItemView[] specialPlayCards = new SpecialPlayItemView[3];

        private static readonly Color CardIdleBg = new Color(1f, 0.98f, 0.94f, 1f);
        private static readonly Color CardActiveBg = new Color(0.89f, 0.97f, 0.90f, 1f);
        private static readonly Color CardRestingBg = new Color(0.95f, 0.91f, 0.86f, 1f);
        private static readonly Color CardPlayActiveBg = new Color(1f, 0.95f, 0.80f, 1f);

        private static readonly Color BtnPerformColor = new Color(0.745098f, 0.117647f, 0.176471f, 1f);
        private static readonly Color BtnActiveColor = new Color(0.16f, 0.58f, 0.34f, 1f);
        private static readonly Color BtnRestingColor = new Color(0.54f, 0.39f, 0.25f, 1f);
        private static readonly Color BtnGoldColor = new Color(0.80f, 0.54f, 0.10f, 1f);
        private static readonly Color BtnDisabledColor = new Color(0.48f, 0.44f, 0.40f, 1f);

        private void Awake()
        {
            if (btnClose != null)
            {
                btnClose.onClick.AddListener(() =>
                {
                    if (UIManager.Instance != null) UIManager.Instance.CloseAllModals();
                });
            }

            BindButtons();
        }

        private void BindButtons()
        {
            for (int i = 0; i < puppetCards.Length; i++)
            {
                int idx = i;
                PuppetGridItemView card = puppetCards[idx];
                if (card?.btnPerform != null)
                {
                    card.btnPerform.onClick.AddListener(() => HandlePuppetCardClicked(idx));
                }
            }

            for (int i = 0; i < specialPlayCards.Length; i++)
            {
                int idx = i;
                SpecialPlayItemView card = specialPlayCards[idx];
                if (card?.btnPerform != null)
                {
                    card.btnPerform.onClick.AddListener(() => HandleSpecialPlayClicked(idx));
                }
            }
        }

        private void OnEnable()
        {
            GameEvents.OnMoneyChanged += OnStateChanged;
            GameEvents.OnStageScheduleUpdated += OnStageUpdated;
            RefreshView();
        }

        private void OnDisable()
        {
            GameEvents.OnMoneyChanged -= OnStateChanged;
            GameEvents.OnStageScheduleUpdated -= OnStageUpdated;
        }

        private void Update()
        {
            if (gameObject.activeInHierarchy)
            {
                RefreshView();
            }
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

        private void OnStateChanged(double current, double delta, string source)
        {
            if (gameObject.activeInHierarchy) RefreshView();
        }

        private void OnStageUpdated()
        {
            if (gameObject.activeInHierarchy) RefreshView();
        }

        public void RefreshView()
        {
            PuppetStageManager stage = PuppetStageManager.Instance;
            if (stage == null) return;

            bool specialActive = stage.IsSpecialPlayActive;
            double money = EconomyManager.Instance != null ? EconomyManager.Instance.CurrentMoney : 0;

            RefreshBanner(stage, specialActive);
            RefreshPuppetCards(stage, specialActive, money);
            RefreshSpecialPlayCards(stage, specialActive, money);
        }

        private void RefreshBanner(PuppetStageManager stage, bool specialActive)
        {
            if (txtStageStatusBanner == null) return;

            if (specialActive && stage.ActivePlay != null)
            {
                int sec = Mathf.CeilToInt(stage.ActivePlayRemainingSeconds);
                txtStageStatusBanner.text =
                    $"<b>ĐANG CÔNG DIỄN VỞ LỚN:</b> {stage.ActivePlay.playTitle} — Còn {FormatDuration(sec)} (Cả 6 con rối trên mặt ao)";
                return;
            }

            int activeCount = stage.activePuppets != null ? stage.activePuppets.Count : 0;
            txtStageStatusBanner.text =
                $"<b>Mặt ao Thủy Đình:</b> Đang diễn {activeCount}/{PuppetStageManager.MAX_SLOTS} con rối • Chọn rối hoặc vở kịch bên dưới";
        }

        private void RefreshPuppetCards(PuppetStageManager stage, bool specialActive, double money)
        {
            for (int i = 0; i < puppetCards.Length; i++)
            {
                PuppetGridItemView card = puppetCards[i];
                if (card == null) continue;

                PuppetData puppet = i < stage.puppetCatalog.Count ? stage.puppetCatalog[i] : null;
                if (puppet == null)
                {
                    if (card.root != null) card.root.SetActive(false);
                    continue;
                }

                if (card.root != null) card.root.SetActive(true);

                if (card.imgPortrait != null)
                {
                    card.imgPortrait.sprite = puppet.puppetAvatar;
                    card.imgPortrait.preserveAspect = true;
                }

                if (card.txtName != null) card.txtName.text = puppet.puppetName;
                if (card.txtCost != null) card.txtCost.text = $"{puppet.performCost}đ";
                if (card.txtDescription != null) card.txtDescription.text = puppet.GetPerformanceSummary();

                bool isPerforming = stage.IsPuppetPerforming(puppet);
                bool isResting = !specialActive && !isPerforming && stage.IsPuppetOnCooldown(puppet);
                bool canAfford = money >= puppet.performCost;

                if (card.imgCardBg != null)
                {
                    card.imgCardBg.color = specialActive
                        ? CardPlayActiveBg
                        : (isPerforming ? CardActiveBg : (isResting ? CardRestingBg : CardIdleBg));
                }

                if (specialActive)
                {
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnGoldColor, "ĐANG DIỄN CẢ ĐOÀN");
                }
                else if (isPerforming)
                {
                    int rem = Mathf.CeilToInt(stage.GetPuppetRemainingSeconds(puppet));
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnActiveColor, $"ĐANG DIỄN ({rem}s)");
                }
                else if (isResting)
                {
                    int restRem = Mathf.CeilToInt(stage.GetCooldownRemainingSeconds(puppet));
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnRestingColor, $"NGHỈ NGƠI ({restRem}s)");
                }
                else if (!canAfford)
                {
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnDisabledColor, $"THIẾU TIỀN ({puppet.performCost}đ)");
                }
                else
                {
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, true, BtnPerformColor, $"DIỄN ({puppet.performCost}đ)");
                }
            }
        }

        private void RefreshSpecialPlayCards(PuppetStageManager stage, bool specialActive, double money)
        {
            bool allPuppetsReady = stage.AreAllPuppetsReadyForSpecialPlay(out _, out float maxRestSec);
            bool anySoloPerforming = stage.HasAnyIndividualPerformanceActive();

            for (int i = 0; i < specialPlayCards.Length; i++)
            {
                SpecialPlayItemView card = specialPlayCards[i];
                if (card == null) continue;

                SpecialPlayDefinition play = i < stage.specialPlays.Count ? stage.specialPlays[i] : null;
                if (play == null)
                {
                    if (card.root != null) card.root.SetActive(false);
                    continue;
                }

                if (card.root != null) card.root.SetActive(true);
                if (card.txtTitle != null) card.txtTitle.text = play.playTitle;
                if (card.txtCost != null) card.txtCost.text = $"{play.coinCost}đ/lần";
                if (card.txtDescription != null) card.txtDescription.text = play.description;

                bool isThisPlayActive = specialActive && stage.ActivePlay == play;
                bool canAfford = money >= play.coinCost;

                if (card.imgCardBg != null)
                {
                    card.imgCardBg.color = isThisPlayActive ? CardPlayActiveBg : CardIdleBg;
                }

                if (isThisPlayActive)
                {
                    int rem = Mathf.CeilToInt(stage.ActivePlayRemainingSeconds);
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnGoldColor, $"ĐANG DIỄN ({FormatDuration(rem)})");
                }
                else if (specialActive)
                {
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnDisabledColor, "ĐANG CÓ VỞ KHÁC");
                }
                else if (!allPuppetsReady)
                {
                    string waitLabel = maxRestSec > 0.05f
                        ? $"CHỜ RỐI NGHỈ ({Mathf.CeilToInt(maxRestSec)}s)"
                        : (anySoloPerforming ? "CHỜ RỐI DIỄN XONG" : "CHƯA SẴN SÀNG");
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnDisabledColor, waitLabel);
                }
                else if (!canAfford)
                {
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, false, BtnDisabledColor, $"THIẾU TIỀN ({play.coinCost}đ)");
                }
                else
                {
                    SetButtonState(card.btnPerform, card.btnBg, card.txtBtnLabel, true, BtnPerformColor, $"CHỌN DIỄN ({play.coinCost}đ)");
                }
            }
        }

        private static void SetButtonState(
            Button btn,
            Image bg,
            TextMeshProUGUI label,
            bool interactable,
            Color color,
            string text)
        {
            if (btn != null) btn.interactable = interactable;
            if (bg != null) bg.color = color;
            if (label != null) label.text = text;
        }

        private static string FormatDuration(int totalSeconds)
        {
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            return mins > 0 ? $"{mins}p{secs:00}s" : $"{secs}s";
        }

        private void HandlePuppetCardClicked(int index)
        {
            PuppetStageManager stage = PuppetStageManager.Instance;
            if (stage == null || index < 0 || index >= stage.puppetCatalog.Count) return;

            stage.TryStartPuppetPerformance(stage.puppetCatalog[index]);
            RefreshView();
        }

        private void HandleSpecialPlayClicked(int index)
        {
            PuppetStageManager stage = PuppetStageManager.Instance;
            if (stage == null || index < 0 || index >= stage.specialPlays.Count) return;

            stage.TryStartSpecialPlay(stage.specialPlays[index]);
            RefreshView();
        }
    }
}
