# El Arca Wrapped — first real-server validation checklist

This checklist is for the first installation on the target Jellyfin server. It is intentionally a reversible, small-scale test. Do not enable tracking until the plugin has been installed and the administrator has reviewed the configuration page.

## Before installation

- [x] Confirmed target server: Jellyfin **12.4**.
- [x] Confirmed current container image reference: `jellyfin/jellyfin:latest`.
- [ ] Before installation, capture the running container's exact image ID/digest as well as the `latest` tag. The tag is mutable, so rollback must use the exact currently running image, not whatever `latest` points to later.
- [ ] Back up the Jellyfin configuration/data directory and note the current container image ID/digest.
- [ ] Keep the existing media library and metadata unchanged.
- [ ] Install only a build explicitly marked for this validation; do not replace the production image or update Jellyfin as part of the test.
- [ ] Confirm the plugin's tracking setting is **disabled** after installation.
- [ ] Verify that the configuration page loads, user list populates, and Preview/Export endpoints are available to an administrator.
- [ ] Confirm non-administrator accounts cannot access plugin endpoints.

## Minimal capture test

Choose a test user and one short film or episode. Keep the test playback device/client consistent.

1. [ ] Enable tracking; record the exact UTC time.
2. [ ] Start playback and let it run for approximately 2 minutes without seeking.
3. [ ] Pause for about 30 seconds; resume and play another minute.
4. [ ] Seek forward once by a noticeable amount, then play another minute.
5. [ ] Stop playback normally. Note the stop time and approximate media position.
6. [ ] Disable tracking after the test to prevent accidental capture during review.
7. [ ] Preview the selected test user's report for the current year.
8. [ ] Confirm there is one session for the test item, not multiple duplicate rows; watched time should be a reasonable approximation of active playback and should not include the pause or seek jump.
9. [ ] Export HTML and open it on a phone with network disconnected. Check layout, rankings, images, and text.

## Data-isolation and resilience checks

- [ ] Select a second user and confirm the first user's test playback is absent.
- [ ] Test an empty user/year: report should render with no-data wording and no fabricated statistics.
- [ ] Confirm missing artwork is handled as a text placeholder without export failure.
- [ ] Check the server log for plugin exceptions after start, progress, pause/resume, seek, and stop.
- [ ] Verify exported HTML is standalone: it should not request authenticated Jellyfin image URLs or other external assets.
- [ ] Confirm generated filenames are safe for user names containing punctuation/non-ASCII characters.

## Stop / rollback

- [ ] Disable tracking immediately if capture results look wrong.
- [ ] Remove the plugin and restore the Jellyfin configuration/data backup if the server becomes unstable.
- [ ] Do not publish or install broadly until the capture test, user isolation, and offline HTML test pass.

## Record results

Capture: Jellyfin version, plugin build/commit, client/device used, test item type, test sequence, approximate active watch time, report totals, log errors, and whether the exported HTML worked offline. Use this to decide which behavior needs adjustment before the first public release.


## Target server details confirmed (2026-11-23)

The administrator confirmed Jellyfin 12.4 and Docker image reference `jellyfin/jellyfin:latest`. This matches the plugin's declared 12.4.0.0 target ABI. Because `latest` can move, the exact running image ID/digest must be recorded before any plugin installation or container recreation; do not pull a newer image as part of this test.
## Confirmed image identifier (2026-11-24)

The administrator additionally supplied the running image details: jellyfin/jellyfin:latest, Jellyfin 12.4, image creation date 2026-10-26, size 1.6 GiB, and short image ID 995797bf8759. This is a short identifier, not a full immutable digest. Before installation or container recreation, inspect and record the full image ID/digest from Container Manager; do not pull or update latest as part of validation.

## Current validation package and exact container image (2026-11-24)

- Latest successful workflow run: `45342017861`, commit `bf3cabc4a5891d644d48e2769f021f884164cf34`; 29/29 tests passed and the build reported 0 warnings and 0 errors.
- Latest artifact: `el-arca-wrapped-validation-package`, artifact ID `14897155521`, expiry `2026-12-08T06:39:35Z`.
- Outer ZIP SHA-256: `62644ceec09ca04b1c365c647dd006dedc3f73edc109233fc0d85748f4156495`.
- Inner plugin ZIP SHA-256: `1968902020d55a625bc2d70fe6de29212cdf987a9595fc0d85e383384248b963`.
- The plugin package is Linux x64 and its `meta.json` declares ABI `12.4.0.0`; it is a validation build, not a stable release.
- Full running image ID supplied by the administrator: `sha256:995797bf87597b4247190e0034827f7887b34e75a4f603374591eab4f44172cb`. Keep using this exact image; do not pull, retag, recreate, or update Jellyfin during plugin validation.
