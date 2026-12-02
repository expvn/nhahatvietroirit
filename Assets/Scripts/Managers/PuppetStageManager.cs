using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Puppets;

namespace RoiRit.Managers
{
    public class ActivePuppetPerformance
    {
        public PuppetData puppetData;
        public PuppetSlot slot;
        public float remainingSeconds;
        public float totalDuration;
        public float waveCooldown;
        public Coroutine waveCoroutine;
    }

    public class PuppetStageManager : Singleton<PuppetStageManager>
    {
        public const int MAX_SLOTS = 6;

        [Header("Stage Slots (6 Children of Puppet_Slots_Container)")]
        public PuppetSlot[] stageSlots = new PuppetSlot[MAX_SLOTS];

        [Header("Catalog: 6 Water Puppets")]
        public List<PuppetData> puppetCatalog = new List<PuppetData>();

        [Header("Catalog: 3 Special Stage Plays (3 min)")]
        public List<SpecialPlayDefinition> specialPlays = new List<SpecialPlayDefinition>();

        [Header("Active State")]
        public List<PuppetData> activePuppets = new List<PuppetData>();
        public int currentUnlockedSlots = MAX_SLOTS;

        // Legacy Compatibility Buffs
        [HideInInspector] public float totalTicketMultiplier = 1f;
        [HideInInspector] public float totalTipChanceBonus = 0f;
        [HideInInspector] public float totalTipAmountMultiplier = 1f;
        [HideInInspector] public float totalServiceTimeReduction = 0f;
        [HideInInspector] public int totalExtraCapacity = 0;
        [HideInInspector] public double[] slotUnlockPrices = new double[6] { 1000, 5000, 15000, 50000, 150000, 500000 };

        private readonly Dictionary<PuppetData, ActivePuppetPerformance> _activePuppetPerformances
            = new Dictionary<PuppetData, ActivePuppetPerformance>();
        private readonly Dictionary<PuppetData, float> _puppetCooldowns
            = new Dictionary<PuppetData, float>();
        private readonly List<PuppetData> _cooldownKeysBuffer = new List<PuppetData>();

        public SpecialPlayDefinition ActivePlay { get; private set; }
        public float ActivePlayRemainingSeconds { get; private set; }
        private Coroutine playShowCoroutine;

        protected override void Awake()
        {
            base.Awake();
            ResolveStageSlots();
            EnsureDefaultSpecialPlays();
        }

        private void Start()
        {
            currentUnlockedSlots = MAX_SLOTS;
            RefreshStageSlots();
            GameEvents.TriggerStageScheduleUpdated();
        }

        private void Update()
        {
            UpdateIndividualPuppetTimers();
            UpdatePuppetCooldowns();
        }

        private void ResolveStageSlots()
        {
            bool anyMissing = stageSlots == null || stageSlots.Length < MAX_SLOTS;
            if (!anyMissing)
            {
                for (int i = 0; i < MAX_SLOTS; i++)
                {
                    if (stageSlots[i] == null) { anyMissing = true; break; }
                }
            }

            if (anyMissing)
            {
                GameObject container = GameObject.Find("Puppet_Slots_Container");
                if (container != null)
                {
                    var found = container.GetComponentsInChildren<PuppetSlot>(true);
                    stageSlots = new PuppetSlot[Mathf.Min(MAX_SLOTS, found.Length)];
                    for (int i = 0; i < stageSlots.Length; i++)
                    {
                        stageSlots[i] = found[i];
                        stageSlots[i].slotIndex = i;
                    }
                }
            }
        }

        private void EnsureDefaultSpecialPlays()
        {
            if (specialPlays != null && specialPlays.Count >= 3) return;

            specialPlays = new List<SpecialPlayDefinition>
            {
                new SpecialPlayDefinition
                {
                    playId = "play_chuteu",
                    playTitle = "Kịch: Chú Tễu diễn hài",
                    description = "Gọi thêm 54 khách rải đều trong 3 phút (cả 6 rối cùng diễn).",
                    coinCost = 260,
                    durationSeconds = 180f,
                    totalGuestsToSpawn = 54
                },
                new SpecialPlayDefinition
                {
                    playId = "play_tamcam",
                    playTitle = "Truyện cổ tích Tấm Cám",
                    description = "Gọi thêm 72 khách rải đều trong 3 phút (cả 6 rối cùng diễn).",
                    coinCost = 360,
                    durationSeconds = 180f,
                    totalGuestsToSpawn = 72
                },
                new SpecialPlayDefinition
                {
                    playId = "play_hoguom",
                    playTitle = "Sự tích Hồ Gươm",
                    description = "Gọi thêm 90 khách rải đều trong 3 phút (cả 6 rối cùng diễn).",
                    coinCost = 480,
                    durationSeconds = 180f,
                    totalGuestsToSpawn = 90
                }
            };
        }

