using System.Collections;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Pooling;
using RoiRit.Managers;
using RoiRit.Effects;

namespace RoiRit.Audience
{
    public enum AudienceState
    {
        Idle,
        MovingToQueue,
        WaitingInQueue,
        EnteringTicketGate,
        WatchingAndWandering,
        WalkingToExit,
        Pooled
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class AudienceController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 160f;
        public float fixedZ = -1f;
        public LayerMask obstacleLayer;
        public float obstacleCheckRadius = 0.4f;

        [Header("Stay Duration (s)")]
        public float minStayDuration = 15f;
        public float maxStayDuration = 45f;

        [Header("Tip Config")]
        public float tipChance = 0.35f;
        public float minTipPercent = 0.2f;
        public float maxTipPercent = 0.5f;

        [Header("Visual Components")]
        public SpriteRenderer spriteRenderer;
        public Animator animator;
        public TicketPopEffect ticketPopPrefab;

        public AudienceState CurrentState { get; private set; } = AudienceState.Idle;

        private Vector3 targetDestination;
        private bool isMoving = false;
        private bool hasTipped = false;
        private float tipTimer = 5f;
        private bool isClimaxBuffActive = false;

        private ShowManager manager;
        private Collider2D watchArea;
        private Transform ticketCounter;
        private Transform entranceGate;
        private Transform exitGate;

        private float minX, maxX, minY, maxY;
        private Coroutine activeStateRoutine;

        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (animator == null) animator = GetComponent<Animator>();
            if (spriteRenderer != null)
            {
                spriteRenderer.spriteSortPoint = SpriteSortPoint.Pivot;
                spriteRenderer.sortingOrder = 5000 - Mathf.RoundToInt(transform.position.y);
            }
        }

        public void Initialize(ShowManager mgr, Collider2D area, Transform counter, 
                               Transform entrance, Transform exit, Vector3 queueSlot)
        {
            manager = mgr;
            watchArea = area;
            ticketCounter = counter;
            entranceGate = entrance;
            exitGate = exit;

            if (watchArea != null)
            {
                Bounds b = watchArea.bounds;
                minX = b.min.x + 0.5f; maxX = b.max.x - 0.5f;
                minY = b.min.y + 0.5f; maxY = b.max.y - 0.5f;
            }
            else
            {
                minX = -1200f; maxX = -400f; minY = 1200f; maxY = 2200f;
            }

            hasTipped = false;
            tipTimer = 5f;
            isClimaxBuffActive = false;

            transform.position = new Vector3(transform.position.x, transform.position.y, fixedZ);
            MoveToQueueSlot(queueSlot);
        }

        private void Update()
        {
            if (isMoving)
            {
                Vector3 target = new Vector3(targetDestination.x, targetDestination.y, fixedZ);
                transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

                if (spriteRenderer != null)
                {
                    if (target.x > transform.position.x + 0.1f)
                        spriteRenderer.flipX = false;
                    else if (target.x < transform.position.x - 0.1f)
                        spriteRenderer.flipX = true;

                    // Dynamically sort by pivot Y
                    spriteRenderer.sortingOrder = 5000 - Mathf.RoundToInt(transform.position.y);
                }

                if (Vector2.Distance(transform.position, target) < 2f)
                {
                    transform.position = target;
                    isMoving = false;
                }
            }
        }

        public void MoveToQueueSlot(Vector3 slotPos)
        {
            CurrentState = AudienceState.MovingToQueue;
            targetDestination = slotPos;
            isMoving = true;
        }

        public void AdmitIntoTheater()
        {
            if (activeStateRoutine != null) StopCoroutine(activeStateRoutine);
            activeStateRoutine = StartCoroutine(EnterTheaterRoutine());
        }

        private IEnumerator EnterTheaterRoutine()
        {
            CurrentState = AudienceState.EnteringTicketGate;

            // 1. Move to ticket counter
            if (ticketCounter != null)
            {
                targetDestination = ticketCounter.position;
                isMoving = true;
                while (isMoving) yield return null;
            }

            // Ticket pop visual effect
            if (ticketPopPrefab != null)
            {
                ticketPopPrefab.TriggerPop(transform.position);
            }

            // 2. Pay ticket money
            int ticketPrice = manager != null ? manager.GetEffectiveTicketPrice() : 1000;
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(ticketPrice, "Vé");
            }
            else if (TopBarController.Instance != null)
            {
                TopBarController.Instance.AddMoney(ticketPrice);
            }

            // 3. Move through entrance gate
            if (entranceGate != null)
            {
                targetDestination = entranceGate.position;
                isMoving = true;
                while (isMoving) yield return null;
            }

