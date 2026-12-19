using System.Reflection;
  using Xunit;

namespace Jellyfin.Plugin.ElArcaWrapped.Tests;

public sealed class PluginConfigurationPageTests
{
    private const string ResourceName =
        "Jellyfin.Plugin.ElArcaWrapped.Configuration.configPage.html";

    [Fact]
    public void EmbedsAllConfigurationAndReportControls()
    {
        var assembly = Assembly.Load(new AssemblyName("Jellyfin.Plugin.ElArcaWrapped"));
        using var stream = assembly.GetManifestResourceStream(ResourceName);
        Assert.NotNull(stream);

        using var reader = new StreamReader(stream!);
        var html = reader.ReadToEnd();

        Assert.Contains("data-require=\"emby-input,emby-button,emby-select\"", html);
        Assert.Contains("id=\"JellystatBaseUrl\"", html);
        Assert.Contains("id=\"JellystatApiKey\"", html);
        Assert.Contains("id=\"TestJellystatConnection\"", html);
        Assert.Contains("id=\"ServerLogoPreview\"", html);
        Assert.Contains("id=\"ReportUser\"", html);
        Assert.Contains("id=\"ReloadUsers\"", html);
        Assert.Contains("Versión de validación 0.5.0.13", html);
        Assert.Contains("id=\"ReportYear\"", html);
        Assert.Contains("id=\"ReportPreset\"", html);
        Assert.Contains("value=\"aura\"", html);
        Assert.Contains("value=\"neon\"", html);
        Assert.Contains("value=\"constellation\"", html);
        Assert.Contains("value=\"hyperloop\"", html);
        Assert.Contains("byId('ReportPreset').value = normalizePresetValue(config.DefaultPreset);", html);
        Assert.Contains("preset: normalizePresetValue(byId('ReportPreset').value)", html);
        Assert.Contains("config.DefaultPreset = normalizePresetValue(byId('ReportPreset').value);", html);
        Assert.Contains("id=\"ReportPreview\"", html);
        Assert.Contains("id=\"ReportDownload\"", html);
        Assert.Contains("function safeFilenamePart(value)", html);
        Assert.Contains("ElArcaWrapped_", html);
        Assert.Contains("safeFilenamePart(userName)", html);
        Assert.Contains("displayName: displayName", html);
        Assert.Contains("selectedUser.textContent", html);
        Assert.Contains("loadWrappedUsers", html);
        Assert.Contains("pageshow", html);
    }
}
