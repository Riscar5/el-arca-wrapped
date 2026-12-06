#!/usr/bin/env python3
"""Add the local imagePath Jellyfin expects to each JPRM-built plugin archive."""
from __future__ import annotations

import json
import sys
import tempfile
import zipfile
from pathlib import Path

ICON_NAME = "image.svg"


def patch_archive(archive: Path) -> None:
    temporary: Path | None = None
    with zipfile.ZipFile(archive, "r") as source:
        names = set(source.namelist())
        if "meta.json" not in names:
            raise RuntimeError(f"{archive.name}: missing meta.json")
        if ICON_NAME not in names:
            raise RuntimeError(f"{archive.name}: missing bundled {ICON_NAME}")

        metadata = json.loads(source.read("meta.json"))
        if metadata.get("image") != ICON_NAME:
            raise RuntimeError(f"{archive.name}: JPRM metadata does not reference {ICON_NAME}")
        metadata["imagePath"] = ICON_NAME
        replacement = (json.dumps(metadata, ensure_ascii=False, indent=4, sort_keys=True) + "\n").encode("utf-8")

        with tempfile.NamedTemporaryFile(prefix=archive.stem, suffix=".zip", dir=archive.parent, delete=False) as handle:
            temporary = Path(handle.name)

        try:
            with zipfile.ZipFile(temporary, "w", compression=zipfile.ZIP_DEFLATED) as destination:
                for info in source.infolist():
                    content = replacement if info.filename == "meta.json" else source.read(info.filename)
                    destination.writestr(info, content)
            temporary.replace(archive)
        finally:
            if temporary is not None and temporary.exists():
                temporary.unlink()


def main() -> int:
    if len(sys.argv) != 2:
        print("Usage: patch_plugin_image.py <artifacts-directory>", file=sys.stderr)
        return 2
    directory = Path(sys.argv[1])
    archives = sorted(directory.glob("*.zip"))
    if not archives:
        print(f"No plugin ZIP archives found in {directory}", file=sys.stderr)
        return 1
    for archive in archives:
        patch_archive(archive)
        print(f"Added imagePath={ICON_NAME} to {archive.name}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
