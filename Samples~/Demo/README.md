# Traffic System Lite Demo Guidance

This package uses synthetic road geometry and placeholder traffic objects only.

Suggested demo:

1. Create a short route graph with several `RouteNode` components.
2. Link nodes through the `Next` collection.
3. Assign an `IntersectionGate` to a node where reservation is required.
4. Configure `TrafficAgent` instances at conservative speeds.
5. Use `TrafficLifecycleSettings` for spawn/despawn distances and active-agent limits.
6. Review route gizmos and runtime occupancy before scaling the demo.

The package is intentionally constrained. It does not redistribute game maps, licensed vehicles, or third-party driving-controller code.
