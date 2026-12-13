using System.Globalization;

namespace Jellyfin.Plugin.ElArcaWrapped.Statistics;

/// <summary>Computes annual metrics from normalized, user-scoped Jellystat activity records.</summary>
public static class WrappedStatisticsCalculator
{
    public static WrappedStatistics Calculate(IEnumerable<PlaybackRecord> source, string userId, int year)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        if (year is < 1900 or > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(year));
        }

        // Enforce user isolation even when the caller has already filtered the history.
        var records = source
            .Where(record => string.Equals(record.UserId, userId, StringComparison.Ordinal))
            .Where(record => record.StartedAtUtc.UtcDateTime.Year == year)
            .Where(record => IsMovie(record) || IsEpisode(record))
            .OrderBy(record => record.StartedAtUtc.UtcDateTime)
            .ToArray();

        var indexed = records.Select(record => (Record: record, Minutes: GetMinutesWatched(record))).ToArray();
        var movies = indexed.Where(item => IsMovie(item.Record)).ToArray();
        var episodes = indexed.Where(item => IsEpisode(item.Record)).ToArray();
        var totalMinutes = indexed.Sum(item => item.Minutes);
        var movieMinutes = movies.Sum(item => item.Minutes);
        var episodeMinutes = episodes.Sum(item => item.Minutes);

        var monthly = Enumerable.Range(1, 12).Select(month =>
        {
            var items = indexed.Where(item => item.Record.StartedAtUtc.UtcDateTime.Month == month).ToArray();
            return new MonthlyActivity(month, items.Length, items.Sum(item => item.Minutes));
        }).ToArray();

        var hourly = Enumerable.Range(0, 24).Select(hour =>
        {
            var items = indexed.Where(item => item.Record.StartedAtUtc.UtcDateTime.Hour == hour).ToArray();
            return new HourlyActivity(hour, items.Length, items.Sum(item => item.Minutes));
        }).ToArray();

        var weekdays = Enum.GetValues<DayOfWeek>().Select(day =>
        {
            var items = indexed.Where(item => item.Record.StartedAtUtc.UtcDateTime.DayOfWeek == day).ToArray();
            return new WeekdayActivity(day, items.Length, items.Sum(item => item.Minutes));
        }).ToArray();

        var genreCounts = new Dictionary<string, (int Plays, double Minutes)>(StringComparer.OrdinalIgnoreCase);
        var genreTitles = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in indexed)
        {
            var normalizedGenres = item.Record.Genres
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(NormalizeGenre)
                .OfType<string>()
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var genre in normalizedGenres)
            {
                var current = genreCounts.GetValueOrDefault(genre);
                genreCounts[genre] = (current.Plays + 1, current.Minutes + item.Minutes);

                if (!genreTitles.TryGetValue(genre, out var titles))
                {
                    titles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    genreTitles.Add(genre, titles);
                }

                var (titleKey, title) = GetGenreTitle(item.Record);
                if (!string.IsNullOrWhiteSpace(title))
                {
                    titles[titleKey] = title;
                }
            }
        }

        var movieDecades = movies
            .Where(item => item.Record.ProductionYear is >= 1900 and <= 9999)
            .GroupBy(item => (item.Record.ProductionYear!.Value / 10) * 10)
            .Select(group =>
            {
                var decadeMovies = group
                    .GroupBy(item => item.Record.ItemId, StringComparer.OrdinalIgnoreCase)
                    .Select(movieGroup =>
                    {
                        var first = movieGroup.First().Record;
                        return new DecadeMovie(
                            first.ItemName,
                            first.ProductionYear ?? 0,
                            movieGroup.Count(),
                            movieGroup.Sum(item => item.Minutes),
                            ParseArtworkId(first.ItemId));
                    })
                    .OrderByDescending(item => item.MinutesWatched)
                    .ThenBy(item => item.Title, StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                return new DecadeActivity(
                    group.Key,
                    group.Count(),
                    group.Sum(item => item.Minutes),
                    decadeMovies);
            })
            .OrderByDescending(item => item.MinutesWatched)
            .ThenByDescending(item => item.Plays)
            .ThenBy(item => item.Decade)
            .ToArray();

        // Rank genres by accumulated watched minutes. Episode rows are frequent, so raw
        // activity counts alone can overstate genres attached to long-running series.
        var topGenres = genreCounts
            .OrderByDescending(pair => pair.Value.Minutes)
            .ThenByDescending(pair => pair.Value.Plays)
            .ThenBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
            .Select(pair => new GenreActivity(
                pair.Key,
                pair.Value.Plays,
                pair.Value.Minutes,
                genreTitles.TryGetValue(pair.Key, out var titles)
                    ? titles.Values.OrderBy(title => title, StringComparer.CurrentCultureIgnoreCase).ToArray()
                    : Array.Empty<string>()))
            .ToArray();

        var firstDate = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var daysInYear = DateTime.IsLeapYear(year) ? 366 : 365;
        var dailyGroups = indexed
            .GroupBy(item => item.Record.StartedAtUtc.UtcDateTime.Date)
            .ToDictionary(group => group.Key, group => group.ToArray());
        var daily = Enumerable.Range(0, daysInYear).Select(offset =>
        {
            var date = firstDate.AddDays(offset);
            if (!dailyGroups.TryGetValue(date.Date, out var items))
            {
                return new DailyActivity(date, 0, 0);
            }

            return new DailyActivity(date, items.Length, items.Sum(item => item.Minutes));
        }).ToArray();

        var activeDates = daily.Where(day => day.Plays > 0).Select(day => day.DateUtc).ToArray();
        var uniqueMovies = movies.Select(item => item.Record.ItemId)
            .Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var uniqueEpisodes = episodes.Select(item => item.Record.ItemId)
            .Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var uniqueSeries = episodes
            .Where(item => !string.IsNullOrWhiteSpace(item.Record.SeriesName))
            .Select(item => GetSeriesKey(item.Record))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        var peakMonth = monthly
            .Where(item => item.Plays > 0)
            .OrderByDescending(item => item.MinutesWatched)
            .ThenByDescending(item => item.Plays)
            .ThenBy(item => item.Month)
            .FirstOrDefault();

        var longestViewingDay = daily
            .Where(day => day.Plays > 0)
            .OrderByDescending(day => day.MinutesWatched)
            .ThenBy(day => day.DateUtc)
            .FirstOrDefault();

        var mostActiveDay = daily
            .Where(day => day.Plays > 0)
            .OrderByDescending(day => day.Plays)
            .ThenByDescending(day => day.MinutesWatched)
            .ThenBy(day => day.DateUtc)
            .FirstOrDefault();

        var longestPlay = indexed
            .OrderByDescending(item => item.Minutes)
            .ThenBy(item => item.Record.StartedAtUtc)
            .FirstOrDefault();

        var activityTimestamps = records
            .Select(record => record.EndedAtUtc ?? record.StartedAtUtc)
            .OrderBy(timestamp => timestamp)
            .ToArray();

        var distinctItemCount = records.Select(record => record.ItemId)
            .Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var repeatedPlays = Math.Max(0, records.Length - distinctItemCount);
        var completionCount = records.Count(record => record.PlayedToCompletion);
        var movieShare = totalMinutes <= 0 ? 0 : movieMinutes * 100d / totalMinutes;
        var episodeShare = totalMinutes <= 0 ? 0 : episodeMinutes * 100d / totalMinutes;
        var viewingProfile = GetViewingProfile(
            records.Length,
            repeatedPlays,
            movieShare,
            episodeShare,
            movies.Length,
            episodes.Length,
            uniqueMovies + uniqueEpisodes,
            genreCounts.Count);

        return new WrappedStatistics
        {
            UserId = userId,
            Year = year,
            TotalPlays = records.Length,
            TotalMinutesWatched = totalMinutes,
            AverageMinutesPerPlay = records.Length == 0 ? 0 : totalMinutes / records.Length,
            RepeatPlays = repeatedPlays,
            LongestViewingDayMinutes = longestViewingDay?.MinutesWatched ?? 0,
            LongestViewingDayDateUtc = longestViewingDay?.DateUtc,
            LongestPlayMinutes = longestPlay.Minutes,
            LongestPlayItemName = longestPlay.Record?.ItemName,
            LongestPlayStartedAtUtc = longestPlay.Record?.StartedAtUtc,
            MoviePlays = movies.Length,
            EpisodePlays = episodes.Length,
            UniqueMovies = uniqueMovies,
            UniqueEpisodes = uniqueEpisodes,
            UniqueSeries = uniqueSeries,
            MovieMinutesWatched = movieMinutes,
            EpisodeMinutesWatched = episodeMinutes,
            MovieViewingSharePercent = movieShare,
            EpisodeViewingSharePercent = episodeShare,
            ActiveDays = activeDates.Length,
            MostActiveDayDateUtc = mostActiveDay?.DateUtc,
            MostActiveDayPlays = mostActiveDay?.Plays ?? 0,
            PeakMonth = peakMonth?.Month,
            PeakMonthMinutesWatched = peakMonth?.MinutesWatched ?? 0,
            GenreDiversityCount = genreCounts.Count,
            CoverageStartUtc = activityTimestamps.Length == 0 ? null : activityTimestamps[0].ToUniversalTime(),
            CoverageEndUtc = activityTimestamps.Length == 0 ? null : activityTimestamps[^1].ToUniversalTime(),
            MonthsWithActivity = monthly.Count(item => item.Plays > 0),
            LongestStreakDays = GetLongestStreak(activeDates),
            CompletedPlays = completionCount,
            CompletionRatePercent = records.Length == 0 ? 0 : completionCount * 100d / records.Length,
            ViewingProfile = viewingProfile,
            DailyActivity = daily,
            MonthlyActivity = monthly,
            HourlyActivityUtc = hourly,
            WeekdayActivityUtc = weekdays,
            TopMovies = RankItems(
                movies.Where(item => item.Minutes > 0),
                record => "movie:" + record.ItemId,
                record => record.ItemName,
                record => record.ItemId),
            FavoriteMovies = RankItems(
                movies.Where(item => item.Record.IsFavorite),
                record => "movie:" + record.ItemId,
                record => record.ItemName,
                record => record.ItemId,
                prioritizePlayCount: true),
            TopSeries = RankItems(
                episodes.Where(item => !string.IsNullOrWhiteSpace(item.Record.SeriesName)),
                record => GetSeriesKey(record),
                record => record.SeriesName!,
                record => record.SeriesId ?? record.ItemId),
            TopGenres = topGenres,
            MovieDecades = movieDecades
        };
    }

    private static double GetMinutesWatched(PlaybackRecord record)
    {
        long? ticks = record.WatchedTicks;
        if (ticks is null && record.EndedAtUtc is { } end && end > record.StartedAtUtc)
        {
            ticks = (end - record.StartedAtUtc).Ticks;
        }

        if (ticks is null || ticks <= 0)
        {
            return 0;
        }

        // Cap implausible durations at known runtime (for example, delayed server activity flushes).
        if (record.RuntimeTicks is > 0)
        {
            ticks = Math.Min(ticks.Value, record.RuntimeTicks.Value);
        }

        return TimeSpan.FromTicks(ticks.Value).TotalMinutes;
    }

    private static bool IsMovie(PlaybackRecord record) =>
        record.ItemType.Contains("Movie", StringComparison.OrdinalIgnoreCase);

    private static bool IsEpisode(PlaybackRecord record) =>
        record.ItemType.Contains("Episode", StringComparison.OrdinalIgnoreCase);

    private static (string Key, string Title) GetGenreTitle(PlaybackRecord record)
    {
        if (IsEpisode(record) && !string.IsNullOrWhiteSpace(record.SeriesName))
        {
            var seriesName = record.SeriesName.Trim();
            var seriesKey = !string.IsNullOrWhiteSpace(record.SeriesId)
                ? "series:" + record.SeriesId.Trim()
                : "series-name:" + seriesName;
            return (seriesKey, seriesName);
        }

        return ("item:" + record.ItemId, record.ItemName.Trim());
    }

    private static string GetSeriesKey(PlaybackRecord record)
    {
        return !string.IsNullOrWhiteSpace(record.SeriesId)
            ? "id:" + record.SeriesId.Trim()
            : "name:" + (record.SeriesName ?? string.Empty).Trim();
    }

    private static string? NormalizeGenre(string value)
    {
        var trimmed = value.Trim();
        return trimmed.ToLowerInvariant() switch
        {
            "drama" or "romance" => null,
            "crime" or "crimen" => "Crimen",
            "war" or "bélico" or "belico" or "bélica" or "belica" or "guerra" => "Bélico",
            "documentary" or "documentaries" or "documental" or "documentales" => "Documentales",
            "action" => "Acción",
            "adventure" => "Aventura",
            "animation" => "Animación",
            "comedy" => "Comedia",
            "family" => "Familia",
            "science fiction" or "sci-fi" or "scifi" => "Ciencia ficción",
            "thriller" or "suspense" => "Suspense",
            "horror" => "Terror",
            "mystery" => "Misterio",
            "fantasy" => "Fantasía",
            "history" => "Historia",
            "music" => "Música",
            "western" => "Western",
            _ => trimmed
        };
    }

    private sealed class RankAggregate
    {
        public RankAggregate(string name)
        {
            Name = name;
        }

        public string Name { get; set; }
        public int Plays { get; set; }
        public double Minutes { get; set; }
        public Guid? ArtworkItemId { get; set; }
        public bool IsFavorite { get; set; }
        public long? RuntimeTicks { get; set; }
        public HashSet<DateTime> ActiveDates { get; } = new();
    }

    private static IReadOnlyList<RankedItem> RankItems(
        IEnumerable<(PlaybackRecord Record, double Minutes)> items,
        Func<PlaybackRecord, string> keySelector,
        Func<PlaybackRecord, string> nameSelector,
        Func<PlaybackRecord, string> artworkItemIdSelector,
        int minimumPlays = 1,
        int minimumActiveDays = 1,
        bool prioritizePlayCount = false,
        bool prioritizeActiveDays = false)
    {
        var aggregates = new Dictionary<string, RankAggregate>(StringComparer.OrdinalIgnoreCase);

        foreach (var (record, watchedMinutes) in items)
        {
            var key = keySelector(record);
            if (string.IsNullOrWhiteSpace(key))
            {
                continue;
            }

            if (!aggregates.TryGetValue(key, out var aggregate))
            {
                aggregate = new RankAggregate(nameSelector(record));
                aggregates.Add(key, aggregate);
            }

            if (string.IsNullOrWhiteSpace(aggregate.Name))
            {
                aggregate.Name = nameSelector(record);
            }

            aggregate.Plays++;
            aggregate.Minutes += watchedMinutes;
            aggregate.RuntimeTicks ??= record.RuntimeTicks is > 0 ? record.RuntimeTicks : null;
            aggregate.ArtworkItemId ??= ParseArtworkId(artworkItemIdSelector(record));
            aggregate.ActiveDates.Add(record.StartedAtUtc.UtcDateTime.Date);
            aggregate.IsFavorite |= record.IsFavorite;
        }

        var ranked = aggregates.Values
            .Where(item => item.Plays >= minimumPlays && item.ActiveDates.Count >= minimumActiveDays);
        ranked = prioritizeActiveDays
            ? ranked.OrderByDescending(item => item.ActiveDates.Count)
                .ThenByDescending(item => item.Plays)
                .ThenByDescending(item => item.Minutes)
                .ThenBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            : prioritizePlayCount
                ? ranked.OrderByDescending(item => item.Plays)
                    .ThenByDescending(item => item.ActiveDates.Count)
                    .ThenByDescending(item => item.Minutes)
                    .ThenBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
                : ranked.OrderByDescending(item => item.Minutes)
                    .ThenByDescending(item => item.Plays)
                    .ThenBy(item => item.Name, StringComparer.OrdinalIgnoreCase);

        return ranked.Take(10)
            .Select(item => new RankedItem(
                item.Name,
                item.Plays,
                item.Minutes,
                item.ArtworkItemId,
                ActiveDaysCount: item.ActiveDates.Count,
                IsFavorite: item.IsFavorite,
                EquivalentFullViews: item.RuntimeTicks is > 0
                    ? item.Minutes / TimeSpan.FromTicks(item.RuntimeTicks.Value).TotalMinutes
                    : null))
            .ToArray();
    }

    private static Guid? ParseArtworkId(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;

    private static ViewingProfile GetViewingProfile(
        int totalRecords,
        int repeatedRecords,
        double movieShare,
        double episodeShare,
        int movieRecords,
        int episodeRecords,
        int uniqueItems,
        int genreCount)
    {
        if (totalRecords < 5)
        {
            return new ViewingProfile(
                "Aún por descubrir",
                "Todavía hay menos de cinco registros de actividad; hacen falta más datos para asignar un perfil orientativo.");
        }

        var repeatShare = repeatedRecords * 100d / totalRecords;
        var uniquenessShare = uniqueItems * 100d / totalRecords;

        if (repeatShare >= 35 && repeatedRecords >= 3)
        {
            return new ViewingProfile(
                "Repetidor",
                $"Has vuelto a títulos que ya aparecían en tu historial: {repeatShare.ToString("0", CultureInfo.InvariantCulture)}% de los registros son reproducciones adicionales.");
        }

        if (episodeShare >= 65 && episodeRecords >= 8)
        {
            return new ViewingProfile(
                "Seriéfilo",
                $"Las series concentran el {episodeShare.ToString("0", CultureInfo.InvariantCulture)}% de tus minutos registrados.");
        }

        if (movieShare >= 65 && movieRecords >= 3)
        {
            return new ViewingProfile(
                "Cinéfilo",
                $"Las películas concentran el {movieShare.ToString("0", CultureInfo.InvariantCulture)}% de tus minutos registrados.");
        }

        if (genreCount >= 5 && uniquenessShare >= 80)
        {
            return new ViewingProfile(
                "Explorador",
                $"Has pasado por {genreCount} géneros y el {uniquenessShare.ToString("0", CultureInfo.InvariantCulture)}% de tus registros corresponde a títulos distintos.");
        }

        if (movieShare >= 30 && episodeShare >= 30)
        {
            return new ViewingProfile(
                "Equilibrado",
                "Has repartido el tiempo entre películas y series sin una preferencia dominante.");
        }

        return new ViewingProfile(
            "A tu ritmo",
            "Tu historial combina distintos formatos sin encajar claramente en un único patrón.");
    }

    private static int GetLongestStreak(IReadOnlyList<DateTime> dates)
    {
        if (dates.Count == 0)
        {
            return 0;
        }

        var longest = 1;
        var current = 1;
        for (var index = 1; index < dates.Count; index++)
        {
            if (dates[index] == dates[index - 1].AddDays(1))
            {
                current++;
                longest = Math.Max(longest, current);
            }
            else
            {
                current = 1;
            }
        }

        return longest;
    }
}
