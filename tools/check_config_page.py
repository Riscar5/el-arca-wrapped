#!/usr/bin/env python3
"""Validate the embedded Jellyfin plugin configuration page and its JavaScript."""
from __future__ import annotations

import re
import subprocess
import tempfile
from pathlib import Path

PAGE = Path("src/Jellyfin.Plugin.ElArcaWrapped/Configuration/configPage.html")
REQUIRED_IDS = (
    "JellystatBaseUrl",
    "JellystatApiKey",
    "TestJellystatConnection",
    "ServerLogoPreview",
    "ReportUser",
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

scripts = re.findall(r"<script\b[^>]*>(.*?)</script>", html, flags=re.IGNORECASE | re.DOTALL)
if len(scripts) != 1:
    raise SystemExit(f"Expected one inline configuration script, found {len(scripts)}.")

with tempfile.NamedTemporaryFile("w", suffix=".js", encoding="utf-8") as script:
    script.write(scripts[0])
    script.flush()
    subprocess.run(["node", "--check", script.name], check=True)

print("Jellyfin configuration page controls and JavaScript syntax validated.")
