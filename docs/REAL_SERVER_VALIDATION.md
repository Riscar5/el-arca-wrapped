# El Arca Wrapped — live-server verification and rollback

This checklist applies to stable updates and future validation builds. It is deliberately reversible and read-only with respect to Jellystat, PostgreSQL, Jellyfin history, media files and library metadata.

## Target environment

- Jellyfin Server: **12.4**
- Target platform: Synology DS224+ / Linux x64
- Jellystat: existing installation accessible from the Jellyfin container
- Keep the existing Jellyfin image, container settings and media/library configuration unchanged during plugin validation.
- Back up the Jellyfin persistent configuration/data directory before a major plugin update.

## Before updating

- [ ] Verify the exact plugin version and successful CI run.
- [ ] Keep the known-good plugin ZIP and the current Jellyfin configuration backup.
- [ ] Use the official Jellyfin plugin repository for stable releases; use Actions artifacts only for explicitly identified validation builds.
- [ ] Do not install two copies of El Arca Wrapped in the same Jellyfin instance; they share one plugin identity.
- [ ] Confirm the plugin loads and its settings page opens after restart.

## Jellystat connection and report integrity

- [ ] Confirm the existing Jellystat base URL is reachable from inside the Jellyfin container.
- [ ] Run **Probar conexión**. Expected result: a successful response and the count of libraries returned by GET /api/getLibraries.
- [ ] Select one Jellyfin user whose playback history is visible in Jellystat.
- [ ] Select a year with known activity and generate the preview.
- [ ] Compare film/episode counts and watched minutes with the corresponding Jellystat history rows.
- [ ] Check a film row: NowPlayingItemId should resolve to a Jellyfin Movie.
- [ ] Check an episode row: EpisodeId should resolve to the actual Jellyfin Episode; NowPlayingItemId may refer to the parent series.
- [ ] Check a repeated play, a user with no activity, and a session close to New Year's Day.
- [ ] Confirm selecting another user changes the report and does not leak rows from the first user.
- [ ] Confirm non-movie/non-episode activity is excluded.
- [ ] Confirm missing library items are not silently misclassified.
- [ ] Treat estimated completion and estimated start time as estimates, not exact Jellystat fields.

## Version 0.4.0 visual verification

- [ ] Confirm the global default preset is saved and applied to new reports.
- [ ] Select a different preset for one report and confirm the global default remains unchanged.
- [ ] Confirm the selected preset is independent of the report year.
- [ ] Preview Neon, Aura, Constellation and Hyperloop.
- [ ] Check the hero animations and the interactive mouse/touch elements.
- [ ] Confirm the report remains readable when animations are inactive or the device/browser has limited graphics performance.
- [ ] Export the HTML and open it offline on a desktop browser and a phone; check layout, fonts, text and embedded poster artwork.

## Safety and rollback

- [ ] No new plugin database file should be created. The plugin must not ship SQLite assemblies/native SQLite runtime.
- [ ] No writes should be made to Jellystat's PostgreSQL data or Jellyfin's history/library.
- [ ] The API key must not appear in the report, URL query string or application logs. It should only be sent in the X-API-Token header.
- [ ] If the plugin fails to load or affects Jellyfin stability, remove El Arca Wrapped using Jellyfin's plugin management page and restart.
- [ ] If Jellyfin cannot start or the plugin cannot be removed normally, stop the container and restore the backed-up persistent configuration/data directory. Do not delete the entire Jellyfin data directory.
- [ ] Restart with the same Jellyfin image/tag and settings recorded before the test.
- [ ] Do not delete old development files automatically; inspect them and decide separately whether they are still needed.

## Record test results

Record the plugin version/commit, Jellyfin version/image ID, Jellystat version, URL form used (without the API key), selected year/user label, source row counts, Wrapped totals, missing library items, theme/browser/device tested, result and sanitized error messages. Never record the API key itself.
