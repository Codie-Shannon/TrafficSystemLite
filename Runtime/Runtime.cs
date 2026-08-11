using System;
using System.Collections.Generic;
using UnityEngine;

namespace CodieShannon.TrafficSystemLite
{
    public enum TrafficAgentState
    {
        Idle,
        FollowingRoute,
        WaitingAtIntersection,
        Despawned
    }

    public sealed class RouteNode : MonoBehaviour
    {
        [Min(0f)] public float SpeedLimitKph = 40f;
        public List<RouteNode> Next = new List<RouteNode>();
        public IntersectionGate Intersection;

        public bool IsValid(out string message)
        {
            if (Next.Contains(this))
            {
                message = "A route node cannot link to itself.";
                return false;
            }

            if (SpeedLimitKph <= 0f)
            {
                message = "Speed limit must be positive.";
                return false;
            }

            message = "Ready";
            return true;
        }

        public RouteNode GetNext(int index = 0)
        {
            if (Next == null || Next.Count == 0)
                return null;

            index = Mathf.Clamp(index, 0, Next.Count - 1);
            return Next[index];
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(transform.position, 0.3f);

            if (Next == null)
                return;

            foreach (var next in Next)
            {
                if (next != null)
                    Gizmos.DrawLine(transform.position, next.transform.position);
            }
        }
    }

    [DisallowMultipleComponent]
    public sealed class IntersectionGate : MonoBehaviour
    {
        [SerializeField, Min(1)] private int capacity = 1;
        private readonly HashSet<TrafficAgent> occupants =
            new HashSet<TrafficAgent>();

        public int Capacity => capacity;
        public int Occupancy => occupants.Count;

        public bool TryEnter(TrafficAgent agent)
        {
            if (agent == null || occupants.Contains(agent))
                return false;

            if (occupants.Count >= capacity)
                return false;

            occupants.Add(agent);
            return true;
        }

        public void Exit(TrafficAgent agent)
        {
            if (agent != null)
                occupants.Remove(agent);
        }

        public bool Contains(TrafficAgent agent) =>
            agent != null && occupants.Contains(agent);
    }

    [Serializable]
    public sealed class TrafficLifecycleSettings
    {
        [Min(1f)] public float SpawnDistance = 60f;
        [Min(1f)] public float DespawnDistance = 120f;
        [Min(1)] public int MaximumActiveAgents = 32;

        public bool IsValid(out string message)
        {
            if (SpawnDistance <= 0f || DespawnDistance <= 0f)
            {
                message = "Spawn and despawn distances must be positive.";
                return false;
            }

            if (DespawnDistance <= SpawnDistance)
            {
                message = "Despawn distance must be greater than spawn distance.";
                return false;
            }

            if (MaximumActiveAgents < 1)
            {
                message = "Maximum active agents must be at least one.";
                return false;
            }

            message = "Ready";
            return true;
        }
    }

    [DisallowMultipleComponent]
    public sealed class TrafficAgent : MonoBehaviour
    {
        [SerializeField] private RouteNode current;
        [SerializeField, Min(0f)] private float speedMetresPerSecond = 5f;
        [SerializeField, Min(1f)] private float stuckTimeoutSeconds = 8f;

        private float lastProgressAt;
        private Vector3 lastPosition;
        private IntersectionGate reservedIntersection;

        public RouteNode Current => current;
        public float SpeedMetresPerSecond => speedMetresPerSecond;
        public TrafficAgentState State { get; private set; } = TrafficAgentState.Idle;

        public void Configure(RouteNode startNode, float speedMps)
        {
            current = startNode;
            speedMetresPerSecond = Mathf.Max(0f, speedMps);
            State = current == null
                ? TrafficAgentState.Idle
                : TrafficAgentState.FollowingRoute;
        }

        public bool TryReserveIntersection(IntersectionGate gate)
        {
            if (gate == null)
                return true;

            if (reservedIntersection == gate)
                return true;

            if (!gate.TryEnter(this))
            {
                State = TrafficAgentState.WaitingAtIntersection;
                return false;
            }

            reservedIntersection = gate;
            State = TrafficAgentState.FollowingRoute;
            return true;
        }

        public void ReleaseIntersection()
        {
            if (reservedIntersection != null)
            {
                reservedIntersection.Exit(this);
                reservedIntersection = null;
            }
        }

        public void AdvanceTo(RouteNode next)
        {
            ReleaseIntersection();
            current = next;
            State = current == null
                ? TrafficAgentState.Idle
                : TrafficAgentState.FollowingRoute;
        }

        public bool ShouldDespawn(
            Vector3 playerPosition,
            float despawnDistance)
        {
            return Vector3.Distance(transform.position, playerPosition) >
                Mathf.Max(0f, despawnDistance);
        }

        private void OnEnable()
        {
            lastPosition = transform.position;
            lastProgressAt = Time.time;
            State = current == null
                ? TrafficAgentState.Idle
                : TrafficAgentState.FollowingRoute;
        }

        private void OnDisable()
        {
            ReleaseIntersection();
            State = TrafficAgentState.Despawned;
        }

        private void Update()
        {
            if (current == null || !current.IsValid(out _))
                return;

            if (!TryReserveIntersection(current.Intersection))
                return;

            transform.position = Vector3.MoveTowards(
                transform.position,
                current.transform.position,
                speedMetresPerSecond * Time.deltaTime);

            if (Vector3.Distance(transform.position, lastPosition) > 0.25f)
            {
                lastPosition = transform.position;
                lastProgressAt = Time.time;
            }

            if (Time.time - lastProgressAt > stuckTimeoutSeconds)
                gameObject.SetActive(false);
        }
    }

    public static class TrafficLifecycle
    {
        public static bool CanSpawn(
            int activeAgents,
            TrafficLifecycleSettings settings)
        {
            if (settings == null || !settings.IsValid(out _))
                return false;

            return activeAgents < settings.MaximumActiveAgents;
        }

        public static bool IsWithinSpawnRange(
            Vector3 candidate,
            Vector3 player,
            TrafficLifecycleSettings settings)
        {
            return settings != null &&
                Vector3.Distance(candidate, player) <= settings.SpawnDistance;
        }

        public static bool ShouldDespawn(
            Vector3 agent,
            Vector3 player,
            TrafficLifecycleSettings settings)
        {
            return settings != null &&
                Vector3.Distance(agent, player) > settings.DespawnDistance;
        }
    }
}
