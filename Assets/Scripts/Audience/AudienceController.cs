using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Managers;
using RoiRit.Pooling;
using RoiRit.World;
using RoiRit.Effects;

namespace RoiRit.Audience
{
    public enum AudienceState
    {
        Pooled,
        MovingToTicketCounter,
        BuyingTicket,
        MovingToStageEntrance,
        WatchingShow,
        MovingToStall,
        VisitingStall,
        ReturningToMainRoad,
        MovingToSightseeing,
        Sightseeing,
        WalkingToExit
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class AudienceController : MonoBehaviour
    {
        public static readonly List<AudienceController> ActiveAudience = new List<AudienceController>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticTracking()
        {
            ActiveAudience.Clear();
        }

        [Header("Movement Settings")]
        public float moveSpeed = 200f;
        public float fixedZ = -1f;
        public bool facesRightByDefault = false;

        [Header("Durations (seconds)")]
        public float ticketPauseMin = 0.35f;
        public float ticketPauseMax = 0.75f;
        public float watchShowMin = 4.0f;
        public float watchShowMax = 8.0f;
        public float stallVisitMin = 2.5f;
        public float stallVisitMax = 5.5f;
        public float sightseeMin = 2.5f;
        public float sightseeMax = 5.0f;

        [Header("Visual Components")]
        public SpriteRenderer spriteRenderer;
        public Animator animator;
        public TicketPopEffect ticketPopPrefab;

        public AudienceState CurrentState { get; private set; } = AudienceState.Pooled;
        public bool IsAmbientGuest { get; private set; }
        public Vector3 TargetDestination => isMoving ? targetDestination : transform.position;

        private ShowManager showManager;
        private VillageWaypointNetwork waypoints;
        private float activeMoveSpeed;
        private float baseAbsScaleX = -1f;
        private Vector3 targetDestination;
        private bool isMoving = false;
        private Coroutine lifecycleRoutine;

        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (animator == null) animator = GetComponent<Animator>();
            EnsureBaseScaleCached();
        }

        private void EnsureBaseScaleCached()
        {
            if (baseAbsScaleX <= 0.001f)
            {
                baseAbsScaleX = Mathf.Abs(transform.localScale.x);
                if (baseAbsScaleX <= 0.001f) baseAbsScaleX = 1f;
            }
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }

        private void SetFacingByMirror(bool shouldMirror)
        {
            EnsureBaseScaleCached();
            Vector3 scale = transform.localScale;
            float targetX = shouldMirror ? -baseAbsScaleX : baseAbsScaleX;
            if (!Mathf.Approximately(scale.x, targetX))
            {
                scale.x = targetX;
                transform.localScale = scale;
            }
        }

        private void OnEnable()
        {
            if (!ActiveAudience.Contains(this))
            {
                ActiveAudience.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveAudience.Remove(this);
            if (lifecycleRoutine != null)
            {
                StopCoroutine(lifecycleRoutine);
                lifecycleRoutine = null;
            }
            isMoving = false;
            CurrentState = AudienceState.Pooled;
            if (baseAbsScaleX > 0.001f)
            {
                Vector3 scale = transform.localScale;
                scale.x = baseAbsScaleX;
                transform.localScale = scale;
            }
        }

        public void BeginVillageVisit(ShowManager mgr, VillageWaypointNetwork wpNetwork, bool isAmbient)
        {
            showManager = mgr;
            waypoints = wpNetwork != null ? wpNetwork : VillageWaypointNetwork.Instance;
            IsAmbientGuest = isAmbient;
            activeMoveSpeed = Mathf.Max(220f, moveSpeed) * Random.Range(0.92f, 1.12f);

            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            EnsureBaseScaleCached();
            SetFacingByMirror(false);

            Vector3 spawnPos = waypoints != null ? waypoints.GetSpawnPointPos(transform) : transform.position;
            transform.position = new Vector3(spawnPos.x, spawnPos.y, fixedZ);
            targetDestination = transform.position;

            if (lifecycleRoutine != null) StopCoroutine(lifecycleRoutine);
            lifecycleRoutine = StartCoroutine(VillageLifecycleRoutine());
        }

        // Legacy signature bridge if anything calls Initialize
        public void Initialize(ShowManager mgr, Collider2D area, Transform counter,
                               Transform entrance, Transform exit, Vector3 queueSlot)
        {
            BeginVillageVisit(mgr, VillageWaypointNetwork.Instance, true);
        }

        private void Update()
        {
            if (!isMoving) return;

            Vector3 target = new Vector3(targetDestination.x, targetDestination.y, fixedZ);
            Vector3 current = transform.position;
            float dx = target.x - current.x;

            if (Mathf.Abs(dx) > 0.25f)
            {
                bool shouldMirror = dx > 0f ? !facesRightByDefault : facesRightByDefault;
                SetFacingByMirror(shouldMirror);
            }

            transform.position = Vector3.MoveTowards(current, target, activeMoveSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, target) <= 1.5f)
            {
                transform.position = target;
                isMoving = false;
            }
        }

