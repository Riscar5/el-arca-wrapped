# Jellyfin plugin repository and automatic updates

This project exposes a standard Jellyfin plugin repository manifest at:

`https://raw.githubusercontent.com/Riscar5/el-arca-wrapped/main/manifest.json`

Do not add this URL to a production Jellyfin server until the first tested release has been merged into `main` and published. Before then, the manifest deliberately contains no downloadable versions.

## One-time setup in Jellyfin

1. Open **Dashboard → Plugins → Repositories**.
2. Add a repository.
3. Use the name **El Arca Wrapped**.
4. Use the manifest URL above.
5. Save, then open the plugin Catalog.

The repository is public, so no GitHub token is required by Jellyfin.

## Release process for maintainers

1. Complete development and review on a feature branch.
2. Merge the tested release commit into `main`.
3. Ensure `src/Jellyfin.Plugin.ElArcaWrapped/build.yaml` contains the release version, target ABI, changelog and image path.
4. Create and push a tag matching that exact version, for example `v0.3.1.0`.
5. The `Publish Jellyfin plugin` workflow verifies that the tagged commit is already on `main`, restores, builds, runs tests and packages the plugin with JPRM.
6. The workflow creates or updates the GitHub Release, calculates the ZIP's MD5 checksum, adds the release to `manifest.json`, and commits the manifest update to `main`.

Tags that point to unmerged feature-branch commits are rejected. The workflow does not publish feature builds or validation artifacts.

## Updating users' installations

After a release is published and the manifest has been updated:

1. Open **Dashboard → Plugins → Catalog**.
2. Refresh the catalog if necessary.
3. Select El Arca Wrapped and install the available update.
4. Restart Jellyfin when prompted so it loads the new plugin assembly.

The plugin's configuration is stored by Jellyfin and is not included in the release ZIP. Keep a backup of the Jellyfin configuration before major updates.

## Manifest details

Each release entry contains the version, changelog, Jellyfin target ABI, permanent GitHub Release asset URL, MD5 checksum and publication timestamp. Older versions are retained in the manifest so Jellyfin can resolve releases consistently.

The release workflow requires repository Actions to be enabled and the workflow's `GITHUB_TOKEN` to have `contents: write` permission. This repository workflow declares that permission explicitly.
