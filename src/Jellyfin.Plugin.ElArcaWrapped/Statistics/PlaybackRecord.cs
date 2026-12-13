namespace Jellyfin.Plugin.ElArcaWrapped.Statistics;

/// <summary>
/// A normalized playback activity record. One Jellystat row is one activity record;
/// it is not guaranteed to represent a complete or unique viewing session.
/// </summary>
public sealed record PlaybackRecord
{
    public required string UserId { get; init; }
    public required string ItemId { get; init; }
    public required string ItemName { get; init; }
    public required string ItemType { get; init; }
    public required DateTimeOffset StartedAtUtc { get; init; }
    public DateTimeOffset? EndedAtUtc { get; init; }
    public long? RuntimeTicks { get; init; }
    public long? WatchedTicks { get; init; }
    public bool PlayedToCompletion { get; init; }
    public string? SeriesId { get; init; }
    public string? SeriesName { get; init; }
    public int? ProductionYear { get; init; }
    public int? SeasonNumber { get; init; }
    public int? EpisodeNumber { get; init; }
    /// <summary>Relative Jellyfin primary-image endpoint; export embeds thumbnails for offline use.</summary>
    public string? PrimaryImagePath { get; init; }
    /// <summary>Whether this movie is marked as a favourite by the selected Jellyfin user.</summary>
    public bool IsFavorite { get; init; }
    public IReadOnlyList<string> Genres { get; init; } = Array.Empty<string>();
}

public sealed record RankedItem(
    string Name,
    int Plays,
    double MinutesWatched,
    Guid? ArtworkItemId = null,
    string? ArtworkDataUri = null,
    int ActiveDaysCount = 1,
    bool IsFavorite = false,
    double? EquivalentFullViews = null);
public sealed record MonthlyActivity(int Month, int Plays, double MinutesWatched);
public sealed record DailyActivity(DateTime DateUtc, int Plays, double MinutesWatched);
public sealed record GenreActivity(string Genre, int Plays, double MinutesWatched, IReadOnlyList<string>? Titles = null);
public sealed record HourlyActivity(int HourUtc, int Plays, double MinutesWatched);
public sealed record WeekdayActivity(DayOfWeek Day, int Plays, double MinutesWatched);
public sealed record DecadeMovie(string Title, int ProductionYear, int Plays, double MinutesWatched, Guid? ArtworkItemId = null, string? ArtworkDataUri = null);
public sealed record DecadeActivity(
    int Decade,
    int Plays,
    double MinutesWatched,
    IReadOnlyList<DecadeMovie>? Movies = null);
public sealed record ViewingProfile(string Name, string Description);

public sealed record WrappedStatistics
{
    public required string UserId { get; init; }
    public required int Year { get; init; }
    public int TotalPlays { get; init; }
    public double TotalMinutesWatched { get; init; }
    public double AverageMinutesPerPlay { get; init; }
    public int RepeatPlays { get; init; }
    public double LongestViewingDayMinutes { get; init; }
    public DateTime? LongestViewingDayDateUtc { get; init; }
    public double LongestPlayMinutes { get; init; }
    public string? LongestPlayItemName { get; init; }
    public DateTimeOffset? LongestPlayStartedAtUtc { get; init; }
    public int MoviePlays { get; init; }
    public int EpisodePlays { get; init; }
    public int UniqueMovies { get; init; }
    public int UniqueEpisodes { get; init; }
    public int UniqueSeries { get; init; }
    public double MovieMinutesWatched { get; init; }
    public double EpisodeMinutesWatched { get; init; }
    public double MovieViewingSharePercent { get; init; }
    public double EpisodeViewingSharePercent { get; init; }
    public int ActiveDays { get; init; }
    public DateTime? MostActiveDayDateUtc { get; init; }
    public int MostActiveDayPlays { get; init; }
    public int? PeakMonth { get; init; }
    public double PeakMonthMinutesWatched { get; init; }
    public int GenreDiversityCount { get; init; }
    /// <summary>Earliest Jellystat activity timestamp for this user/year (UTC); not proof of continuous coverage.</summary>
    public DateTimeOffset? CoverageStartUtc { get; init; }
    /// <summary>Latest Jellystat activity timestamp for this user/year (UTC); not proof of continuous coverage.</summary>
    public DateTimeOffset? CoverageEndUtc { get; init; }
    public int MonthsWithActivity { get; init; }
    public int LongestStreakDays { get; init; }
    public int CompletedPlays { get; init; }
    public double CompletionRatePercent { get; init; }
    public ViewingProfile ViewingProfile { get; init; } = new("A tu ritmo", "No hay datos suficientes para describir el patrón de visionado.");
    public IReadOnlyList<DailyActivity> DailyActivity { get; init; } = Array.Empty<DailyActivity>();
    public IReadOnlyList<MonthlyActivity> MonthlyActivity { get; init; } = Array.Empty<MonthlyActivity>();
    public IReadOnlyList<HourlyActivity> HourlyActivityUtc { get; init; } = Array.Empty<HourlyActivity>();
    public IReadOnlyList<WeekdayActivity> WeekdayActivityUtc { get; init; } = Array.Empty<WeekdayActivity>();
    /// <summary>Movies ranked by accumulated watched minutes, with duration-based equivalent full-view estimates.</summary>
    public IReadOnlyList<RankedItem> TopMovies { get; init; } = Array.Empty<RankedItem>();
    /// <summary>Movies marked as favourites by this Jellyfin user and present in the selected year history.</summary>
    public IReadOnlyList<RankedItem> FavoriteMovies { get; init; } = Array.Empty<RankedItem>();
    public IReadOnlyList<RankedItem> TopSeries { get; init; } = Array.Empty<RankedItem>();
    public IReadOnlyList<GenreActivity> TopGenres { get; init; } = Array.Empty<GenreActivity>();
    public IReadOnlyList<DecadeActivity> MovieDecades { get; init; } = Array.Empty<DecadeActivity>();
}
