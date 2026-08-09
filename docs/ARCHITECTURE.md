# Architecture

## Overview

```text
Reviewer / operator
        |
        v
Evidence UI / application shell
        |
        v
TrafficGraph and project-specific domain rules
        |
        +--> synthetic fixtures
        +--> audit/evidence output
        +--> reports/exports
```

## Stack

Unity 2022.3 LTS / C#

## Design principles

1. **Synthetic by default.** The demo uses generated roads and vehicle placeholders. No Tokyo Nights maps, vehicles, or licensed assets are included.
2. **Review before consequence.** Ambiguous, destructive, external, or
   security-sensitive actions stop at an explicit review boundary.
3. **Evidence is part of the product.** The two screenshot groups, tests,
   reports, and limitations are maintained with source.
4. **No reskinned-clone claim.** The domain engine and evidence surfaces are
   specific to Traffic System Lite.
5. **Fail visibly.** Unknown, offline, invalid, conflicting, or unsupported
   states are represented explicitly.

## Product boundary

- Not realistic traffic AI
- No city-scale promise
- No licensed game assets
- Preview screenshots require real Unity capture before release
