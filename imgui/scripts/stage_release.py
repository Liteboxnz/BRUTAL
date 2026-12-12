#!/usr/bin/env python3
"""Merge per-RID install trees, require identical desktop layouts, record the wasm32 delta."""

import argparse
import json
import shutil
import sys
from pathlib import Path

DESKTOP = ("win-x64", "linux-x64", "osx-x64", "osx-arm64")
REQUIRED = DESKTOP + ("browser-wasm",)
REFERENCE = "linux-x64"


def load_layout(path: Path) -> dict:
    with path.open(encoding="utf-8") as handle:
        return json.load(handle)


def types_blob(doc: dict) -> str:
    return json.dumps(doc["types"], sort_keys=True, indent=2) + "\n"


def write_delta(reference: dict, wasm: dict, dest: Path) -> None:
    lines = [
        "browser-wasm versus linux-x64.",
        "Pointer-sized fields move. ImU64 fields (ImTextureID) should not.",
        f"pointer {reference['abi']['pointer']} -> {wasm['abi']['pointer']}",
        f"long    {reference['abi']['long']} -> {wasm['abi']['long']}",
        f"size_t  {reference['abi']['size_t']} -> {wasm['abi']['size_t']}",
        "",
    ]
    ref_types = reference["types"]
    wasm_types = wasm["types"]
    names = sorted(set(ref_types) | set(wasm_types))
    for name in names:
        left = ref_types.get(name)
        right = wasm_types.get(name)
        if left is None or right is None:
            lines.append(f"{name}: missing on one target")
            continue
        if left == right:
            lines.append(f"{name}: identical  size={left['size']} align={left['align']}")
            continue
        lines.append(
            f"{name}: size {left['size']}->{right['size']}  align {left['align']}->{right['align']}"
        )
        fields = sorted(set(left.get("fields", {})) | set(right.get("fields", {})))
        for field in fields:
            lo = left.get("fields", {}).get(field)
            hi = right.get("fields", {}).get(field)
            if lo != hi:
                lines.append(f"  {field}: {lo} -> {hi}")
    dest.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--artifacts", type=Path, required=True, help="download-artifact directory")
    parser.add_argument("--stage", type=Path, required=True, help="merged package root")
    args = parser.parse_args()

    layouts = {}
    include_src = None
    targets_dir = None

    for rid in REQUIRED:
        root = args.artifacts / f"native-{rid}"
        layout_path = root / "layout" / f"{rid}.json"
        if not layout_path.is_file():
            print(f"missing layout report: {layout_path}", file=sys.stderr)
            return 1
        layouts[rid] = load_layout(layout_path)
        native = root / "native" / rid
        if not native.is_dir() or not any(native.iterdir()):
            print(f"missing static library under {native}", file=sys.stderr)
            return 1
        if include_src is None:
            include_src = root / "include"
            targets_dir = root / "buildTransitive"

    reference_text = types_blob(layouts[REFERENCE])
    for rid in DESKTOP:
        if rid == REFERENCE:
            continue
        other = types_blob(layouts[rid])
        if other != reference_text:
            print(f"desktop layout mismatch: {REFERENCE} != {rid}", file=sys.stderr)
            print(f"--- {REFERENCE}")
            print(reference_text)
            print(f"--- {rid}")
            print(other)
            return 1
        # long / wchar_t may differ (LLP64 vs LP64) as long as no probed struct uses them.
        print(f"{rid} matches {REFERENCE}")

    required_targets = (
        "LiteboxNZ.Brutal.ImGui.targets",
        "LiteboxNZ.Brutal.ImGui.Ahwoo.targets",
    )
    if include_src is None or targets_dir is None or any(
        not (targets_dir / name).is_file() for name in required_targets
    ):
        print("missing include tree or buildTransitive targets", file=sys.stderr)
        return 1

    stage = args.stage
    if stage.exists():
        shutil.rmtree(stage)
    (stage / "native").mkdir(parents=True)
    (stage / "layout").mkdir(parents=True)
    shutil.copytree(include_src, stage / "include")
    staged_targets = stage / "buildTransitive"
    staged_targets.mkdir()
    for name in required_targets:
        shutil.copy2(targets_dir / name, staged_targets / name)

    for rid in REQUIRED:
        src = args.artifacts / f"native-{rid}" / "native" / rid
        shutil.copytree(src, stage / "native" / rid)
        shutil.copy2(
            args.artifacts / f"native-{rid}" / "layout" / f"{rid}.json",
            stage / "layout" / f"{rid}.json",
        )

    write_delta(layouts[REFERENCE], layouts["browser-wasm"], stage / "layout" / "wasm-delta.txt")
    print(f"staged {stage}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
