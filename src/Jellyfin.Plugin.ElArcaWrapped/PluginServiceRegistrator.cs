using Jellyfin.Plugin.ElArcaWrapped.Export;
using Jellyfin.Plugin.ElArcaWrapped.Services;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.ElArcaWrapped;

/// <summary>Registers the Jellystat API reader and report rendering services.</summary>
public sealed class PluginServiceRegistrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        serviceCollection.AddSingleton<HttpClient>(_ => new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        });
        serviceCollection.AddSingleton<JellystatClient>();
        serviceCollection.AddSingleton<JellystatPlaybackHistoryService>();
        serviceCollection.AddSingleton<StandaloneHtmlRenderer>();
        serviceCollection.AddSingleton<ArtworkEmbedder>();
    }
}