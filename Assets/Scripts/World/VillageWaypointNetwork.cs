using UnityEngine;
using RoiRit.Audience;
using RoiRit.Core;

namespace RoiRit.World
{
    /// <summary>
    /// Centralized Village Waypoint Graph for Play Scene navigation.
    /// Scatters guests into random, non-overlapping positions around each marked waypoint.
    /// </summary>
    public class VillageWaypointNetwork : Singleton<VillageWaypointNetwork>
    {
        [Header("Main Entrance & Exit")]
        public Transform waypointSpawnPoint;    // Waypoint_SpawnPoint
        public Transform waypointTicketCounter; // Waypoint_TicketCounter
        public Transform gateEntrance;          // Gate_Entrance
        public Transform gateExit;              // Gate_Exit

        [Header("Main Spine Road Junctions")]
        public Transform toHeRoad;              // ToHe (1)
        public Transform souvenirRoad;          // QuaLuuNiem (1)
        public Transform puppetRoad;            // ConRoi (1)

        [Header("Stall Stopping Points")]
        public Transform toHeStall;             // ToHe
        public Transform souvenirStall;         // QuaLuuNiem
        public Transform puppetStall;           // ConRoi

        [Header("Sightseeing Spots")]
        public Transform gateExit1;             // Gate_Exit (1)
        public Transform gateExit2;             // Gate_Exit (2)

        [Header("Random Scatter Radii (World Units)")]
        public Vector2 spawnScatterRadius = new Vector2(65f, 45f);
        public Vector2 ticketCounterScatterRadius = new Vector2(125f, 75f);
        public Vector2 gateEntranceScatterRadius = new Vector2(250f, 95f);
        public Vector2 roadJunctionScatterRadius = new Vector2(85f, 45f);
        public Vector2 stallStopScatterRadius = new Vector2(140f, 80f);
        public Vector2 sightseeingScatterRadius = new Vector2(150f, 90f);
        public Vector2 gateExitScatterRadius = new Vector2(85f, 45f);

        [Tooltip("Minimum preferred distance (world units) between audience destinations at waypoints.")]
        public float minGuestSpacing = 110f;

        protected override void Awake()
        {
            base.Awake();
            ResolveMissingReferences();
        }

        public void ResolveMissingReferences()
        {
            waypointSpawnPoint ??= FindWaypoint("Waypoint_SpawnPoint");
            waypointTicketCounter ??= FindWaypoint("Waypoint_TicketCounter");
            gateEntrance ??= FindWaypoint("Gate_Entrance");
            gateExit ??= FindWaypoint("Gate_Exit");

            toHeRoad ??= FindWaypoint("ToHe (1)");
            souvenirRoad ??= FindWaypoint("QuaLuuNiem (1)");
            puppetRoad ??= FindWaypoint("ConRoi (1)");

            toHeStall ??= FindWaypoint("ToHe");
            souvenirStall ??= FindWaypoint("QuaLuuNiem");
            puppetStall ??= FindWaypoint("ConRoi");

            gateExit1 ??= FindWaypoint("Gate_Exit (1)");
            gateExit2 ??= FindWaypoint("Gate_Exit (2)");
        }

        private Transform FindWaypoint(string objName)
        {
            GameObject parent = GameObject.Find("Waypoint");
            if (parent != null)
            {
                Transform child = parent.transform.Find(objName);
                if (child != null) return child;
            }

            GameObject found = GameObject.Find(objName);
            return found != null ? found.transform : null;
        }

        public Vector3 GetSpawnPointPos(Transform requester = null)
        {
            Vector3 center = waypointSpawnPoint != null ? waypointSpawnPoint.position : new Vector3(-1483f, 2807f, -1f);
            return GetScatteredPosition(center, spawnScatterRadius, requester);
        }

        /// <summary>
        /// Random open point surrounding Waypoint_TicketCounter so arriving guests do not stack.
        /// </summary>
        public Vector3 GetTicketCounterPos(Transform requester = null)
        {
            Vector3 center = waypointTicketCounter != null ? waypointTicketCounter.position : new Vector3(-1175f, 2958f, -1f);
            return GetScatteredPosition(center, ticketCounterScatterRadius, requester);
        }

        /// <summary>
        /// Random open point in the Gate_Entrance viewing courtyard.
        /// </summary>
        public Vector3 GetGateEntrancePos(Transform requester = null)
        {
            Vector3 center = gateEntrance != null ? gateEntrance.position : new Vector3(2f, 2834f, -1f);
            return GetScatteredPosition(center, gateEntranceScatterRadius, requester);
        }

