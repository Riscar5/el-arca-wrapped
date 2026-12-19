using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Export;
using Jellyfin.Plugin.ElArcaWrapped.Services;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;
using MediaBrowser.Common.Api;
using MediaBrowser.Controller.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.ElArcaWrapped.Api;

/// <summary>Admin-only endpoints for previewing and exporting a user's annual recap.</summary>
[ApiController]
[Authorize(Policy = Policies.RequiresElevation)]
[Route("ElArcaWrapped")]
[Produces(MediaTypeNames.Application.Json)]
public sealed class ElArcaWrappedController : ControllerBase
{
    private readonly JellystatClient _jellystatClient;
    private readonly JellystatPlaybackHistoryService _historyService;
    private readonly IUserManager _userManager;
    private readonly StandaloneHtmlRenderer _renderer;
    private readonly ArtworkEmbedder _artworkEmbedder;

    public ElArcaWrappedController(
        JellystatClient jellystatClient,
        JellystatPlaybackHistoryService historyService,
        IUserManager userManager,
        StandaloneHtmlRenderer renderer,
        ArtworkEmbedder artworkEmbedder)
    {
        _jellystatClient = jellystatClient;
        _historyService = historyService;
        _userManager = userManager;
        _renderer = renderer;
        _artworkEmbedder = artworkEmbedder;
    }

    /// <summary>Returns selectable Jellyfin users (admin-only endpoint).</summary>
    [HttpGet("Users")]
    public ActionResult<IReadOnlyList<WrappedUserOption>> GetUsers()
    {
        return _userManager.GetUsers()
            .OrderBy(user => user.Username, StringComparer.OrdinalIgnoreCase)
            .Select(user => new WrappedUserOption(user.Id, user.Username ?? string.Empty))
            .ToArray();
    }

