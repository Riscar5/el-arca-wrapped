using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ElArcaWrapped.Configuration;

/// <summary>Connection settings for the read-only Jellystat history source.</summary>
public sealed class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Base URL of the Jellystat web/API service, for example http://nas:3000/.</summary>
    public string JellystatBaseUrl { get; set; } = string.Empty;

    /// <summary>Jellystat API key. It is sent only in the X-API-Token request header.</summary>
    public string JellystatApiKey { get; set; } = string.Empty;

    /// <summary>Optional server logo, normalized to a PNG data URI and embedded in exported HTML.</summary>
    public string ServerLogoDataUri { get; set; } = string.Empty;

    /// <summary>Globally preferred visual preset used for generated reports; never stored per year.</summary>
    public string DefaultPreset { get; set; } = "hollywood";
}