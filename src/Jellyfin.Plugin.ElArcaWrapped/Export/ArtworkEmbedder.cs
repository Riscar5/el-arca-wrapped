using Jellyfin.Plugin.ElArcaWrapped.Statistics;
using MediaBrowser.Controller.Drawing;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Drawing;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.ElArcaWrapped.Export;

/// <summary>Embeds small primary-image thumbnails into a standalone report when available.</summary>
public sealed class ArtworkEmbedder
{
    private const int MaxImageBytes = 400 * 1024;
    private const int MaxDecadeImageBytes = 48 * 1024;
    private readonly ILibraryManager _libraryManager;
    private readonly IImageProcessor _imageProcessor;
    private readonly ILogger<ArtworkEmbedder> _logger;

    public ArtworkEmbedder(ILibraryManager libraryManager, IImageProcessor imageProcessor, ILogger<ArtworkEmbedder> logger)
    {
        _libraryManager = libraryManager;
        _imageProcessor = imageProcessor;
        _logger = logger;
    }

    public async Task<WrappedReportData> EmbedAsync(WrappedReportData report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var movies = await EmbedItemsAsync(report.Statistics.TopMovies, preferSeriesArtwork: false).ConfigureAwait(false);
        var favourites = await EmbedItemsAsync(report.Statistics.FavoriteMovies, preferSeriesArtwork: false).ConfigureAwait(false);
        var series = await EmbedItemsAsync(report.Statistics.TopSeries, preferSeriesArtwork: true).ConfigureAwait(false);
        var decades = await EmbedDecadeMoviesAsync(report.Statistics.MovieDecades).ConfigureAwait(false);
        return report with
        {
            Statistics = report.Statistics with
            {
                TopMovies = movies,
                FavoriteMovies = favourites,
                TopSeries = series,
                MovieDecades = decades
            }
        };
    }

    private async Task<IReadOnlyList<RankedItem>> EmbedItemsAsync(IReadOnlyList<RankedItem> ranked, bool preferSeriesArtwork)
    {
        var result = new List<RankedItem>(ranked.Count);
        foreach (var item in ranked)
        {
            if (item.ArtworkDataUri is not null || item.ArtworkItemId is not { } itemId)
            {
                result.Add(item);
                continue;
            }

            var dataUri = await TryEmbedArtworkAsync(
                itemId, preferSeriesArtwork, 320, 480, 78, MaxImageBytes, item.Name).ConfigureAwait(false);
            result.Add(dataUri is null ? item : item with { ArtworkDataUri = dataUri });
        }

        return result;
    }

    private async Task<IReadOnlyList<DecadeActivity>> EmbedDecadeMoviesAsync(IReadOnlyList<DecadeActivity> decades)
    {
        var result = new List<DecadeActivity>(decades.Count);
        foreach (var decade in decades)
        {
            var sourceMovies = decade.Movies ?? Array.Empty<DecadeMovie>();
            var movies = new List<DecadeMovie>(sourceMovies.Count);
            foreach (var movie in sourceMovies)
            {
                if (movie.ArtworkDataUri is not null || movie.ArtworkItemId is not { } itemId)
                {
                    movies.Add(movie);
                    continue;
                }

                // Decade posters are deliberately smaller than ranking posters. They are
                // displayed as compact cards and capped to avoid bloating a standalone export.
                var dataUri = await TryEmbedArtworkAsync(
                    itemId, false, 180, 270, 65, MaxDecadeImageBytes, movie.Title).ConfigureAwait(false);
                movies.Add(dataUri is null ? movie : movie with { ArtworkDataUri = dataUri });
            }

            result.Add(decade with { Movies = movies });
        }

        return result;
    }

    private async Task<string?> TryEmbedArtworkAsync(
        Guid itemId,
        bool preferSeriesArtwork,
        int maxWidth,
        int maxHeight,
        int quality,
        int maxBytes,
        string itemName)
    {
        try
        {
            var libraryItem = _libraryManager.GetItemById(itemId);
            // Ranked series currently carry a representative episode ID; resolve the parent
            // series so the exported artwork is a series poster rather than episode still.
            if (preferSeriesArtwork && libraryItem is Episode episode && episode.Series is { } parentSeries)
            {
                libraryItem = parentSeries;
            }

            var image = libraryItem?.GetImageInfo(ImageType.Primary, 0);
            if (libraryItem is null || image is null || string.IsNullOrWhiteSpace(image.Path))
            {
                return null;
            }

            var options = new ImageProcessingOptions
            {
                Item = libraryItem,
                ItemId = libraryItem.Id,
                Image = image,
                MaxWidth = maxWidth,
                MaxHeight = maxHeight,
                Quality = quality,
                SupportedOutputFormats = [ImageFormat.Jpg]
            };

            var processed = await _imageProcessor.ProcessImage(options).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(processed.Path) || !File.Exists(processed.Path))
            {
                return null;
            }

            var fileInfo = new FileInfo(processed.Path);
            if (fileInfo.Length <= 0 || fileInfo.Length > maxBytes)
            {
                return null;
            }

            var bytes = await File.ReadAllBytesAsync(processed.Path).ConfigureAwait(false);
            if (bytes.Length <= 0 || bytes.Length > maxBytes)
            {
                return null;
            }

            return "data:image/jpeg;base64," + Convert.ToBase64String(bytes);
        }
        catch (Exception exception)
        {
            _logger.LogDebug(exception, "Could not embed artwork for Wrapped item {ItemName}", itemName);
            return null;
        }
    }
}