        public void RefreshStageSlots()
        {
            if (stageSlots == null) return;
            for (int i = 0; i < stageSlots.Length; i++)
            {
                if (stageSlots[i] != null)
                {
                    stageSlots[i].SetUnlocked(true);
                }
            }
        }

        public bool IsSpecialPlayActive => ActivePlay != null && ActivePlayRemainingSeconds > 0f;

        public bool IsPuppetPerforming(PuppetData data)
        {
            if (data == null) return false;
            return IsSpecialPlayActive || _activePuppetPerformances.ContainsKey(data);
        }

        public bool IsPuppetOnCooldown(PuppetData data)
        {
            if (data == null) return false;
            return _puppetCooldowns.TryGetValue(data, out float rem) && rem > 0.05f;
        }

        public float GetCooldownRemainingSeconds(PuppetData data)
        {
            if (data == null) return 0f;
            return _puppetCooldowns.TryGetValue(data, out float rem) && rem > 0f ? rem : 0f;
        }

        public float GetPuppetRemainingSeconds(PuppetData data)
        {
            if (data == null) return 0f;
            if (IsSpecialPlayActive) return ActivePlayRemainingSeconds;
            return _activePuppetPerformances.TryGetValue(data, out var perf) ? perf.remainingSeconds : 0f;
        }

        /// <summary>
        /// Spawns a chosen puppet at a random free child slot of Puppet_Slots_Container for 1 minute,
        /// calling staggered guests over its configured interval throughout the performance.
        /// </summary>
        public bool TryStartPuppetPerformance(PuppetData data)
        {
            if (data == null) return false;

            if (IsSpecialPlayActive)
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowError($"Đang công diễn '{ActivePlay.playTitle}'!");
                return false;
            }

            if (_activePuppetPerformances.ContainsKey(data))
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowWarning($"{data.puppetName} đang biểu diễn trên sân khấu!");
                return false;
            }

            if (IsPuppetOnCooldown(data))
            {
                int waitSec = Mathf.CeilToInt(GetCooldownRemainingSeconds(data));
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowWarning($"{data.puppetName} đang nghỉ ngơi (còn {waitSec}s)!");
                return false;
            }

