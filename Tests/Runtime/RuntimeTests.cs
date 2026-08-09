using NUnit.Framework;
using UnityEngine;

namespace CodieShannon.TrafficSystemLite.Tests
{
    public sealed class RouteNodeTests
    {
        [Test] public void SelfLinkIsRejected()
        {
            var go = new GameObject("node");
            var node = go.AddComponent<RouteNode>();
            node.Next.Add(node);
            Assert.False(node.IsValid(out _));
            Object.DestroyImmediate(go);
        }
    }
}
