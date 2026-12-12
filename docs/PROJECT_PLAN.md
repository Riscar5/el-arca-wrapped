# El Arca Wrapped — project plan

## Product goal

Create an individual, story-driven annual viewing recap for each Jellyfin user. An administrator selects a user and year, previews the result, and exports a standalone HTML file suitable for offline viewing or sharing.

## Agreed data architecture

- Jellystat is the source of playback history, accessed through its HTTP API.
- Jellyfin is the source of users and current library metadata/artwork.
- El Arca Wrapped owns **no database**: no SQLite, no direct PostgreSQL connection, no database migrations and no playback-event capture.
- All requests to Jellystat are read-only and use X-API-Token.
- The plugin must never write to either Jellystat or Jellyfin databases.
- Historical reports are limited by Jellystat's retained/synchronized history and the current Jellyfin library.

## Implemented on feature/jellystat-history-source

- Configuration fields for Jellystat base URL and API key.
- API connection test against GET /api/getLibraries.
- Jellystat API client using X-API-Token, with user-scoped POST /api/getUserHistory, year-range filters, pagination, a bounded page limit and clear HTTP error messages.
- Normalization of Jellystat history rows into the statistics model. Episode rows use Jellystat's EpisodeId rather than the series-level NowPlayingItemId.
- In-process Jellyfin library resolution for movie/episode type, runtime, genres, year and artwork.
- A conservative report completion estimate (at least 90% of the current Jellyfin runtime), clearly identified as an estimate rather than a source fact.
- Admin-only preview and HTML export, user isolation guard, coverage notice for unresolvable library items.
- Removal of the plugin's SQLite session store, playback event consumers, fallback event session resolver, playback-time estimator and SQLite packaging dependencies.
- Existing responsive standalone HTML renderer and artwork embedder retained.

## Version 0.3.0 — statistics engine

- Adds a complete UTC daily calendar (365/366 days), with one activity bucket per day.
- Separates movie and episode records, unique movies/episodes/series, watched minutes and time shares.
- Adds the peak month, the busiest activity day, and the day with the most minutes.
- Keeps the longest individual activity record separate from the longest aggregate viewing day.
- Ranks movies by Jellyfin item ID and series by series item ID when available; falls back to the series name when Jellystat metadata has no series ID.
- Adds a rule-based, explicitly indicative viewing profile. It is not a personality assessment and requires at least five activity records.
- Genre totals can overlap because one item may have multiple genres; they must not be presented as shares that sum to 100%.
- Keeps all calendar, month, weekday and hour grouping in UTC in this version. Local-time conversion remains a later improvement.

The profile rules are deterministic: fewer than five records means insufficient data; repeated-item records at or above 35% with at least three repeats means Repetidor; episode minutes at or above 65% with at least eight episode records means Seriéfilo; movie minutes at or above 65% with at least three movie records means Cinéfilo; otherwise five or more genres with at least 80% unique-item ratio means Explorador; a minimum 30% share for both formats means Equilibrado; remaining profiles are A tu ritmo. These labels describe only the selected year's recorded activity.

## Source/API assumptions to validate

1. Jellystat's /api/getUserHistory returns a pages count and results array and accepts the ActivityDateInserted date-range filter.
2. The Jellystat row uses PlaybackDuration in seconds and ActivityDateInserted as its activity timestamp. The report treats each returned row as one activity record and estimates its start by subtracting PlaybackDuration; hour/day groupings depend on the accuracy of those source fields.
3. Movies use NowPlayingItemId; episode rows use EpisodeId for the actual episode and NowPlayingItemId for its series.
4. Jellystat's UserId format may be GUID with or without hyphens; the adapter tries the standard form and retries the compact form only when the first query returns no rows.
5. Jellyfin's current library may no longer contain items that were played historically. Episode rows can still be classified from Jellystat's EpisodeId and retained with reduced metadata; unknown items and movies that cannot be classified are excluded and surfaced in the coverage note.

The assumptions above are confirmed against the Jellystat public source/API implementation, but still require a test against the user's installed Jellystat version.

## Testing plan

- Unit tests for API-key header, JSON response parsing, page traversal and request filters.
- Build and run all existing statistics/report-renderer tests.
- Run the live-server checklist in REAL_SERVER_VALIDATION.md.
- Specifically compare a user's Jellystat page history against the Wrapped preview for one selected year; check one film, one episode, repeated playback and a year-boundary session.
- Open the exported HTML offline on a phone and verify artwork, mobile layout and text.

## Known limitations

- No reliable completion flag is exposed by Jellystat for every activity row; completion is estimated at 90% of the current Jellyfin runtime.
- Activity start time is derived by subtracting Jellystat's recorded duration from its activity timestamp. Counts represent the activity rows returned by Jellystat; the plugin does not merge or invent sessions. Hour/day groupings depend on the accuracy of the source timestamp and duration.
- Calendar buckets use UTC; local timezone support is a later improvement.
- Library metadata comes from the current Jellyfin library. Historical episodes can still be counted when Jellystat retains EpisodeId, but removed items may lack current title, runtime, genres and artwork. Unclassifiable items are omitted.
- Maximum history page count is bounded to prevent an unexpectedly large response from exhausting Jellyfin resources.
- CI is not a substitute for testing against the live Jellystat/Jellyfin containers.
- This is a development branch, not a stable release. Do not install it until CI passes and the admin chooses to run the reversible test.

## Version 0.4.0 — visual redesign and selectable themes

- Keep one report template and one statistics/data pipeline; visual presets must only change presentation.
- Provide four CSS-only visual presets: Hollywood, Neon, Editorial and Retro Cinema.
- Let the administrator select the preset used by each generated HTML report, regardless of report year.
- Save a single global default preset in Jellyfin plugin configuration. Do not store preset assignments by year and do not create per-year preset records.
- Embed the selected CSS in the standalone HTML so the exported report works offline and does not depend on external fonts, stylesheets or services.
- Respect reduced-motion preferences and keep decorative transitions lightweight.
- Preserve the Jellystat history source, Jellyfin metadata/artwork, existing report metrics and the no-plugin-owned-database architecture.

## Later improvements (after 0.4.0 validation)

- Add configurable local timezone support (prefer the Jellyfin host timezone only if it can be resolved reliably).
- Consider multi-year comparisons in a later version only when Jellystat history coverage is sufficient and comparable.

- Validate time-range filtering and user ID representation against the installed Jellystat version.
- Consider a local timezone setting based on Jellyfin/server timezone.
- Improve visual storytelling and mobile layout based on actual preview.
- Prepare the public plugin manifest and installation/update instructions only after live validation.