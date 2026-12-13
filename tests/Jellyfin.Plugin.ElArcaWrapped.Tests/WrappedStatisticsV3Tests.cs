using Jellyfin.Plugin.ElArcaWrapped.Statistics;
using Xunit;

namespace Jellyfin.Plugin.ElArcaWrapped.Tests;

public sealed class WrappedStatisticsV3Tests
{
    private static PlaybackRecord Record(
        string itemId,
        string itemType,
        DateTime date,
        double minutes,
        string? seriesName = null,
        string? seriesId = null,
        params string[] genres)
    {
        var start = new DateTimeOffset(date, TimeSpan.Zero);
        return new PlaybackRecord
        {
            UserId = "u1",
            ItemId = itemId,
            ItemName = itemId,
            ItemType = itemType,
            StartedAtUtc = start,
            EndedAtUtc = start.AddMinutes(minutes),
            WatchedTicks = TimeSpan.FromMinutes(minutes).Ticks,
            RuntimeTicks = TimeSpan.FromHours(4).Ticks,
            SeriesName = seriesName,
            SeriesId = seriesId,
            Genres = genres
        };
    }

    [Fact]
    public void BuildsEveryDayOfLeapYearCalendarAndKeepsEmptyDays()
    {
        var result = WrappedStatisticsCalculator.Calculate(
            [Record("m1", "Movie", new DateTime(2024, 1, 3), 90)],
            "u1",
            2024);

        Assert.Equal(366, result.DailyActivity.Count);
        Assert.Equal(new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), result.DailyActivity[0].DateUtc);
        Assert.Equal(0, result.DailyActivity[0].Plays);
        Assert.Equal(1, result.DailyActivity[2].Plays);
        Assert.Equal(90, result.DailyActivity[2].MinutesWatched, 1);
        Assert.Equal(365, WrappedStatisticsCalculator.Calculate([], "u1", 2025).DailyActivity.Count);
    }

    [Fact]
    public void SeparatesMovieAndEpisodeTimeAndComputesShares()
    {
        var result = WrappedStatisticsCalculator.Calculate(
        [
            Record("m1", "Movie", new DateTime(2026, 1, 1), 120),
            Record("e1", "Episode", new DateTime(2026, 1, 2), 60, "Series", "series-1")
        ], "u1", 2026);

        Assert.Equal(120, result.MovieMinutesWatched, 1);
        Assert.Equal(60, result.EpisodeMinutesWatched, 1);
        Assert.Equal(2d / 3d * 100d, result.MovieViewingSharePercent, 1);
        Assert.Equal(1d / 3d * 100d, result.EpisodeViewingSharePercent, 1);
        Assert.Equal(1, result.UniqueMovies);
        Assert.Equal(1, result.UniqueEpisodes);
        Assert.Equal(1, result.UniqueSeries);
    }

    [Fact]
    public void FindsPeakMonthBusiestDayAndLongestViewingDayIndependently()
    {
        var result = WrappedStatisticsCalculator.Calculate(
        [
            Record("m1", "Movie", new DateTime(2026, 1, 2, 10, 0, 0), 50),
            Record("m2", "Movie", new DateTime(2026, 1, 2, 12, 0, 0), 60),
            Record("m3", "Movie", new DateTime(2026, 2, 10, 10, 0, 0), 120)
        ], "u1", 2026);

        Assert.Equal(2, result.PeakMonth);
        Assert.Equal(120, result.PeakMonthMinutesWatched, 1);
        Assert.Equal(new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc), result.MostActiveDayDateUtc);
        Assert.Equal(2, result.MostActiveDayPlays);
        Assert.Equal(new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), result.LongestViewingDayDateUtc);
        Assert.Equal(120, result.LongestViewingDayMinutes, 1);
    }

    [Fact]
    public void AssignsSeriefiloProfileWhenEpisodeViewingClearlyDominates()
    {
        var records = Enumerable.Range(1, 8)
            .Select(index => Record($"e{index}", "Episode", new DateTime(2026, 1, index), 45, "Series", "series-1"))
            .Concat([
                Record("m1", "Movie", new DateTime(2026, 2, 1), 90),
                Record("m2", "Movie", new DateTime(2026, 2, 2), 90)
            ]);

        var result = WrappedStatisticsCalculator.Calculate(records, "u1", 2026);

        Assert.Equal("Seriéfilo", result.ViewingProfile.Name);
        Assert.Contains("67", result.ViewingProfile.Description);
    }

    [Fact]
    public void DoesNotAssignProfileWithFewerThanFiveActivityRecords()
    {
        var records = Enumerable.Range(1, 4)
            .Select(index => Record($"m{index}", "Movie", new DateTime(2026, 1, index), 90));

        var result = WrappedStatisticsCalculator.Calculate(records, "u1", 2026);

        Assert.Equal("Aún por descubrir", result.ViewingProfile.Name);
    }

    [Fact]
    public void CountsRepeatedItemRowsAndAssignsRepeaterProfile()
    {
        var records = Enumerable.Range(1, 5)
            .Select(index => Record("same-movie", "Movie", new DateTime(2026, 1, index), 90));

        var result = WrappedStatisticsCalculator.Calculate(records, "u1", 2026);

        Assert.Equal(4, result.RepeatPlays);
        Assert.Equal("Repetidor", result.ViewingProfile.Name);
    }

    [Fact]
    public void DoesNotMergeDifferentMoviesThatShareTheSameTitle()
    {
        var records = new[]
        {
            Record("movie-id-1", "Movie", new DateTime(2026, 1, 1), 90) with { ItemName = "The Same Title" },
            Record("movie-id-2", "Movie", new DateTime(2026, 1, 2), 120) with { ItemName = "The Same Title" }
        };

        var result = WrappedStatisticsCalculator.Calculate(records, "u1", 2026);

        Assert.Equal(2, result.UniqueMovies);
        Assert.Equal(2, result.TopMovies.Count);
    }

    [Fact]
    public void DistinguishesSeriesWithTheSameNameWhenSeriesIdsExist()
    {
        var records = new[]
        {
            Record("episode-1", "Episode", new DateTime(2026, 1, 1), 45, "Same Series Name", "series-id-1"),
            Record("episode-2", "Episode", new DateTime(2026, 1, 2), 50, "Same Series Name", "series-id-2")
        };

        var result = WrappedStatisticsCalculator.Calculate(records, "u1", 2026);

        Assert.Equal(2, result.UniqueSeries);
        Assert.Equal(2, result.TopSeries.Count);
    }

    [Fact]
    public void CountsGenreOncePerRecordAndRanksByAccumulatedMinutes()
    {
        var records = new[]
        {
            Record("m1", "Movie", new DateTime(2026, 1, 1), 90, genres: ["Drama", "Drama", "Comedy"]),
            Record("m2", "Movie", new DateTime(2026, 1, 2), 60, genres: ["Drama"])
        };

        var result = WrappedStatisticsCalculator.Calculate(records, "u1", 2026);

        Assert.Equal(1, result.GenreDiversityCount);
        Assert.Equal("Comedia", result.TopGenres[0].Genre);
        Assert.Equal(90, result.TopGenres[0].MinutesWatched, 1);
        Assert.Equal(1, result.TopGenres.Single(item => item.Genre == "Comedia").Plays);
        Assert.DoesNotContain(result.TopGenres, item => item.Genre is "Drama" or "Romance" or "Drama y romance");
        Assert.Equal(90, result.TopGenres.Single(item => item.Genre == "Comedia").MinutesWatched, 1);
    }

    [Fact]
    public void OmitsDramaAndRomanceWhileRecognizingOtherGenres()
    {
        var record = Record(
            "genre-film",
            "Movie",
            new DateTime(2026, 3, 1),
            100,
            genres: ["Drama", "Romance", "Crime", "War", "Documentary", "Science Fiction", "Animation"]);

        var result = WrappedStatisticsCalculator.Calculate([record], "u1", 2026);

        Assert.Equal(5, result.GenreDiversityCount);
        Assert.DoesNotContain(result.TopGenres, item => item.Genre is "Drama" or "Romance" or "Drama y romance");
        Assert.Contains(result.TopGenres, item => item.Genre == "Crimen" && item.Plays == 1);
        Assert.Contains(result.TopGenres, item => item.Genre == "Bélico" && item.Plays == 1);
        Assert.Contains(result.TopGenres, item => item.Genre == "Documentales" && item.Plays == 1);
        Assert.Contains(result.TopGenres, item => item.Genre == "Ciencia ficción" && item.Plays == 1);
        Assert.Contains(result.TopGenres, item => item.Genre == "Animación" && item.Plays == 1);
    }
}