        /// <summary>
        /// Random point around the stall's main-road junction when approaching.
        /// </summary>
        public Vector3 GetStallRoadApproachPos(StallType stall, Transform requester = null)
        {
            Transform tr = GetRoadTransform(stall);
            Vector3 center = tr != null ? tr.position : (gateEntrance != null ? gateEntrance.position : new Vector3(2f, 2834f, -1f));
            return GetScatteredPosition(center, roadJunctionScatterRadius, requester);
        }

        /// <summary>
        /// Random point around the stall's main-road junction when returning to the main street.
        /// </summary>
        public Vector3 GetStallRoadReturnPos(StallType stall, Transform requester = null)
        {
            Transform tr = GetRoadTransform(stall);
            Vector3 center = tr != null ? tr.position : new Vector3(29f, 1936f, -1f);
            return GetScatteredPosition(center, roadJunctionScatterRadius, requester);
        }

        /// <summary>
        /// Random open standing spot around the craft stall counter (ToHe, QuaLuuNiem, ConRoi).
        /// </summary>
        public Vector3 GetStallStopPos(StallType stall, Transform requester = null)
        {
            Transform tr = GetStallTransform(stall);
            if (tr == null) return GetStallRoadApproachPos(stall, requester);
            return GetScatteredPosition(tr.position, stallStopScatterRadius, requester);
        }

        /// <summary>
        /// Random open sightseeing spot around Gate_Exit (1) or Gate_Exit (2).
        /// </summary>
        public Vector3 GetSightseeingPos(int index, Transform requester = null)
        {
            Transform tr = index == 0 ? gateExit1 : gateExit2;
            Vector3 center = tr != null ? tr.position : (index == 0 ? new Vector3(-1383f, 1825f, -1f) : new Vector3(1340f, 1840f, -1f));
            return GetScatteredPosition(center, sightseeingScatterRadius, requester);
        }

        public Vector3 GetPuppetRoadExitJunctionPos(Transform requester = null)
        {
            Vector3 center = puppetRoad != null ? puppetRoad.position : new Vector3(29f, 1936f, -1f);
            return GetScatteredPosition(center, roadJunctionScatterRadius, requester);
        }

        public Vector3 GetGateExitPos(Transform requester = null)
        {
            Vector3 center = gateExit != null ? gateExit.position : new Vector3(34f, 1351f, -1f);
            return GetScatteredPosition(center, gateExitScatterRadius, requester);
        }

        /// <summary>
        /// Samples random points within an ellipse around <paramref name="center"/> and returns
        /// one well separated from other active guests' destinations whenever possible.
        /// </summary>
        private Vector3 GetScatteredPosition(Vector3 center, Vector2 radius, Transform requester)
        {
            const int maxSamples = 8;
            Vector3 bestCandidate = center;
            float bestNearestDistSqr = -1f;
            float desiredDistSqr = minGuestSpacing * minGuestSpacing;

            for (int attempt = 0; attempt < maxSamples; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle;
                Vector3 candidate = new Vector3(
                    center.x + offset.x * radius.x,
                    center.y + offset.y * radius.y,
                    center.z
                );

                float nearestDistSqr = GetNearestOtherGuestDistSqr(candidate, requester);
                if (nearestDistSqr >= desiredDistSqr)
                {
                    return candidate;
                }

                if (nearestDistSqr > bestNearestDistSqr)
                {
                    bestNearestDistSqr = nearestDistSqr;
                    bestCandidate = candidate;
                }
            }

            return bestCandidate;
        }

        private static float GetNearestOtherGuestDistSqr(Vector3 candidate, Transform requester)
        {
            var guests = AudienceController.ActiveAudience;
            float minDistSqr = float.MaxValue;

            for (int i = 0; i < guests.Count; i++)
            {
                AudienceController other = guests[i];
                if (other == null || !other.gameObject.activeInHierarchy) continue;
                if (requester != null && other.transform == requester) continue;

                Vector3 otherTarget = other.TargetDestination;
                float dx = candidate.x - otherTarget.x;
                float dy = candidate.y - otherTarget.y;
                float distSqr = dx * dx + dy * dy;
                if (distSqr < minDistSqr)
                {
                    minDistSqr = distSqr;
                }
            }

            return minDistSqr;
        }

        public Transform GetRoadTransform(StallType stall)
        {
            switch (stall)
            {
                case StallType.ToHe: return toHeRoad;
                case StallType.Souvenir: return souvenirRoad;
                case StallType.PuppetWorkshop: return puppetRoad;
                default: return toHeRoad;
            }
        }

        public Transform GetStallTransform(StallType stall)
        {
            switch (stall)
            {
                case StallType.ToHe: return toHeStall;
                case StallType.Souvenir: return souvenirStall;
                case StallType.PuppetWorkshop: return puppetStall;
                default: return toHeStall;
            }
        }
    }
}
