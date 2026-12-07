using System.Globalization;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.ElArcaWrapped.Services;

/// <summary>
/// Converts Jellystat's activity rows into normalized report records using Jellyfin's
/// in-process library catalog for canonical media type, runtime, genres and artwork IDs.
/// </summary>
public sealed class JellystatPlaybackHistoryService
{
    private const long MaximumSinglePlaybackSeconds = 7 * 24 * 60 * 60;
    private readonly JellystatClient _client;
    private readonly ILibraryManager _libraryManager;
    private readonly IUserManager _userManager;
    private readonly IUserDataManager _userDataManager;
    private readonly ILogger<JellystatPlaybackHistoryService> _logger;

    public JellystatPlaybackHistoryService(
        JellystatClient client,
        ILibraryManager libraryManager,
        IUserManager userManager,
        IUserDataManager userDataManager,
        ILogger<JellystatPlaybackHistoryService> logger)
    {
        _client = client;
        _libraryManager = libraryManager;
        _userManager = userManager;
        _userDataManager = userDataManager;
        _logger = logger;
    }

    public async Task<PlaybackHistoryLoadResult> GetRecordsAsync(
        string baseUrl,
        string apiKey,
        Guid userId,
        int year,
        CancellationToken cancellationToken = default)
    {
        if (year is < 1900 or > 9998)
        {
            throw new ArgumentOutOfRangeException(nameof(year));
        }

        // Jellyfin/Jellystat deployments may persist GUIDs with or without hyphens.
        // Query the canonical GUID representation first and use the alternate only
        // when Jellystat returns no history for that representation.
        var raw = await _client.GetUserHistoryAsync(baseUrl, apiKey, userId.ToString("D"), year, cancellationToken)
            .ConfigureAwait(false);
        if (raw.Count == 0)
        {
            raw = await _client.GetUserHistoryAsync(baseUrl, apiKey, userId.ToString("N"), year, cancellationToken)
                .ConfigureAwait(false);
        }

        var records = new List<PlaybackRecord>(raw.Count);
        var movieItems = new Dictionary<Guid, BaseItem>();
        var missingMetadataRecords = 0;

        foreach (var entry in raw)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!TryParseUtc(entry.ActivityDateInserted, out var endedAtUtc))
            {
                continue;
            }

            var durationSeconds = entry.PlaybackDurationSeconds.GetValueOrDefault();
            if (durationSeconds <= 0 || durationSeconds > MaximumSinglePlaybackSeconds)
            {
                continue;
            }

            var startedAtUtc = endedAtUtc - TimeSpan.FromSeconds(durationSeconds);
            if (startedAtUtc.UtcDateTime.Year != year)
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(entry.UserId))
            {
                if (!Guid.TryParse(entry.UserId, out var rowUserId) || rowUserId != userId)
                {
                    // Extra guard: never mix another user's row into the selected report.
                    continue;
                }
            }

            var episodeId = ParseGuid(entry.EpisodeId);
            var mediaId = episodeId ?? ParseGuid(entry.NowPlayingItemId);
            if (mediaId is null)
            {
                missingMetadataRecords++;
                continue;
            }

            var item = _libraryManager.GetItemById(mediaId.Value);
            if (item is null)
            {
                missingMetadataRecords++;
            }

            var episode = item as Episode;
            var isEpisode = episodeId is not null;
            var isMovie = !isEpisode
                && item is not null
                && string.Equals(item.GetType().Name, "Movie", StringComparison.OrdinalIgnoreCase);

            if (isMovie && item is not null)
            {
                movieItems[mediaId.Value] = item;
            }

            // Jellystat's NowPlayingItemId points to a series for episode rows;
            // EpisodeId is the actual Jellyfin episode item ID.
            if (!isEpisode && !isMovie)
            {
                continue;
            }

            var runtimeTicks = item?.RunTimeTicks;
            var watchedTicks = TimeSpan.FromSeconds(durationSeconds).Ticks;
            var completedEstimate = runtimeTicks is > 0
                && watchedTicks >= runtimeTicks.Value * 0.90d;

            records.Add(new PlaybackRecord
            {
                UserId = userId.ToString("N"),
                ItemId = mediaId.Value.ToString("N"),
                ItemName = FirstNonEmpty(item?.Name, entry.NowPlayingItemName, "Título no disponible"),
                ItemType = isEpisode ? "Episode" : "Movie",
                StartedAtUtc = startedAtUtc,
                EndedAtUtc = endedAtUtc,
                RuntimeTicks = runtimeTicks,
                WatchedTicks = watchedTicks,
                PlayedToCompletion = completedEstimate,
                SeriesId = isEpisode ? entry.NowPlayingItemId : null,
                SeriesName = isEpisode
                    ? FirstNonEmpty(episode?.SeriesName, entry.SeriesName)
                    : null,
                ProductionYear = item?.ProductionYear,
                SeasonNumber = episode?.ParentIndexNumber ?? entry.SeasonNumber,
                EpisodeNumber = episode?.IndexNumber ?? entry.EpisodeNumber,
                PrimaryImagePath = $"/Items/{mediaId.Value:N}/Images/Primary",
                Genres = (item?.Genres ?? Array.Empty<string>())
                    .Concat(episode?.Series?.Genres ?? Array.Empty<string>())
                    .Where(genre => !string.IsNullOrWhiteSpace(genre))
                    .Select(genre => genre.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray()
            });
        }

        // Read favourites from Jellyfin's per-user data in one batch. This is
        // optional enrichment: a user-data lookup failure must never block a report.
        var favoriteIds = new HashSet<Guid>();
        try
        {
            var user = _userManager.GetUserById(userId);
            if (user is not null && movieItems.Count > 0)
            {
                var userData = _userDataManager.GetUserDataBatch(movieItems.Values.ToArray(), user);
                favoriteIds = userData
                    .Where(pair => pair.Value.IsFavorite)
                    .Select(pair => pair.Key)
                    .ToHashSet();
            }
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Could not read Jellyfin favourite flags for user {UserId}; continuing without favourite badges.",
                userId);
        }

        var normalizedRecords = records.Select(record =>
            Guid.TryParse(record.ItemId, out var itemId) && favoriteIds.Contains(itemId)
                ? record with { IsFavorite = true }
                : record).ToArray();

        return new PlaybackHistoryLoadResult(normalizedRecords, missingMetadataRecords, raw.Count);
    }

    private static bool TryParseUtc(string? value, out DateTimeOffset result)
    {
        return DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out result);
    }

    private static Guid? ParseGuid(string? value)
    {
        return Guid.TryParse(value, out var id) ? id : null;
    }

    private static string FirstNonEmpty(params string?[] values)
    {
        return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim() ?? string.Empty;
    }
}

public sealed record PlaybackHistoryLoadResult(
    IReadOnlyList<PlaybackRecord> Records,
    int MissingMetadataRecords,
    int SourceRecordCount);
