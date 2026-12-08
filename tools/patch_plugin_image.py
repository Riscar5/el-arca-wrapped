#!/usr/bin/env python3
"""Ensure the plugin ZIP contains its square catalogue icon and source PNG asset."""
from __future__ import annotations

import json
import sys
import tempfile
import zipfile
from pathlib import Path

ICON_NAME = "image.svg"
IMAGE_ASSET_NAME = "image.png"


def patch_archive(archive: Path, image_asset: Path) -> None:
    if not image_asset.is_file() or image_asset.stat().st_size == 0:
        raise RuntimeError(f"Missing or empty plugin image asset: {image_asset}")
    image_bytes = image_asset.read_bytes()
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
                    if info.filename == "meta.json":
                        content = replacement
                    elif info.filename == IMAGE_ASSET_NAME:
                        content = image_bytes
                    else:
                        content = source.read(info.filename)
                    destination.writestr(info, content)
                if IMAGE_ASSET_NAME not in names:
                    destination.writestr(IMAGE_ASSET_NAME, image_bytes)
            temporary.replace(archive)
        finally:
            if temporary is not None and temporary.exists():
                temporary.unlink()


def main() -> int:
    if len(sys.argv) != 3:
        print("Usage: patch_plugin_image.py <artifacts-directory> <plugin-source-directory>", file=sys.stderr)
        return 2
    directory = Path(sys.argv[1])
    image_asset = Path(sys.argv[2]) / IMAGE_ASSET_NAME
    archives = sorted(directory.glob("*.zip"))
    if not archives:
        print(f"No plugin ZIP archives found in {directory}", file=sys.stderr)
        return 1
    for archive in archives:
        patch_archive(archive, image_asset)
        print(f"Added imagePath={ICON_NAME} and bundled {IMAGE_ASSET_NAME} in {archive.name}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
