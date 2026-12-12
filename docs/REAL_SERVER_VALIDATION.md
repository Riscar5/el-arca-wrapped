# El Arca Wrapped — Jellystat integration validation

This checklist is for the first live test of the **development** integration branch. It is designed to be reversible and read-only with respect to Jellystat, PostgreSQL, Jellyfin history, media files and library metadata.

## Target environment already identified

- Jellyfin Server: **12.4**
- Container image reference: jellyfin/jellyfin:latest
- Recorded running image ID prefix: `995797bf8759` (only this 12-character prefix was retained; do not treat it as a complete SHA-256 digest).
- Target platform: Synology DS224+ / Linux x64
- Keep the exact existing Jellyfin image. Do not pull latest, upgrade Jellyfin, recreate the production container or change media/library configuration as part of this test.
- The administrator has already been creating a backup of the Jellyfin configuration directory. Verify that archive is complete before installing any test build.

## Before installation

- [ ] Verify CI succeeded for the exact feature-branch commit being tested.
- [ ] Keep the existing Jellyfin container image and configuration backup unchanged.
- [ ] Install only the explicitly marked validation package; do not install a stable/public release.
- [ ] Confirm the plugin loads and its settings page opens.
- [ ] Confirm the existing Jellyfin user selector populates.
- [ ] Confirm normal non-admin users cannot call the plugin preview/export/test endpoints.

## Configure Jellystat

- [ ] In Jellystat, create a dedicated API key from its API Keys settings.
- [ ] Copy the key directly into the plugin settings; do not paste it into chat, screenshots or logs.
- [ ] Enter a Jellystat URL that is reachable **from inside the Jellyfin container**. Use the NAS LAN address and Jellystat's published port if container DNS/network routing does not resolve the service name.
- [ ] Click **Probar conexión**. Expected result: a successful response and the count of libraries returned by GET /api/getLibraries.
- [ ] Save the configuration only after the connection test succeeds.
- [ ] Do not change Jellystat's PostgreSQL settings or database. The plugin does not connect to PostgreSQL directly.

## Report verification

1. [ ] Select one Jellyfin user whose playback history is visible in Jellystat.
2. [ ] Select a year with known activity and generate the preview.
3. [ ] Compare the report's film/episode counts and watched minutes with the corresponding Jellystat history rows. Jellystat's activity timestamp represents the recorded activity end/flush time; watched minutes are subtracted to derive the approximate start.
4. [ ] Check a film row: NowPlayingItemId should resolve to a Jellyfin Movie.
5. [ ] Check an episode row: EpisodeId should resolve to the actual Jellyfin Episode; NowPlayingItemId may refer to the parent series.
6. [ ] Check at least one repeated play, a user with no activity, and a session close to New Year's Day.
7. [ ] Confirm selecting another user changes the report and does not leak rows from the first user.
8. [ ] Confirm non-movie/non-episode activity is excluded.
9. [ ] Confirm removed/missing library items are mentioned in the report coverage note rather than silently misclassified.
10. [ ] Confirm estimated completion is visibly labelled as an estimate; do not treat it as an exact Jellystat field.
11. [ ] Export the HTML and open it on a phone with network disconnected. Check layout, text and embedded poster artwork.

## Safety and rollback

- [ ] No new plugin database file should be created. The build must not contain SQLite assemblies/native SQLite runtime.
- [ ] No writes should be made to Jellystat's PostgreSQL data or Jellyfin's history/library.
- [ ] The API key must not appear in the report, URL query string or application logs. It should only be sent in the X-API-Token header.
- [ ] If the plugin fails to load or affects Jellyfin stability, remove its plugin folder and restore the known-good Jellyfin config backup if needed.
- [ ] Do not delete any old playback-sessions.db files automatically. They may be retained until the administrator decides they are no longer needed.
- [ ] Do not merge to develop/main or publish as stable until all checks pass.

## Record test results

Record the plugin commit, Jellyfin version/image ID, Jellystat version, URL form used (without the API key), selected year/user label, known source row counts, Wrapped totals, skipped library items, test result and any sanitized error messages. Never record the API key itself.