        private IEnumerator MoveToPointRoutine(Vector3 dest)
        {
            targetDestination = new Vector3(dest.x, dest.y, fixedZ);
            isMoving = true;
            while (isMoving)
            {
                yield return null;
            }
        }

        private IEnumerator VillageLifecycleRoutine()
        {
            if (waypoints == null) waypoints = VillageWaypointNetwork.Instance;
            if (waypoints == null) yield break;

            // 1. MANDATORY: Walk from Waypoint_SpawnPoint to a random open spot near Waypoint_TicketCounter
            CurrentState = AudienceState.MovingToTicketCounter;
            yield return MoveToPointRoutine(waypoints.GetTicketCounterPos(transform));

            // Buy Ticket
            CurrentState = AudienceState.BuyingTicket;
            yield return new WaitForSeconds(Random.Range(ticketPauseMin, ticketPauseMax));
            GrantTicketPurchase();

            // 2. Walk to a random open spot in the Gate_Entrance viewing courtyard & watch show
            CurrentState = AudienceState.MovingToStageEntrance;
            yield return MoveToPointRoutine(waypoints.GetGateEntrancePos(transform));

            CurrentState = AudienceState.WatchingShow;
            float watchDur = Random.Range(watchShowMin, watchShowMax);
            yield return new WaitForSeconds(watchDur);
            TryDropBonusRewardOnService(0.15f);

            // 3. Visit stalls (MUST visit at least 1 stall before departing!)
            var availableStalls = new List<StallType>
            {
                StallType.ToHe,
                StallType.Souvenir,
                StallType.PuppetWorkshop
            };
            ShuffleList(availableStalls);

            StallType? lastStallOnRoad = null;
            int stallsVisited = 0;

            for (int i = 0; i < availableStalls.Count; i++)
            {
                // Guaranteed first stall; after >= 1 stall, 35% chance to browse another stall
                if (stallsVisited >= 1 && Random.value > 0.35f)
                {
                    break;
                }

                StallType nextStall = availableStalls[i];

                // Walk along main central road spine to next stall's road junction
                CurrentState = AudienceState.MovingToStall;
                yield return MoveToPointRoutine(waypoints.GetStallRoadApproachPos(nextStall, transform));

                // Enter an open spot around the stall counter
                yield return MoveToPointRoutine(waypoints.GetStallStopPos(nextStall, transform));

                // Stand at stall for random time and maybe purchase service
                CurrentState = AudienceState.VisitingStall;
                float stopDur = Random.Range(stallVisitMin, stallVisitMax);
                yield return new WaitForSeconds(stopDur * 0.6f);

                EvaluateStallPurchase(nextStall);

                yield return new WaitForSeconds(stopDur * 0.4f);
                stallsVisited++;

                // Step out onto a random open spot along the main central road (<Stall> (1))
                CurrentState = AudienceState.ReturningToMainRoad;
                yield return MoveToPointRoutine(waypoints.GetStallRoadReturnPos(nextStall, transform));
                lastStallOnRoad = nextStall;
            }

            // 4. Depart via Main Road Spine -> Optional Sightseeing (Gate_Exit (1)/(2)) -> ConRoi (1) -> Gate_Exit
            bool wantSightseeing = Random.value < 0.55f;

            if (wantSightseeing)
            {
                int sightIdx = Random.Range(0, 2); // 0 = Gate_Exit (1), 1 = Gate_Exit (2)

                // If leaving from ToHe (1) or QuaLuuNiem (1), walk down main spine to ConRoi (1) intersection before branching out
                if (lastStallOnRoad != StallType.PuppetWorkshop)
                {
                    CurrentState = AudienceState.MovingToSightseeing;
                    yield return MoveToPointRoutine(waypoints.GetPuppetRoadExitJunctionPos(transform));
                }

                // Walk to a random open spot around Gate_Exit (1) or Gate_Exit (2)
                CurrentState = AudienceState.MovingToSightseeing;
                yield return MoveToPointRoutine(waypoints.GetSightseeingPos(sightIdx, transform));

                // Stand & sightsee for a moment
                CurrentState = AudienceState.Sightseeing;
                yield return new WaitForSeconds(Random.Range(sightseeMin, sightseeMax));
            }

            // Walk to ConRoi (1) road hub before final Gate_Exit
            if (wantSightseeing || lastStallOnRoad != StallType.PuppetWorkshop)
            {
                CurrentState = AudienceState.WalkingToExit;
                yield return MoveToPointRoutine(waypoints.GetPuppetRoadExitJunctionPos(transform));
            }

            // Final walk to Gate_Exit
            CurrentState = AudienceState.WalkingToExit;
            yield return MoveToPointRoutine(waypoints.GetGateExitPos(transform));

            // Recycle cleanly back to Audience_Village_Live Object Pool
            FinishAndRecycle();
        }

