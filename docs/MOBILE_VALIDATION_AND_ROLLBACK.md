# El Arca Wrapped — installation, mobile use and rollback

This document applies to published stable releases. Validation artifacts are temporary and must not be confused with official releases.

## Install or update

1. In Jellyfin, open **Dashboard → Plugins → Repositories**.
2. Add the El Arca Wrapped repository if it is not already present:
   https://raw.githubusercontent.com/Riscar5/el-arca-wrapped/main/manifest.json
3. Open **Dashboard → Plugins → Catalog** and refresh the catalog if needed.
4. Install or update El Arca Wrapped, then restart Jellyfin when prompted.
5. Confirm the plugin loads and the existing Jellystat settings are still present.

Before a major update, back up Jellyfin's persistent configuration/data directory. Do not install a second copy of this plugin in the same Jellyfin instance.

## Open and share the report on mobile

- Generate and export the standalone HTML from the plugin configuration page.
- Open the downloaded HTML in a browser that supports local HTML files. Browser behavior varies; when the Jellyfin mobile app closes its preview or does not offer a download action, use the device browser or a desktop browser to retrieve/open the file.
- The exported report embeds its required styles, scripts, fonts and available artwork. Once downloaded, it should not need a connection to Jellyfin or Jellystat to display.
- Treat the HTML as personal information: it contains an individual's viewing history and should only be shared with people the user chooses.

## Rollback

If Jellyfin becomes unstable, the plugin page fails, or errors appear that affect the server:

1. Stop testing and note the relevant sanitized logs.
2. If Jellyfin remains responsive, remove **El Arca Wrapped only** using Jellyfin's plugin management page and restart.
3. If Jellyfin cannot start or the plugin cannot be removed normally, stop the Jellyfin container. Restore the backed-up persistent configuration/data directory, or remove only the exact plugin folder if it is identifiable and the backup is available. Do not delete the entire Jellyfin data directory.
4. Start the container using the same image/tag and settings recorded before the update.
5. Confirm Jellyfin and existing libraries/plugins are back to their pre-update state.

Removing the plugin does not automatically justify deleting unrelated files left by earlier development versions. Inspect any old development data separately before cleanup.
