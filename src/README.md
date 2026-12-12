# Source code

The C# plugin source targets Jellyfin 12.4 / .NET 10.

Current integration on feature/jellystat-history-source:

- Jellystat HTTP API client for read-only playback history
- Jellyfin library lookup for canonical media metadata and artwork
- Per-user/year statistics and report calculations
- Admin-only configuration, connection test, preview and HTML export
- Responsive standalone HTML renderer

El Arca Wrapped does not own a database, connect directly to PostgreSQL, or capture Jellyfin playback events.