            List<PuppetSlot> freeSlots = GetFreeSlots();
            if (freeSlots.Count == 0)
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowError("Tất cả 6 vị trí biểu diễn đang bận!");
                return false;
            }

            int cost = Mathf.Max(1, data.performCost);
            if (EconomyManager.Instance == null || !EconomyManager.Instance.SpendMoney(cost))
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowError($"Không đủ {cost}đ để cho {data.puppetName} diễn!");
                return false;
            }

            PuppetSlot randomSlot = freeSlots[Random.Range(0, freeSlots.Count)];
            randomSlot.PlacePuppet(data);

            if (!activePuppets.Contains(data))
                activePuppets.Add(data);

            float duration = data.performDurationSeconds > 0f ? data.performDurationSeconds : 60f;
            var perf = new ActivePuppetPerformance
            {
                puppetData = data,
                slot = randomSlot,
                remainingSeconds = duration,
                totalDuration = duration,
                waveCooldown = 0f
            };

            _activePuppetPerformances[data] = perf;

            // Start first wave immediately staggered across its interval
            TriggerWaveForPuppet(perf);

            GameEvents.TriggerPuppetPerformanceStarted(data.puppetName, randomSlot.slotIndex, duration);
            GameEvents.TriggerStageScheduleUpdated();
            if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowSuccess($"{data.puppetName} bắt đầu diễn 1 phút (-{cost}đ)!");
            }
            return true;
        }

        private void UpdateIndividualPuppetTimers()
        {
            if (_activePuppetPerformances.Count == 0) return;

            List<PuppetData> finished = null;
            foreach (var kvp in _activePuppetPerformances)
            {
                ActivePuppetPerformance perf = kvp.Value;
                perf.remainingSeconds -= Time.deltaTime;
                perf.waveCooldown -= Time.deltaTime;

                if (perf.waveCooldown <= 0f && perf.remainingSeconds > 0.25f)
                {
                    TriggerWaveForPuppet(perf);
                }

                if (perf.remainingSeconds <= 0f)
                {
                    if (finished == null) finished = new List<PuppetData>();
                    finished.Add(kvp.Key);
                }
            }

            if (finished != null)
            {
                foreach (var p in finished)
                {
                    StopSinglePuppetPerformance(p);
                }
            }
        }

        private void TriggerWaveForPuppet(ActivePuppetPerformance perf)
        {
            float interval = Mathf.Max(1f, perf.puppetData.guestCallIntervalSeconds);
            int batchCount = Mathf.Max(1, perf.puppetData.guestBatchCount);

            float activeWindow = Mathf.Min(interval, Mathf.Max(0.5f, perf.remainingSeconds));
            int guestsThisWave = activeWindow < interval * 0.5f
                ? Mathf.Max(1, Mathf.RoundToInt(batchCount * (activeWindow / interval)))
                : batchCount;

            perf.waveCooldown = interval;
            perf.waveCoroutine = ShowManager.Instance != null
                ? ShowManager.Instance.ScheduleExtraGuestsOverWindow(guestsThisWave, activeWindow)
                : null;
        }

        private void StopSinglePuppetPerformance(PuppetData data)
        {
            if (!_activePuppetPerformances.TryGetValue(data, out var perf)) return;
            _activePuppetPerformances.Remove(data);

            int slotIdx = perf.slot != null ? perf.slot.slotIndex : -1;
            if (perf.slot != null)
            {
                perf.slot.RemovePuppet();
            }
            activePuppets.Remove(data);

            StartPuppetRestCooldown(data);

            GameEvents.TriggerPuppetPerformanceEnded(data.puppetName, slotIdx);
            GameEvents.TriggerStageScheduleUpdated();
        }

        private void StartPuppetRestCooldown(PuppetData data)
        {
            if (data == null) return;
            float restSeconds = data.restCooldownSeconds > 0f ? data.restCooldownSeconds : 30f;
            _puppetCooldowns[data] = restSeconds;
        }

        private void UpdatePuppetCooldowns()
        {
            if (_puppetCooldowns.Count == 0) return;

            _cooldownKeysBuffer.Clear();
            foreach (var key in _puppetCooldowns.Keys)
            {
                _cooldownKeysBuffer.Add(key);
            }

            bool anyExpired = false;
            for (int i = 0; i < _cooldownKeysBuffer.Count; i++)
            {
                PuppetData data = _cooldownKeysBuffer[i];
                float remaining = _puppetCooldowns[data] - Time.deltaTime;
                if (remaining <= 0f)
                {
                    _puppetCooldowns.Remove(data);
                    anyExpired = true;
                }
                else
                {
                    _puppetCooldowns[data] = remaining;
                }
            }

            if (anyExpired)
            {
                GameEvents.TriggerStageScheduleUpdated();
            }
        }

        public bool HasAnyIndividualPerformanceActive() => _activePuppetPerformances.Count > 0;

        /// <summary>
        /// Special full-cast plays can only start when every puppet in the catalog
        /// is in the idle ready ("chờ diễn") state — neither currently performing nor resting.
        /// </summary>
        public bool AreAllPuppetsReadyForSpecialPlay(out string blockingReason, out float maxCooldownSeconds)
        {
            maxCooldownSeconds = 0f;

            if (IsSpecialPlayActive)
            {
                blockingReason = $"Đang diễn vở '{ActivePlay.playTitle}'!";
                return false;
            }

            if (puppetCatalog == null || puppetCatalog.Count == 0)
            {
                blockingReason = "Chưa có danh sách con rối!";
                return false;
            }

            string busyReason = string.Empty;

            for (int i = 0; i < puppetCatalog.Count; i++)
            {
                PuppetData puppet = puppetCatalog[i];
                if (puppet == null) continue;

                if (_activePuppetPerformances.ContainsKey(puppet))
                {
                    if (string.IsNullOrEmpty(busyReason))
                        busyReason = $"Cần chờ {puppet.puppetName} diễn xong rồi mới diễn cả đoàn!";
                }

                float restRem = GetCooldownRemainingSeconds(puppet);
                if (restRem > 0.05f)
                {
                    if (restRem > maxCooldownSeconds) maxCooldownSeconds = restRem;
                    if (string.IsNullOrEmpty(busyReason))
                        busyReason = $"Cần tất cả con rối hết nghỉ ngơi ({puppet.puppetName} còn {Mathf.CeilToInt(restRem)}s)!";
                }
            }

            if (!string.IsNullOrEmpty(busyReason))
            {
                blockingReason = busyReason;
                return false;
            }

            blockingReason = string.Empty;
            return true;
        }

        /// <summary>
        /// Starts one of the 3 full special plays (3 minutes):
        /// displays ALL 6 puppets on stage simultaneously and spawns guests evenly across 3 minutes.
        /// Requires every puppet to be in the ready ("chờ diễn") state first.
        /// </summary>
        public bool TryStartSpecialPlay(SpecialPlayDefinition play)
        {
            if (play == null) return false;

            if (IsSpecialPlayActive)
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowError($"Đang diễn vở '{ActivePlay.playTitle}'!");
                return false;
            }

            if (!AreAllPuppetsReadyForSpecialPlay(out string blockingReason, out _))
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowWarning(blockingReason);
                return false;
            }

            if (EconomyManager.Instance == null || !EconomyManager.Instance.SpendMoney(play.coinCost))
            {
                if (InGameNotification.Instance != null) InGameNotification.Instance.ShowError($"Cần {play.coinCost}đ để mở '{play.playTitle}'!");
                return false;
            }

            ActivePlay = play;
            ActivePlayRemainingSeconds = play.durationSeconds;

            // Spawn ALL 6 puppets across Slot_01..Slot_06 simultaneously
            for (int i = 0; i < stageSlots.Length && i < puppetCatalog.Count; i++)
            {
                if (stageSlots[i] != null && puppetCatalog[i] != null)
                {
                    stageSlots[i].PlacePuppet(puppetCatalog[i]);
                    if (!activePuppets.Contains(puppetCatalog[i]))
                        activePuppets.Add(puppetCatalog[i]);
                }
            }

            if (playShowCoroutine != null) StopCoroutine(playShowCoroutine);
            playShowCoroutine = StartCoroutine(RunSpecialPlayRoutine(play));

            GameEvents.TriggerPlayShowStarted(play.playTitle, play.durationSeconds);
            GameEvents.TriggerStageScheduleUpdated();
            if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowSuccess($"Công diễn '{play.playTitle}' (3 phút - {play.totalGuestsToSpawn} khách)!");
            }
            return true;
        }

        private IEnumerator RunSpecialPlayRoutine(SpecialPlayDefinition play)
        {
            // Schedule exact 180 guests distributed smoothly over 3 minutes (180 seconds)
            if (ShowManager.Instance != null)
            {
                ShowManager.Instance.ScheduleExtraGuestsOverWindow(play.totalGuestsToSpawn, play.durationSeconds);
            }

            while (ActivePlayRemainingSeconds > 0f)
            {
                ActivePlayRemainingSeconds -= Time.deltaTime;
                yield return null;
            }

            ActivePlayRemainingSeconds = 0f;
            string finishedTitle = play.playTitle;
            ActivePlay = null;
            playShowCoroutine = null;

            ClearAllStageSlots();

            for (int i = 0; i < puppetCatalog.Count; i++)
            {
                StartPuppetRestCooldown(puppetCatalog[i]);
            }

            GameEvents.TriggerPlayShowEnded(finishedTitle);
            GameEvents.TriggerStageScheduleUpdated();
            if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowSuccess($"Vở diễn '{finishedTitle}' đã khép màn tốt đẹp!");
            }
        }

        private void ClearAllIndividualPerformances()
        {
            var keys = new List<PuppetData>(_activePuppetPerformances.Keys);
            foreach (var k in keys)
            {
                if (_activePuppetPerformances[k].waveCoroutine != null && ShowManager.Instance != null)
                    ShowManager.Instance.StopCoroutine(_activePuppetPerformances[k].waveCoroutine);
            }
            _activePuppetPerformances.Clear();
            ClearAllStageSlots();
        }

        private void ClearAllStageSlots()
        {
            if (stageSlots != null)
            {
                for (int i = 0; i < stageSlots.Length; i++)
                {
                    if (stageSlots[i] != null) stageSlots[i].RemovePuppet();
                }
            }
            activePuppets.Clear();
        }

        private List<PuppetSlot> GetFreeSlots()
        {
            var free = new List<PuppetSlot>();
            if (stageSlots == null) return free;
            for (int i = 0; i < stageSlots.Length; i++)
            {
                if (stageSlots[i] != null && stageSlots[i].IsAvailable())
                    free.Add(stageSlots[i]);
            }
            return free;
        }

        // Compatibility helpers for any legacy UI callers
        public bool IsScenarioComboActive(int scenarioId) => IsSpecialPlayActive;
        public void RecalculateAllBuffs() => GameEvents.TriggerPuppetBuffsRecalculated();
        public bool TryDeployPuppet(PuppetData data, PuppetSlot targetSlot = null) => TryStartPuppetPerformance(data);
        public void RecallPuppet(PuppetData data) => StopSinglePuppetPerformance(data);
        public bool TryBuyNextSlot() => false;
    }
}
