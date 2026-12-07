#!/usr/bin/env python3
"""Integration test for the JPRM meta.json imagePath post-processor."""
from __future__ import annotations

import json
import tempfile
import zipfile
from pathlib import Path

from patch_plugin_image import patch_archive


def main() -> None:
    with tempfile.TemporaryDirectory() as temporary:
        archive = Path(temporary) / "plugin.zip"
        with zipfile.ZipFile(archive, "w", compression=zipfile.ZIP_DEFLATED) as package:
            package.writestr(
                "meta.json",
                json.dumps({"name": "El Arca Wrapped", "image": "image.svg"}),
            )
            package.writestr("image.svg", "<svg></svg>")
            package.writestr("plugin.dll", b"test-dll")

        patch_archive(archive)

        with zipfile.ZipFile(archive, "r") as package:
            metadata = json.loads(package.read("meta.json"))
            assert metadata["image"] == "image.svg"
            assert metadata["imagePath"] == "image.svg"
            assert package.read("image.svg") == b"<svg></svg>"
            assert package.read("plugin.dll") == b"test-dll"

    print("Plugin imagePath patcher integration test passed.")


if __name__ == "__main__":
    main()
