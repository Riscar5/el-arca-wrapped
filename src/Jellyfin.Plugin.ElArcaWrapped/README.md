# El Arca Wrapped — plugin source

Stable baseline: **0.4.0.0**.

The plugin reads playback history from Jellystat's HTTP API, resolves current users and library metadata through Jellyfin, and renders an individual standalone HTML recap. It does not own a playback database and does not capture playback events.

The four report presets, embedded assets and animation scripts are part of the standalone HTML renderer. See the repository-level README and docs/PROJECT_PLAN.md for configuration, release and development details.
