using System.Collections.Generic;
using UnityEngine;

namespace CodieShannon.TrafficSystemLite
{
    public sealed class RouteNode : MonoBehaviour
    {
        [Min(0f)] public float SpeedLimitKph = 40f;
        public List<RouteNode> Next = new();

        public bool IsValid(out string message)
        {
            if (Next.Contains(this)) { message = "A route node cannot link to itself."; return false; }
            if (SpeedLimitKph <= 0f) { message = "Speed limit must be positive."; return false; }
            message = "Ready";
            return true;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(transform.position, 0.3f);
            foreach (var next in Next)
                if (next != null) Gizmos.DrawLine(transform.position, next.transform.position);
        }
    }

    public sealed class TrafficAgent : MonoBehaviour
    {
        [SerializeField] private RouteNode current;
        [SerializeField, Min(0f)] private float speedMetresPerSecond = 5f;
        [SerializeField, Min(1f)] private float stuckTimeoutSeconds = 8f;
        private float lastProgressAt;
        private Vector3 lastPosition;

        private void OnEnable() { lastPosition = transform.position; lastProgressAt = Time.time; }
        private void Update()
        {
            if (current == null || !current.IsValid(out _)) return;
            transform.position = Vector3.MoveTowards(transform.position, current.transform.position, speedMetresPerSecond * Time.deltaTime);
            if (Vector3.Distance(transform.position, lastPosition) > 0.25f) { lastPosition = transform.position; lastProgressAt = Time.time; }
            if (Time.time - lastProgressAt > stuckTimeoutSeconds) gameObject.SetActive(false);
        }
    }
}