        private void GrantTicketPurchase()
        {
            if (ticketPopPrefab != null)
            {
                ticketPopPrefab.TriggerPop(transform.position);
            }

            int ticketPrice = EconomyManager.Instance != null ? EconomyManager.Instance.baseTicketPrice : 4;
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoneyAtWorldPosition(ticketPrice, transform.position, "Vé");
            }
            if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowTicket(ticketPrice);
            }
            GameEvents.TriggerGuestServed();
        }

        private void EvaluateStallPurchase(StallType stall)
        {
            if (StallManager.Instance == null) return;

            if (StallManager.Instance.TryProcessGuestPurchase(stall, transform.position, out int earned))
            {
                StartCoroutine(CheerJumpRoutine());
                TryDropBonusRewardOnService(0.20f);

                if (InGameNotification.Instance != null)
                {
                    switch (stall)
                    {
                        case StallType.ToHe:
                            InGameNotification.Instance.ShowToHeSold(earned);
                            break;
                        case StallType.Souvenir:
                            InGameNotification.Instance.ShowSouvenirSold(earned);
                            break;
                        case StallType.PuppetWorkshop:
                            InGameNotification.Instance.PushMessage($"Xưởng rối: +{earned}đ", new Color(1f, 0.78f, 0.25f));
                            break;
                    }
                }
            }
        }

        private static void TryDropBonusRewardOnService(float chance)
        {
            if (BonusCoinDropManager.Instance != null && Random.value < chance)
            {
                BonusCoinDropManager.Instance.SpawnRandomBonusCoin(5, 10);
            }
        }

        public void OnShowCompletedClimax()
        {
            if (gameObject.activeInHierarchy && CurrentState == AudienceState.WatchingShow)
            {
                StartCoroutine(CheerJumpRoutine());
            }
        }

        private IEnumerator CheerJumpRoutine()
        {
            Vector3 anchorPos = transform.position;
            float jumpHeight = 14f;

            for (int j = 0; j < 2; j++)
            {
                float t = 0f;
                while (t < 0.12f)
                {
                    if (isMoving) yield break;
                    t += Time.deltaTime;
                    transform.position = anchorPos + new Vector3(0f, Mathf.Lerp(0f, jumpHeight, t / 0.12f), 0f);
                    yield return null;
                }
                t = 0f;
                while (t < 0.12f)
                {
                    if (isMoving) yield break;
                    t += Time.deltaTime;
                    transform.position = anchorPos + new Vector3(0f, Mathf.Lerp(jumpHeight, 0f, t / 0.12f), 0f);
                    yield return null;
                }
            }

            if (!isMoving)
                transform.position = anchorPos;
        }

        private void FinishAndRecycle()
        {
            lifecycleRoutine = null;
            CurrentState = AudienceState.Pooled;
            if (showManager != null)
            {
                showManager.NotifyAudienceExited(this);
            }

            if (AudiencePoolManager.Instance != null)
            {
                AudiencePoolManager.Instance.ReturnAudience(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private static void ShuffleList<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
