#!/usr/bin/env python3
"""Integration test for the JPRM icon metadata and PNG asset post-processor."""
from __future__ import annotations

import json
import tempfile
import zipfile
from pathlib import Path

from patch_plugin_image import patch_archive


def main() -> None:
    with tempfile.TemporaryDirectory() as temporary:
        root = Path(temporary)
        archive = root / "plugin.zip"
        image_asset = root / "image.png"
        image_asset.write_bytes(b"final-png-test-asset")

        with zipfile.ZipFile(archive, "w", compression=zipfile.ZIP_DEFLATED) as package:
            package.writestr(
                "meta.json",
                json.dumps({"name": "El Arca Wrapped", "image": "image.svg"}),
            )
            package.writestr("image.svg", '<svg><image href="image.png"/></svg>')
            package.writestr("plugin.dll", b"test-dll")

        patch_archive(archive, image_asset)

        with zipfile.ZipFile(archive, "r") as package:
            metadata = json.loads(package.read("meta.json"))
            assert metadata["image"] == "image.svg"
            assert metadata["imagePath"] == "image.svg"
            assert package.read("image.svg") == b'<svg><image href="image.png"/></svg>'
            assert package.read("image.png") == b"final-png-test-asset"
            assert package.read("plugin.dll") == b"test-dll"

    print("Plugin imagePath and PNG asset integration test passed.")


if __name__ == "__main__":
    main()
