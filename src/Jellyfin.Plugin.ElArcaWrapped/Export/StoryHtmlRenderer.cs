using System.Globalization;
using System.Net;
using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;

namespace Jellyfin.Plugin.ElArcaWrapped.Export;

/// <summary>Builds a short, data-driven story above the complete annual report.</summary>
internal static class StoryHtmlRenderer
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

    public static void Append(StringBuilder sb, WrappedReportData report, string preset, string? serverLogoDataUri)
    {
        ArgumentNullException.ThrowIfNull(sb);
        ArgumentNullException.ThrowIfNull(report);

        var stats = report.Statistics;
        const int chapterCount = 6;

        sb.Append("<section id=\"story-experience\" class=\"story-experience\" data-story-experience aria-label=\"El Arca Wrapped interactivo\">");
        sb.Append("<div class=\"story-topbar\">");
        sb.Append("<div class=\"story-brand\"><span>EL ARCA</span><strong>WRAPPED</strong></div>");
        sb.Append("<div class=\"story-current\"><span>ESTÁS VIENDO</span><strong data-story-current>Tu año en imágenes</strong></div>");
        sb.Append("<a class=\"story-report-button\" href=\"#full-report\" data-story-open-report>Ver datos completos <span aria-hidden=\"true\">↗</span></a>");
        sb.Append("</div>");

        sb.Append("<div class=\"story-stage\"><div class=\"story-track\" data-story-track role=\"region\" aria-roledescription=\"historia interactiva\" aria-label=\"Desliza horizontalmente para cambiar de sección\" tabindex=\"0\">");
        sb.Append("<section id=\"story-cover\" class=\"story-chapter story-cover\" data-story-chapter data-story-title=\"Tu año en imágenes\" role=\"group\" aria-roledescription=\"portada\" aria-label=\"Portada del Wrapped\"><div class=\"story-chapter-scroll story-cover-scroll\" data-story-scroll tabindex=\"0\" aria-label=\"Desplázate verticalmente por la portada\">");
        ThemeCompositionRenderer.AppendHeaderAndHero(sb, report, serverLogoDataUri, preset);
        sb.Append("</div></section>");

        AppendNumbersChapter(sb, stats);
        AppendFormatsChapter(sb, stats);
        AppendTopTitlesChapter(sb, stats);
        AppendMonthlyChapter(sb, stats, preset);
        AppendSignatureChapter(sb, stats);
        sb.Append("</div></div>");

        sb.Append("<nav class=\"story-controls\" data-story-controls hidden aria-label=\"Navegación entre secciones\">");
        sb.Append("<button class=\"story-nav-button story-nav-previous\" type=\"button\" data-story-prev disabled aria-label=\"Sección anterior\"><span aria-hidden=\"true\">←</span><span class=\"story-nav-word\">Anterior</span></button>");
        sb.Append("<div class=\"story-nav-center\"><div class=\"story-nav-meta\"><span data-story-status>01 / ");
        sb.Append(chapterCount.ToString(CultureInfo.InvariantCulture));
        sb.Append("</span><span class=\"story-nav-hint\" data-story-hint>DESLIZA PARA CONTINUAR</span></div><div class=\"story-progress\" data-story-progress role=\"progressbar\" aria-label=\"Progreso del Wrapped\" aria-valuemin=\"1\" aria-valuemax=\"");
        sb.Append(chapterCount.ToString(CultureInfo.InvariantCulture));
        sb.Append("\" aria-valuenow=\"1\"><span data-story-progress-fill></span></div><div class=\"story-dots\" data-story-dots aria-label=\"Ir directamente a una sección\"></div></div>");
        sb.Append("<button class=\"story-nav-button story-nav-next\" type=\"button\" data-story-next aria-label=\"Siguiente sección\"><span class=\"story-nav-word\">Siguiente</span><span aria-hidden=\"true\">→</span></button>");
        sb.Append("</nav></section>");
    }

    private static void AppendNumbersChapter(StringBuilder sb, WrappedStatistics stats)
    {
        BeginChapter(sb, 1, "EL AÑO EN CIFRAS", "Un año lleno de historias.", "Este es el resumen de toda la actividad registrada.");
        sb.Append("<div class=\"story-stat-grid\">");
        Metric(sb, FormatHours(stats.TotalMinutesWatched), "horas de visionado");
        Metric(sb, stats.TotalPlays.ToString("N0", CultureInfo.InvariantCulture), "registros de reproducción");
        Metric(sb, stats.ActiveDays.ToString("N0", CultureInfo.InvariantCulture), "días con actividad");
        Metric(sb, stats.UniqueEpisodes.ToString("N0", CultureInfo.InvariantCulture), "capítulos distintos");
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
        FormatMetric(sb, "Series", stats.EpisodePlays, stats.EpisodeMinutesWatched, stats.EpisodeViewingSharePercent, "episode");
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
        ThemeCompositionRenderer.AppendMonthlyChart(sb, stats.MonthlyActivity, preset, "story");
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
        BeginChapter(sb, 5, "TU FIRMA DE VISIONADO", "Las pequeñas cosas que definen el año.", "Tu perfil, todos tus géneros y las épocas del cine que han formado parte de tu año.");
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
            var genres = stats.TopGenres;
            var maximum = Math.Max(1, genres.Max(item => item.MinutesWatched));
            sb.Append("<div class=\"story-genre-list\"><h4>Todos tus géneros</h4>");
            foreach (var genre in genres)
            {
                var width = Math.Clamp(genre.MinutesWatched / maximum * 100, 0, 100).ToString("0.#", CultureInfo.InvariantCulture);
                var titles = genre.Titles ?? Array.Empty<string>();
                sb.Append("<details class=\"story-genre-item\"><summary class=\"story-genre-summary\"><span class=\"story-genre-heading\"><strong>");
                sb.Append(E(genre.Genre));
                sb.Append("</strong><span>");
                sb.Append(FormatMinutes(genre.MinutesWatched));
                sb.Append(" · ");
                sb.Append(titles.Count.ToString("N0", CultureInfo.InvariantCulture));
                sb.Append(titles.Count == 1 ? " título" : " títulos");
                sb.Append("</span></span><span class=\"story-genre-track\"><span style=\"width:");
                sb.Append(width);
                sb.Append("%\"></span></span></summary><ul class=\"story-genre-title-list\">");
                if (titles.Count == 0)
                {
                    sb.Append("<li class=\"genre-title-empty\">No hay títulos asociados.</li>");
                }
                else
                {
                    foreach (var title in titles)
                    {
                        sb.Append("<li>");
                        sb.Append(E(title));
                        sb.Append("</li>");
                    }
                }
                sb.Append("</ul></details>");
            }
            sb.Append("</div>");
        }
        else
        {
            sb.Append("<p class=\"story-chapter-note\">No hay etiquetas de género disponibles para este periodo.</p>");
        }

        AppendSignatureDecades(sb, stats.MovieDecades);
        sb.Append("<div class=\"story-ending\"><span>FIN DE ESTE RECORRIDO</span><strong>Tu próxima historia empieza cuando le das al play.</strong><a class=\"story-restart-button\" href=\"#story-cover\" data-story-restart>Volver a la portada <span aria-hidden=\"true\">↺</span></a></div>");
        EndChapter(sb);
    }

    private static void AppendSignatureDecades(StringBuilder sb, IReadOnlyList<DecadeActivity> decades)
    {
        sb.Append("<div class=\"story-signature-decades\"><h4>Las décadas de tus películas</h4><p class=\"story-chapter-note\">Abre cada década para descubrir las películas, sus carátulas y el año de estreno.</p>");
        if (decades.Count == 0)
        {
            sb.Append("<p class=\"story-chapter-note\">No hay películas con año de producción disponible para agrupar por décadas.</p></div>");
            return;
        }

        var maximum = Math.Max(1, decades.Max(item => item.MinutesWatched));
        sb.Append("<div class=\"story-decade-list\">");
        foreach (var decade in decades.OrderBy(item => item.Decade))
        {
            var movies = decade.Movies ?? Array.Empty<DecadeMovie>();
            var width = Math.Clamp(decade.MinutesWatched / maximum * 100, 0, 100).ToString("0.#", CultureInfo.InvariantCulture);
            sb.Append("<details class=\"story-decade-item\"><summary><span class=\"story-decade-title\">");
            sb.Append(decade.Decade.ToString(CultureInfo.InvariantCulture));
            sb.Append("s</span><span class=\"story-decade-meta\">");
            sb.Append(movies.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(movies.Count == 1 ? " película" : " películas");
            sb.Append(" · ");
            sb.Append(decade.Plays.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(decade.Plays == 1 ? " registro" : " registros");
            sb.Append("</span><strong class=\"story-decade-time\">");
            sb.Append(FormatMinutes(decade.MinutesWatched));
            sb.Append("</strong><span class=\"story-decade-bar\"><span style=\"width:");
            sb.Append(width);
            sb.Append("%\"></span></span></summary><div class=\"story-decade-grid\">");

            foreach (var movie in movies.OrderByDescending(item => item.MinutesWatched)
                         .ThenBy(item => item.Title, StringComparer.OrdinalIgnoreCase))
            {
                sb.Append("<article class=\"story-decade-movie\">");
                if (IsEmbeddedImage(movie.ArtworkDataUri))
                {
                    sb.Append("<img class=\"story-decade-poster\" src=\"");
                    sb.Append(E(movie.ArtworkDataUri!));
                    sb.Append("\" alt=\"Carátula de ");
                    sb.Append(E(movie.Title));
                    sb.Append("\" loading=\"lazy\" decoding=\"async\">");
                }
                else
                {
                    sb.Append("<span class=\"story-decade-poster story-decade-poster-placeholder\" aria-hidden=\"true\"></span>");
                }

                sb.Append("<span class=\"story-decade-copy\"><strong>");
                sb.Append(E(movie.Title));
                sb.Append("</strong><small>");
                sb.Append(movie.ProductionYear.ToString(CultureInfo.InvariantCulture));
                sb.Append(" · ");
                sb.Append(movie.Plays.ToString("N0", CultureInfo.InvariantCulture));
                sb.Append(movie.Plays == 1 ? " registro" : " registros");
                sb.Append("</small><b>");
                sb.Append(FormatMinutes(movie.MinutesWatched));
                sb.Append("</b></span></article>");
            }

            sb.Append("</div></details>");
        }
        sb.Append("</div></div>");
    }

    private static void BeginChapter(StringBuilder sb, int number, string kicker, string heading, string summary)
    {
        sb.Append("<section class=\"story-chapter\" data-story-chapter data-story-title=\"");
        sb.Append(E(heading));
        sb.Append("\" role=\"group\" aria-roledescription=\"sección\" aria-label=\"");
        sb.Append(E(heading));
        sb.Append("\"><div class=\"story-chapter-scroll\" data-story-scroll tabindex=\"0\" aria-label=\"Contenido de ");
        sb.Append(E(heading));
        sb.Append("\"><div class=\"story-chapter-content\"><p class=\"story-chapter-kicker\">");
        sb.Append(number.ToString("00", CultureInfo.InvariantCulture));
        sb.Append(" / ");
        sb.Append(E(kicker));
        sb.Append("</p><h3>");
        sb.Append(E(heading));
        sb.Append("</h3><p class=\"story-chapter-summary\">");
        sb.Append(E(summary));
        sb.Append("</p>");
    }

    private static void EndChapter(StringBuilder sb) => sb.Append("</div></div></section>");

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
