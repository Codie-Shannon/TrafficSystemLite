# Traffic System Lite Synthetic Evidence Report

## Metrics

| Metric | Value | Context |
| --- | --- | --- |
| Active vehicles | 28 | Cap 40 |
| Route nodes | 64 | 2 invalid blocked |
| Pool reuse | 93% | Synthetic demo |
| Frame budget | 1.8 ms | Target hardware estimate |

## Review records

| Vehicle | Route | State | Speed | Lifecycle |
| --- | --- | --- | --- | --- |
| Traffic-018 | Town loop | Following | 34 km/h | Active |
| Traffic-021 | Depot route | Yielding | 0 km/h | Active |
| Traffic-024 | Highway east | Cruising | 58 km/h | Active |
| Traffic-031 | Town loop | Stuck | 0 km/h | Recover |

## Assurance

| Check | State | Evidence |
| --- | --- | --- |
| Broken-link detection | Prepared | Invalid graph excluded |
| Spawn cap | Prepared | Capacity enforced |
| Stuck recovery | Prepared | Timeout and safe recycle |
| Adapter boundary | Prepared | Controller explicit |

## Boundary

The demo uses generated roads and vehicle placeholders. No Tokyo Nights maps, vehicles, or licensed assets are included.
