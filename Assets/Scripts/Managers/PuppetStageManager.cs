using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Puppets;

namespace RoiRit.Managers
{
    [System.Serializable]
    public class ScenarioDefinition
    {
        public int scenarioId = 1;
        public string scenarioName = "Làng Quê";
        public float comboTicketBonus = 0.3f;
        public float comboTipChanceBonus = 0.15f;
        public float comboTipAmountBonus = 0.35f;
        public int comboExtraCapacity = 3;
        public float comboServiceReduction = 0.15f;
    }

    public class PuppetStageManager : Singleton<PuppetStageManager>
    {
        [Header("Stage Slots (6 Slots)")]
        public PuppetSlot[] stageSlots = new PuppetSlot[6];

        [Header("Unlocked Slots")]
        public int currentUnlockedSlots = 1;
        public const int MAX_SLOTS = 6;

        [Header("Slot Unlock Prices")]
        public double[] slotUnlockPrices = new double[6] { 1000, 5000, 15000, 50000, 150000, 500000 };

        [Header("Active Performing Puppets")]
        public List<PuppetData> activePuppets = new List<PuppetData>();

        [Header("Scenario Combo Definitions")]
        public List<ScenarioDefinition> availableScenarios = new List<ScenarioDefinition>
        {
            new ScenarioDefinition { scenarioId = 1, scenarioName = "Làng Quê", comboTicketBonus = 0.25f, comboTipChanceBonus = 0.15f, comboTipAmountBonus = 0.3f, comboExtraCapacity = 2 },
            new ScenarioDefinition { scenarioId = 2, scenarioName = "Sự Tích Hồ Gươm", comboTicketBonus = 0.4f, comboTipChanceBonus = 0.2f, comboTipAmountBonus = 0.5f, comboExtraCapacity = 4 },
            new ScenarioDefinition { scenarioId = 3, scenarioName = "Tứ Linh", comboTicketBonus = 0.5f, comboTipChanceBonus = 0.25f, comboTipAmountBonus = 0.6f, comboExtraCapacity = 5 }
        };

        [Header("Calculated Total Buffs")]
        public float totalTicketMultiplier = 1f;
        public float totalTipChanceBonus = 0f;
        public float totalTipAmountMultiplier = 1f;
        public float totalServiceTimeReduction = 0f;
        public int totalExtraCapacity = 0;

        private HashSet<int> activeComboScenarios = new HashSet<int>();

        protected override void Awake()
        {
            base.Awake();
            if (activePuppets == null) activePuppets = new List<PuppetData>();
        }

        private void Start()
        {
            RefreshStageSlots();
            RecalculateAllBuffs();
        }

        public void RefreshStageSlots()
        {
            if (stageSlots == null) return;
            for (int i = 0; i < stageSlots.Length; i++)
            {
                if (stageSlots[i] != null)
                {
                    bool isSlotUnlocked = i < currentUnlockedSlots;
                    stageSlots[i].SetUnlocked(isSlotUnlocked);
                }
            }
        }

        public bool TryBuyNextSlot()
        {
            if (currentUnlockedSlots >= MAX_SLOTS) return false;
            if (slotUnlockPrices == null || currentUnlockedSlots >= slotUnlockPrices.Length) return false;

            double price = slotUnlockPrices[currentUnlockedSlots];

            bool paid = false;
            if (EconomyManager.Instance != null)
            {
                paid = EconomyManager.Instance.SpendMoney(price);
            }
            else if (TopBarController.Instance != null)
            {
                paid = TopBarController.Instance.SpendMoney(price);
            }

            if (paid)
            {
                currentUnlockedSlots++;
                RefreshStageSlots();
                GameEvents.TriggerSlotUnlocked(currentUnlockedSlots - 1);
                return true;
            }

            return false;
        }

