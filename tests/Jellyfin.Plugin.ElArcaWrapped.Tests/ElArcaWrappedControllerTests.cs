using System.Reflection;
using Jellyfin.Plugin.ElArcaWrapped.Api;
using Xunit;

namespace Jellyfin.Plugin.ElArcaWrapped.Tests;

public sealed class ElArcaWrappedControllerTests
{
    [Theory]
    [InlineData("Ana María", 2026, "ElArcaWrapped_Ana-María_2026.html")]
    [InlineData("User/Name", 2025, "ElArcaWrapped_User-Name_2025.html")]
    [InlineData("User / Name", 2024, "ElArcaWrapped_User-Name_2024.html")]
    public void BuildsUserAndYearHtmlFilename(string displayName, int year, string expected)
    {
        var method = typeof(ElArcaWrappedController).GetMethod(
            "BuildExportFilename",
            BindingFlags.NonPublic | BindingFlags.Static);

        Assert.NotNull(method);
        Assert.Equal(expected, method!.Invoke(null, new object[] { displayName, year }));
    }
}
