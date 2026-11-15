using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Audience;
using RoiRit.Pooling;

namespace RoiRit.Managers
{
    public class ShowManager : Singleton<ShowManager>
    {
        [Header("Game State")]
        public bool isGameStarted = true;

        [Header("Capacity & Economy")]
        [Range(1, 20)] public int currentLevel = 1;
        public int audiencePerLevel = 5;
        public int currentTicketPrice = 1000;
        public float serviceInterval = 0.6f;
        public float spawnInterval = 1.2f;

        [Header("Waypoints")]
        public Transform spawnPoint;
        public Transform ticketCounter;
        public Transform entranceGate;
        public Transform exitGate;
        public Collider2D watchArea;

        [Header("Queue Settings")]
        public Vector2 queueDirection = new Vector2(-1f, 0f);
        public float queueSpacing = 35f; // Match world scale

        private readonly List<AudienceController> waitingQueue = new List<AudienceController>();
        private readonly List<AudienceController> insideAudience = new List<AudienceController>();

        private Coroutine spawnRoutine;
        private Coroutine serveRoutine;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            if (isGameStarted)
            {
                TurnOnGame();
            }
        }

        public void TurnOnGame()
        {
            isGameStarted = true;
            Time.timeScale = 1f;

            if (spawnRoutine != null) StopCoroutine(spawnRoutine);
            if (serveRoutine != null) StopCoroutine(serveRoutine);

            spawnRoutine = StartCoroutine(ContinuousSpawnRoutine());
            serveRoutine = StartCoroutine(TicketServingRoutine());
            GameEvents.TriggerShowStateChanged(true);
        }

        public void TurnOffGame()
        {
            isGameStarted = false;

            if (spawnRoutine != null) StopCoroutine(spawnRoutine);
            if (serveRoutine != null) StopCoroutine(serveRoutine);

            // Return all active audiences to pool
            AudiencePoolManager.Instance?.ReturnAllAudiences();
            waitingQueue.Clear();
            insideAudience.Clear();
            GameEvents.TriggerShowStateChanged(false);
            GameEvents.TriggerAudienceCountChanged(0);
        }

        public int GetInsideAudienceCount() => insideAudience.Count;

        public int GetMaxCapacity()
        {
            int baseCap = currentLevel * audiencePerLevel;
            int extra = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalExtraCapacity : 0;
            return baseCap + extra;
        }

        public int GetEffectiveTicketPrice()
        {
            float mult = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalTicketMultiplier : 1f;
            return Mathf.RoundToInt(currentTicketPrice * mult);
        }

        public float GetEffectiveServiceInterval()
        {
            float reduction = PuppetStageManager.Instance != null ? PuppetStageManager.Instance.totalServiceTimeReduction : 0f;
            return Mathf.Max(0.15f, serviceInterval - reduction);
        }

        public void TriggerShowCompletedClimax()
        {
            if (!isGameStarted) return;

            bool isBroken = WorkshopManager.Instance != null && WorkshopManager.Instance.isPuppetBroken;
            if (isBroken) return; // Skip cheer if puppet broken

            foreach (var aud in insideAudience)
            {
                if (aud != null) aud.OnShowCompletedClimax();
            }
            GameEvents.TriggerShowClimax();
        }

        private IEnumerator ContinuousSpawnRoutine()
        {
            while (isGameStarted)
            {
                int maxCapacity = GetMaxCapacity();
                int currentTotal = waitingQueue.Count + insideAudience.Count;

                if (currentTotal < maxCapacity && spawnPoint != null && ticketCounter != null)
                {
                    SpawnAndQueueAudience();
                }

                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private IEnumerator TicketServingRoutine()
        {
            while (isGameStarted)
            {
                if (waitingQueue.Count > 0)
                {
                    AudienceController firstInLine = waitingQueue[0];
                    waitingQueue.RemoveAt(0);

                    if (firstInLine != null)
                    {
                        insideAudience.Add(firstInLine);
                        GameEvents.TriggerAudienceCountChanged(insideAudience.Count);
                        firstInLine.AdmitIntoTheater();
                        UpdateQueuePositions();
                    }
                }

                yield return new WaitForSeconds(GetEffectiveServiceInterval());
            }
        }

        private void SpawnAndQueueAudience()
        {
            if (AudiencePoolManager.Instance == null) return;

            int stars = StageUpgradeManager.Instance != null ? StageUpgradeManager.Instance.CurrentFameStars : 0;
            Vector3 spawnPos = spawnPoint.position + new Vector3(Random.Range(-5f, 5f), 0, 0);

            AudienceController aud = AudiencePoolManager.Instance.SpawnRandomAudience(stars, spawnPos);
            if (aud != null)
            {
                int queueIndex = waitingQueue.Count;
                waitingQueue.Add(aud);

                Vector3 targetQueuePos = GetQueueSlotPosition(queueIndex);
                aud.Initialize(this, watchArea, ticketCounter, entranceGate, exitGate, targetQueuePos);
            }
        }

        public Vector3 GetQueueSlotPosition(int index)
        {
            Vector3 basePos = ticketCounter != null ? ticketCounter.position : Vector3.zero;
            Vector3 offset = new Vector3(queueDirection.x, queueDirection.y, 0f).normalized * (index * queueSpacing);
            return basePos + offset;
        }

        private void UpdateQueuePositions()
        {
            for (int i = 0; i < waitingQueue.Count; i++)
            {
                if (waitingQueue[i] != null)
                {
                    waitingQueue[i].MoveToQueueSlot(GetQueueSlotPosition(i));
                }
            }
        }

        public void OnAudienceLeft(AudienceController aud)
        {
            if (insideAudience.Contains(aud))
            {
                insideAudience.Remove(aud);
                GameEvents.TriggerAudienceCountChanged(insideAudience.Count);
            }
        }
    }
}