        public bool TryDeployPuppet(PuppetData data, PuppetSlot targetSlot = null)
        {
            if (data == null || activePuppets.Contains(data)) return false;
            if (currentUnlockedSlots <= 0) return false;

            if (targetSlot != null && targetSlot.IsAvailable())
            {
                targetSlot.PlacePuppet(data);
                activePuppets.Add(data);
                RecalculateAllBuffs();
                return true;
            }

            if (stageSlots != null)
            {
                for (int i = 0; i < stageSlots.Length; i++)
                {
                    if (stageSlots[i] != null && stageSlots[i].IsAvailable())
                    {
                        stageSlots[i].PlacePuppet(data);
                        activePuppets.Add(data);
                        RecalculateAllBuffs();
                        return true;
                    }
                }
            }

            return false;
        }

        public void RecallPuppet(PuppetData data)
        {
            if (data == null || !activePuppets.Contains(data)) return;

            if (stageSlots != null)
            {
                for (int i = 0; i < stageSlots.Length; i++)
                {
                    if (stageSlots[i] != null && stageSlots[i].currentPuppet == data)
                    {
                        stageSlots[i].RemovePuppet();
                        break;
                    }
                }
            }

            activePuppets.Remove(data);
            RecalculateAllBuffs();
        }

        public bool IsScenarioComboActive(int scenarioId)
        {
            return activeComboScenarios.Contains(scenarioId);
        }

        public void RecalculateAllBuffs()
        {
            bool isBroken = WorkshopManager.Instance != null && WorkshopManager.Instance.isPuppetBroken;

            if (isBroken)
            {
                totalTicketMultiplier = 1f;
                totalTipChanceBonus = 0f;
                totalTipAmountMultiplier = 1f;
                totalServiceTimeReduction = 0f;
                totalExtraCapacity = 0;
                activeComboScenarios.Clear();
                GameEvents.TriggerPuppetBuffsRecalculated();
                return;
            }

            float pTicketBonus = 0f;
            float pTipChance = 0f;
            float pTipAmount = 0f;
            float pServiceReduction = 0f;
            int pCapacity = 0;

            Dictionary<int, int> counts = new Dictionary<int, int>();

            foreach (var p in activePuppets)
            {
                if (p != null)
                {
                    if (p.buffStats != null)
                    {
                        pTicketBonus += p.buffStats.ticketBonusPercent;
                        pTipChance += p.buffStats.tipChanceBonus;
                        pTipAmount += p.buffStats.tipAmountBonusPercent;
                        pServiceReduction += p.buffStats.serviceTimeReduction;
                        pCapacity += p.buffStats.extraCapacity;
                    }

                    if (!counts.ContainsKey(p.scenarioId)) counts[p.scenarioId] = 0;
                    counts[p.scenarioId]++;
                }
            }

            activeComboScenarios.Clear();
            float comboTicket = 0f;
            float comboTipChance = 0f;
            float comboTipAmount = 0f;
            float comboService = 0f;
            int comboCapacity = 0;

            foreach (var kvp in counts)
            {
                if (kvp.Value >= 2)
                {
                    activeComboScenarios.Add(kvp.Key);
                    var def = availableScenarios.Find(s => s.scenarioId == kvp.Key);
                    if (def != null)
                    {
                        comboTicket += def.comboTicketBonus;
                        comboTipChance += def.comboTipChanceBonus;
                        comboTipAmount += def.comboTipAmountBonus;
                        comboService += def.comboServiceReduction;
                        comboCapacity += def.comboExtraCapacity;
                    }
                }
            }

            totalTicketMultiplier = 1f + pTicketBonus + comboTicket;
            totalTipChanceBonus = pTipChance + comboTipChance;
            totalTipAmountMultiplier = 1f + pTipAmount + comboTipAmount;
            totalServiceTimeReduction = pServiceReduction + comboService;
            totalExtraCapacity = pCapacity + comboCapacity;

            GameEvents.TriggerPuppetBuffsRecalculated();
        }
    }
}
