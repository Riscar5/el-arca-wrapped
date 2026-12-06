#!/usr/bin/env python3
"""Add a validated El Arca Wrapped release to a Jellyfin plugin manifest."""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from datetime import datetime, timezone
from pathlib import Path
from urllib.parse import quote

import yaml


def version_key(value: str) -> tuple[int, ...]:
    if not re.fullmatch(r"\\d+(?:\\.\\d+)*", value):
        raise ValueError(f"Unsupported numeric plugin version: {value!r}")
    return tuple(int(part) for part in value.split("."))


def load_manifest(path: Path) -> list[dict]:
    if not path.exists():
        return []
    raw = json.loads(path.read_text(encoding="utf-8"))
    if isinstance(raw, dict):
        # Discard the original empty placeholder manifest used during project setup.
        if raw.get("guid") in (None, "", "00000000-0000-0000-0000-000000000000"):
            return []
        raw = [raw]
    if not isinstance(raw, list) or any(not isinstance(item, dict) for item in raw):
        raise ValueError("Jellyfin manifest must be a JSON array of plugin entries.")
    return raw


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--manifest", type=Path, required=True)
    parser.add_argument("--build-yaml", type=Path, required=True)
    parser.add_argument("--project-dir", required=True)
    parser.add_argument("--package", type=Path, required=True)
    parser.add_argument("--repository", required=True, help="GitHub owner/repository")
    parser.add_argument("--release-tag", required=True)
    args = parser.parse_args()

    if not args.package.is_file() or args.package.stat().st_size == 0:
        raise SystemExit(f"Package does not exist or is empty: {args.package}")

    metadata = yaml.safe_load(args.build_yaml.read_text(encoding="utf-8"))
    if not isinstance(metadata, dict):
        raise SystemExit("Plugin build.yaml must contain a YAML object.")

    required = ("guid", "name", "version", "targetAbi", "owner", "category")
    missing = [key for key in required if not metadata.get(key)]
    if missing:
        raise SystemExit("Missing required build.yaml fields: " + ", ".join(missing))

    version = str(metadata["version"])
    version_key(version)
    expected_tag = f"v{version}"
    if args.release_tag != expected_tag:
        raise SystemExit(f"Release tag must be {expected_tag}, not {args.release_tag}.")

    checksum = hashlib.md5(args.package.read_bytes()).hexdigest()
    asset_name = quote(args.package.name)
    tag = quote(args.release_tag, safe="")
    source_url = (
        f"https://github.com/{args.repository}/releases/download/{tag}/{asset_name}"
    )

    image_name = str(metadata.get("image") or "").strip()
    if image_name.startswith(("https://", "http://")):
        image_url = image_name
    elif image_name:
        image_url = (
            "https://raw.githubusercontent.com/"
            f"{args.repository}/main/{args.project_dir.strip('/')}/{image_name.lstrip('/')}"
        )
    else:
        image_url = ""

    manifest = load_manifest(args.manifest)
    guid = str(metadata["guid"]).lower()
    entry = next((item for item in manifest if str(item.get("guid", "")).lower() == guid), None)

    if entry is None:
        entry = {"guid": guid, "versions": []}
        manifest.append(entry)

    entry.update(
        {
            "guid": guid,
            "name": str(metadata["name"]),
            "description": str(metadata.get("description") or ""),
            "overview": str(metadata.get("overview") or ""),
            "owner": str(metadata["owner"]),
            "category": str(metadata["category"]),
            "imageUrl": image_url,
        }
    )

    versions = entry.get("versions") or []
    if not isinstance(versions, list):
        raise SystemExit("The plugin entry's versions field must be an array.")

    release = {
        "version": version,
        "changelog": str(metadata.get("changelog") or ""),
        "targetAbi": str(metadata["targetAbi"]),
        "sourceUrl": source_url,
        "checksum": checksum,
        "timestamp": datetime.now(timezone.utc).replace(microsecond=0).isoformat().replace("+00:00", "Z"),
    }

    versions = [
        item for item in versions
        if not (isinstance(item, dict) and str(item.get("version")) == version)
    ]
    versions.append(release)
    versions.sort(key=lambda item: version_key(str(item["version"])), reverse=True)
    entry["versions"] = versions

    args.manifest.parent.mkdir(parents=True, exist_ok=True)
    args.manifest.write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2) + "\\n",
        encoding="utf-8",
    )

    # Re-open the file to ensure it is valid JSON before the workflow commits it.
    json.loads(args.manifest.read_text(encoding="utf-8"))
    print(f"Updated manifest for {metadata['name']} {version}")
    print(f"Package MD5: {checksum}")
    print(f"Release asset: {source_url}")


if __name__ == "__main__":
    main()
