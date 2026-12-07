#!/usr/bin/env python3
"""Validate the embedded Jellyfin plugin configuration page, JavaScript and icon."""
from __future__ import annotations

import re
import subprocess
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path

PAGE = Path("src/Jellyfin.Plugin.ElArcaWrapped/Configuration/configPage.html")
ICON = Path("src/Jellyfin.Plugin.ElArcaWrapped/image.svg")
REQUIRED_IDS = (
    "JellystatBaseUrl",
    "JellystatApiKey",
    "TestJellystatConnection",
    "ServerLogoPreview",
    "ReportUser",
    "ReloadUsers",
    "ReportYear",
    "ReportPreview",
    "ReportDownload",
)

html = PAGE.read_text(encoding="utf-8")
for element_id in REQUIRED_IDS:
    if f'id="{element_id}"' not in html:
        raise SystemExit(f"Configuration page is missing required control: {element_id}")

if 'data-require="emby-input,emby-button,emby-select"' not in html:
    raise SystemExit("Configuration page must declare emby-select as a required component.")

if "Versión de validación 0.3.2.1" not in html:
    raise SystemExit("Configuration page does not identify the 0.3.2.1 validation build.")

scripts = re.findall(r"<script\b[^>]*>(.*?)</script>", html, flags=re.IGNORECASE | re.DOTALL)
if len(scripts) != 1:
    raise SystemExit(f"Expected one inline configuration script, found {len(scripts)}.")

with tempfile.NamedTemporaryFile("w", suffix=".js", encoding="utf-8") as script:
    script.write(scripts[0])
    script.flush()
    subprocess.run(["node", "--check", script.name], check=True)

root = ET.parse(ICON).getroot()
if root.tag.split("}")[-1] != "svg" or root.attrib.get("viewBox") != "0 0 512 512":
    raise SystemExit("The Jellyfin catalogue icon must be a square 512x512 SVG.")
if any(node.tag.split("}")[-1] == "text" for node in root.iter()):
    raise SystemExit("The Jellyfin catalogue icon must be symbol-only, without a clipped wordmark.")

print("Jellyfin configuration page, JavaScript and catalogue icon validated.")
