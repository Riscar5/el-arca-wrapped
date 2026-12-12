using System.Net;
using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Services;
using Xunit;

namespace Jellyfin.Plugin.ElArcaWrapped.Tests;

public sealed class JellystatClientTests
{
    [Fact]
    public async Task TestConnectionUsesApiTokenHeaderAndCountsLibraries()
    {
        var handler = new RecordingHandler(_ => JsonResponse("""[{"Id":"library-1"},{"Id":"library-2"}]"""));
        var client = new JellystatClient(new HttpClient(handler));

        var count = await client.TestConnectionAsync("http://127.0.0.1:3000", "test-api-key");

        Assert.Equal(2, count);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal("/api/getLibraries", request.Uri!.AbsolutePath);
        Assert.Equal("test-api-key", request.ApiKey);
        Assert.DoesNotContain("test-api-key", request.Uri.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetUserHistoryReadsEveryPageAndSendsUserAndYearFilter()
    {
        const string userId = "9f5b2d8e-4c31-4a76-9d12-6b8e0f3a51c7";
        var handler = new RecordingHandler(call =>
            call.Uri!.Query.Contains("page=1", StringComparison.Ordinal)
                ? JsonResponse("""{"pages":2,"results":[{"UserId":"9f5b2d8e-4c31-4a76-9d12-6b8e0f3a51c7","NowPlayingItemId":"11111111-1111-1111-1111-111111111111","NowPlayingItemName":"Film","PlaybackDuration":"3600","ActivityDateInserted":"2026-03-01T21:00:00Z"}]}""")
                : JsonResponse("""{"pages":2,"results":[{"UserId":"9f5b2d8e-4c31-4a76-9d12-6b8e0f3a51c7","NowPlayingItemId":"22222222-2222-2222-2222-222222222222","NowPlayingItemName":"Film 2","PlaybackDuration":1800,"ActivityDateInserted":"2026-04-02T18:30:00Z"}]}"""));
        var client = new JellystatClient(new HttpClient(handler));

        var records = await client.GetUserHistoryAsync("http://127.0.0.1:3000/", "secret-key", userId, 2026);

        Assert.Equal(2, records.Count);
        Assert.Equal(3600, records[0].PlaybackDurationSeconds);
        Assert.Equal(1800, records[1].PlaybackDurationSeconds);
        Assert.Equal(2, handler.Requests.Count);
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("/api/getUserHistory", request.Uri!.AbsolutePath);
            Assert.Equal("secret-key", request.ApiKey);
            Assert.Contains("ActivityDateInserted", request.Uri.Query);
            Assert.Contains("2025", Uri.UnescapeDataString(request.Uri.Query));
            Assert.Contains("2027", Uri.UnescapeDataString(request.Uri.Query));
            Assert.Contains(userId, request.Body);
        });
    }

    [Fact]
    public async Task ParsesEpisodeMetadataFieldsReturnedByJellystat()
    {
        const string episodeId = "33333333-3333-3333-3333-333333333333";
        var handler = new RecordingHandler(_ => JsonResponse(
            """{"pages":1,"results":[{"UserId":"9f5b2d8e-4c31-4a76-9d12-6b8e0f3a51c7","NowPlayingItemId":"44444444-4444-4444-4444-444444444444","EpisodeId":"33333333-3333-3333-3333-333333333333","NowPlayingItemName":"The Episode","SeriesName":"The Series","SeasonNumber":2,"EpisodeNumber":7,"PlaybackDuration":2400,"ActivityDateInserted":"2026-06-01T21:00:00Z"}]}"""));
        var client = new JellystatClient(new HttpClient(handler));

        var rows = await client.GetUserHistoryAsync(
            "http://127.0.0.1:3000", "secret-key",
            "9f5b2d8e-4c31-4a76-9d12-6b8e0f3a51c7", 2026);

        var row = Assert.Single(rows);
        Assert.Equal(episodeId, row.EpisodeId);
        Assert.Equal("The Series", row.SeriesName);
        Assert.Equal(2, row.SeasonNumber);
        Assert.Equal(7, row.EpisodeNumber);
        Assert.Equal(2400, row.PlaybackDurationSeconds);
    }

    [Fact]
    public async Task RejectsHistoryLargerThanConfiguredSafetyLimit()
    {
        var handler = new RecordingHandler(_ => JsonResponse(
            """{"pages":501,"results":[]}"""));
        var client = new JellystatClient(new HttpClient(handler));

        var exception = await Assert.ThrowsAsync<JellystatApiException>(() =>
            client.GetUserHistoryAsync(
                "http://127.0.0.1:3000", "secret-key",
                "9f5b2d8e-4c31-4a76-9d12-6b8e0f3a51c7", 2026));

        Assert.Contains("límite de seguridad", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task MapsUnauthorizedConnectionTestToSafeApiError()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized));
        var client = new JellystatClient(new HttpClient(handler));

        var exception = await Assert.ThrowsAsync<JellystatApiException>(() =>
            client.TestConnectionAsync("http://127.0.0.1:3000", "invalid-key"));

        Assert.Contains("clave API", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("invalid-key", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RejectsNonHttpBaseUrlBeforeSendingRequest()
    {
        var handler = new RecordingHandler(_ => JsonResponse("[]"));
        var client = new JellystatClient(new HttpClient(handler));

        await Assert.ThrowsAsync<JellystatApiException>(() =>
            client.TestConnectionAsync("file:///tmp/jellystat", "secret-key"));

        Assert.Empty(handler.Requests);
    }

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class RecordingHandler(Func<RequestSnapshot, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public List<RequestSnapshot> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync(cancellationToken);
            var apiKey = request.Headers.TryGetValues("X-API-Token", out var values)
                ? values.Single()
                : null;
            var snapshot = new RequestSnapshot(request.Method, request.RequestUri, apiKey, body);
            Requests.Add(snapshot);
            return responseFactory(snapshot);
        }
    }

    private sealed record RequestSnapshot(HttpMethod Method, Uri? Uri, string? ApiKey, string Body);
}