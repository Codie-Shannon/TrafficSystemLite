# Traffic System Lite

> A constrained reusable Unity traffic package with route graphs, pooling, intersection rules, lifecycle limits, and debug tools.

**Status:** generated review baseline (`v0.1.0`)  
**Portfolio lane:** Unity tooling  
**Stack:** Unity 2022.3 LTS / C#  
**Evidence plan:** exactly two screenshot groups

## Purpose

Provide a small reusable traffic framework rather than a city-scale or realism claim.

## What it proves

Route graph modelling, spawn/pool management, simple vehicle behaviour, intersection handling, gizmos, diagnostics, and performance boundaries.

## Intended audience

Unity developers needing lightweight ambient traffic or test-scene movement.

## Evidence groups

1. **SG01 - Route Graph, Spawn, and Intersection Demo**
   - desktop overview
   - desktop workflow
   - desktop review surface
   - mobile workflow

2. **SG02 - Diagnostics, Performance, and Package Proof**
   - desktop assurance
   - desktop reporting
   - desktop boundaries
   - mobile assurance

The generated screenshots are stored in [`docs/screenshot-groups`](docs/screenshot-groups).

## Synthetic demonstration metrics

| Metric | Value | Context |
| --- | --- | --- |
| Active vehicles | 28 | Cap 40 |
| Route nodes | 64 | 2 invalid blocked |
| Pool reuse | 93% | Synthetic demo |
| Frame budget | 1.8 ms | Target hardware estimate |

## Run the evidence UI

```powershell
./tools/run-demo.ps1
```

Then open the local URL printed by the script.

## Verify the repository

```powershell
./tools/verify-release.ps1
```

The verifier checks documentation, source boundaries, screenshot count and dimensions, public-safety patterns, and the native test path available for this stack.

## Generated baseline versus final release

This repository is a **substantial generated implementation baseline**, not a claim that a platform-specific final release has already been manually reviewed on Codie's Windows hardware.

Before publishing the repository as a finished product:

1. run the native build and tests on the required toolchain;
2. launch the real application or editor package;
3. replace generated preview screenshots where `BUILD_STATUS.md` says recapture is required;
4. review accessibility, privacy, security, and claims;
5. create the final GitHub repository and release only after the gates pass.

## Data boundary

The demo uses generated roads and vehicle placeholders. No Tokyo Nights maps, vehicles, or licensed assets are included.

## Out of scope

- Not realistic traffic AI
- No city-scale promise
- No licensed game assets
- Preview screenshots require real Unity capture before release

## Repository map

```text
src/                     product source
tests/                   deterministic tests or smoke harness
evidence-site/           generated public-safe review surface
docs/                    architecture, roadmap, evidence, limitations
tools/                   local run and verification commands
.github/workflows/       CI template
```

## Rights

Public visibility does not grant a blanket open-source licence. See
[`RIGHTS_AND_LICENSING.md`](RIGHTS_AND_LICENSING.md).

Created by **Codie Shannon**.
