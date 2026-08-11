from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def fail(message: str) -> None:
    print(message, file=sys.stderr)
    raise SystemExit(1)

def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--allow-pending-review", action="store_true")
    args = parser.parse_args()

    package = json.loads(
        (ROOT / "package.json").read_text(encoding="utf-8-sig")
    )

    if package.get("name") != "com.codieshannon.traffic-system-lite":
        fail("Unexpected package name.")

    if package.get("version") != "1.0.0":
        fail("Expected package version 1.0.0.")

    if not str(package.get("unity", "")).startswith("2022.3"):
        fail("Package must target Unity 2022.3.")

    required = [
        "Runtime/Runtime.cs",
        "Runtime/TrafficSystemLite.Runtime.asmdef",
        "Editor/Editor.cs",
        "Editor/TrafficSystemLite.Editor.asmdef",
        "Tests/Runtime/RuntimeTests.cs",
        "Tests/Runtime/TrafficSystemLite.Tests.asmdef",
        "Samples~/Demo/README.md",
        "docs/MASTER.md",
        "docs/CASE_STUDY.md",
        "docs/LIMITATIONS.md",
    ]

    if not args.allow_pending_review:
        required += [
            "docs/manual-validation/v1.0.0-native-review.json",
            "docs/release-notes/v1.0.0.md",
        ]

    for rel in required:
        if not (ROOT / rel).is_file():
            fail(f"Missing required package file: {rel}")

    runtime_asm = json.loads(
        (ROOT / "Runtime/TrafficSystemLite.Runtime.asmdef")
        .read_text(encoding="utf-8-sig")
    )
    editor_asm = json.loads(
        (ROOT / "Editor/TrafficSystemLite.Editor.asmdef")
        .read_text(encoding="utf-8-sig")
    )
    tests_asm = json.loads(
        (ROOT / "Tests/Runtime/TrafficSystemLite.Tests.asmdef")
        .read_text(encoding="utf-8-sig")
    )

    if runtime_asm.get("references") not in ([], None):
        fail("Runtime assembly must remain dependency-light.")

    if "TrafficSystemLite.Runtime" not in editor_asm.get("references", []):
        fail("Editor assembly must reference runtime assembly.")

    if editor_asm.get("includePlatforms") != ["Editor"]:
        fail("Editor assembly must be editor-only.")

    if "TrafficSystemLite.Runtime" not in tests_asm.get("references", []):
        fail("Tests assembly must reference runtime assembly.")

    implementation_paths = [
        ROOT / "Runtime/Runtime.cs",
        ROOT / "Editor/Editor.cs",
        ROOT / "Tests/Runtime/RuntimeTests.cs",
    ]

    forbidden = [
        re.compile(r"(?i)Assembly-CSharp"),
        re.compile(r"(?i)Realistic\s*Car\s*Controller"),
        re.compile(r"(?i)NWH\s*Vehicle"),
    ]

    for path in implementation_paths:
        text = path.read_text(encoding="utf-8", errors="ignore")
        if any(rx.search(text) for rx in forbidden):
            fail(
                "Game/controller-specific dependency wording found in "
                f"implementation: {path.relative_to(ROOT)}"
            )

    groups = sorted(
        (ROOT / "docs/screenshot-groups").glob("screenshot-group-*")
    )

    if len(groups) != 2:
        fail(f"Expected 2 screenshot groups, found {len(groups)}")

    screenshots = []
    for group in groups:
        pngs = sorted(group.glob("*.png"))
        if len(pngs) != 4:
            fail(
                f"{group.name}: expected 4 PNG screenshots, found {len(pngs)}"
            )
        screenshots.extend(pngs)

    approved = False

    if not args.allow_pending_review:
        review = json.loads(
            (ROOT / "docs/manual-validation/v1.0.0-native-review.json")
            .read_text(encoding="utf-8-sig")
        )
        approved = review.get("approved") is True

        if not approved:
            fail("Native evidence review is not approved.")

    secret_patterns = [
        re.compile(r"-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----"),
        re.compile(r"ghp_[A-Za-z0-9]{20,}"),
        re.compile(
            r"(?i)(api[_ -]?key|password|secret|token)\s*[:=]\s*"
            r"['\"][A-Za-z0-9_\-]{16,}"
        ),
    ]

    ignored = {
        ".git", "Library", "Temp", "Logs", "UserSettings",
        "artifacts", "__pycache__",
    }

    bad = []
    for path in ROOT.rglob("*"):
        if not path.is_file():
            continue

        if any(part in ignored for part in path.parts):
            continue

        if path.suffix.lower() in {
            ".png", ".jpg", ".jpeg", ".zip", ".dll", ".pdb",
            ".exe", ".asset", ".unity"
        }:
            continue

        text = path.read_text(encoding="utf-8", errors="ignore")

        if any(rx.search(text) for rx in secret_patterns):
            bad.append(str(path.relative_to(ROOT)))

    if bad:
        fail("Credential-like content found: " + ", ".join(bad))

    print("Traffic System Lite package verification passed.")
    print("Version:           1.0.0")
    print("Unity target:      2022.3")
    print("Runtime assembly:  dependency-light")
    print("Editor assembly:   editor-only")
    print("Screenshot groups: 2")
    print("Screenshots:       8")
    print(f"Evidence approved: {approved}")
    print("Game dependency:   none")
    print("Public boundary:   passed")

if __name__ == "__main__":
    main()
