using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;

namespace RoiRit.World
{
    /// <summary>
    /// Centralized Village Waypoint Graph for Play Scene navigation.
    /// Ensures audience follows the main road spine, stall branches, and sightseeing spots accurately.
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

        public Vector3 GetSpawnPointPos()
        {
            return waypointSpawnPoint != null ? waypointSpawnPoint.position : new Vector3(-1483f, 2807f, -1f);
        }

        /// <summary>
        /// Waypoint_TicketCounter with x +- 10 tolerance.
        /// </summary>
        public Vector3 GetTicketCounterPos()
        {
            Vector3 p = waypointTicketCounter != null ? waypointTicketCounter.position : new Vector3(-1175f, 2958f, -1f);
            p.x += Random.Range(-10f, 10f);
            return p;
        }

        /// <summary>
        /// Gate_Entrance (watching stage) with x +- 10 tolerance.
        /// </summary>
        public Vector3 GetGateEntrancePos()
        {
            Vector3 p = gateEntrance != null ? gateEntrance.position : new Vector3(2f, 2834f, -1f);
            p.x += Random.Range(-10f, 10f);
            return p;
        }

        /// <summary>
        /// Main-road junction corresponding to each stall (x +- 10 when approaching).
        /// </summary>
        public Vector3 GetStallRoadApproachPos(StallType stall)
        {
            Transform tr = GetRoadTransform(stall);
            Vector3 p = tr != null ? tr.position : GetGateEntrancePos();
            p.x += Random.Range(-10f, 10f);
            return p;
        }

        /// <summary>
        /// Main-road junction with strict x +- 5 and y +- 5 when leaving a stall to main street.
        /// </summary>
        public Vector3 GetStallRoadReturnPos(StallType stall)
        {
            Transform tr = GetRoadTransform(stall);
            Vector3 p = tr != null ? tr.position : new Vector3(29f, 1936f, -1f);
            p.x += Random.Range(-5f, 5f);
            p.y += Random.Range(-5f, 5f);
            return p;
        }

        /// <summary>
        /// Stall counter position (ToHe, QuaLuuNiem, ConRoi) with x +- 5 tolerance.
        /// </summary>
        public Vector3 GetStallStopPos(StallType stall)
        {
            Transform tr = GetStallTransform(stall);
            Vector3 p = tr != null ? tr.position : GetStallRoadApproachPos(stall);
            p.x += Random.Range(-5f, 5f);
            return p;
        }

        /// <summary>
        /// Gate_Exit (1) or Gate_Exit (2) sightseeing point with x +- 5 and y +- 5 tolerance.
        /// </summary>
        public Vector3 GetSightseeingPos(int index)
        {
            Transform tr = index == 0 ? gateExit1 : gateExit2;
            Vector3 p = tr != null ? tr.position : (index == 0 ? new Vector3(-1383f, 1825f, -1f) : new Vector3(1340f, 1840f, -1f));
            p.x += Random.Range(-5f, 5f);
            p.y += Random.Range(-5f, 5f);
            return p;
        }

        public Vector3 GetPuppetRoadExitJunctionPos()
        {
            Vector3 p = puppetRoad != null ? puppetRoad.position : new Vector3(29f, 1936f, -1f);
            p.x += Random.Range(-5f, 5f);
            p.y += Random.Range(-5f, 5f);
            return p;
        }

        public Vector3 GetGateExitPos()
        {
            return gateExit != null ? gateExit.position : new Vector3(34f, 1351f, -1f);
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
