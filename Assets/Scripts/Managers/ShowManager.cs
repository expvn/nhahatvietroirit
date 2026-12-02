using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Audience;
using RoiRit.Pooling;
using RoiRit.World;

namespace RoiRit.Managers
{
    public class ShowManager : Singleton<ShowManager>
    {
        [Header("Game State")]
        public bool isGameStarted = true;

        [Header("Ambient Village Audience Config")]
        [Tooltip("Số lượng khách làng quê tự nhiên luôn luân chuyển trên bản đồ")]
        public int targetAmbientCount = 3;
        public float initialSpawnStaggerMin = 1.6f;
        public float initialSpawnStaggerMax = 3.2f;
        public float respawnMinDelay = 4.0f;
        public float respawnMaxDelay = 9.0f;

        [Header("Compatibility Fields")]
        [Range(1, 20)] public int currentLevel = 1;
        public int audiencePerLevel = 5;
        public int currentTicketPrice = 4;
        public float serviceInterval = 0.6f;

        private readonly List<AudienceController> activeAudiences = new List<AudienceController>();
        private Coroutine initialSpawnRoutine;
        private int pendingAmbientRespawns = 0;
        private SceneLoader cachedSceneLoader;

        protected override void Awake()
        {
            base.Awake();
            currentTicketPrice = EconomyManager.Instance != null ? EconomyManager.Instance.baseTicketPrice : 4;
        }

        private void Start()
        {
            cachedSceneLoader = FindAnyObjectByType<SceneLoader>();
            if (isGameStarted)
            {
                TurnOnGame();
            }
        }

        private void Update()
        {
            if (isGameStarted) return;

            // Safeguard: auto-start village flow once gameplay HUD is visible (no splash/menu/loading blocking)
            if (cachedSceneLoader != null && IsIntroOrMenuVisible(cachedSceneLoader))
                return;

            if (cachedSceneLoader == null ||
                cachedSceneLoader.gameplayCG == null ||
                (cachedSceneLoader.gameplayCG.gameObject.activeInHierarchy && cachedSceneLoader.gameplayCG.alpha >= 0.9f))
            {
                TurnOnGame();
            }
        }

        private static bool IsIntroOrMenuVisible(SceneLoader loader)
        {
            return (loader.studioLogoCG != null && loader.studioLogoCG.gameObject.activeInHierarchy)
                || (loader.gameLogoCG != null && loader.gameLogoCG.gameObject.activeInHierarchy)
                || (loader.mainMenuCG != null && loader.mainMenuCG.gameObject.activeInHierarchy)
                || (loader.loadingCG != null && loader.loadingCG.gameObject.activeInHierarchy);
        }

        public void TurnOnGame()
        {
            isGameStarted = true;
            Time.timeScale = 1f;

            if (initialSpawnRoutine != null) StopCoroutine(initialSpawnRoutine);
            initialSpawnRoutine = StartCoroutine(SpawnInitialAmbientGuestsRoutine());

            GameEvents.TriggerShowStateChanged(true);
        }

        public void TurnOffGame()
        {
            isGameStarted = false;
            StopAllCoroutines();
            initialSpawnRoutine = null;
            pendingAmbientRespawns = 0;

            if (AudiencePoolManager.Instance != null)
            {
                AudiencePoolManager.Instance.ReturnAllAudiences();
            }
            activeAudiences.Clear();

            GameEvents.TriggerShowStateChanged(false);
            GameEvents.TriggerAudienceCountChanged(0);
        }

        public int GetInsideAudienceCount() => activeAudiences.Count;
        public int GetEffectiveTicketPrice() => currentTicketPrice;
        public int GetMaxCapacity() => Mathf.Max(targetAmbientCount, activeAudiences.Count + 10);

        private IEnumerator SpawnInitialAmbientGuestsRoutine()
        {
            // Give SceneLoader/UI 1 frame to finish scene initialization
            yield return null;

            while (isGameStarted)
            {
                int currentAmbient = CountActiveAmbient() + pendingAmbientRespawns;
                if (currentAmbient < targetAmbientCount)
                {
                    SpawnSingleAudience(isAmbient: true);
                    yield return new WaitForSeconds(Random.Range(initialSpawnStaggerMin, initialSpawnStaggerMax));
                }
                else
                {
                    yield break;
                }
            }
        }

