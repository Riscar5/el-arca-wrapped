# El Arca Wrapped

A Jellyfin plugin that creates an individual, story-driven annual viewing recap for each server user. It can preview the report in Jellyfin and export it as a self-contained HTML file that can be opened offline or shared.

## Data architecture

- **Jellystat is the playback-history source.** The plugin reads a user's history through Jellystat's HTTP API (POST /api/getUserHistory).
- **Jellyfin supplies the library context.** The plugin resolves movie and episode IDs against the current Jellyfin library to obtain media type, runtime, genres, production year and artwork.
- **No plugin-owned database.** The plugin does not create SQLite files, connect directly to PostgreSQL, subscribe to playback events, or write to Jellyfin/Jellystat databases.
- API access is read-only. Jellystat's API key is sent in the X-API-Token HTTP header; it is not embedded in exported reports.
- Reports are user-scoped and admin-only. The selected Jellyfin user is cross-checked against the user ID in each history row.

## Current development build

Version 0.2.0.0 is an experimental integration build for Jellyfin Server 12.4 / .NET 10. It is not a stable release and has not yet been validated against the administrator's live Jellystat/Jellyfin instances.

### Configuration

1. In Jellystat, create a dedicated API key under its API Keys settings.
2. In Jellyfin, open **Dashboard → Plugins → El Arca Wrapped → Settings**.
3. Enter the Jellystat base URL reachable from the Jellyfin container, such as http://NAS:3000/, and the API key.
4. Use **Probar conexión**. The plugin checks the key against Jellystat's read-only /api/getLibraries endpoint.
5. Save the settings, choose a Jellyfin user and year, then preview or export the HTML report.

Do not paste the API key into chat, screenshots, issue reports or public logs. Keep the key private and use a dedicated key for this integration.

### Report calculations and coverage

- The source duration in Jellystat is used to calculate watched time; the activity timestamp is treated as the end/flush time, so the report estimates its start time by subtracting duration.
- Calendar grouping is currently in UTC.
- Jellystat does not provide a definitive completion flag for every historical activity row. “Completed” is therefore shown only as an estimate when a recorded playback reaches at least 90% of the current Jellyfin runtime.
- Music, extras and unsupported item types are excluded. An episode can still be counted when Jellystat supplies its EpisodeId even if that episode has disappeared from the current Jellyfin library; missing title metadata, artwork, genre or runtime is then flagged in the report's coverage note. A movie or unknown item that cannot be resolved/classified is omitted.
- The report counts the activity rows returned by Jellystat; it does not merge or invent sessions. The estimated start time is calculated by subtracting PlaybackDuration from ActivityDateInserted, so hour/day groupings depend on the accuracy of those source fields. The report can only include history that Jellystat has retained and synchronized. It does not infer a full year of activity when coverage is incomplete.
- Standalone HTML embeds bounded-size JPEG artwork where Jellyfin can provide it. Missing artwork falls back to placeholders.

## Compatibility and safety

- Target: Jellyfin 12.4.0 API ABI, .NET 10, Linux x64 package intended for the Synology DS224+.
- The plugin only calls Jellystat read endpoints. No SQL connection string or PostgreSQL credentials are required.
- The plugin does not change library metadata, media files, Jellystat settings, or existing databases.
- Any old playback-sessions.db left by earlier development versions is not read or modified by this version. Remove it manually only after deciding it is no longer needed.

## Build and tests

The GitHub Actions workflow restores, builds, runs automated tests and creates a validation package. It does not perform installation on a Jellyfin server.

## Project status

The active integration work is on feature/jellystat-history-source. Do not merge it into develop/main or publish it as stable until CI and the reversible live-server checklist in docs/REAL_SERVER_VALIDATION.md pass.

## License

License selection and distribution files are still pending.