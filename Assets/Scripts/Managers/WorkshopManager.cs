using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Managers
{
    public class WorkshopManager : Singleton<WorkshopManager>
    {
        [Header("=== 1. TÒ HE CONFIG ===")]
        public float baseSellDuration = 300f;
        public float reductionPerAudience = 5f;
        public float minSellDuration = 60f;
        public int craftBonusReward = 20000;
        public float payoutInterval = 5f;
        public float basePricePercent = 0.30f;
        public float bonusPercentPer2Audience = 0.05f;
        public float maxPricePercent = 0.67f;

        [Range(0f, 1f)] public float currentToHeStock = 0f;

        [Header("=== 2. PUPPET DURABILITY CONFIG ===")]
        public float totalDurabilitySeconds = 300f; // 5 minutes standard
        [Range(0f, 1f)] public float currentPuppetDurability = 1f;
        public bool isPuppetBroken = false;

        private float payoutTimer = 0f;

        protected override void Awake()
        {
            base.Awake();
            currentPuppetDurability = 1f;
            isPuppetBroken = false;
        }

        private void Start()
        {
            GameEvents.TriggerToHeStockChanged(currentToHeStock);
            GameEvents.TriggerPuppetDurabilityChanged(currentPuppetDurability, isPuppetBroken);
        }

        private void Update()
        {
            HandleToHeConsumption();
            HandlePuppetWear();
        }

        private void HandleToHeConsumption()
        {
            if (currentToHeStock > 0f)
            {
                int audienceCount = ShowManager.Instance != null ? ShowManager.Instance.GetInsideAudienceCount() : 0;
                float totalDuration = Mathf.Max(minSellDuration, baseSellDuration - (audienceCount * reductionPerAudience));
                float drainSpeed = 1f / totalDuration;

                currentToHeStock = Mathf.Max(0f, currentToHeStock - drainSpeed * Time.deltaTime);

                payoutTimer += Time.deltaTime;
                if (payoutTimer >= payoutInterval)
                {
                    payoutTimer = 0f;
                    SellSingleToHe(audienceCount);
                }

                GameEvents.TriggerToHeStockChanged(currentToHeStock);
            }
        }

        private void SellSingleToHe(int audienceCount)
        {
            int ticketPrice = ShowManager.Instance != null ? ShowManager.Instance.GetEffectiveTicketPrice() : 1000;
            int pairs = audienceCount / 2;
            float finalPercent = Mathf.Min(basePricePercent + (pairs * bonusPercentPer2Audience), maxPricePercent);
            int toHePrice = Mathf.Max(100, Mathf.RoundToInt(ticketPrice * finalPercent));

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(toHePrice, "Tò He");
            }
            else if (TopBarController.Instance != null)
            {
                TopBarController.Instance.AddMoney(toHePrice);
            }
        }

        private void HandlePuppetWear()
        {
            bool isShowing = ShowManager.Instance != null && ShowManager.Instance.isGameStarted;
            bool hasPuppets = PuppetStageManager.Instance != null && PuppetStageManager.Instance.activePuppets.Count > 0;

            if (isShowing && hasPuppets && !isPuppetBroken)
            {
                float wearRate = 1f / totalDurabilitySeconds;
                currentPuppetDurability = Mathf.Max(0f, currentPuppetDurability - wearRate * Time.deltaTime);

                if (currentPuppetDurability <= 0f)
                {
                    currentPuppetDurability = 0f;
                    OnPuppetBroken();
                }

                GameEvents.TriggerPuppetDurabilityChanged(currentPuppetDurability, isPuppetBroken);
            }
        }

        private void OnPuppetBroken()
        {
            isPuppetBroken = true;
            PuppetStageManager.Instance?.RecalculateAllBuffs();
            GameEvents.TriggerPuppetDurabilityChanged(currentPuppetDurability, isPuppetBroken);
        }

        public void OnToHeCraftedSuccess()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(craftBonusReward, "Nặn Tò He Thưởng");
            }
            else if (TopBarController.Instance != null)
            {
                TopBarController.Instance.AddMoney(craftBonusReward);
            }

            currentToHeStock = 1f;
            payoutTimer = 0f;
            GameEvents.TriggerToHeStockChanged(currentToHeStock);
        }

        public void OnPuppetRepairedSuccess()
        {
            currentPuppetDurability = 1f;
            isPuppetBroken = false;
            PuppetStageManager.Instance?.RecalculateAllBuffs();
            GameEvents.TriggerPuppetDurabilityChanged(currentPuppetDurability, isPuppetBroken);
        }
    }
}