            // 4. Enter watching and wandering phase
            activeStateRoutine = StartCoroutine(WatchAndWanderRoutine());
        }

        private IEnumerator WatchAndWanderRoutine()
        {
            CurrentState = AudienceState.WatchingAndWandering;
            float stayDuration = Random.Range(minStayDuration, maxStayDuration);
            float elapsed = 0f;

            while (elapsed < stayDuration)
            {
                // Pick a safe wander position
                targetDestination = GetSafeWanderTarget();
                isMoving = true;
                while (isMoving)
                {
                    HandleTipEvaluation();
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                // Watch puppet show for a few seconds
                float waitTime = Random.Range(3f, 7f);
                float subElapsed = 0f;
                while (subElapsed < waitTime && elapsed < stayDuration)
                {
                    subElapsed += Time.deltaTime;
                    elapsed += Time.deltaTime;
                    HandleTipEvaluation();
                    yield return null;
                }
            }

            // Time's up -> leave
            activeStateRoutine = StartCoroutine(LeaveRoutine());
        }

        private Vector3 GetSafeWanderTarget()
        {
            int maxAttempts = 20;
            for (int i = 0; i < maxAttempts; i++)
            {
                float rx = Random.Range(minX, maxX);
                float ry = Random.Range(minY, maxY);
                Vector2 candidate = new Vector2(rx, ry);

                if (watchArea != null && !watchArea.OverlapPoint(candidate))
                    continue;

                if (obstacleLayer.value != 0)
                {
                    Collider2D hit = Physics2D.OverlapCircle(candidate, obstacleCheckRadius, obstacleLayer);
                    if (hit != null) continue;
                }

                return new Vector3(candidate.x, candidate.y, fixedZ);
            }

            return new Vector3(transform.position.x, transform.position.y, fixedZ);
        }

        private void HandleTipEvaluation()
        {
            if (hasTipped) return;

            tipTimer -= Time.deltaTime;
            if (tipTimer <= 0f)
            {
                tipTimer = 5.0f;
                TryEvaluateTip();
            }
        }

        private void TryEvaluateTip()
        {
            if (hasTipped) return;

            float chance = tipChance;
            float multiplier = 1f;

            if (PuppetStageManager.Instance != null)
            {
                chance += PuppetStageManager.Instance.totalTipChanceBonus;
                multiplier = PuppetStageManager.Instance.totalTipAmountMultiplier;
            }

            if (isClimaxBuffActive) chance += 0.15f;

            if (Random.value <= chance)
            {
                hasTipped = true;
                int baseTicket = manager != null ? manager.GetEffectiveTicketPrice() : 1000;
                float rate = Random.Range(minTipPercent, maxTipPercent);
                if (isClimaxBuffActive) rate *= 1.5f;
                rate *= multiplier;

                int tipAmount = Mathf.Max(100, Mathf.RoundToInt(baseTicket * rate));
                SpawnTipCoin(tipAmount);
            }

            isClimaxBuffActive = false;
        }

        public void OnShowCompletedClimax()
        {
            StartCoroutine(CheerJumpRoutine());
            if (!hasTipped)
            {
                isClimaxBuffActive = true;
            }
        }

        private void SpawnTipCoin(int amount)
        {
            StartCoroutine(CheerJumpRoutine());

            if (CoinPoolManager.Instance != null)
            {
                CoinPoolManager.Instance.SpawnCoin(transform.position, amount);
            }
            else if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(amount, "Tip");
            }
        }

        private IEnumerator CheerJumpRoutine()
        {
            Vector3 basePos = transform.position;
            float jumpHeight = 15f;

            for (int j = 0; j < 2; j++)
            {
                float t = 0f;
                while (t < 0.12f)
                {
                    t += Time.deltaTime;
                    transform.position = basePos + new Vector3(0, Mathf.Lerp(0, jumpHeight, t / 0.12f), 0);
                    yield return null;
                }
                t = 0f;
                while (t < 0.12f)
                {
                    t += Time.deltaTime;
                    transform.position = basePos + new Vector3(0, Mathf.Lerp(jumpHeight, 0, t / 0.12f), 0);
                    yield return null;
                }
            }
            transform.position = basePos;
        }

        private IEnumerator LeaveRoutine()
        {
            CurrentState = AudienceState.WalkingToExit;

            if (exitGate != null)
            {
                targetDestination = exitGate.position;
                isMoving = true;
                while (isMoving) yield return null;
            }

            manager?.OnAudienceLeft(this);

            // Return to pool instead of Destroy!
            CurrentState = AudienceState.Pooled;
            if (AudiencePoolManager.Instance != null)
            {
                AudiencePoolManager.Instance.ReturnAudience(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