        private int CountActiveAmbient()
        {
            int c = 0;
            for (int i = 0; i < activeAudiences.Count; i++)
            {
                if (activeAudiences[i] != null && activeAudiences[i].IsAmbientGuest)
                    c++;
            }
            return c;
        }

        /// <summary>
        /// Spawns a single pooled audience member under Audience_Village_Live at Waypoint_SpawnPoint.
        /// </summary>
        public AudienceController SpawnSingleAudience(bool isAmbient)
        {
            if (!isGameStarted || AudiencePoolManager.Instance == null) return null;

            VillageWaypointNetwork wp = VillageWaypointNetwork.Instance;
            Vector3 spawnPos = wp != null ? wp.GetSpawnPointPos() : new Vector3(-1483f, 2807f, -1f);

            int stars = StageUpgradeManager.Instance != null ? StageUpgradeManager.Instance.CurrentFameStars : 0;
            AudienceController aud = AudiencePoolManager.Instance.SpawnRandomAudience(stars, spawnPos);
            if (aud != null)
            {
                if (!activeAudiences.Contains(aud))
                    activeAudiences.Add(aud);

                aud.BeginVillageVisit(this, wp, isAmbient);
                GameEvents.TriggerAudienceCountChanged(activeAudiences.Count);
            }
            return aud;
        }

        /// <summary>
        /// Spawns N extra guests staggered organically across [0..windowSeconds], so they arrive one by one smoothly.
        /// Example: 5 guests over 6s -> slices of 1.2s with random offset inside each slice.
        /// Example: 180 guests over 180s -> slices of 1.0s over the full 3-minute play.
        /// </summary>
        public Coroutine ScheduleExtraGuestsOverWindow(int guestCount, float windowSeconds)
        {
            if (guestCount <= 0 || windowSeconds <= 0f) return null;
            return StartCoroutine(StaggeredGuestBatchRoutine(guestCount, windowSeconds));
        }

        private IEnumerator StaggeredGuestBatchRoutine(int guestCount, float windowSeconds)
        {
            float sliceDuration = windowSeconds / guestCount;
            float elapsed = 0f;

            for (int i = 0; i < guestCount; i++)
            {
                if (!isGameStarted) yield break;

                float sliceStart = i * sliceDuration;
                // Keep subtle random jitter inside each slice without overtaking the next slice
                float minOffset = sliceDuration * 0.1f;
                float maxOffset = sliceDuration * 0.85f;
                float targetTime = sliceStart + Random.Range(minOffset, maxOffset);

                float wait = Mathf.Max(0f, targetTime - elapsed);
                if (wait > 0f)
                {
                    yield return new WaitForSeconds(wait);
                    elapsed += wait;
                }

                if (!isGameStarted) yield break;
                SpawnSingleAudience(isAmbient: false);
            }
        }

        public void NotifyAudienceExited(AudienceController aud)
        {
            if (aud != null && activeAudiences.Contains(aud))
            {
                activeAudiences.Remove(aud);
                GameEvents.TriggerAudienceCountChanged(activeAudiences.Count);
            }

            if (isGameStarted && aud != null && aud.IsAmbientGuest)
            {
                int totalAmbient = CountActiveAmbient() + pendingAmbientRespawns;
                if (totalAmbient < targetAmbientCount)
                {
                    StartCoroutine(RespawnAmbientAfterDelayRoutine(Random.Range(respawnMinDelay, respawnMaxDelay)));
                }
            }
        }

        private IEnumerator RespawnAmbientAfterDelayRoutine(float delay)
        {
            pendingAmbientRespawns++;
            yield return new WaitForSeconds(delay);
            pendingAmbientRespawns = Mathf.Max(0, pendingAmbientRespawns - 1);

            if (isGameStarted && CountActiveAmbient() < targetAmbientCount)
            {
                SpawnSingleAudience(isAmbient: true);
            }
        }

        public void TriggerShowCompletedClimax()
        {
            if (!isGameStarted) return;
            foreach (var aud in activeAudiences)
            {
                if (aud != null) aud.OnShowCompletedClimax();
            }
            GameEvents.TriggerShowClimax();
        }
    }
}
