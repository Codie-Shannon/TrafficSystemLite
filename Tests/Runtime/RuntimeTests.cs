using NUnit.Framework;
using UnityEngine;

namespace CodieShannon.TrafficSystemLite.Tests
{
    public sealed class TrafficSystemLiteTests
    {
        [Test]
        public void SelfLinkIsRejected()
        {
            var go = new GameObject("node");
            var node = go.AddComponent<RouteNode>();
            node.Next.Add(node);

            Assert.False(node.IsValid(out _));
            Object.DestroyImmediate(go);
        }

        [Test]
        public void PositiveUnlinkedNodeIsValid()
        {
            var go = new GameObject("node");
            var node = go.AddComponent<RouteNode>();

            Assert.True(node.IsValid(out var message));
            Assert.AreEqual("Ready", message);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void ZeroSpeedLimitIsRejected()
        {
            var go = new GameObject("node");
            var node = go.AddComponent<RouteNode>();
            node.SpeedLimitKph = 0f;

            Assert.False(node.IsValid(out _));
            Object.DestroyImmediate(go);
        }

        [Test]
        public void GetNextReturnsFirstLinkedNode()
        {
            var a = new GameObject("a").AddComponent<RouteNode>();
            var b = new GameObject("b").AddComponent<RouteNode>();
            a.Next.Add(b);

            Assert.AreSame(b, a.GetNext());

            Object.DestroyImmediate(a.gameObject);
            Object.DestroyImmediate(b.gameObject);
        }

        [Test]
        public void EmptyRouteReturnsNoNextNode()
        {
            var node = new GameObject("node").AddComponent<RouteNode>();
            Assert.IsNull(node.GetNext());
            Object.DestroyImmediate(node.gameObject);
        }

        [Test]
        public void IntersectionHonoursCapacity()
        {
            var gate = new GameObject("gate").AddComponent<IntersectionGate>();
            var a = new GameObject("a").AddComponent<TrafficAgent>();
            var b = new GameObject("b").AddComponent<TrafficAgent>();

            Assert.True(gate.TryEnter(a));
            Assert.False(gate.TryEnter(b));

            Object.DestroyImmediate(gate.gameObject);
            Object.DestroyImmediate(a.gameObject);
            Object.DestroyImmediate(b.gameObject);
        }

        [Test]
        public void IntersectionReleaseAllowsNextAgent()
        {
            var gate = new GameObject("gate").AddComponent<IntersectionGate>();
            var a = new GameObject("a").AddComponent<TrafficAgent>();
            var b = new GameObject("b").AddComponent<TrafficAgent>();

            Assert.True(gate.TryEnter(a));
            gate.Exit(a);
            Assert.True(gate.TryEnter(b));

            Object.DestroyImmediate(gate.gameObject);
            Object.DestroyImmediate(a.gameObject);
            Object.DestroyImmediate(b.gameObject);
        }

        [Test]
        public void AgentStoresConfiguredRoute()
        {
            var node = new GameObject("node").AddComponent<RouteNode>();
            var agent = new GameObject("agent").AddComponent<TrafficAgent>();

            agent.Configure(node, 7f);

            Assert.AreSame(node, agent.Current);
            Assert.AreEqual(7f, agent.SpeedMetresPerSecond);

            Object.DestroyImmediate(node.gameObject);
            Object.DestroyImmediate(agent.gameObject);
        }

        [Test]
        public void AgentWaitsWhenIntersectionUnavailable()
        {
            var gate = new GameObject("gate").AddComponent<IntersectionGate>();
            var a = new GameObject("a").AddComponent<TrafficAgent>();
            var b = new GameObject("b").AddComponent<TrafficAgent>();

            Assert.True(a.TryReserveIntersection(gate));
            Assert.False(b.TryReserveIntersection(gate));
            Assert.AreEqual(
                TrafficAgentState.WaitingAtIntersection,
                b.State);

            Object.DestroyImmediate(gate.gameObject);
            Object.DestroyImmediate(a.gameObject);
            Object.DestroyImmediate(b.gameObject);
        }

        [Test]
        public void AgentCanReleaseIntersection()
        {
            var gate = new GameObject("gate").AddComponent<IntersectionGate>();
            var agent = new GameObject("agent").AddComponent<TrafficAgent>();

            Assert.True(agent.TryReserveIntersection(gate));
            Assert.True(gate.Contains(agent));

            agent.ReleaseIntersection();

            Assert.False(gate.Contains(agent));

            Object.DestroyImmediate(gate.gameObject);
            Object.DestroyImmediate(agent.gameObject);
        }

        [Test]
        public void AgentDespawnCheckUsesDistance()
        {
            var agent = new GameObject("agent").AddComponent<TrafficAgent>();
            agent.transform.position = Vector3.zero;

            Assert.False(agent.ShouldDespawn(new Vector3(5f, 0f, 0f), 10f));
            Assert.True(agent.ShouldDespawn(new Vector3(20f, 0f, 0f), 10f));

            Object.DestroyImmediate(agent.gameObject);
        }

        [Test]
        public void LifecycleRejectsInvertedDistances()
        {
            var settings = new TrafficLifecycleSettings
            {
                SpawnDistance = 100f,
                DespawnDistance = 50f,
                MaximumActiveAgents = 10
            };

            Assert.False(settings.IsValid(out _));
        }

        [Test]
        public void LifecycleAcceptsConservativeDefaults()
        {
            var settings = new TrafficLifecycleSettings();
            Assert.True(settings.IsValid(out _));
        }

        [Test]
        public void LifecycleHonoursMaximumAgents()
        {
            var settings = new TrafficLifecycleSettings
            {
                MaximumActiveAgents = 2
            };

            Assert.True(TrafficLifecycle.CanSpawn(1, settings));
            Assert.False(TrafficLifecycle.CanSpawn(2, settings));
        }

        [Test]
        public void SpawnRangeIsPlayerAware()
        {
            var settings = new TrafficLifecycleSettings
            {
                SpawnDistance = 50f,
                DespawnDistance = 100f
            };

            Assert.True(TrafficLifecycle.IsWithinSpawnRange(
                new Vector3(20f, 0f, 0f),
                Vector3.zero,
                settings));

            Assert.False(TrafficLifecycle.IsWithinSpawnRange(
                new Vector3(70f, 0f, 0f),
                Vector3.zero,
                settings));
        }

        [Test]
        public void DespawnRangeIsPlayerAware()
        {
            var settings = new TrafficLifecycleSettings
            {
                SpawnDistance = 50f,
                DespawnDistance = 100f
            };

            Assert.False(TrafficLifecycle.ShouldDespawn(
                new Vector3(80f, 0f, 0f),
                Vector3.zero,
                settings));

            Assert.True(TrafficLifecycle.ShouldDespawn(
                new Vector3(120f, 0f, 0f),
                Vector3.zero,
                settings));
        }
    }
}
