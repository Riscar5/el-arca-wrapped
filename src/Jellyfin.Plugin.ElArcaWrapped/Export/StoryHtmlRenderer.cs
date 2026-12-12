using System.Globalization;
using System.Net;
using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;

namespace Jellyfin.Plugin.ElArcaWrapped.Export;

/// <summary>Builds a short, data-driven story above the complete annual report.</summary>
internal static class StoryHtmlRenderer
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

    public static void Append(StringBuilder sb, WrappedReportData report, string preset)
    {
        ArgumentNullException.ThrowIfNull(sb);
        ArgumentNullException.ThrowIfNull(report);

        var stats = report.Statistics;
        const int chapterCount = 5;

        sb.Append("<section class=\"story-experience\" data-story-experience aria-labelledby=\"story-heading\">");
        sb.Append("<div class=\"story-experience-head\"><div><p class=\"kicker\">TU AÑO EN CINCO MOMENTOS</p><h2 id=\"story-heading\">Tu historia de ");
        sb.Append(report.Year.ToString(CultureInfo.InvariantCulture));
        sb.Append(".</h2><p class=\"muted\">Una selección de datos reales de tu historial de visionado.</p></div><a class=\"story-full-report-link\" href=\"#full-report\">Ver informe completo ↓</a></div>");

        sb.Append("<div class=\"story-controls\" data-story-controls hidden aria-label=\"Controles de la historia\">");
        sb.Append("<button class=\"story-nav-button\" type=\"button\" data-story-prev disabled aria-label=\"Capítulo anterior\">← Anterior</button>");
        sb.Append("<span class=\"story-status\" data-story-status aria-live=\"polite\">Capítulo 1 de ");
        sb.Append(chapterCount.ToString(CultureInfo.InvariantCulture));
        sb.Append("</span><div class=\"story-progress\" data-story-progress role=\"progressbar\" aria-label=\"Progreso de la historia\" aria-valuemin=\"1\" aria-valuemax=\"");
        sb.Append(chapterCount.ToString(CultureInfo.InvariantCulture));
        sb.Append("\" aria-valuenow=\"1\"><span data-story-progress-fill></span></div><div class=\"story-dots\" data-story-dots aria-label=\"Ir a un capítulo\"></div>");
        sb.Append("<button class=\"story-nav-button\" type=\"button\" data-story-next aria-label=\"Siguiente capítulo\">Siguiente →</button></div>");

        sb.Append("<div class=\"story-track\" data-story-track role=\"region\" aria-roledescription=\"historia\" aria-label=\"Capítulos interactivos\" tabindex=\"0\">");
        AppendNumbersChapter(sb, report, stats);
        AppendFormatsChapter(sb, stats);
        AppendTopTitlesChapter(sb, stats);
        AppendMonthlyChapter(sb, stats, preset);
        AppendSignatureChapter(sb, stats);
        sb.Append("</div></section>");
    }

    private static void AppendNumbersChapter(StringBuilder sb, WrappedReportData report, WrappedStatistics stats)
    {
        BeginChapter(sb, 1, "EL AÑO EN CIFRAS", "Un año lleno de historias.", "Este es el resumen de toda la actividad registrada.");
        sb.Append("<p class=\"story-chapter-user\">");
        sb.Append(E(report.DisplayName));
        sb.Append("</p><div class=\"story-stat-grid\">");
        Metric(sb, FormatHours(stats.TotalMinutesWatched), "horas de visionado");
        Metric(sb, stats.TotalPlays.ToString("N0", CultureInfo.InvariantCulture), "registros de reproducción");
        Metric(sb, stats.ActiveDays.ToString("N0", CultureInfo.InvariantCulture), "días con actividad");
        Metric(sb, (stats.UniqueMovies + stats.UniqueSeries).ToString("N0", CultureInfo.InvariantCulture), "películas y series distintas");
        sb.Append("</div>");
        if (stats.MonthsWithActivity > 0)
        {
            sb.Append("<p class=\"story-chapter-note\">Hubo actividad en <strong>");
            sb.Append(stats.MonthsWithActivity.ToString(CultureInfo.InvariantCulture));
            sb.Append(" de los 12 meses</strong> del periodo.</p>");
        }
        else
        {
            sb.Append("<p class=\"story-chapter-note\">No hay actividad registrada para resumir este año.</p>");
        }
        EndChapter(sb);
    }

    private static void AppendFormatsChapter(StringBuilder sb, WrappedStatistics stats)
    {
        BeginChapter(sb, 2, "TU MEZCLA AUDIOVISUAL", "Películas y series, a tu manera.", "El reparto se calcula con los minutos registrados para cada formato.");
        FormatMetric(sb, "Películas", stats.MoviePlays, stats.MovieMinutesWatched, stats.MovieViewingSharePercent, "movie");
        FormatMetric(sb, "Episodios", stats.EpisodePlays, stats.EpisodeMinutesWatched, stats.EpisodeViewingSharePercent, "episode");
        sb.Append("<p class=\"story-chapter-note\">Contenidos distintos: <strong>");
        sb.Append(stats.UniqueMovies.ToString("N0", CultureInfo.InvariantCulture));
        sb.Append(" películas</strong> y <strong>");
        sb.Append(stats.UniqueSeries.ToString("N0", CultureInfo.InvariantCulture));
        sb.Append(" series</strong>.</p>");
        EndChapter(sb);
    }

    private static void FormatMetric(StringBuilder sb, string label, int plays, double minutes, double share, string kind)
    {
        var width = Math.Clamp(share, 0, 100).ToString("0.#", CultureInfo.InvariantCulture);
        sb.Append("<div class=\"story-format-row story-format-");
        sb.Append(kind);
        sb.Append("\"><div class=\"story-format-label\"><strong>");
        sb.Append(E(label));
        sb.Append("</strong><span>");
        sb.Append(plays.ToString("N0", CultureInfo.InvariantCulture));
        sb.Append(plays == 1 ? " registro" : " registros");
        sb.Append(" · ");
        sb.Append(FormatHours(minutes));
        sb.Append("</span></div><strong class=\"story-format-share\">");
        sb.Append(share.ToString("0", CultureInfo.InvariantCulture));
        sb.Append("%</strong><div class=\"story-format-track\"><span style=\"width:");
        sb.Append(width);
        sb.Append("%\"></span></div></div>");
    }

    private static void AppendTopTitlesChapter(StringBuilder sb, WrappedStatistics stats)
    {
        BeginChapter(sb, 3, "LAS HISTORIAS DESTACADAS", "Los títulos que más tiempo te acompañaron.", "Selección ordenada por minutos de visionado acumulados.");
        sb.Append("<div class=\"story-top-grid\">");
        AppendTopGroup(sb, "Películas", stats.TopMovies);
        AppendTopGroup(sb, "Series", stats.TopSeries);
        sb.Append("</div>");
        EndChapter(sb);
    }

    private static void AppendTopGroup(StringBuilder sb, string heading, IReadOnlyList<RankedItem> items)
    {
        sb.Append("<div class=\"story-top-group\"><h4>");
        sb.Append(E(heading));
        sb.Append("</h4>");
        var topItems = items.Take(3).ToArray();
        if (topItems.Length == 0)
        {
            sb.Append("<p class=\"muted\">No hay datos suficientes.</p>");
        }

        for (var i = 0; i < topItems.Length; i++)
        {
            var item = topItems[i];
            sb.Append("<article class=\"story-top-item\">");
            if (IsEmbeddedImage(item.ArtworkDataUri))
            {
                sb.Append("<img class=\"story-poster\" src=\"");
                sb.Append(E(item.ArtworkDataUri!));
                sb.Append("\" alt=\"\" loading=\"lazy\">");
            }
            else
            {
                sb.Append("<span class=\"story-poster story-poster-placeholder\" aria-hidden=\"true\"></span>");
            }
            sb.Append("<div class=\"story-top-copy\"><small>");
            sb.Append((i + 1).ToString("00", CultureInfo.InvariantCulture));
            sb.Append("</small><strong>");
            sb.Append(E(item.Name));
            sb.Append("</strong><span>");
            sb.Append(FormatMinutes(item.MinutesWatched));
            sb.Append(" · ");
            sb.Append(item.Plays.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(item.Plays == 1 ? " registro" : " registros");
            sb.Append("</span></div></article>");
        }
        sb.Append("</div>");
    }

    private static void AppendMonthlyChapter(StringBuilder sb, WrappedStatistics stats, string preset)
    {
        BeginChapter(sb, 4, "EL RITMO DE TU AÑO", "Cada mes tuvo su propio pulso.", "La actividad mensual se muestra con los datos disponibles en Jellystat.");
        sb.Append("<div class=\"story-monthly-chart\">");
        ThemeCompositionRenderer.AppendMonthlyChart(sb, stats.MonthlyActivity, preset);
        sb.Append("</div>");
        if (stats.PeakMonth is { } peakMonth)
        {
            sb.Append("<p class=\"story-chapter-note\">Tu mes con más minutos registrados fue <strong>");
            sb.Append(E(Spanish.DateTimeFormat.GetMonthName(peakMonth)));
            sb.Append("</strong>, con <strong>");
            sb.Append(FormatHours(stats.PeakMonthMinutesWatched));
            sb.Append("</strong>.</p>");
        }
        else
        {
            sb.Append("<p class=\"story-chapter-note\">Todavía no hay un mes destacado con los datos disponibles.</p>");
        }
        EndChapter(sb);
    }

    private static void AppendSignatureChapter(StringBuilder sb, WrappedStatistics stats)
    {
        BeginChapter(sb, 5, "TU FIRMA DE VISIONADO", "Las pequeñas cosas que definen el año.", "Indicadores descriptivos calculados a partir de los registros disponibles.");
        sb.Append("<div class=\"story-profile\"><span class=\"story-profile-label\">TU PERFIL INDICATIVO</span><strong>");
        sb.Append(E(stats.ViewingProfile.Name));
        sb.Append("</strong><p>");
        sb.Append(E(stats.ViewingProfile.Description));
        sb.Append("</p></div>");

        sb.Append("<div class=\"story-signature-grid\">");
        Metric(sb, stats.LongestStreakDays.ToString(CultureInfo.InvariantCulture) + " días", "racha más larga");
        Metric(sb, FormatMinutes(stats.LongestPlayMinutes), "registro individual más largo");
        Metric(sb, stats.GenreDiversityCount.ToString(CultureInfo.InvariantCulture), "géneros identificados");
        sb.Append("</div>");

        if (stats.TopGenres.Count > 0)
        {
            var topGenres = stats.TopGenres.Take(3).ToArray();
            sb.Append("<div class=\"story-genre-list\"><h4>Tus géneros más presentes</h4>");
            var maximum = Math.Max(1, topGenres.Max(item => item.MinutesWatched));
            foreach (var genre in topGenres)
            {
                var width = Math.Clamp(genre.MinutesWatched / maximum * 100, 0, 100).ToString("0.#", CultureInfo.InvariantCulture);
                sb.Append("<div class=\"story-genre-row\"><div><strong>");
                sb.Append(E(genre.Genre));
                sb.Append("</strong><span>");
                sb.Append(FormatMinutes(genre.MinutesWatched));
                sb.Append("</span></div><div class=\"story-genre-track\"><span style=\"width:");
                sb.Append(width);
                sb.Append("%\"></span></div></div>");
            }
            sb.Append("</div>");
        }
        EndChapter(sb);
    }

    private static void BeginChapter(StringBuilder sb, int number, string kicker, string heading, string summary)
    {
        sb.Append("<section class=\"story-chapter\" data-story-chapter role=\"group\" aria-roledescription=\"capítulo\" aria-label=\"Capítulo ");
        sb.Append(number.ToString(CultureInfo.InvariantCulture));
        sb.Append(": ");
        sb.Append(E(heading));
        sb.Append("\"><p class=\"story-chapter-kicker\">");
        sb.Append(number.ToString("00", CultureInfo.InvariantCulture));
        sb.Append(" / ");
        sb.Append(E(kicker));
        sb.Append("</p><h3>");
        sb.Append(E(heading));
        sb.Append("</h3><p class=\"story-chapter-summary\">");
        sb.Append(E(summary));
        sb.Append("</p>");
    }

    private static void EndChapter(StringBuilder sb) => sb.Append("</section>");

    private static void Metric(StringBuilder sb, string value, string label)
    {
        sb.Append("<article class=\"story-metric\"><strong>");
        sb.Append(E(value));
        sb.Append("</strong><span>");
        sb.Append(E(label));
        sb.Append("</span></article>");
    }

    private static bool IsEmbeddedImage(string? value) =>
        !string.IsNullOrWhiteSpace(value)
        && (value.StartsWith("data:image/jpeg;base64,", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("data:image/png;base64,", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("data:image/webp;base64,", StringComparison.OrdinalIgnoreCase));

    private static string FormatHours(double minutes) => (minutes / 60).ToString("N1", CultureInfo.InvariantCulture) + " h";
    private static string FormatMinutes(double minutes) => minutes < 60
        ? Math.Round(minutes).ToString("N0", CultureInfo.InvariantCulture) + " min"
        : $"{(int)(minutes / 60)} h {Math.Round(minutes % 60):N0} min";
    private static string E(string value) => WebUtility.HtmlEncode(value);
}