    /// <summary>Tests a Jellystat URL and API key without saving either value.</summary>
    [HttpPost("TestConnection")]
    public async Task<IActionResult> TestConnectionAsync(
        [FromBody, Required] JellystatConnectionTestRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var libraryCount = await _jellystatClient
                .TestConnectionAsync(request.BaseUrl, request.ApiKey, cancellationToken)
                .ConfigureAwait(false);
            return Ok(new JellystatConnectionTestResult(
                true,
                $"Conexión correcta. Jellystat ha devuelto {libraryCount} bibliotecas.",
                libraryCount));
        }
        catch (JellystatApiException exception)
        {
            return StatusCode(502, new JellystatConnectionTestResult(false, exception.Message, 0));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new JellystatConnectionTestResult(false, exception.Message, 0));
        }
    }

    /// <summary>Returns the calculated statistics for the selected user and year.</summary>
    [HttpGet("Preview")]
    public async Task<ActionResult<WrappedReportData>> PreviewAsync(
        [FromQuery, Required] Guid userId,
        [FromQuery, Range(1900, 9998)] int year,
        CancellationToken cancellationToken,
        [FromQuery, StringLength(256)] string? displayName = null)
    {
        try
        {
            var report = await CreateReportAsync(userId, year, displayName, cancellationToken).ConfigureAwait(false);
            if (report is null)
            {
                return NotFound();
            }

            return Ok(report);
        }
        catch (JellystatApiException exception)
        {
            return StatusCode(502, new { message = exception.Message });
        }
    }

    /// <summary>Downloads a self-contained HTML recap for the selected user and year.</summary>
    [HttpGet("Export")]
    [Produces(MediaTypeNames.Text.Html)]
    public async Task<IActionResult> ExportAsync(
        [FromQuery, Required] Guid userId,
        [FromQuery, Range(1900, 9998)] int year,
        CancellationToken cancellationToken,
        [FromQuery] string? preset = null,
        [FromQuery, StringLength(256)] string? displayName = null)
    {
        try
        {
            var report = await CreateReportAsync(userId, year, displayName, cancellationToken).ConfigureAwait(false);
            if (report is null)
            {
                return NotFound();
            }

            report = await _artworkEmbedder.EmbedAsync(report).ConfigureAwait(false);
            var serverLogoDataUri = Plugin.Instance?.Configuration.ServerLogoDataUri ?? string.Empty;
            var selectedPreset = string.IsNullOrWhiteSpace(preset)
                ? Plugin.Instance?.Configuration.DefaultPreset
                : preset;
            var html = _renderer.Render(report, serverLogoDataUri, selectedPreset);
            var filename = BuildExportFilename(report.DisplayName, year);
            return File(System.Text.Encoding.UTF8.GetBytes(html), "text/html; charset=utf-8", filename);
        }
        catch (JellystatApiException exception)
        {
            return StatusCode(502, new { message = exception.Message });
        }
    }

    private async Task<WrappedReportData?> CreateReportAsync(
        Guid userId,
        int year,
        string? selectedDisplayName,
        CancellationToken cancellationToken)
    {
        var user = _userManager.GetUserById(userId);
        if (user is null)
        {
            return null;
        }

        var configuration = Plugin.Instance?.Configuration
            ?? throw new JellystatApiException("No se ha podido leer la configuración de El Arca Wrapped.");
        if (string.IsNullOrWhiteSpace(configuration.JellystatBaseUrl)
            || string.IsNullOrWhiteSpace(configuration.JellystatApiKey))
        {
            throw new JellystatApiException("Configura la URL y la clave API de Jellystat y prueba la conexión antes de generar el informe.");
        }

        var loaded = await _historyService.GetRecordsAsync(
            configuration.JellystatBaseUrl,
            configuration.JellystatApiKey,
            userId,
            year,
            cancellationToken).ConfigureAwait(false);

        var userKey = userId.ToString("N");
        var statistics = WrappedStatisticsCalculator.Calculate(loaded.Records, userKey, year);
        var coverageNote = "El historial de reproducciones procede de Jellystat; Jellyfin aporta el catálogo y los metadatos de las películas, episodios y carátulas. " +
            "La cobertura depende del historial que Jellystat haya conservado y sincronizado. Los contadores corresponden a las filas de actividad devueltas por Jellystat; el plugin no fusiona ni inventa sesiones. " +
            "La hora de inicio se estima restando PlaybackDuration a ActivityDateInserted, por lo que las agrupaciones horarias dependen de la precisión de esos datos de origen.";
        if (loaded.MissingMetadataRecords > 0)
        {
            coverageNote += $" Hay {loaded.MissingMetadataRecords:N0} registros cuyos metadatos no se han podido recuperar de la biblioteca actual de Jellyfin. Los episodios identificados por Jellystat se conservan si el historial incluye su EpisodeId; los elementos que no se pueden clasificar se omiten.";
        }

        return WrappedReportDataFactory.Create(
            statistics,
            ResolveDisplayName(selectedDisplayName, user.Username),
            DateTimeOffset.UtcNow,
            coverageNote);
    }

    private static string ResolveDisplayName(string? selectedDisplayName, string? username) =>
        !string.IsNullOrWhiteSpace(selectedDisplayName) ? selectedDisplayName.Trim()
        : !string.IsNullOrWhiteSpace(username) ? username.Trim()
        : "Usuario";

    private static string BuildExportFilename(string displayName, int year) =>
        $"ElArcaWrapped_{SafeFilename(displayName)}_{year}.html";

    private static string SafeFilename(string name)
    {
        var safe = new StringBuilder(name.Length);
        var separatorPending = false;
        foreach (var character in name.Trim())
        {
            if (char.IsLetterOrDigit(character) || character is '-' or '_')
            {
                safe.Append(character);
                separatorPending = false;
            }
            else if (!separatorPending)
            {
                safe.Append('-');
                separatorPending = true;
            }
        }

        var result = safe.ToString().Trim('-');
        return string.IsNullOrWhiteSpace(result) ? "usuario" : result;
    }
}

/// <summary>Small user selector DTO that does not expose unrelated user properties.</summary>
public sealed record WrappedUserOption(Guid Id, string Name);

public sealed record JellystatConnectionTestRequest(string BaseUrl, string ApiKey);

public sealed record JellystatConnectionTestResult(bool Success, string Message, int LibraryCount);