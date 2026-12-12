using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.ElArcaWrapped.Services;

/// <summary>Read-only HTTP client for Jellystat's public API.</summary>
public sealed class JellystatClient : IDisposable
{
    private const int PageSize = 200;
    private const int MaximumPages = 500;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    private readonly HttpClient _httpClient;

    public JellystatClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(60);
    }

    /// <summary>Checks the URL and API key by calling Jellystat's read-only library endpoint.</summary>
    public async Task<int> TestConnectionAsync(string baseUrl, string apiKey, CancellationToken cancellationToken = default)
    {
        var baseUri = NormalizeBaseUri(baseUrl);
        ValidateApiKey(apiKey);

        using var request = CreateRequest(HttpMethod.Get, new Uri(baseUri, "api/getLibraries"), apiKey);
        using var response = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JellystatApiException("Jellystat ha respondido, pero /api/getLibraries no ha devuelto una lista válida.");
        }

        return document.RootElement.GetArrayLength();
    }

    /// <summary>Loads all playback-history pages for one user and calendar year (UTC).</summary>
    public async Task<IReadOnlyList<JellystatHistoryEntry>> GetUserHistoryAsync(
        string baseUrl,
        string apiKey,
        string userId,
        int year,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        if (year is < 1900 or > 9998)
        {
            throw new ArgumentOutOfRangeException(nameof(year));
        }

        var baseUri = NormalizeBaseUri(baseUrl);
        ValidateApiKey(apiKey);

        // Jellystat timestamps a playback when the activity is flushed/ended. A small
        // buffer on both sides lets the normalizer include sessions that cross New Year.
        var start = new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(-7);
        var end = new DateTimeOffset(year + 1, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(7);
        var filters = JsonSerializer.Serialize(new[]
        {
            new
            {
                field = "ActivityDateInserted",
                min = start.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture),
                max = end.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture)
            }
        });

        var all = new List<JellystatHistoryEntry>();
        var pagesReported = 1;

        for (var page = 1; page <= pagesReported; page++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var query = $"size={PageSize}&page={page}&sort=ActivityDateInserted&desc=true&filters={Uri.EscapeDataString(filters)}";
            using var request = CreateRequest(
                HttpMethod.Post,
                new Uri(baseUri, $"api/getUserHistory?{query}"),
                apiKey);
            request.Content = new StringContent(
                JsonSerializer.Serialize(new { userid = userId }),
                Encoding.UTF8,
                "application/json");

            using var response = await SendAsync(request, cancellationToken).ConfigureAwait(false);
            await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            var result = await JsonSerializer.DeserializeAsync<JellystatHistoryPage>(stream, JsonOptions, cancellationToken)
                .ConfigureAwait(false);
            if (result is null)
            {
                throw new JellystatApiException("Jellystat ha devuelto una respuesta vacía al consultar el historial.");
            }

            if (result.Pages > MaximumPages)
            {
                throw new JellystatApiException(
                    $"El historial de este usuario supera el límite de seguridad de {MaximumPages * PageSize:N0} registros por informe. No se ha generado un Wrapped parcial.");
            }

            pagesReported = Math.Max(1, result.Pages);
            if (result.Results is { Count: > 0 })
            {
                all.AddRange(result.Results);
            }

            if (result.Results is null || result.Results.Count == 0)
            {
                break;
            }
        }

        return all;
    }

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (HttpRequestException exception)
        {
            throw new JellystatApiException(
                "No se puede acceder a Jellystat. Comprueba que la dirección y el puerto sean accesibles desde el contenedor de Jellyfin.",
                null,
                exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new JellystatApiException(
                "Jellystat no ha respondido dentro del tiempo de espera. Comprueba la red y vuelve a probar.",
                null,
                exception);
        }
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, Uri uri, string apiKey)
    {
        var request = new HttpRequestMessage(method, uri);
        request.Headers.TryAddWithoutValidation("X-API-Token", apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return request;
    }

    private static Uri NormalizeBaseUri(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !string.IsNullOrEmpty(uri.Query)
            || !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new JellystatApiException("La URL de Jellystat debe ser una dirección HTTP o HTTPS válida, sin usuario, contraseña, parámetros ni fragmentos.");
        }

        var normalized = uri.AbsoluteUri.EndsWith("/", StringComparison.Ordinal)
            ? uri.AbsoluteUri
            : uri.AbsoluteUri + "/";
        return new Uri(normalized, UriKind.Absolute);
    }

    private static void ValidateApiKey(string apiKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        if (apiKey.Length > 512 || apiKey.Contains('\r') || apiKey.Contains('\n'))
        {
            throw new JellystatApiException("La clave API de Jellystat no tiene un formato válido.");
        }
    }

    private static Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return Task.CompletedTask;
        }

        var status = response.StatusCode;
        var message = status switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                "Jellystat ha rechazado la clave API. Comprueba que sea válida y que esté configurada en la cabecera X-API-Token.",
            HttpStatusCode.NotFound =>
                "No se encuentra la API de Jellystat en esa dirección. Comprueba la URL base y el puerto.",
            HttpStatusCode.TooManyRequests =>
                "Jellystat está limitando temporalmente las peticiones. Vuelve a intentarlo más tarde.",
            _ => $"Jellystat ha respondido con el error HTTP {(int)status} ({status})."
        };

        // Do not include response bodies: some reverse proxies may echo request details.
        cancellationToken.ThrowIfCancellationRequested();
        throw new JellystatApiException(message, status);
    }
}

public sealed class JellystatApiException : Exception
{
    public JellystatApiException(string message, HttpStatusCode? statusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode? StatusCode { get; }
}

public sealed class JellystatHistoryPage
{
    [JsonPropertyName("pages")]
    public int Pages { get; init; } = 1;

    [JsonPropertyName("results")]
    public List<JellystatHistoryEntry>? Results { get; init; }
}

/// <summary>Subset of the Jellystat history row used to build a Wrapped report.</summary>
public sealed class JellystatHistoryEntry
{
    [JsonPropertyName("UserId")]
    public string? UserId { get; init; }

    [JsonPropertyName("NowPlayingItemId")]
    public string? NowPlayingItemId { get; init; }

    [JsonPropertyName("NowPlayingItemName")]
    public string? NowPlayingItemName { get; init; }

    [JsonPropertyName("EpisodeId")]
    public string? EpisodeId { get; init; }

    [JsonPropertyName("SeriesName")]
    public string? SeriesName { get; init; }

    [JsonPropertyName("SeasonNumber")]
    public int? SeasonNumber { get; init; }

    [JsonPropertyName("EpisodeNumber")]
    public int? EpisodeNumber { get; init; }

    [JsonPropertyName("PlaybackDuration")]
    public long? PlaybackDurationSeconds { get; init; }

    [JsonPropertyName("ActivityDateInserted")]
    public string? ActivityDateInserted { get; init; }
}
